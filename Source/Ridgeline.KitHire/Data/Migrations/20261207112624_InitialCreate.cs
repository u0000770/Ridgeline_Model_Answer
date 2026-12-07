using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ridgeline.KitHire.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "KitItems",
                columns: table => new
                {
                    KitItemId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Description = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    DailyHireCost = table.Column<double>(type: "REAL", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KitItems", x => x.KitItemId);
                });

            migrationBuilder.CreateTable(
                name: "KitPacks",
                columns: table => new
                {
                    KitPackId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    PackName = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KitPacks", x => x.KitPackId);
                });

            migrationBuilder.CreateTable(
                name: "KitBookings",
                columns: table => new
                {
                    KitBookingId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ClientReferenceId = table.Column<int>(type: "INTEGER", nullable: false),
                    NumberOfParticipants = table.Column<int>(type: "INTEGER", nullable: false),
                    KitPackId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KitBookings", x => x.KitBookingId);
                    table.ForeignKey(
                        name: "FK_KitBookings_KitPacks_KitPackId",
                        column: x => x.KitPackId,
                        principalTable: "KitPacks",
                        principalColumn: "KitPackId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PackKitItems",
                columns: table => new
                {
                    KitPackId = table.Column<int>(type: "INTEGER", nullable: false),
                    KitItemId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PackKitItems", x => new { x.KitPackId, x.KitItemId });
                    table.ForeignKey(
                        name: "FK_PackKitItems_KitItems_KitItemId",
                        column: x => x.KitItemId,
                        principalTable: "KitItems",
                        principalColumn: "KitItemId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PackKitItems_KitPacks_KitPackId",
                        column: x => x.KitPackId,
                        principalTable: "KitPacks",
                        principalColumn: "KitPackId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_KitBookings_KitPackId",
                table: "KitBookings",
                column: "KitPackId");

            migrationBuilder.CreateIndex(
                name: "IX_PackKitItems_KitItemId",
                table: "PackKitItems",
                column: "KitItemId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "KitBookings");

            migrationBuilder.DropTable(
                name: "PackKitItems");

            migrationBuilder.DropTable(
                name: "KitItems");

            migrationBuilder.DropTable(
                name: "KitPacks");
        }
    }
}
