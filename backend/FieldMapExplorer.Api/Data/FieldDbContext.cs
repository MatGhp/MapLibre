using FieldMapExplorer.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace FieldMapExplorer.Api.Data;

public class FieldDbContext(DbContextOptions<FieldDbContext> options) : DbContext(options)
{
    public DbSet<Field> Fields => Set<Field>();
}
