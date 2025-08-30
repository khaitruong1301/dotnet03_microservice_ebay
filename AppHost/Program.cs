var builder = DistributedApplication.CreateBuilder(args);

var oderApi = builder.AddProject<Projects.OrderService>("oder-api");
var paymentApi = builder.AddProject<Projects.PaymentService>("payment-api");
var identityApi = builder.AddProject<Projects.IdentityService>("identity-api");
var productApi = builder.AddProject<Projects.ProductService>("product-api");

builder.AddProject<Projects.BlazorWebApp>("webapp")
    .WithReference(oderApi)
    .WithReference(paymentApi)
    .WithReference(identityApi)
    .WithReference(productApi);

builder.Build().Run();
