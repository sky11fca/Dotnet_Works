using FluentValidation;
using LAB2.Features.Books;
using LAB2.Persistence;
using LAB2.Validators;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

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

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<BookContext>();
    context.Database.EnsureCreated();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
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

