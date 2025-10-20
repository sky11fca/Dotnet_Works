using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using UserManagement.Features.Users;
using UserManagement.Persistence;
using UserManagement.Validators;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddDbContext<UserManagementContext>(options =>
    options.UseSqlite("Data Source=usermanagement.db"));
builder.Services.AddScoped<CreateUserHandler>();
builder.Services.AddScoped<GetAllUsersHandler>();
builder.Services.AddScoped<DeleteUserHandler>();
builder.Services.AddValidatorsFromAssemblyContaining<CreateUserValidator>();

builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc(
        "v1", 
        new Microsoft.OpenApi.Models.OpenApiInfo()
        {
            Title = "User Management API", 
            Version = "v1",
            Description = "A simple example ASP.NET Core Web API",
            Contact = new OpenApiContact()
            {
                Name = "API Support",
                Email = "support@api.ro",
            }
        });
});

var app = builder.Build();

// Ensure the database is created at runtime
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<UserManagementContext>();
    context.Database.EnsureCreated();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(
            c =>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "UserManagement v1");
                c.RoutePrefix = string.Empty;
                c.DisplayRequestDuration();
            });
    
    
    app.MapOpenApi();
}


app.UseHttpsRedirection();

app.MapPost("/users", async (CreateUserRequest req, CreateUserHandler handler) =>
    await handler.Handle(req));
app.MapGet("/users", async (GetAllUsersHandler handler) =>
    await handler.Handle(new GetAllUserRequest()));
app.MapDelete("/users/{id:guid}", async (Guid id, DeleteUserHandler handler) =>
{
    await handler.Handle(new DeleteuserRequest(id));
});

app.Run();

