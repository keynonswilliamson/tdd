using tdd.Application.Interfaces;
using tdd.Application.Services;
using tdd.Infrastructure.Repositories;

namespace tdd
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add Razor Pages to the services container.
            builder.Services.AddRazorPages();

            // Configure Dependency Injection (DI) - this is where the magic happens!
            // 
            // How it works:
            // 1. Register repositories (Infrastructure layer) - these are concrete implementations
            // 2. Register services (Application layer) - these use the repositories
            // 3. Use interfaces everywhere - makes swapping implementations super easy
            //
            // Why this is awesome:
            // - Loose coupling: Components depend on interfaces, not concrete classes
            // - Super testable: Easy to inject mocks in tests
            // - Flexible: Swap implementations without changing dependent code
            // - Single Responsibility: Each class has one clear job

            // Register repositories (Infrastructure layer).
            // Using Scoped lifetime because:
            // - Each HTTP request gets its own instance (thread-safe!)
            // - Works great with async operations
            // - Matches how database contexts work (also Scoped)
            // When you add a real database, AddDbContext is also Scoped, so it'll fit right in
            builder.Services.AddScoped<ICustomerRepository, FakeCustomerRepository>();
            builder.Services.AddScoped<IOrderRepository, FakeOrderRepository>();
            builder.Services.AddScoped<ICustomerServiceRecordRepository, FakeCustomerServiceRecordRepository>();

            // Register services (Application layer).
            // The DI container automatically figures out dependencies:
            // - When CustomerService is needed, it needs ICustomerRepository
            // - Container finds FakeCustomerRepository (registered above)
            // - Creates an instance and injects it into CustomerService constructor
            // All this magic happens automatically!
            builder.Services.AddScoped<ICustomerService, CustomerService>();
            builder.Services.AddScoped<IOrderService, OrderService>();
            builder.Services.AddScoped<ICustomerServiceRecordService, CustomerServiceRecordService>();

            // DI Lifetime options:
            // - Transient: New instance every time (good for lightweight, stateless services)
            // - Scoped: One instance per HTTP request (perfect for repositories/services)
            // - Singleton: One instance for entire app lifetime (good for caching, config)

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();

            app.UseRouting();

            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapRazorPages()
               .WithStaticAssets();

            app.Run();
        }
    }
}
