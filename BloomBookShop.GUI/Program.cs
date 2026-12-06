// Mục đích: cấu hình host GUI và backend DTO–DAO–BUS; phụ thuộc ASP.NET Core và BUS.
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using BloomBookShop.BUS;
using BloomBookShop.BUS.Services;
using BloomBookShop.BUS.Infrastructure;
using BloomBookShop.BUS.Exceptions;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews(options => options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute()));
builder.Services.AddAntiforgery(options => options.HeaderName = "X-CSRF-TOKEN");
BackendConfiguration.Configure(builder.Configuration.GetConnectionString("BookShop") ?? string.Empty);
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(options =>
{
    options.Cookie.Name = "Bloom.BookShop.Session";
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Strict;
    options.ExpireTimeSpan = TimeSpan.FromHours(8);
    options.Events.OnRedirectToLogin = context => { context.Response.StatusCode = 401; return Task.CompletedTask; };
    options.Events.OnRedirectToAccessDenied = context => { context.Response.StatusCode = 403; return Task.CompletedTask; };
    options.Events.OnValidatePrincipal = async context =>
    {
        var principal = context.Principal!;
        if (!int.TryParse(principal.FindFirstValue(ClaimTypes.NameIdentifier),out var id)) { context.RejectPrincipal(); return; }
        try
        {
            if (principal.IsInRole("Customer")) { if ((await new UserBUS().GetById(id,context.HttpContext.RequestAborted)).Status!="Active") context.RejectPrincipal(); }
            else { var staff=await AuthorizationUtil.Staff(id,ct:context.HttpContext.RequestAborted); if (!principal.IsInRole(staff.Role)) context.RejectPrincipal(); }
        }
        catch (BusinessException) { context.RejectPrincipal(); }
    };
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.Use(async (context, next) =>
{
    try { await next(); }
    catch (BusinessException ex)
    {
        if (context.Response.HasStarted) throw;
        context.Response.StatusCode = 400;
        await context.Response.WriteAsJsonAsync(new { message = ex.Message });
    }
    catch (Exception ex) when (BackendErrors.IsDatabaseError(ex))
    {
        if (context.Response.HasStarted) throw;
        app.Logger.LogError(ex,"Backend database operation failed.");
        context.Response.StatusCode = 503;
        await context.Response.WriteAsJsonAsync(new { message = "Không thể truy cập cơ sở dữ liệu. Vui lòng kiểm tra cấu hình hoặc thử lại." });
    }
});
app.UseAuthentication();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
