using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TP2.Migrations
{
    /// <inheritdoc />
    public partial class LikedMovies : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Movies_Customers_CustomerId",
                table: "Movies");

            migrationBuilder.DropIndex(
                name: "IX_Movies_CustomerId",
                table: "Movies");

            migrationBuilder.DropColumn(
                name: "CustomerId",
                table: "Movies");

            migrationBuilder.CreateTable(
                name: "CustomerLikedMovies",
                columns: table => new
                {
                    CustomerId = table.Column<int>(type: "int", nullable: false),
                    LikedMoviesId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CustomerLikedMovies", x => new { x.CustomerId, x.LikedMoviesId });
                    table.ForeignKey(
                        name: "FK_CustomerLikedMovies_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CustomerLikedMovies_Movies_LikedMoviesId",
                        column: x => x.LikedMoviesId,
                        principalTable: "Movies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CustomerLikedMovies_LikedMoviesId",
                table: "CustomerLikedMovies",
                column: "LikedMoviesId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CustomerLikedMovies");

            migrationBuilder.AddColumn<int>(
                name: "CustomerId",
                table: "Movies",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Movies_CustomerId",
                table: "Movies",
                column: "CustomerId");

            migrationBuilder.AddForeignKey(
                name: "FK_Movies_Customers_CustomerId",
                table: "Movies",
                column: "CustomerId",
                principalTable: "Customers",
                principalColumn: "Id");
        }
    }
}
