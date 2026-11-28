using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GameApi.Data.Migrations;

[DbContext(typeof(GameDbContext))]
public sealed class GameDbContextModelSnapshot : ModelSnapshot
{
    protected override void BuildModel(ModelBuilder modelBuilder) => InitialCreate.BuildInitialModel(modelBuilder);
}
