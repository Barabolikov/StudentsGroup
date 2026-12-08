using Microsoft.EntityFrameworkCore;
using StudentRecords.Models;

namespace StudentRecords.Data;

// Контекст бази даних: одиниця роботи з БД (відстеження змін, SaveChanges) і точка доступу до таблиць.
// Реєструється в Program.cs через AddDbContext — час життя Scoped (один екземпляр на HTTP-запит).
public class AppDbContext : DbContext
{
    // Параметри (провайдер SQL Server, рядок підключення) передає контейнер залежностей
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    // Кожна властивість DbSet<T> відповідає таблиці
    public DbSet<Group> Groups => Set<Group>();
    public DbSet<Student> Students => Set<Student>();

    // Fluent API: те, що неможливо (або незручно) описати атрибутами
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Group>(e =>
        {
            // Шифр групи унікальний
            e.HasIndex(g => g.Code).IsUnique();
        });

        modelBuilder.Entity<Student>(e =>
        {
            // Зв'язок «один до багатьох»: у студента одна група, у групи багато студентів.
            // DeleteBehavior.Restrict — групу, у якій є студенти, видалити не можна
            // (за Cascade разом з групою видалилися б і всі її студенти).
            e.HasOne(s => s.Group)
             .WithMany(g => g.Students)
             .HasForeignKey(s => s.GroupId)
             .OnDelete(DeleteBehavior.Restrict);

            // Email студента унікальний (раніше перевірявся лише в коді сторінки)
            e.HasIndex(s => s.Email).IsUnique();

            // Телефон у форматі +380XXXXXXXXX — 13 символів
            e.Property(s => s.Phone).HasMaxLength(13);

            // Дата народження без часу — тип date замість datetime2
            e.Property(s => s.BirthDate).HasColumnType("date");

            // Значення за замовчуванням на боці SQL Server — для рядків, доданих в обхід застосунку
            e.Property(s => s.CreatedAt).HasDefaultValueSql("GETDATE()");
        });

        // Початкові дані (потрапляють у міграцію як InsertData)
        modelBuilder.Entity<Group>().HasData(SeedData.Groups);
        modelBuilder.Entity<Student>().HasData(SeedData.Students);
    }
}
