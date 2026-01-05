using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TodoAPI_Test.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreateFix : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Username = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Role = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RefreshToken = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RefreshTokenExpiryTime = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TodoAPI_Tests",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsCompleted = table.Column<bool>(type: "bit", nullable: false),
                    Priority = table.Column<int>(type: "int", nullable: false),
                    DueDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ParentId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TodoAPI_Tests", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TodoAPI_Tests_TodoAPI_Tests_ParentId",
                        column: x => x.ParentId,
                        principalTable: "TodoAPI_Tests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TodoAPI_Tests_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TodoAPI_TestTodoAPI_Test",
                columns: table => new
                {
                    DependenciesId = table.Column<int>(type: "int", nullable: false),
                    TodoAPI_TestId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TodoAPI_TestTodoAPI_Test", x => new { x.DependenciesId, x.TodoAPI_TestId });
                    table.ForeignKey(
                        name: "FK_TodoAPI_TestTodoAPI_Test_TodoAPI_Tests_DependenciesId",
                        column: x => x.DependenciesId,
                        principalTable: "TodoAPI_Tests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TodoAPI_TestTodoAPI_Test_TodoAPI_Tests_TodoAPI_TestId",
                        column: x => x.TodoAPI_TestId,
                        principalTable: "TodoAPI_Tests",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_TodoAPI_Tests_ParentId",
                table: "TodoAPI_Tests",
                column: "ParentId");

            migrationBuilder.CreateIndex(
                name: "IX_TodoAPI_Tests_UserId",
                table: "TodoAPI_Tests",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_TodoAPI_TestTodoAPI_Test_TodoAPI_TestId",
                table: "TodoAPI_TestTodoAPI_Test",
                column: "TodoAPI_TestId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TodoAPI_TestTodoAPI_Test");

            migrationBuilder.DropTable(
                name: "TodoAPI_Tests");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
