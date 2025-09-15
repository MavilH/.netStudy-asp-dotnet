namespace HttpContext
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

            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
        /*
         HttpContext chứa toàn bộ thông tin về ngữ cảnh mà request của mình đc thực thi
         nó như một bộ chứa các giá trị đc đưa vào từ các request/middleware
        nếu đc đưa vào từ middleware thì ta phải xài middleware tương ứng thì ms lấy đc giá trị

        HttpContext là đối tượng đại diện cho toàn bộ thông tin của 1 HTTP request đang diễn ra.
        Mỗi khi có một request đến server, ASP.NET Core sẽ tạo một HttpContext mới 
        và truyền nó suốt vòng đời của request đó.

        HttpContext chứa rất nhiều thứ, phổ biến nhất là:
        Thuộc tính	    Ý nghĩa
        ------------------------
        Request	        Thông tin về request từ client: URL, method (GET/POST), header, body, query string
        Response	    Thông tin trả về cho client: status code, header, cookie, body
        User	        Thông tin người dùng (Identity + Claims) – dùng cho authentication/authorization
        Session	        Dữ liệu lưu tạm cho user (nếu bật session)
        Items	        Dictionary để lưu dữ liệu tạm trong suốt vòng đời request
        Connection	    Thông tin kết nối: IP, port, protocol
        TraceIdentifier	ID duy nhất của request, dùng để log/tracking


        Danh sách các method là danh sác các phương thức đc khai báo trong HttpContext
        Extention method là method đc khai báo bên ngoài với cú pháp đặt biệt để ta có thể xử dụng 
            */
    }
}
