using Microsoft.EntityFrameworkCore;
using SmartMealService.Client;

namespace SmartMealService.ConsoleApp;

internal sealed class DishRepository(string connectionString)
{
    private const string DishesTable = "dishes";

    private readonly string _connectionString = connectionString;

    public async Task InitializeAsync(CancellationToken cancellationToken)
    {
        await using DishesDbContext context = CreateDishesContext();
        await context.Database.MigrateAsync(cancellationToken);
    }

    public async Task SaveDishesAsync(IEnumerable<Dish> dishes, CancellationToken cancellationToken)
    {
        Dictionary<string, Dish> latestDishesByArticle = new(StringComparer.Ordinal);
        foreach (Dish dish in dishes)
        {
            latestDishesByArticle[dish.Article] = dish;
        }

        if (latestDishesByArticle.Count == 0)
        {
            return;
        }

        await using DishesDbContext context = CreateDishesContext();
        List<string> articles = latestDishesByArticle.Keys.ToList();
        Dictionary<string, DishEntity> existingDishes = await context.Dishes
            .Where(dish => articles.Contains(dish.Article))
            .ToDictionaryAsync(dish => dish.Article, StringComparer.Ordinal, cancellationToken);

        DateTimeOffset updatedAt = DateTimeOffset.UtcNow;

        foreach (Dish dish in latestDishesByArticle.Values)
        {
            if (existingDishes.TryGetValue(dish.Article, out DishEntity? existingDish))
            {
                existingDish.Id = dish.Id;
                existingDish.Name = dish.Name;
                existingDish.Price = dish.Price;
                existingDish.IsWeighted = dish.IsWeighted;
                existingDish.FullPath = dish.FullPath;
                existingDish.UpdatedAt = updatedAt;

                continue;
            }

            context.Dishes.Add(DishEntity.Create(dish, updatedAt));
        }

        await context.SaveChangesAsync(cancellationToken);
    }

    private DishesDbContext CreateDishesContext() => new(_connectionString);

    internal sealed class DishesDbContext(string connectionString) : DbContext
    {
        public DbSet<DishEntity> Dishes => Set<DishEntity>();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseNpgsql(connectionString);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<DishEntity>(entity =>
            {
                entity.ToTable(DishesTable);
                entity.HasKey(dish => dish.Article);

                entity.Property(dish => dish.Article)
                    .HasColumnName("article");
                entity.Property(dish => dish.Id)
                    .HasColumnName("id");
                entity.Property(dish => dish.Name)
                    .HasColumnName("name");
                entity.Property(dish => dish.Price)
                    .HasColumnName("price")
                    .HasColumnType("numeric(18, 2)");
                entity.Property(dish => dish.IsWeighted)
                    .HasColumnName("is_weighted");
                entity.Property(dish => dish.FullPath)
                    .HasColumnName("full_path");
                entity.Property(dish => dish.UpdatedAt)
                    .HasColumnName("updated_at");
            });
        }
    }

    internal sealed class DishEntity
    {
        public string Article { get; set; } = string.Empty;

        public string Id { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;

        public decimal Price { get; set; }

        public bool IsWeighted { get; set; }

        public string FullPath { get; set; } = string.Empty;

        public DateTimeOffset UpdatedAt { get; set; }

        public static DishEntity Create(Dish dish, DateTimeOffset updatedAt) => new()
        {
            Article = dish.Article,
            Id = dish.Id,
            Name = dish.Name,
            Price = dish.Price,
            IsWeighted = dish.IsWeighted,
            FullPath = dish.FullPath,
            UpdatedAt = updatedAt
        };
    }
}
