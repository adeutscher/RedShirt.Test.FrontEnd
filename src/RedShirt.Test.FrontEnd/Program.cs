using Auth0.AspNetCore.Authentication;
using Microsoft.AspNetCore.HttpOverrides;
using RedShirt.Test.FrontEnd.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration
    .AddConfiguration(new ConfigurationBuilder()
        .AddEnvironmentVariablesWithSegmentSupport()
        .Build()
    );

builder.Services
    .AddAuth0WebAppAuthentication(options =>
    {
        options.Domain = builder.Configuration["Auth0:Domain"]!;
        options.ClientId = builder.Configuration["Auth0:ClientId"]!;
    });

// Necessary to tell an HTTP app running in a container that it's actually behind an HTTPS proxy/load balancer
builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders =
        ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
});

// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Necessary to tell an HTTP app running in a container that it's actually behind an HTTPS proxy/load balancer
app
    .UseForwardedHeaders()
    .Use((context, next) =>
    {
        // https://stackoverflow.com/questions/48776900/facebook-login-recommending-to-require-https-how-to-configure-http-redirect-ur
        if (context.Request.Headers["x-forwarded-proto"] == "https")
        {
            context.Request.Scheme = "https";
        }

        return next();
    });

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
        "default",
        "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

await app.RunAsync();