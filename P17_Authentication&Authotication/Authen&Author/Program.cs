namespace Authen_Author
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
         Authentication để xác định/ xác thực người dùng/ Họ là ai?
         Ahthorization để xem người dùng đó có quyền gì, được truy cập vào tài nguyên nào / Họ được làm gì?

        Khi user truy cập vào tính năng mà cần xác thực trong khi chưa xác thực thì sẽ gọi hàm challange để bắt đăng nhập
        khi user truy cập vào tính năng mà không có quyền truy cập thì sẽ gọi hàm forbid

        khi ta muốn setup 1 hàm sao cho user phải xác thực rồi thì ms xài ddc hàm đó thì ta thêm
        attribute [authorize] vào hàm đó
        Còn nếu muốn tất cả các hàm luôn thì ta thêm vào trước class
        Khi thêm vào trước class sẽ có 1 case khi có 1 vài hàm k cần xác thực vẫn xài được thì thêm 
        attribute [AllowAnonymous] vào trước hàm đó

        có 2 kiểu authorization là theo role\claim hoặc theo policy-base
        Một authorization service sẽ chữ tập hợp các handler và mỗi handler sẽ làm việc với một
        authenrization requirement chứa định nghĩa về một yêu cầu nào đó
        Cặp handler và requirement đó sẽ quy định user đó phải có cái ... đó thì mới được truy cập vào chức năng nào đó
        Nhưng trong nhiều trường hợp ta cần xác thực user dựa trên nhiều yếu tố, vd như vừa phải có claim đó vừa phải có role đó
        Sự kết hợp xác thực của nhiều cái như vậy gọi là Policy 
         */
    }
}
