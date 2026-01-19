using HPlusSport.API.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers()
    .ConfigureApiBehaviorOptions(options =>
    options.SuppressModelStateInvalidFilter = true); //shows invalid or bad requests - postman

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<ShopContext>(options =>
{
    options.UseInMemoryDatabase("Shop");
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

//minimal api
using(var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ShopContext>();
    await db.Database.EnsureCreatedAsync();
}

app.MapGet("/product", async (ShopContext _context) =>
{
    return await _context.Products.ToArrayAsync();
});

app.MapGet("/product/available", async (ShopContext _context) =>
{
    var product = await _context.Products.Where(x => x.IsAvailable).ToArrayAsync();
    if (product == null)
        return Results.NotFound();

    return Results.Ok(product);
});

app.MapGet("/product/{id}", async (int id , ShopContext _context) =>
{
    var product = await _context.Products.FindAsync(id);
    if (product == null)
        return Results.NotFound();

    return Results.Ok(product);
}).WithName("GetProduct"); ;



app.MapPost("/product", async (ShopContext _context , Product product) =>
{
    _context.Products.Add(product);
    await _context.SaveChangesAsync();

    return Results.CreatedAtRoute(
        "GetProduct", new { id = product.Id },
        product);
});

app.MapPut("/product/{id}", async (Product product,int id, ShopContext _context) =>
{
    if(id!= product.Id)
        return Results.NotFound();
    _context.Entry(product).State = EntityState.Modified;

    try
    {
        await _context.SaveChangesAsync();
    }
    catch(DbUpdateConcurrencyException)
    {
        if (!_context.Products.Any(x => x.Id == id))
            return Results.NotFound();
        else
            throw;
    }

    return Results.NoContent();
});

app.MapDelete("/product/{id}", async (int id, ShopContext _context) =>
{
    var product = await _context.Products.FindAsync(id);
    if (product == null)
        return Results.NotFound();
    _context.Products.Remove(product);
    await _context.SaveChangesAsync();

    return Results.Ok(product);
});

app.Run();
