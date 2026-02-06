using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TP3.Migrations
{
    /// <inheritdoc />
    public partial class RenameMembershiptypeToMembershipType : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Customers_MembershipTypes_membershiptypeId",
                table: "Customers");

            migrationBuilder.RenameColumn(
                name: "membershiptypeId",
                table: "Customers",
                newName: "MembershipTypeId");

            migrationBuilder.RenameIndex(
                name: "IX_Customers_membershiptypeId",
                table: "Customers",
                newName: "IX_Customers_MembershipTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_Customers_MembershipTypes_MembershipTypeId",
                table: "Customers",
                column: "MembershipTypeId",
                principalTable: "MembershipTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Customers_MembershipTypes_MembershipTypeId",
                table: "Customers");

            migrationBuilder.RenameColumn(
                name: "MembershipTypeId",
                table: "Customers",
                newName: "membershiptypeId");

            migrationBuilder.RenameIndex(
                name: "IX_Customers_MembershipTypeId",
                table: "Customers",
                newName: "IX_Customers_membershiptypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_Customers_MembershipTypes_membershiptypeId",
                table: "Customers",
                column: "membershiptypeId",
                principalTable: "MembershipTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
