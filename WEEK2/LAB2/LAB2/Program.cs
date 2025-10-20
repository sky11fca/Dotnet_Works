using FluentValidation;
using LAB2.Features.Books;
using LAB2.Persistence;
using LAB2.Validators;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddDbContext<BookContext>(options =>
    {;
    options.UseSqlite("Data Source=library.db");
});

builder.Services.AddScoped<CreateBookCommand>();
builder.Services.AddScoped<GetAllBooksQuery>();
builder.Services.AddScoped<GetBookByIdQuery>();
builder.Services.AddScoped<DeleteBookCommand>();


builder.Services.AddValidatorsFromAssemblyContaining<CreateBookValidator>();

builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc(
        "v1",
        new OpenApiInfo()
        {
            Title = "Book Management API",
            Version = "v1",
            Description = "Book management API using ASP.NET Core",
            Contact = new OpenApiContact
            {
                Name = "Your Name",
                Email = "bobby@example.ro"
            }
        });
});


var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<BookContext>();
    context.Database.EnsureCreated();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Book Management API v1");
        c.RoutePrefix = string.Empty;
        c.DisplayRequestDuration();
    });
    
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapPost("/books", async ([FromServices]CreateBookCommand command, CreateBookRequest request) =>
{
    return await command.ExecuteAsync(request);
});

app.MapGet("/books", async ([FromServices] GetAllBooksQuery query) =>
{
    return await query.ExecuteAsync();
});

app.MapGet("/books/{id:guid}", async ([FromServices] BookContext context, Guid id) =>
{
    var book = await context.Books.FindAsync(id);
    return book;
});

app.MapDelete("/books/{id:guid}", async ([FromServices] DeleteBookCommand command, Guid id) =>
{
    return await command.ExecuteAsync(new DeleteBookRequest(id));
});


app.Run();

