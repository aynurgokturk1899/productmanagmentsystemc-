using Microsoft.EntityFrameworkCore;
using MyMiniProject.Business;
using MyMiniProject.DataAccess;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("PostgreSql")));
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IProductService, ProductService>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    context.Database.EnsureCreated();
    context.Database.ExecuteSqlRaw("""
        ALTER TABLE "Products"
        ADD COLUMN IF NOT EXISTS "Category" text NOT NULL DEFAULT 'Genel';
        ALTER TABLE "Products"
        ADD COLUMN IF NOT EXISTS "Stock" integer NOT NULL DEFAULT 0;
        """);
}

app.MapControllers();

app.Run();
