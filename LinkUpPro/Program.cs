using LinkUpPro.Core.Application;
using LinkUpPro.Infrastructure.Identity;
using LinkUpPro.Infrastructure.Persistence;
using LinkUpPro.Infrastructure.Shared;
using LinkUpPro.Middleware;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews().AddRazorRuntimeCompilation();

builder.Services.AddSession(opt =>
{
    opt.IdleTimeout = TimeSpan.FromMinutes(30);
    opt.Cookie.HttpOnly = true;
});

builder.Services.AddPersistenceLayerIoc(builder.Configuration);
builder.Services.AddApplicationLayerIoc();
builder.Services.AddIdentityLayerIoc(builder.Configuration);
builder.Services.AddSharedLayerIoc(builder.Configuration);
builder.Services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();


var app = builder.Build();

var env = app.Services.GetRequiredService<IWebHostEnvironment>();
LinkUpPro.Helpers.FileManager.Configure(env);

app.UseDeveloperExceptionPage();
app.UseStaticFiles();
app.UseRouting();
app.UseSession();
app.UseMiddleware<InactividadMiddleware>();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Login}/{action=Index}/{id?}");

app.Use(async (context, next) =>
{
    try
    {
        await next();
    }
    catch (Exception ex)
    {
        context.Response.ContentType = "text/html";
        await context.Response.WriteAsync($@"
            <h2 style='color:red'>Error capturado en pipeline:</h2>
            <pre>{ex.GetType().Name}: {ex.Message}</pre>
            <pre>{ex.StackTrace}</pre>
            <pre>Inner: {ex.InnerException?.Message}</pre>
            <pre>Inner2: {ex.InnerException?.InnerException?.Message}</pre>
        ");
    }
});

await app.RunAsync();