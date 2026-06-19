using Microsoft.EntityFrameworkCore;

namespace baikiemtra3.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<Room_BCS240053> Rooms_BCS240053 { get; set; }
        public DbSet<RoomType_BCS240053> RoomTypes_BCS240053 { get; set; }
        public DbSet<RoomImage_BCS240053> RoomImages_BCS240053 { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Room_BCS240053>().ToTable("Rooms_BCS240053");
            modelBuilder.Entity<RoomType_BCS240053>().ToTable("RoomTypes_BCS240053");
            modelBuilder.Entity<RoomImage_BCS240053>().ToTable("RoomImages_BCS240053");

            modelBuilder.Entity<Room_BCS240053>()
                .Property(r => r.Price)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Room_BCS240053>()
                .HasIndex(r => new { r.Name, r.RoomTypeId })
                .IsUnique();

            modelBuilder.Entity<Room_BCS240053>()
                .HasOne(r => r.RoomType)
                .WithMany(rt => rt.Rooms)
                .HasForeignKey(r => r.RoomTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<RoomImage_BCS240053>()
                .HasOne(ri => ri.Room)
                .WithMany(r => r.RoomImages)
                .HasForeignKey(ri => ri.RoomId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}