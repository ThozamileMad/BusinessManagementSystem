using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace BusinessManagementSystem.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Businesses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BusinessName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    PhoneNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Address = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Businesses", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Roles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Roles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FirstName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BusinessId = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Categories_Businesses_BusinessId",
                        column: x => x.BusinessId,
                        principalTable: "Businesses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Sales",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BusinessId = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    SaleDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TotalAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    PaymentMethod = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Sales", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Sales_Businesses_BusinessId",
                        column: x => x.BusinessId,
                        principalTable: "Businesses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Sales_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserOrganizations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    BusinessId = table.Column<int>(type: "int", nullable: false),
                    RoleId = table.Column<int>(type: "int", nullable: false),
                    JoinedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserOrganizations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserOrganizations_Businesses_BusinessId",
                        column: x => x.BusinessId,
                        principalTable: "Businesses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserOrganizations_Roles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "Roles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserOrganizations_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BusinessId = table.Column<int>(type: "int", nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: false),
                    ProductName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    SKU = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PurchasePrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    SellingPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    QuantityInStock = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Products_Businesses_BusinessId",
                        column: x => x.BusinessId,
                        principalTable: "Businesses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Products_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SaleItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SaleId = table.Column<int>(type: "int", nullable: false),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    SubTotal = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SaleItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SaleItems_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SaleItems_Sales_SaleId",
                        column: x => x.SaleId,
                        principalTable: "Sales",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Businesses",
                columns: new[] { "Id", "Address", "BusinessName", "CreatedAt", "Email", "IsActive", "PhoneNumber" },
                values: new object[,]
                {
                    { 1, "12 Vilakazi Street, Soweto, Johannesburg", "Madela Traders", new DateTime(2026, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "info@madelatraders.co.za", true, "0115550101" },
                    { 2, "45 Rivonia Road, Sandton, Johannesburg", "Lexxis Café", new DateTime(2026, 2, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "hello@lexxiscafe.co.za", true, "0115550202" },
                    { 3, "88 Chris Hani Road, Soweto, Johannesburg", "Soweto Hardware", new DateTime(2026, 3, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "sales@sowetohardware.co.za", true, "0115550303" }
                });

            migrationBuilder.InsertData(
                table: "Roles",
                columns: new[] { "Id", "Description", "Name" },
                values: new object[,]
                {
                    { 1, "Full access to the business", "Owner" },
                    { 2, "Manages products, categories and sales", "Manager" },
                    { 3, "Can process sales only", "Cashier" }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "CreatedAt", "Email", "FirstName", "IsActive", "LastName", "PasswordHash" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 1, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "thozamile@example.com", "Thozamile", true, "Madela", "$2a$11$K1xYc0dummyHashOneAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA" },
                    { 2, new DateTime(2026, 1, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "lerato@example.com", "Lerato", true, "Mokoena", "$2a$11$K1xYc0dummyHashTwoAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA" },
                    { 3, new DateTime(2026, 2, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "sipho@example.com", "Sipho", true, "Dlamini", "$2a$11$K1xYc0dummyHashThreeAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA" },
                    { 4, new DateTime(2026, 2, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "naledi@example.com", "Naledi", true, "Khumalo", "$2a$11$K1xYc0dummyHashFourAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA" },
                    { 5, new DateTime(2026, 3, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "kagiso@example.com", "Kagiso", true, "Naidoo", "$2a$11$K1xYc0dummyHashFiveAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA" }
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "BusinessId", "Description", "Name" },
                values: new object[,]
                {
                    { 1, 1, "Everyday pantry staples", "Groceries" },
                    { 2, 1, "Cold drinks and water", "Beverages" },
                    { 3, 2, "Beans, grounds and instant coffee", "Coffee" },
                    { 4, 2, "Freshly baked goods", "Pastries" },
                    { 5, 3, "Hand and power tools", "Tools" },
                    { 6, 3, "Paint and painting accessories", "Paint" }
                });

            migrationBuilder.InsertData(
                table: "Sales",
                columns: new[] { "Id", "BusinessId", "PaymentMethod", "SaleDate", "Status", "TotalAmount", "UserId" },
                values: new object[,]
                {
                    { 1, 1, "Cash", new DateTime(2026, 11, 1, 10, 15, 0, 0, DateTimeKind.Utc), "Completed", 209.95m, 2 },
                    { 2, 1, "Card", new DateTime(2026, 11, 3, 14, 30, 0, 0, DateTimeKind.Utc), "Completed", 134.44m, 1 },
                    { 3, 2, "Card", new DateTime(2026, 11, 5, 8, 45, 0, 0, DateTimeKind.Utc), "Completed", 332.00m, 4 },
                    { 4, 2, "EFT", new DateTime(2026, 11, 7, 11, 20, 0, 0, DateTimeKind.Utc), "Pending", 154.00m, 3 },
                    { 5, 3, "Cash", new DateTime(2026, 11, 9, 9, 5, 0, 0, DateTimeKind.Utc), "Completed", 319.97m, 5 },
                    { 6, 3, "Card", new DateTime(2026, 11, 12, 15, 50, 0, 0, DateTimeKind.Utc), "Completed", 1608.98m, 1 }
                });

            migrationBuilder.InsertData(
                table: "UserOrganizations",
                columns: new[] { "Id", "BusinessId", "IsActive", "JoinedAt", "RoleId", "UserId" },
                values: new object[,]
                {
                    { 1, 1, true, new DateTime(2026, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 1 },
                    { 2, 1, true, new DateTime(2026, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 2 },
                    { 3, 2, true, new DateTime(2026, 2, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 3 },
                    { 4, 2, true, new DateTime(2026, 2, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 4 },
                    { 5, 3, true, new DateTime(2026, 3, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 5 },
                    { 6, 3, true, new DateTime(2026, 3, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 1 }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "BusinessId", "CategoryId", "CreatedAt", "Description", "IsActive", "ProductName", "PurchasePrice", "QuantityInStock", "SKU", "SellingPrice" },
                values: new object[,]
                {
                    { 1, 1, 1, new DateTime(2026, 1, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Super fine white maize meal", true, "Maize Meal 5kg", 45.00m, 120, "GRC-001", 62.99m },
                    { 2, 1, 1, new DateTime(2026, 1, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Refined sunflower cooking oil", true, "Sunflower Oil 2L", 55.00m, 80, "GRC-002", 74.50m },
                    { 3, 1, 2, new DateTime(2026, 1, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "Carbonated soft drink", true, "Cola 2L", 18.00m, 200, "BEV-001", 27.99m },
                    { 4, 1, 2, new DateTime(2026, 1, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "Still spring water", true, "Mineral Water 500ml", 5.00m, 300, "BEV-002", 9.99m },
                    { 5, 2, 3, new DateTime(2026, 2, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dark roast whole beans", true, "Espresso Beans 1kg", 180.00m, 40, "COF-001", 260.00m },
                    { 6, 2, 3, new DateTime(2026, 2, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "Single serve cappuccino sachet", true, "Instant Cappuccino Sachet", 12.00m, 150, "COF-002", 22.00m },
                    { 7, 2, 4, new DateTime(2026, 3, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Freshly baked butter croissant", true, "Butter Croissant", 8.00m, 60, "PST-001", 18.00m },
                    { 8, 2, 4, new DateTime(2026, 3, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Large blueberry muffin", true, "Blueberry Muffin", 10.00m, 50, "PST-002", 22.00m },
                    { 9, 3, 5, new DateTime(2026, 3, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "450g steel claw hammer", true, "Claw Hammer", 70.00m, 35, "TLS-001", 119.99m },
                    { 10, 3, 5, new DateTime(2026, 3, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "18V cordless drill with battery", true, "Cordless Drill 18V", 650.00m, 15, "TLS-002", 949.00m },
                    { 11, 3, 6, new DateTime(2026, 4, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Interior PVA white paint", true, "White Paint 5L", 210.00m, 25, "PNT-001", 329.99m },
                    { 12, 3, 6, new DateTime(2026, 4, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Roller, tray and brush set", true, "Paint Roller Set", 45.00m, 40, "PNT-002", 79.99m }
                });

            migrationBuilder.InsertData(
                table: "SaleItems",
                columns: new[] { "Id", "ProductId", "Quantity", "SaleId", "SubTotal", "UnitPrice" },
                values: new object[,]
                {
                    { 1, 1, 2, 1, 125.98m, 62.99m },
                    { 2, 3, 3, 1, 83.97m, 27.99m },
                    { 3, 2, 1, 2, 74.50m, 74.50m },
                    { 4, 4, 6, 2, 59.94m, 9.99m },
                    { 5, 5, 1, 3, 260.00m, 260.00m },
                    { 6, 7, 4, 3, 72.00m, 18.00m },
                    { 7, 6, 5, 4, 110.00m, 22.00m },
                    { 8, 8, 2, 4, 44.00m, 22.00m },
                    { 9, 9, 2, 5, 239.98m, 119.99m },
                    { 10, 12, 1, 5, 79.99m, 79.99m },
                    { 11, 10, 1, 6, 949.00m, 949.00m },
                    { 12, 11, 2, 6, 659.98m, 329.99m }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Businesses_Email",
                table: "Businesses",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Categories_BusinessId_Name",
                table: "Categories",
                columns: new[] { "BusinessId", "Name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Products_BusinessId_SKU",
                table: "Products",
                columns: new[] { "BusinessId", "SKU" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Products_CategoryId",
                table: "Products",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Roles_Name",
                table: "Roles",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SaleItems_ProductId",
                table: "SaleItems",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_SaleItems_SaleId",
                table: "SaleItems",
                column: "SaleId");

            migrationBuilder.CreateIndex(
                name: "IX_Sales_BusinessId",
                table: "Sales",
                column: "BusinessId");

            migrationBuilder.CreateIndex(
                name: "IX_Sales_UserId",
                table: "Sales",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_UserOrganizations_BusinessId",
                table: "UserOrganizations",
                column: "BusinessId");

            migrationBuilder.CreateIndex(
                name: "IX_UserOrganizations_RoleId",
                table: "UserOrganizations",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_UserOrganizations_UserId_BusinessId",
                table: "UserOrganizations",
                columns: new[] { "UserId", "BusinessId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                table: "Users",
                column: "Email",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SaleItems");

            migrationBuilder.DropTable(
                name: "UserOrganizations");

            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "Sales");

            migrationBuilder.DropTable(
                name: "Roles");

            migrationBuilder.DropTable(
                name: "Categories");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Businesses");
        }
    }
}
