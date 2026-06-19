using Microsoft.EntityFrameworkCore;
using baikiemtra3.Data;

namespace baikiemtra3
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Đăng ký DbContext
            builder.Services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(
                    builder.Configuration.GetConnectionString("DefaultConnection")));

            builder.Services.AddControllersWithViews();

            var app = builder.Build();

            // Seed data mẫu
            using (var scope = app.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                 db.Database.EnsureCreated();

                if (!db.RoomTypes_BCS240053.Any())
                {
                    var types = new List<RoomType_BCS240053>
                    {
                        new() { Name = "Phòng đơn",    Description = "Phòng cho 1 người" },
                        new() { Name = "Phòng đôi",    Description = "Phòng cho 2 người" },
                        new() { Name = "Phòng studio", Description = "Phòng có bếp riêng" },
                    };
                    db.RoomTypes_BCS240053.AddRange(types);
                    db.SaveChanges();

                    var rooms = new List<Room_BCS240053>
                    {
                        new() { Name = "P101", Price = 2500000, Area = 18, IsAvailable = true,  Description = "Tầng 1", RoomTypeId = types[0].Id },
                        new() { Name = "P102", Price = 2800000, Area = 20, IsAvailable = true,  Description = "Tầng 1", RoomTypeId = types[0].Id },
                        new() { Name = "P201", Price = 3500000, Area = 25, IsAvailable = false, Description = "Tầng 2", RoomTypeId = types[1].Id },
                        new() { Name = "P202", Price = 3800000, Area = 28, IsAvailable = true,  Description = "Tầng 2", RoomTypeId = types[1].Id },
                        new() { Name = "P301", Price = 5000000, Area = 35, IsAvailable = true,  Description = "Tầng 3", RoomTypeId = types[2].Id },
                    };
                    db.Rooms_BCS240053.AddRange(rooms);
                    db.SaveChanges();
                }
            }

            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseRouting();
            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
