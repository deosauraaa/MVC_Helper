using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MVC_Codefirst_MultiplePages.Migrations
{
    /// <inheritdoc />
    public partial class FIXEDCASCADE : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Students_Schools_ScoolId",
                table: "Students");

            migrationBuilder.DropForeignKey(
                name: "FK_Subjects_Students_StudentId",
                table: "Subjects");

            migrationBuilder.DropForeignKey(
                name: "FK_Subjects_UDC_SubjectId",
                table: "Subjects");

            migrationBuilder.AddForeignKey(
                name: "FK_Students_Schools_ScoolId",
                table: "Students",
                column: "ScoolId",
                principalTable: "Schools",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Subjects_Students_StudentId",
                table: "Subjects",
                column: "StudentId",
                principalTable: "Students",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Subjects_UDC_SubjectId",
                table: "Subjects",
                column: "SubjectId",
                principalTable: "UDC",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Students_Schools_ScoolId",
                table: "Students");

            migrationBuilder.DropForeignKey(
                name: "FK_Subjects_Students_StudentId",
                table: "Subjects");

            migrationBuilder.DropForeignKey(
                name: "FK_Subjects_UDC_SubjectId",
                table: "Subjects");

            migrationBuilder.AddForeignKey(
                name: "FK_Students_Schools_ScoolId",
                table: "Students",
                column: "ScoolId",
                principalTable: "Schools",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Subjects_Students_StudentId",
                table: "Subjects",
                column: "StudentId",
                principalTable: "Students",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Subjects_UDC_SubjectId",
                table: "Subjects",
                column: "SubjectId",
                principalTable: "UDC",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
