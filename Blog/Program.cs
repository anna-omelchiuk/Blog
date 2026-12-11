using Blog.Data;
using Blog.Interfaces;
using Blog.Models;
using Blog.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

IConfigurationRoot _confString = new ConfigurationBuilder().
SetBasePath(AppDomain.CurrentDomain.BaseDirectory).AddJsonFile("appsettings.json").Build();


builder.Services.AddDbContext<ApplicationContext>(options =>
                options.UseSqlServer(_confString.GetConnectionString("DefaultConnection")));


builder.Services.AddIdentity<User, IdentityRole>(opts =>
{
    opts.Password.RequiredLength = 5;   
    opts.Password.RequireNonAlphanumeric = false;   
    opts.Password.RequireLowercase = false; 
    opts.Password.RequireUppercase = false; 
    opts.Password.RequireDigit = false; 
})
    .AddEntityFrameworkStores<ApplicationContext>();

builder.Services.AddScoped<IMembership, MembershipRepository>();
builder.Services.AddScoped<ICategory, CategoryRepository>();
builder.Services.AddScoped<IPublication, PublicationRepository>();
builder.Services.AddTransient<ISubscriber, SubscriberRepository>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var applicationContext = services.GetRequiredService<ApplicationContext>();


        //applicationContext.Database.EnsureDeleted();
        applicationContext.Database.EnsureCreated();

        
        applicationContext.Database.ExecuteSqlRaw(@"
            IF OBJECT_ID(N'[dbo].[Subscribers]', N'U') IS NULL
            BEGIN
            CREATE TABLE [dbo].[Subscribers] (
            [Id] int IDENTITY(1,1) NOT NULL CONSTRAINT [PK_Subscribers] PRIMARY KEY,
            [Email] nvarchar(max) NULL,
            [Date] datetime2 NOT NULL CONSTRAINT [DF_Subscribers_Date] DEFAULT (GETDATE()));
            END");


        var userManager = services.GetRequiredService<UserManager<User>>();
        var rolesManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        await RoleInitializer.InitializeAsync(userManager, rolesManager);
        await ContentInitializer.InitializeAsync(applicationContext);
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred while seeding the database.");
    }
}


if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
