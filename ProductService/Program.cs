using Microsoft.EntityFrameworkCore;
using ProductService.Kafka;
using ProductService.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddSwaggerGen();
builder.Services.AddControllers();

//thêm cors cho các domain trong hệ thống micro
builder.Services.AddCors(options =>
{
    options.AddPolicy("allow-fe-cors",  policy =>
    {
        policy.WithOrigins("http://localhost:5254", "https://localhost:7194") //cho phép các domain này kết nối
              .AllowAnyHeader()  //cho phép bất kỳ header nào
              .AllowAnyMethod() //cho phép bất kỳ method nào (GET, POST, PUT, DELETE)
              .AllowCredentials(); // cho phép gửi cookie
    });
});

//entity framework
builder.Services.AddDbContext<ProductDBContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("ProductDbService")));

//Gắn background service cho kafka consumer
builder.Services.AddHostedService<KafkaConsumer>();


var app = builder.Build();

app.UseCors("allow-fe-cors"); //sử dụng cors đã khai báo ở trên

// Configure the HTTP request pipeline.
// if (app.Environment.IsDevelopment())
// {
app.UseSwagger();
app.UseSwaggerUI();
// }

app.MapControllers();



app.UseHttpsRedirection();

app.Run();
