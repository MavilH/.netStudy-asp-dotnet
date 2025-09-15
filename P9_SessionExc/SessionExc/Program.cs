namespace SessionExc
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            builder.Services.AddSingleton<IMySessionStorageEgine>(services => {
                var path = Path.Combine(builder.Environment.ContentRootPath);
                Directory.CreateDirectory(path); //tạo nếu nó chưa tồn tại
                return new FileMySessionStorageEngine(path);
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

            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }

        /*
        Session - Cookie
        HTTP là một giao thức stateless, nghĩa là web server không lưu gì sau khi request/connection kết thúc
        Nhưng đôi khi ta vẫn muốn lưu lại một số thông tin trạng thái sau mỗi request nên ta có session và cookie
        
        
        Session là stateful, lưu dữ liệu trên server để ghi nhớ trạng thái giữa các request.
        Dữ liệu quan trọng thường không được lưu trực tiếp ở client để tăng tính bảo mật, chỉ có các
        script, các ctrinh phía server mới truy cập vào session thôi, mỗi session sẽ được gắn liền với 
        một phiên của người dùng thông qua session ID sẽ được gửi về phía client.

        Cookie là cơ chế lưu trữ dữ liệu nhỏ (key-value) ở phía client.
        Cookie thường được dùng để lưu session ID, giúp server nhận diện client
        và truy xuất đúng dữ liệu session đã lưu.

        Một tập hợp cookie có thể xem như một cơ sở dữ liệu nhỏ dạng key-value (giống dictionary).
        Khi client gửi request, trình duyệt sẽ tự động gửi kèm cookie cho server.
        Server đọc session ID từ cookie để lấy dữ liệu từ session.
        Nếu có thay đổi, server sẽ trả về cookie mới hoặc cookie đã được cập nhật cho client.
        Thông tin được lưu trong cookie sẽ không được bảo mật
        */
    }
}
