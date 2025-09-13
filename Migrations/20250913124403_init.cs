using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace FP.Migrations
{
    /// <inheritdoc />
    public partial class init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "categories",
                columns: table => new
                {
                    CategoryId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_categories", x => x.CategoryId);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FName = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    LName = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    password = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "products",
                columns: table => new
                {
                    ProductId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    title = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    ImagePath = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_products", x => x.ProductId);
                    table.ForeignKey(
                        name: "FK_products_categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "categories",
                        principalColumn: "CategoryId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "Email", "FName", "LName", "password" },
                values: new object[,]
                {
                    { 1, "john.doe@example.com", "John", "Doe", "Password123!" },
                    { 2, "jane.smith@example.com", "Jane", "Smith", "SecurePass456!" },
                    { 3, "michael.johnson@example.com", "Michael", "Johnson", "MyPass789@" },
                    { 4, "emily.brown@example.com", "Emily", "Brown", "StrongPass321#" },
                    { 5, "david.wilson@example.com", "David", "Wilson", "WilsonPass654$" },
                    { 6, "sarah.taylor@example.com", "Sarah", "Taylor", "TaylorSecure987%" },
                    { 7, "chris.anderson@example.com", "Chris", "Anderson", "Anderson!234" },
                    { 8, "laura.martinez@example.com", "Laura", "Martinez", "LauraMartinez567*" }
                });

            migrationBuilder.InsertData(
                table: "categories",
                columns: new[] { "CategoryId", "Description", "Name" },
                values: new object[,]
                {
                    { 1, "All food related products from Beef Poultry Dairy to Vegetables and Fruits ", "Food" },
                    { 2, "Gym Equipment and Fitness&Sports related Products", " Sports" },
                    { 3, " Stoves Mixers Microwaves and all Kitchen Appliances", "Kitchen" },
                    { 4, "All makeup related Products like brushes and LipSticks", "MakeUp Products" },
                    { 5, "All SmartPhones and tablets related products", "SmartPhones&Tablets" }
                });

            migrationBuilder.InsertData(
                table: "products",
                columns: new[] { "ProductId", "CategoryId", "Description", "ImagePath", "Price", "Quantity", "title" },
                values: new object[,]
                {
                    { 1, 1, "A sleek wireless mouse with ergonomic design.", "https://m.media-amazon.com/images/I/61LtuGzXeaL._AC_SL1500_.jpg", 20.99m, 50, "Wireless Mouse" },
                    { 2, 1, "RGB backlit mechanical keyboard with blue switches.", "https://m.media-amazon.com/images/I/71cngLX2P5L._AC_SL1500_.jpg", 59.99m, 35, "Mechanical Keyboard" },
                    { 3, 2, "Surround sound gaming headset with noise-cancelling mic.", "https://m.media-amazon.com/images/I/71Z4kC2tG7L._AC_SL1500_.jpg", 39.99m, 40, "Gaming Headset" },
                    { 4, 3, "27-inch 4K UHD monitor with HDR support.", "https://m.media-amazon.com/images/I/81VL2sM0U0L._AC_SL1500_.jpg", 299.99m, 20, "4K Monitor" },
                    { 5, 4, "1TB portable external SSD with fast USB-C connection.", "https://m.media-amazon.com/images/I/81qFyjJYKnL._AC_SL1500_.jpg", 89.99m, 60, "External SSD" },
                    { 6, 5, "Adjustable aluminum stand for smartphones and tablets.", "https://m.media-amazon.com/images/I/61cT1VXh6RL._AC_SL1500_.jpg", 15.99m, 75, "Smartphone Stand" },
                    { 7, 2, "Portable Bluetooth speaker with deep bass and 12h battery.", "https://m.media-amazon.com/images/I/81-vxTP1A9L._AC_SL1500_.jpg", 49.99m, 45, "Bluetooth Speaker" },
                    { 8, 4, "7-in-1 USB-C hub with HDMI, USB 3.0, and SD card reader.", "https://m.media-amazon.com/images/I/71dF21F8r1L._AC_SL1500_.jpg", 29.99m, 55, "USB-C Hub" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_products_CategoryId",
                table: "products",
                column: "CategoryId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "products");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "categories");
        }
    }
}
