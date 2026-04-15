global using jf_assigment_1.Models;
using jf_assigment_1.Database;
using jf_assigment_1.Services;
using Microsoft.EntityFrameworkCore;
using jf_assigment_1.Security;
using Microsoft.AspNetCore.Identity;
using System.Net;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();


builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IBookRepository, BookRepository>();
builder.Services.AddScoped<IBorrowRecordRepository, BorrowRecordRepository>();
builder.Services.AddScoped<IEquimentRepostiory, EquipmentRepository>();
builder.Services.AddScoped<ILoanRepository, LoanRepository>();



builder.Services.AddHttpContextAccessor();
builder.Services.AddHttpClient("IT_ASSET_API").ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
{
    UseCookies = true,
    CookieContainer = new CookieContainer()  // shared container persists cookies
});


builder.Services.AddCookies();
builder.Services.AddAuthorization();

builder.Services.AddDbContext<LibraryMangementDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Library")));
builder.Services.AddIdentityCore<AppUser>(options =>
    {
        options.Password.RequiredLength = 8;
        options.Password.RequireDigit = true;
        options.Password.RequireUppercase = true;
        options.Password.RequireLowercase = true;
        options.Password.RequireNonAlphanumeric = true;
        options.User.RequireUniqueEmail = true;
    })
    .AddRoles<IdentityRole<int>>()
    .AddEntityFrameworkStores<LibraryMangementDbContext>()
    .AddSignInManager()
    .AddDefaultTokenProviders();

var app = builder.Build();

LibraryMangementDataSeed.PopulateData(app);

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
