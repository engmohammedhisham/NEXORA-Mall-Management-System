using Mall_Mangement_System.Data;
using Microsoft.AspNetCore.Authentication.Cookies;
const string AdminRole = "Mall Administrator";
const string TenantRole = "Store Manager/Tenant";
const string AdminPolicy = "AdminOnly";
const string TenantPolicy = "TenantOnly";
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorPages(options =>{
    options.Conventions.AuthorizeFolder("/");
    options.Conventions.AuthorizeFolder("/Admin", AdminPolicy);
    options.Conventions.AuthorizeFolder("/Tenant", TenantPolicy);
    options.Conventions.AuthorizePage("/Index", AdminPolicy);
    options.Conventions.AllowAnonymousToPage("/SignIn");
    options.Conventions.AllowAnonymousToPage("/Welcome");
    options.Conventions.AllowAnonymousToPage("/Error");
    options.Conventions.AllowAnonymousToPage("/AccessDenied");
    options.Conventions.AllowAnonymousToPage("/Privacy");
});
builder.Services.AddScoped<MallDatabase>();
builder.Services.AddScoped<MallUnitsDatabase>();
builder.Services.AddScoped<AuthenticationDatabase>();
builder.Services.AddScoped<DashboardAnalyticsDatabase>();
builder.Services.AddScoped<FinanceDatabase>();
builder.Services.AddScoped<OperationsDatabase>();
builder.Services.AddScoped<PeopleDatabase>();
builder.Services.AddScoped<LeasingDatabase>();
builder.Services.AddScoped<RetailDatabase>();
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(options =>{
        options.LoginPath = "/SignIn";
        options.AccessDeniedPath = "/AccessDenied";
        options.Cookie.Name = "NexoraMall.Auth";
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.Cookie.SecurePolicy = builder.Environment.IsDevelopment()
            ? CookieSecurePolicy.SameAsRequest
            : CookieSecurePolicy.Always;
        options.SlidingExpiration = true;
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
    });
builder.Services.AddAuthorization(options =>{
    options.AddPolicy(AdminPolicy, policy =>{
        policy.RequireAuthenticatedUser();
        policy.RequireRole(AdminRole);
    });

    options.AddPolicy(TenantPolicy, policy =>{
        policy.RequireAuthenticatedUser();
        policy.RequireRole(TenantRole);
    });
});
var app = builder.Build();
if (!app.Environment.IsDevelopment()){
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}
app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapStaticAssets();
app.MapRazorPages().WithStaticAssets();
app.Run();
