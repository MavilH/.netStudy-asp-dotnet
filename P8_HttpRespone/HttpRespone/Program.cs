namespace HttpRespone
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
         4 thành phần quan trọng nhất của 1 respone là
        StatusCode: khi trả về một respone thì luôn có 1 con số chính là status code
        ContentType: mô tả loại dữ liệu mà respone đang trả về/ nếu k trả về gì hết thì mặc nhiên nó là TextPlain/TextHtml
        Headers: chứ một tập respone header, mang dữ liệu dạng key-value, dùng để lưu nhiều giá trị
        BodyL là một stream giúp gửi dữ liệu về cho client, có nhận body hay không dựa thheo statusCode

         */
    }
}
