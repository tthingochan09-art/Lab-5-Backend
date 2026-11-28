using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace GameApi.Data.Migrations;

[DbContext(typeof(GameDbContext))]
[Migration("20261125000000_InitialCreate")]
public sealed class InitialCreate : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterDatabase().Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "Accounts",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                Username = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                PasswordHash = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4")
            },
            constraints: table => table.PrimaryKey("PK_Accounts", account => account.Id))
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "Characters",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                AccountId = table.Column<int>(type: "int", nullable: false),
                Name = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                Class = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                Level = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                HP = table.Column<int>(type: "int", nullable: false, defaultValue: 100)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Characters", character => character.Id);
                table.ForeignKey(
                    name: "FK_Characters_Accounts_AccountId",
                    column: character => character.AccountId,
                    principalTable: "Accounts",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateIndex("IX_Accounts_Username", "Accounts", "Username", unique: true);
        migrationBuilder.CreateIndex("IX_Characters_AccountId", "Characters", "AccountId");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable("Characters");
        migrationBuilder.DropTable("Accounts");
    }

    protected override void BuildTargetModel(ModelBuilder modelBuilder) => BuildInitialModel(modelBuilder);

    internal static void BuildInitialModel(ModelBuilder modelBuilder)
    {
        modelBuilder.HasAnnotation("ProductVersion", "8.0.13");
        modelBuilder.HasAnnotation("Relational:MaxIdentifierLength", 64);
        modelBuilder.HasCharSet("utf8mb4");
        modelBuilder.AutoIncrementColumns();

        modelBuilder.Entity("GameApi.Models.Account", account =>
        {
            account.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int");
            account.Property<string>("Username").IsRequired().HasMaxLength(50).HasColumnType("varchar(50)");
            account.Property<string>("PasswordHash").IsRequired().HasMaxLength(255).HasColumnType("varchar(255)");
            account.HasKey("Id");
            account.HasIndex("Username").IsUnique();
            account.ToTable("Accounts");
        });

        modelBuilder.Entity("GameApi.Models.Character", character =>
        {
            character.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int");
            character.Property<int>("AccountId").HasColumnType("int");
            character.Property<string>("Name").IsRequired().HasMaxLength(50).HasColumnType("varchar(50)");
            character.Property<string>("Class").IsRequired().HasMaxLength(30).HasColumnType("varchar(30)");
            character.Property<int>("Level").ValueGeneratedOnAdd().HasColumnType("int").HasDefaultValue(1);
            character.Property<int>("HP").ValueGeneratedOnAdd().HasColumnType("int").HasDefaultValue(100);
            character.HasKey("Id");
            character.HasIndex("AccountId");
            character.ToTable("Characters");
            character.HasOne("GameApi.Models.Account", null)
                .WithMany("Characters")
                .HasForeignKey("AccountId")
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired();
        });

        modelBuilder.Entity("GameApi.Models.Account").Navigation("Characters");
    }
}
