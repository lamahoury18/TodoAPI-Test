using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TodoAPITest.Migrations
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
                name: "TodoAPITests",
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
                    table.PrimaryKey("PK_TodoAPITests", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TodoAPITests_TodoAPITests_ParentId",
                        column: x => x.ParentId,
                        principalTable: "TodoAPITests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TodoAPITests_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TodoAPITestTodoAPITest",
                columns: table => new
                {
                    DependenciesId = table.Column<int>(type: "int", nullable: false),
                    TodoAPITestId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TodoAPITestTodoAPITest", x => new { x.DependenciesId, x.TodoAPITestId });
                    table.ForeignKey(
                        name: "FK_TodoAPITestTodoAPITest_TodoAPITests_DependenciesId",
                        column: x => x.DependenciesId,
                        principalTable: "TodoAPITests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TodoAPITestTodoAPITest_TodoAPITests_TodoAPITestId",
                        column: x => x.TodoAPITestId,
                        principalTable: "TodoAPITests",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_TodoAPITests_ParentId",
                table: "TodoAPITests",
                column: "ParentId");

            migrationBuilder.CreateIndex(
                name: "IX_TodoAPITests_UserId",
                table: "TodoAPITests",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_TodoAPITestTodoAPITest_TodoAPITestId",
                table: "TodoAPITestTodoAPITest",
                column: "TodoAPITestId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TodoAPITestTodoAPITest");

            migrationBuilder.DropTable(
                name: "TodoAPITests");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
