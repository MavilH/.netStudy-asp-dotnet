namespace Routing
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();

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
            //lệnh này dùng để đăng kí các routing middleware vào hệ thống để nó bắt các UIL gửi lên và nó xử lí các UIL đó và 
            //nó tìm các ActionMethod đã được dki vào hệ thống

            app.UseAuthorization();

            app.MapStaticAssets();

            //mức độ ưu tiên giảm dần từ trên xuống dưới nên cái nào ở trên sẽ đc ưu tiên hơn
            app.MapControllerRoute(
                name: "product-details",
                pattern: "p/{id}/{name}",
                defaults: new {controller = "Product", action = "Details", id = "1", name = "a"}
                ); //để default z nếu k truyền sẽ lấy 2 giá trị này


            app.MapControllerRoute(
                name: "collection",
                pattern: "c/{id}",
                defaults: new { controller = "Collection", action = "Index", id = 1}
                );


            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}") //tên Controller/action/tham số mặc nhiên controller là home và action là index
                .WithStaticAssets();
            //lệnh này dùng để đặt ra các quy tắt cho việc tìm kiếm đó

            app.Run();
        }
    }
}
