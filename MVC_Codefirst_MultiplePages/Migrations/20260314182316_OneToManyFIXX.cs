using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MVC_Codefirst_MultiplePages.Migrations
{
    /// <inheritdoc />
    public partial class OneToManyFIXX : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Students_ScoolId",
                table: "Students");

            migrationBuilder.CreateIndex(
                name: "IX_Students_ScoolId",
                table: "Students",
                column: "ScoolId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Students_ScoolId",
                table: "Students");

            migrationBuilder.CreateIndex(
                name: "IX_Students_ScoolId",
                table: "Students",
                column: "ScoolId",
                unique: true);
        }
    }
}
