using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<CrudDb>(options => options.UseInMemoryDatabase("CrudDatabase"));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApiDocument(config =>
{
    config.DocumentName = "TodoAPI";
    config.Title = "TodoAPI v1";
    config.Version = "v1";
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseOpenApi();
    app.UseSwaggerUi(config =>
    {
        config.DocumentTitle = "TodoAPI";
        config.Path = "/swagger";
        config.DocumentPath = "/swagger/{documentName}/swagger.json";
        config.DocExpansion = "list";
    });
}

app.MapGet("/allitems", async (CrudDb db) =>
    await db.Items.ToListAsync());

app.MapGet("/item/{id}", async (int id, CrudDb db) =>
    await db.Items.FindAsync(id)
        is Item item
            ? Results.Ok(item)
            : Results.NotFound());

app.MapPost("/item", async (Item item, CrudDb db) =>
{
    db.Items.Add(item);
    await db.SaveChangesAsync();

    return Results.Created($"/item/{item.Id}", item);
});

app.MapPut("/item/{id}", async (int id, Item inputItem, CrudDb db) =>
{
    var item = await db.Items.FindAsync(id);

    if (item is null) return Results.NotFound();

    item.Name = inputItem.Name;
    item.Description = inputItem.Description;

    await db.SaveChangesAsync();

    return Results.NoContent();
});

app.MapDelete("/item/{id}", async (int id, CrudDb db) =>
{
    if (await db.Items.FindAsync(id) is Item item)
    {
        db.Items.Remove(item);
        await db.SaveChangesAsync();
        return Results.Ok(item);
    }

    return Results.NotFound();
});

app.Run();

