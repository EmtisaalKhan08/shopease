using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ShopEase.Migrations
{
    public partial class AddProductImageFileName : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ImageFileName",
                table: "Products",
                type: "nvarchar(max)",
                nullable: true);

            // If you want to initialize existing products to specific images,
            // uncomment and edit the SQL below to match your product IDs and filenames.
            // migrationBuilder.Sql("UPDATE Products SET ImageFileName = 'facewash-1.jfif' WHERE ProductId = 1");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ImageFileName",
                table: "Products");
        }
    }
}
