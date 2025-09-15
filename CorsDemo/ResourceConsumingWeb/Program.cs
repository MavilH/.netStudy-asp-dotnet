namespace ResourceConsumingWeb
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            builder.Services.AddCors(options =>
                options.AddDefaultPolicy(
                    builder =>
                    {
                        builder.AllowAnyOrigin()
                        .AllowAnyHeader()
                        .AllowAnyMethod();
                        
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
            app.UseCors();
            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
        /*
         Same-origin policy là ràng buộc bắt buộc chỉ có những nguồn có cùng domain mới được gọi tới 
        các api/các chức năng bên trong một project, một domain 

        Cors được sinh ra không phải để tăng tính báo mật mà nó giúp cho ràng buộc same-origin policy được mềm dẽo
        hơn, thích nghi với nhiều tình huống hơn chứ không phải lúc nào ta cũng chỉ gọi các hàm/api bên trong cùng 1
        domain
         */
    }
}
