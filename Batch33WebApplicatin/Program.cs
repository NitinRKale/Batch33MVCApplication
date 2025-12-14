
using Batch33WebApplicatin.IRepository;
using Batch33WebApplicatin.Models;
using Batch33WebApplicatin.Repository;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
//builder.Services.AddControllersWithViews();
builder.Services.AddControllersWithViews()
.AddJsonOptions(options =>
{
    // A property naming policy, or null to leave property names unchanged.
    options.JsonSerializerOptions.PropertyNamingPolicy = null;
});

//// Register the DbContext with SQL Server using the connection string from appsettings.json
builder.Services.AddDbContext<DotNetBatch33DBContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Batch33ConnectionString")));

/// Register Identity Services
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength = 5;
})
 .AddEntityFrameworkStores<DotNetBatch33DBContext>()
 .AddDefaultTokenProviders();

// Configure authentication cookie settings
builder.Services.ConfigureApplicationCookie(options =>
{
    options.Events = new CookieAuthenticationEvents
    {
        OnRedirectToLogin = context =>
        {
            // Handle redirect to login page when user is not authenticated
            context.Response.Redirect("/Account/Login");
            return Task.CompletedTask;
        },
        OnRedirectToAccessDenied = context =>
        {
            // Handle redirect to access denied page when user does not have permission
            context.Response.Redirect("/Home/UnAuthorized");
            return Task.CompletedTask;
        }
    };
});

builder.Services.AddScoped<IEmployeesRepository, EmployeesRepository>();
builder.Services.AddScoped<IDepartmentRepository, DepartmentRepository>();
builder.Services.AddScoped<IDesignationRepository, DesignationRepository>();

var app = builder.Build();


//seed Roles - Insert Roles into Role table
using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    string[] roleNames = { "Admin", "SupreAdmin", "User", "GuestUser" }; // Define your roles here
    foreach (var roleName in roleNames)
    {
        if (!await roleManager.RoleExistsAsync(roleName))
        {
            await roleManager.CreateAsync(new IdentityRole(roleName));
        }
    }
}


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

//////https://localhost:7122/Student/EmployeeList
//app.MapControllerRoute(
//    name: "EmployeeList",
//    pattern: "Home/EmployeeList",
//    defaults: new { controller = "Home", action = "EmployeeList" }
//);

//////https://localhost:7122/EmployeeDetails/10
//app.MapControllerRoute(
//    name: "EmployeeDetails",
//    pattern: "EmployeeDetails/{ID}",
//    defaults: new { controller = "Home", action = "EmployeeDetails" }
//);


//app.MapControllerRoute(
//         name: "EmployeeDetails",
//         pattern: "Home/EmployeeDetails/{empid?}",
//         new { Controller = "Home", action = "EmployeeDetails" },
//         new { empid = @"\d{4}" }
// );

//app.MapControllerRoute(
//    name: "EmployeeList",
//    pattern: "EmployeeList/Home",
//    new { action = "EmployeeList", controller = "Home" }   
//);

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=EmployeeCRUDUsingAPI}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
