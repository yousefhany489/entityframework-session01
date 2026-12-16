using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Assignment_EFCore1.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Table_Authors",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FirstName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    EmailAddress = table.Column<string>(type: "nvarchar(254)", nullable: false),
                    Biography = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    DOB = table.Column<DateTime>(type: "date", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Table_Authors", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "Table_Books",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BookTitle = table.Column<string>(name: "Book Title", type: "nvarchar(50)", maxLength: 50, nullable: false),
                    BookPrice = table.Column<decimal>(name: "Book Price", type: "decimal(10,2)", nullable: false),
                    ISBNnumber = table.Column<string>(name: "ISBN number", type: "nvarchar(max)", nullable: true),
                    NumberOfpages = table.Column<int>(name: "Number Of pages", type: "int", nullable: false),
                    Publishyear = table.Column<int>(name: "Publish year", type: "int", nullable: false),
                    BookStatues = table.Column<bool>(name: "Book Statues", type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Table_Books", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "Table_Categories",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Categoryname = table.Column<string>(name: "Category name", type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CategoryDescription = table.Column<string>(name: "Category Description", type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Categorystatues = table.Column<bool>(name: "Category statues", type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Table_Categories", x => x.ID);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Table_Authors");

            migrationBuilder.DropTable(
                name: "Table_Books");

            migrationBuilder.DropTable(
                name: "Table_Categories");
        }
    }
}
