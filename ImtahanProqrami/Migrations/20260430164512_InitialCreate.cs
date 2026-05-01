using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ImtahanProqrami.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Dersler",
                columns: table => new
                {
                    Code = table.Column<string>(type: "char(3)", maxLength: 3, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Class = table.Column<int>(type: "int", nullable: false),
                    TeacherFirstName = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    TeacherLastName = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Dersler", x => x.Code);
                });

            migrationBuilder.CreateTable(
                name: "Sagirdler",
                columns: table => new
                {
                    Number = table.Column<int>(type: "int", nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Class = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Sagirdler", x => x.Number);
                });

            migrationBuilder.CreateTable(
                name: "Imtahanlar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SubjectCode = table.Column<string>(type: "char(3)", maxLength: 3, nullable: false),
                    StudentNumber = table.Column<int>(type: "int", nullable: false),
                    ExamDate = table.Column<DateTime>(type: "date", nullable: false),
                    Mark = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Imtahanlar", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Imtahanlar_Dersler_SubjectCode",
                        column: x => x.SubjectCode,
                        principalTable: "Dersler",
                        principalColumn: "Code",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Imtahanlar_Sagirdler_StudentNumber",
                        column: x => x.StudentNumber,
                        principalTable: "Sagirdler",
                        principalColumn: "Number",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Imtahanlar_StudentNumber",
                table: "Imtahanlar",
                column: "StudentNumber");

            migrationBuilder.CreateIndex(
                name: "IX_Imtahanlar_SubjectCode_StudentNumber_ExamDate",
                table: "Imtahanlar",
                columns: new[] { "SubjectCode", "StudentNumber", "ExamDate" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Imtahanlar");

            migrationBuilder.DropTable(
                name: "Dersler");

            migrationBuilder.DropTable(
                name: "Sagirdler");
        }
    }
}
