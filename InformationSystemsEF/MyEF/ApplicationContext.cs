using Microsoft.EntityFrameworkCore;
using InformationSystemsEF.MyEF.Entities;
using System.IO;

namespace InformationSystemsEF.MyEF
{
    public class ApplicationContext : DbContext
    {
        public DbSet<User> Users => Set<User>();
        public DbSet<Role> Roles => Set<Role>();
        public DbSet<Book> Books => Set<Book>();
        public DbSet<Author> Authors => Set<Author>();
        public DbSet<Rent> Rents => Set<Rent>();
        public DbSet<Worker> Workers => Set<Worker>();
        public DbSet<VipUser> VipUsers => Set<VipUser>();


        // Автоматическое создани БД
        public ApplicationContext() => Database.EnsureCreated();
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Строка соединения
            optionsBuilder.UseJet(@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=D:\Coding()\Code_files\VS2026\РазработкаИнформационныхСистем\InformationSystemsEF\InformationSystemsEF\InformationSystemsEF\Data\db.accdb");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // ========== НАСТРОЙКА ТАБЛИЦ И КОЛОНОК (для совместимости со старой БД) ==========

            // Book
            modelBuilder.Entity<Book>().ToTable("books");
            modelBuilder.Entity<Book>().Property(b => b.BookId).HasColumnName("book_id");
            modelBuilder.Entity<Book>().Property(b => b.BookName).HasColumnName("book_name");
            modelBuilder.Entity<Book>().Property(b => b.BookIsbn).HasColumnName("book_isbn");
            modelBuilder.Entity<Book>().Property(b => b.BookYear).HasColumnName("book_year");
            modelBuilder.Entity<Book>().Property(b => b.BookAvailable).HasColumnName("book_available");

            // Author
            modelBuilder.Entity<Author>().ToTable("authors");
            modelBuilder.Entity<Author>().Property(a => a.AuthorId).HasColumnName("author_id");
            modelBuilder.Entity<Author>().Property(a => a.AuthorName).HasColumnName("author_name");

            // Worker
            modelBuilder.Entity<Worker>().ToTable("workers");
            modelBuilder.Entity<Worker>().Property(w => w.Id).HasColumnName("worker_id");
            modelBuilder.Entity<Worker>().Property(w => w.Name).HasColumnName("worker_name");
            modelBuilder.Entity<Worker>().Property(w => w.Email).HasColumnName("worker_email");
            modelBuilder.Entity<Worker>().Property(w => w.Phone).HasColumnName("worker_phone");
            modelBuilder.Entity<Worker>().Property(w => w.RegistrationDate).HasColumnName("worker_registration");
            modelBuilder.Entity<Worker>().Property(w => w.Position).HasColumnName("worker_position");

            // User (Person)
            modelBuilder.Entity<User>().ToTable("users");
            modelBuilder.Entity<User>().Property(u => u.Id).HasColumnName("user_id");
            modelBuilder.Entity<User>().Property(u => u.Name).HasColumnName("user_name");
            modelBuilder.Entity<User>().Property(u => u.Email).HasColumnName("user_email");
            modelBuilder.Entity<User>().Property(u => u.Phone).HasColumnName("user_phone");
            modelBuilder.Entity<User>().Property(u => u.RegistrationDate).HasColumnName("user_registration");

            // VipUser
            modelBuilder.Entity<VipUser>().ToTable("vip_users");
            modelBuilder.Entity<VipUser>().Property(v => v.UserId).HasColumnName("user_id");
            modelBuilder.Entity<VipUser>().Property(v => v.VipCardNumber).HasColumnName("vip_card_number");
            modelBuilder.Entity<VipUser>().Property(v => v.DiscountPercent).HasColumnName("discount_percent");

            // Rent
            modelBuilder.Entity<Rent>().ToTable("rents");
            modelBuilder.Entity<Rent>().Property(r => r.RentId).HasColumnName("rent_id");
            modelBuilder.Entity<Rent>().Property(r => r.RentDate).HasColumnName("rent_date");
            modelBuilder.Entity<Rent>().Property(r => r.ReturnDate).HasColumnName("return_date");

            // ========== НАСТРОЙКА СВЯЗЕЙ ==========

            // Связь многие-ко-многим Book <-> Author через таблицу book_authors
            modelBuilder.Entity<Book>()
                .HasMany(b => b.Authors)
                .WithMany(a => a.Books)
                .UsingEntity<Dictionary<string, object>>(
                    "book_authors",
                    j => j.HasOne<Author>().WithMany().HasForeignKey("author_id"),
                    j => j.HasOne<Book>().WithMany().HasForeignKey("book_id")
                );

            // Связь User -> Role (многие-к-одному)
            modelBuilder.Entity<User>()
                .HasOne(u => u.Role)
                .WithMany(r => r.Users)
                .HasForeignKey(u => u.RoleId)
                .OnDelete(DeleteBehavior.Restrict);

            // Связь User -> VipUser (один-к-одному)
            modelBuilder.Entity<User>()
                .HasOne(u => u.VipUser)
                .WithOne(v => v.User)
                .HasForeignKey<VipUser>(v => v.UserId);

            // Связи Rent
            modelBuilder.Entity<Rent>()
                .HasOne(r => r.User)
                .WithMany(u => u.Rents)
                .HasForeignKey(r => r.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Rent>()
                .HasOne(r => r.Book)
                .WithMany(b => b.Rents)
                .HasForeignKey(r => r.BookId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Rent>()
                .HasOne(r => r.Worker)
                .WithMany(w => w.Rents)
                .HasForeignKey(r => r.WorkerId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}