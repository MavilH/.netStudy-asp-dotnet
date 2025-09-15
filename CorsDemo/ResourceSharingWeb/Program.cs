namespace ResourceSharingWeb
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            builder.Services.AddCors(options =>
            {
                options.AddDefaultPolicy(
                    builder =>
                    {
                        builder.WithOrigins() //withOrigins để cấu hình
                                                //cố định origin
                                                //còn AllowAnyOrigin là cho tất cả
                        .AllowAnyHeader()
                        .AllowAnyMethod();
                    });
                options.AddPolicy("Policy7051", builder =>
                {

                    builder.WithOrigins("https://localhost:7051") //withOrigins để cấu hình
                                                                  //cố định origin
                                                                  //còn AllowAnyOrigin là cho tất cả
                    .AllowAnyHeader()
                    .AllowAnyMethod();
                });
            });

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
                app.UseCors();
                app.UseAuthorization();

                app.MapStaticAssets();
                app.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Home}/{action=Index}/{id?}")
                    .WithStaticAssets();

                app.Run();
            }
    }
    }
