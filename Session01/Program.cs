using Session01.CustomMiddleware;

namespace Session01
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews(); // Add services for controllers with views without Razor Pages
            builder.Services.AddControllers(); // Add services for controllers without views
            builder.Services.AddRazorPages(); // Add services for Razor Pages
            builder.Services.AddMvc(); // Add services for MVC (Model-View-Controller) pattern
            builder.Services.AddMvcCore(); // Add services for MVC Core (minimal set of features for MVC)

            
            var app = builder.Build();

            //app.UseMiddleware<CustomMiddleware.RequestTimingMiddleware>();
            app.UseRequestTiming(); // Use the custom middleware for request timing

            app.Use(async(context,next) =>
            {
                Console.WriteLine($"Hello "); //request path
                await next.Invoke(context);
                Console.WriteLine($"Bye");//response status code
            });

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
            app.UseStaticFiles(); // Serve static files from the wwwroot folder
            //app.MapConnections(); // Map SignalR connections

            app.MapStaticAssets();

            // http://localhost
            // baseurl => homecontroller => index action method
            //baseurl/products => productscontroller => index action method
            //baseurl/product/getproduct => productcontroller => getproduct action method
            //baseurl/product/getproduct/1 => productcontroller => getproduct action method with id parameter

            //convention routing

            app.MapControllerRoute(
                name: "default",
                pattern: "Test/{id}" ,
                defaults : new
                {
                    controller = "Product",
                    action = "GetProductById"
                }
                );

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
