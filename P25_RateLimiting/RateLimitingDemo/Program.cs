using Microsoft.AspNetCore.RateLimiting;
using System.Threading.RateLimiting;

namespace RateLimitingDemo
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            builder.Services.AddRateLimiter(rateLimitingOption =>
                rateLimitingOption.AddConcurrencyLimiter("ConcurrencyLimit", options =>
                {
                    options.PermitLimit = 1; //số request sử lí đồng thời
                    options.QueueLimit = 1 ; //độ dài của hàng đợi
                    //options.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
                    options.QueueProcessingOrder = QueueProcessingOrder.NewestFirst;
                                                            //nếu hàng đợi đầy thì khi có request
                                                            //mới tới thì request tới sớm nhất cút (gửi lỗi về)
                                                            //để request mới thêm vào cuối hàng đợi
                })
                .AddFixedWindowLimiter("FixedWindowLimit", options =>
                {
                    options.PermitLimit = 5;
                    options.QueueLimit = 10;
                    options.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
                    options.AutoReplenishment = true; // tự động cập nhật
                    options.Window = TimeSpan.FromSeconds(5); // sau 5 giây thì cập nhật lại
                })
            );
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
            app.UseRateLimiter();
            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
        /*
         Rate limiting giúp cho web chúng ta chạy mượt mà hơn/ giới hạn tổng lượng tài nguyên mà user đc 
        phép truy cập chứ không phải 1 phương án phòng tránh ddos

        RateLimit cung cấp 4 thuật toán hổ trợ cho chúng ta:
        - Fixed window
            + Chúng ta có thể quy định lượng request có thể gửi trong khoảng thời gian cụ thể
                vd: trong 1 giờ chỉ được gửi 5000 request, nếu mới 30 phút mà bạn gửi hết 5000 request
                thì phải sau 30 phút nữa (đủ 1 giờ) thì ms gửi dc request tiếp
        - Sliding window
            + Khác với fixed là sau khoảng thời gian cố định sẽ reset lại lượng request được gửi
            thì sliding window sẽ check request gửi trong 1 lượng thời gian
            vd ta quy định 10 giây chỉ được gửi 4 request thì nếu ta gửi request ở giây thứ 0, 2, 3, 4
            thì sẽ không được gửi request tiếp cho đến giây thứ 11 lúc này nó sẽ check từ 1 -> 11 (10 giây)
            thì request gửi lúc 0 giây đã ra khỏi hệ thống check nên chúng ta được gửi tiếp 1 request mới
        - Token bucket
            + Token ở đây có thể hiểu như là một lần được gửi request, với cách này chúng ta phải quy định
            số request tối đa mà người đó có thể có trong Token bucket (cái xô) và sau bao lâu chúng ta 
            sẽ đổ đầy xô đó với những token (cho nó token để nó được gửi request, gửi 1 request sẽ tốn 1 token)
            vd t quy định trong xô chỉ đc tối đa 10 token và sẽ cập nhật trong 1 phút, thì sau 1 phút nó sẽ 
            kiểm tra và cập nhật số token về lại 10
        - Concurrency
            + Không liên quan đến thời gian, ta dùng cái này để quy định số lượng request được xử lí đồng thời
            , những request sau đó sẽ bị reject cho tới khi có 1 trong những request kia đc xử lí xog

        
        
         */
    }
}
