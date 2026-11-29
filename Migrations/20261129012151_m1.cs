using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SoruCevapPortali.Migrations
{
    /// <inheritdoc />
    public partial class m1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Updated = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UserName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Role = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PhotoUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Updated = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Questions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Content = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Updated = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Questions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Questions_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Questions_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Answers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Content = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsAccepted = table.Column<bool>(type: "bit", nullable: false),
                    QuestionId = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Updated = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Answers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Answers_Questions_QuestionId",
                        column: x => x.QuestionId,
                        principalTable: "Questions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Answers_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Created", "IsActive", "Name", "Updated" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 11, 29, 0, 0, 0, 0, DateTimeKind.Utc), true, "Yazılım Geliştirme", new DateTime(2026, 11, 29, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 2, new DateTime(2026, 11, 29, 0, 0, 0, 0, DateTimeKind.Utc), true, "Veritabanı", new DateTime(2026, 11, 29, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 3, new DateTime(2026, 11, 29, 0, 0, 0, 0, DateTimeKind.Utc), true, "Web Tasarım", new DateTime(2026, 11, 29, 0, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "Created", "Email", "FullName", "IsActive", "Password", "PhotoUrl", "Role", "Updated", "UserName" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 11, 29, 0, 0, 0, 0, DateTimeKind.Utc), "admin@sorucevap.local", "Sistem Yöneticisi", true, "95DEF92913054D8413CD9779FA38AB05", "no-img.png", "Admin", new DateTime(2026, 11, 29, 0, 0, 0, 0, DateTimeKind.Utc), "admin" },
                    { 2, new DateTime(2026, 11, 29, 0, 0, 0, 0, DateTimeKind.Utc), "uye1@sorucevap.local", "Örnek Üye", true, "95DEF92913054D8413CD9779FA38AB05", "no-img.png", "Uye", new DateTime(2026, 11, 29, 0, 0, 0, 0, DateTimeKind.Utc), "uye1" }
                });

            migrationBuilder.InsertData(
                table: "Questions",
                columns: new[] { "Id", "CategoryId", "Content", "Created", "IsActive", "Title", "Updated", "UserId" },
                values: new object[,]
                {
                    { 1, 1, "Code-First yaklaşımında GenericRepository kullanmanın controller katmanına sağladığı avantajlar nelerdir?", new DateTime(2026, 11, 29, 0, 0, 0, 0, DateTimeKind.Utc), true, "ASP.NET Core MVC'de Repository Deseni neden kullanılır?", new DateTime(2026, 11, 29, 0, 0, 0, 0, DateTimeKind.Utc), 2 },
                    { 2, 2, "Model değişikliklerinden sonra SQL Server veritabanını güncellemek için hangi komutları çalıştırmalıyız?", new DateTime(2026, 11, 29, 0, 0, 0, 0, DateTimeKind.Utc), true, "Entity Framework Core'da Migration nasıl alınır?", new DateTime(2026, 11, 29, 0, 0, 0, 0, DateTimeKind.Utc), 2 },
                    { 3, 3, "Form verilerini JSON dönen bir controller action'ına $.ajax ile nasıl gönderebiliriz?", new DateTime(2026, 11, 29, 0, 0, 0, 0, DateTimeKind.Utc), true, "jQuery AJAX ile sayfa yenilenmeden veri nasıl eklenir?", new DateTime(2026, 11, 29, 0, 0, 0, 0, DateTimeKind.Utc), 1 }
                });

            migrationBuilder.InsertData(
                table: "Answers",
                columns: new[] { "Id", "Content", "Created", "IsAccepted", "IsActive", "QuestionId", "Updated", "UserId" },
                values: new object[,]
                {
                    { 1, "Veritabanı erişim kodlarını merkezileştirir, kod tekrarını önler ve test edilebilirliği artırır.", new DateTime(2026, 11, 29, 0, 0, 0, 0, DateTimeKind.Utc), true, true, 1, new DateTime(2026, 11, 29, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 2, "Package Manager Console üzerinden Add-Migration ve ardından Update-Database komutları çalıştırılır.", new DateTime(2026, 11, 29, 0, 0, 0, 0, DateTimeKind.Utc), true, true, 2, new DateTime(2026, 11, 29, 0, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 3, "$.ajax({ url: '/Controller/Action', method: 'POST', data: obj, success: function(res) { ... } }) yapısını kullanabilirsiniz.", new DateTime(2026, 11, 29, 0, 0, 0, 0, DateTimeKind.Utc), false, true, 3, new DateTime(2026, 11, 29, 0, 0, 0, 0, DateTimeKind.Utc), 2 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Answers_QuestionId",
                table: "Answers",
                column: "QuestionId");

            migrationBuilder.CreateIndex(
                name: "IX_Answers_UserId",
                table: "Answers",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Questions_CategoryId",
                table: "Questions",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Questions_UserId",
                table: "Questions",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Answers");

            migrationBuilder.DropTable(
                name: "Questions");

            migrationBuilder.DropTable(
                name: "Categories");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
