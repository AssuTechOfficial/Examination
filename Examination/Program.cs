using Examination.Models.PaymentGetway;
using Examination.SQLHelpers; 
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
SqlHelper.SQLConnection = builder.Configuration.GetConnectionString("SQLConnection");
RazorPayConfig.Merchant_ID = builder.Configuration["RazorpayGetway:ApiID"];
RazorPayConfig.Merchant_Key = builder.Configuration["RazorpayGetway:ApiKey"];
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
});
builder.Services.AddControllersWithViews();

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
app.UseSession();
app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "areas",
    pattern: "{area}/{controller=Admin}/{action=Index}/{id?}");
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Login}/{id?}");

app.Run();
