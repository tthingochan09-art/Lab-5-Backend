using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GameApi.Data.Migrations;

[DbContext(typeof(GameDbContext))]
[Migration("20261128000000_AddCreatedAt")]
public sealed class AddCreatedAt : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<DateTime>("CreatedAt", "Accounts", "datetime(6)", nullable: true);
        migrationBuilder.AddColumn<DateTime>("CreatedAt", "Characters", "datetime(6)", nullable: true);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn("CreatedAt", "Characters");
        migrationBuilder.DropColumn("CreatedAt", "Accounts");
    }

    protected override void BuildTargetModel(ModelBuilder modelBuilder) => BuildUpdatedModel(modelBuilder);

    internal static void BuildUpdatedModel(ModelBuilder modelBuilder)
    {
        InitialCreate.BuildInitialModel(modelBuilder);
        modelBuilder.Entity("GameApi.Models.Account").Property<DateTime?>("CreatedAt").HasColumnType("datetime(6)");
        modelBuilder.Entity("GameApi.Models.Character").Property<DateTime?>("CreatedAt").HasColumnType("datetime(6)");
    }
}
