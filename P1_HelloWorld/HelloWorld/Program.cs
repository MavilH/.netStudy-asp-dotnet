namespace HelloWorld
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            builder.Services.AddTransient<IRepository>(services => new MyRepository(services.GetRequiredService<ILogger<MyRepository>>()));
            /*Bạn nói cho DI Container biết rằng: “Mỗi khi có nơi nào cần IRepository, 
             hãy tạo ra một instance của MyRepository để đưa vào”

            
                            AddTransient - AddScope - AddSingleton
            là cách bạn đăng ký vòng đời (lifecycle) của một service trong DI Container.
            -AddTransient: khi gửi một request sẽ tạo một instance mới hoàn toàn
                + Dùng khi service nhẹ, stateless (không lưu trữ dữ liệu lâu dài)
            
            -AddScope: Mỗi vòng đời Http request chỉ tạo một instance duy nhất -> cùng một request
            sẽ dùng chung một instance
                + Dùng khi service cần giữ trạng thái trong một request nhưng không chia sẽ với các
                request khác.

            -AddSingleton: Tạo một instance duy nhất dùng chung cho tất cả request
                + Dùng cho service nặng, cần cache, lưu dữ liệu lâu dài
             */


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
    }
}
