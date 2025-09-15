using Infratructure;
using Microsoft.Extensions.FileSystemGlobbing;
using UseCase;

namespace ToDoList
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            builder.Services.AddSingleton<IToDoItemRepository, InMemoryToDoItemRepository>();
            builder.Services.AddTransient<ToDoListManager>();
            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
        /*
         Mỗi hệ thống có thể có một hoặc nhiều user
         Các user này đc gọi là actor, đại diện cho người dùng/thành phần bên ngoài
        tương tác với hệ thống của chúng ta để hoàn thành mục đích nào đó 
        
        * Use Case diagram là diagram gồm user và chức năng của user đó
        * Trong một hệ thống quản lí thì việc quan trọng nhất là quản lí trạng thái của các entity
         
        
        *Entity và UseCase 
        - Entity là các thành phần phải quản lí
        - UseCase là các quy trình làm việc trên các entity đó theo các bước đc quy định bởi project
         */
    }
}
