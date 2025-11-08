using Microsoft.EntityFrameworkCore;

class CrudDb : DbContext
{
    public CrudDb(DbContextOptions<CrudDb> options) : base(options)
    { }

    public DbSet<Item> Items { get; set; }
}