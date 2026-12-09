using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace UMS.DAL.Migrations;

/// <inheritdoc />
public partial class _20261209091443_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "courses",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Code = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Credits = table.Column<int>(type: "int", nullable: false),
                CreatedBy = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                ModifiedBy = table.Column<int>(type: "int", nullable: false),
                ModificationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                TenantId = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_courses", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "semesters",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                EndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreatedBy = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                ModifiedBy = table.Column<int>(type: "int", nullable: false),
                ModificationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                TenantId = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_semesters", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "students",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Fname = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Lname = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                CreatedBy = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                ModifiedBy = table.Column<int>(type: "int", nullable: false),
                ModificationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                TenantId = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_students", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "registrations",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                StudentId = table.Column<int>(type: "int", nullable: false),
                CourseId = table.Column<int>(type: "int", nullable: false),
                SemesterId = table.Column<int>(type: "int", nullable: false),
                CreatedBy = table.Column<int>(type: "int", nullable: false),
                CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                ModifiedBy = table.Column<int>(type: "int", nullable: false),
                ModificationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                TenantId = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_registrations", x => x.Id);
                table.ForeignKey(
                    name: "FK_registrations_courses_CourseId",
                    column: x => x.CourseId,
                    principalTable: "courses",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_registrations_semesters_SemesterId",
                    column: x => x.SemesterId,
                    principalTable: "semesters",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_registrations_students_StudentId",
                    column: x => x.StudentId,
                    principalTable: "students",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_registrations_CourseId",
            table: "registrations",
            column: "CourseId");

        migrationBuilder.CreateIndex(
            name: "IX_registrations_SemesterId",
            table: "registrations",
            column: "SemesterId");

        migrationBuilder.CreateIndex(
            name: "IX_registrations_StudentId_CourseId_SemesterId",
            table: "registrations",
            columns: new[] { "StudentId", "CourseId", "SemesterId" },
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "registrations");

        migrationBuilder.DropTable(
            name: "courses");

        migrationBuilder.DropTable(
            name: "semesters");

        migrationBuilder.DropTable(
            name: "students");
    }
}
