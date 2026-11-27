using System.Linq;
using BookStore.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Data;

public class BookStoreDbContext : DbContext
{
    public BookStoreDbContext(DbContextOptions<BookStoreDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users { get; set; } = null!;
    public DbSet<University> Universities { get; set; } = null!;
    public DbSet<Department> Departments { get; set; } = null!;
    public DbSet<Course> Courses { get; set; } = null!;
    public DbSet<Book> Books { get; set; } = null!;
    public DbSet<CourseBook> CourseBooks { get; set; } = null!;
    public DbSet<ResaleBook> ResaleBooks { get; set; } = null!;
    public DbSet<StudyPlan> StudyPlans { get; set; } = null!;
    public DbSet<StudyPlanTask> StudyPlanTasks { get; set; } = null!;
    public DbSet<ReadingProgress> ReadingProgresses { get; set; } = null!;
    public DbSet<StudyMaterial> StudyMaterials { get; set; } = null!;
    public DbSet<WishlistItem> WishlistItems { get; set; } = null!;
    public DbSet<PriceAlert> PriceAlerts { get; set; } = null!;
    public DbSet<Quiz> Quizzes { get; set; } = null!;
    public DbSet<QuizQuestion> QuizQuestions { get; set; } = null!;
    public DbSet<QuizResult> QuizResults { get; set; } = null!;
    public DbSet<Order> Orders { get; set; } = null!;
    public DbSet<OrderItem> OrderItems { get; set; } = null!;
    public DbSet<AiConversation> AiConversations { get; set; } = null!;
    public DbSet<AiMessage> AiMessages { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // 1. Configure all decimal properties to decimal(18,2)
        foreach (var property in modelBuilder.Model.GetEntityTypes()
                     .SelectMany(t => t.GetProperties())
                     .Where(p => p.ClrType == typeof(decimal) || p.ClrType == typeof(decimal?)))
        {
            property.SetColumnType("decimal(18,2)");
        }

        // 2. CourseBook relationships
        modelBuilder.Entity<CourseBook>(entity =>
        {
            entity.HasKey(cb => cb.Id);

            entity.HasOne(cb => cb.Course)
                .WithMany(c => c.CourseBooks)
                .HasForeignKey(cb => cb.CourseId)
                .OnDelete(DeleteBehavior.ClientSetNull);

            entity.HasOne(cb => cb.Book)
                .WithMany(b => b.CourseBooks)
                .HasForeignKey(cb => cb.BookId)
                .OnDelete(DeleteBehavior.ClientSetNull);
        });

        // 3. Quiz relationships
        modelBuilder.Entity<Quiz>(entity =>
        {
            entity.HasKey(q => q.Id);

            entity.HasMany(q => q.QuizQuestions)
                .WithOne(qq => qq.Quiz)
                .HasForeignKey(qq => qq.QuizId);
        });

        // 4. ResaleBook relationship
        modelBuilder.Entity<ResaleBook>(entity =>
        {
            entity.HasKey(rb => rb.Id);

            entity.HasOne(rb => rb.Seller)
                .WithMany(u => u.Resales)
                .HasForeignKey(rb => rb.SellerId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // 5. Order relationships (Connected to User.Orders to stop shadow UserId1)
        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(o => o.Id);

            entity.HasOne(o => o.User)
                .WithMany(u => u.Orders)
                .HasForeignKey(o => o.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // 6. OrderItem relationships (Connected to Book.OrderItems and Order.OrderItems to stop shadow BookId1)
        modelBuilder.Entity<OrderItem>(entity =>
        {
            entity.HasKey(oi => oi.Id);

            entity.HasOne(oi => oi.Book)
                .WithMany(b => b.OrderItems)
                .HasForeignKey(oi => oi.BookId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(oi => oi.Order)
                .WithMany(o => o.OrderItems)
                .HasForeignKey(oi => oi.OrderId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // 7. PriceAlert relationships
        modelBuilder.Entity<PriceAlert>(entity =>
        {
            entity.HasKey(pa => pa.Id);

            entity.HasOne(pa => pa.Book)
                .WithMany(b => b.PriceAlerts)
                .HasForeignKey(pa => pa.BookId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}