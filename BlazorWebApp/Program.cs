using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using BlazorWebApp.Data;
using Blazored.LocalStorage;
using BlazorWebApp.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();
builder.Services.AddSingleton<WeatherForecastService>();

//Cấu hình httpclient cho 2 microservice User và product
// builder.Services.AddHttpClient("GateWayApi", client =>
// {
//     client.BaseAddress = new Uri("https://localhost:7076");
// });

// Đăng ký named clients với BaseAddress bao gồm cả path của microservice.
// Chú ý: thêm '/' cuối để các đường dẫn tương đối được ghép đúng.
builder.Services.AddHttpClient("GateWayApiProduct", client =>
{
    client.BaseAddress = new Uri("https://localhost:7076/product-service/api/");
});

builder.Services.AddHttpClient("GateWayApiUser", client =>
{
    client.BaseAddress = new Uri("https://localhost:7076/user-service/api/");
});


builder.Services.AddHttpClient("GateWayApiOrder", client =>
{
    client.BaseAddress = new Uri("https://localhost:7076/order-service/api/");
});

//Add service blazor storage
builder.Services.AddBlazoredLocalStorage();
//add product order service
builder.Services.AddScoped<ProductOrderService>();



var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.MapBlazorHub();
app.MapFallbackToPage("/_Host");

app.Run();
