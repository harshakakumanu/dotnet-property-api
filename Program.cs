using dotnet_property_api.Models;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

var listings = new List<Listing>
{
    new("p-101", "Vancouver", 920000, 2),
    new("p-102", "Toronto", 1100000, 3),
    new("p-103", "Calgary", 640000, 4)
};

app.MapGet("/health", () => Results.Ok(new { status = "ok" }));
app.MapGet("/api/listings", () => Results.Ok(listings));
app.MapPost("/api/leads", (LeadRequest request) =>
    Results.Created($"/api/leads/{request.Email}", new { request.ListingId, request.Name, request.Email, Status = "captured" }));

app.Run();
