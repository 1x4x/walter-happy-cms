using WalterHappyCMS.Components;
using WalterHappyCMS;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorComponents().AddInteractiveServerComponents();
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(o=>o.LoginPath="/login");
builder.Services.AddAuthorization();
builder.Services.AddCascadingAuthenticationState();
builder.Services.AddSingleton<Store>();
var app=builder.Build();
app.UseStaticFiles();
app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();
app.MapPost("/signin", async (HttpContext ctx, IConfiguration config) => {
 if (!await ctx.RequestServices.GetRequiredService<Microsoft.AspNetCore.Antiforgery.IAntiforgery>().IsRequestValidAsync(ctx)) return Results.BadRequest();
 var f=await ctx.Request.ReadFormAsync();
 foreach(var role in new[]{"Admin","Customer","User"}) {
 var name=config[$"Accounts:{role}:Name"]; var hash=config[$"Accounts:{role}:Hash"];
 if(string.IsNullOrEmpty(name)||string.IsNullOrEmpty(hash)||name!=f["name"].ToString()) continue;
 if(new PasswordHasher<string>().VerifyHashedPassword(name,hash,f["password"].ToString())==PasswordVerificationResult.Failed) continue;
 await ctx.SignInAsync(new ClaimsPrincipal(new ClaimsIdentity(new[]{new Claim(ClaimTypes.Name,name),new Claim(ClaimTypes.Role,role)},CookieAuthenticationDefaults.AuthenticationScheme)));
 return Results.Redirect("/");
 }
 return Results.Redirect("/login?failed=1");
});
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();
app.Run();