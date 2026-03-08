using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace web_fastfood_Snakoo.Migrations
{
    /// <inheritdoc />
    public partial class Bai1_Fluent : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    CategoryId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CategoryName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.CategoryId);
                });

            migrationBuilder.CreateTable(
                name: "Combos",
                columns: table => new
                {
                    ComboId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ComboName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Image = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AverageRating = table.Column<double>(type: "float", nullable: false),
                    ReviewCount = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Combos", x => x.ComboId);
                });

            migrationBuilder.CreateTable(
                name: "Roles",
                columns: table => new
                {
                    RoleId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleName = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Roles", x => x.RoleId);
                });

            migrationBuilder.CreateTable(
                name: "Foods",
                columns: table => new
                {
                    FoodId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FoodName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Image = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: false),
                    AverageRating = table.Column<double>(type: "float", nullable: false),
                    ReviewCount = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Foods", x => x.FoodId);
                    table.ForeignKey(
                        name: "FK_Foods_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "CategoryId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Avatar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RoleId = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    GoogleId = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.UserId);
                    table.ForeignKey(
                        name: "FK_Users_Roles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "Roles",
                        principalColumn: "RoleId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ComboDetails",
                columns: table => new
                {
                    ComboId = table.Column<int>(type: "int", nullable: false),
                    FoodId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ComboDetails", x => new { x.ComboId, x.FoodId });
                    table.ForeignKey(
                        name: "FK_ComboDetails_Combos_ComboId",
                        column: x => x.ComboId,
                        principalTable: "Combos",
                        principalColumn: "ComboId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ComboDetails_Foods_FoodId",
                        column: x => x.FoodId,
                        principalTable: "Foods",
                        principalColumn: "FoodId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "FoodImages",
                columns: table => new
                {
                    FoodImageId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FoodId = table.Column<int>(type: "int", nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FoodImages", x => x.FoodImageId);
                    table.ForeignKey(
                        name: "FK_FoodImages_Foods_FoodId",
                        column: x => x.FoodId,
                        principalTable: "Foods",
                        principalColumn: "FoodId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ComboPriceHistories",
                columns: table => new
                {
                    ComboPriceHistoryId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ComboId = table.Column<int>(type: "int", nullable: false),
                    OldPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    NewPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ChangedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ChangedBy = table.Column<int>(type: "int", nullable: true),
                    Note = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ComboPriceHistories", x => x.ComboPriceHistoryId);
                    table.ForeignKey(
                        name: "FK_ComboPriceHistories_Combos_ComboId",
                        column: x => x.ComboId,
                        principalTable: "Combos",
                        principalColumn: "ComboId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ComboPriceHistories_Users_ChangedBy",
                        column: x => x.ChangedBy,
                        principalTable: "Users",
                        principalColumn: "UserId");
                });

            migrationBuilder.CreateTable(
                name: "ComboReviews",
                columns: table => new
                {
                    ComboReviewId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ComboId = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    Rating = table.Column<int>(type: "int", nullable: false),
                    Comment = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ComboReviews", x => x.ComboReviewId);
                    table.ForeignKey(
                        name: "FK_ComboReviews_Combos_ComboId",
                        column: x => x.ComboId,
                        principalTable: "Combos",
                        principalColumn: "ComboId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ComboReviews_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "FoodPriceHistories",
                columns: table => new
                {
                    FoodPriceHistoryId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FoodId = table.Column<int>(type: "int", nullable: false),
                    OldPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    NewPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ChangedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ChangedBy = table.Column<int>(type: "int", nullable: true),
                    Note = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FoodPriceHistories", x => x.FoodPriceHistoryId);
                    table.ForeignKey(
                        name: "FK_FoodPriceHistories_Foods_FoodId",
                        column: x => x.FoodId,
                        principalTable: "Foods",
                        principalColumn: "FoodId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_FoodPriceHistories_Users_ChangedBy",
                        column: x => x.ChangedBy,
                        principalTable: "Users",
                        principalColumn: "UserId");
                });

            migrationBuilder.CreateTable(
                name: "FoodReviews",
                columns: table => new
                {
                    FoodReviewId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FoodId = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    Rating = table.Column<int>(type: "int", nullable: false),
                    Comment = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FoodReviews", x => x.FoodReviewId);
                    table.ForeignKey(
                        name: "FK_FoodReviews_Foods_FoodId",
                        column: x => x.FoodId,
                        principalTable: "Foods",
                        principalColumn: "FoodId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_FoodReviews_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    OrderId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    OrderDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TotalAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.OrderId);
                    table.ForeignKey(
                        name: "FK_Orders_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OrderDetails",
                columns: table => new
                {
                    OrderDetailId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderId = table.Column<int>(type: "int", nullable: false),
                    FoodId = table.Column<int>(type: "int", nullable: true),
                    ComboId = table.Column<int>(type: "int", nullable: true),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderDetails", x => x.OrderDetailId);
                    table.ForeignKey(
                        name: "FK_OrderDetails_Combos_ComboId",
                        column: x => x.ComboId,
                        principalTable: "Combos",
                        principalColumn: "ComboId");
                    table.ForeignKey(
                        name: "FK_OrderDetails_Foods_FoodId",
                        column: x => x.FoodId,
                        principalTable: "Foods",
                        principalColumn: "FoodId");
                    table.ForeignKey(
                        name: "FK_OrderDetails_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "OrderId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "CategoryId", "CategoryName", "Description", "IsActive" },
                values: new object[,]
                {
                    { 1, "Burger", "Burger các loại", true },
                    { 2, "Gà rán", "Gà chiên giòn", true },
                    { 3, "Pizza", "Pizza mini", true },
                    { 4, "Nước uống", "Đồ uống", true },
                    { 5, "Món phụ", "Ăn kèm", true }
                });

            migrationBuilder.InsertData(
                table: "Combos",
                columns: new[] { "ComboId", "AverageRating", "ComboName", "Description", "Image", "IsActive", "Price", "ReviewCount" },
                values: new object[,]
                {
                    { 1, 4.5, "Combo Tiết Kiệm", "Burger + nước", "combo1.jpg", true, 89000m, 2 },
                    { 2, 0.0, "Combo Gia Đình", "Cho 4 người", "combo2.jpg", true, 199000m, 0 },
                    { 3, 0.0, "Combo Cặp Đôi", "Cho 2 người", "combo3.jpg", true, 129000m, 0 },
                    { 4, 0.0, "Combo Trưa", "Ăn trưa", "combo4.jpg", true, 99000m, 0 },
                    { 5, 0.0, "Combo Snack", "Ăn nhẹ", "combo5.jpg", true, 59000m, 0 }
                });

            migrationBuilder.InsertData(
                table: "Roles",
                columns: new[] { "RoleId", "RoleName" },
                values: new object[,]
                {
                    { 1, "Admin" },
                    { 2, "Customer" }
                });

            migrationBuilder.InsertData(
                table: "Foods",
                columns: new[] { "FoodId", "AverageRating", "CategoryId", "Description", "FoodName", "Image", "IsActive", "Price", "ReviewCount" },
                values: new object[,]
                {
                    { 1, 4.5, 1, "Burger bò phô mai", "Burger Bò", "burgerbo.png", true, 45000m, 2 },
                    { 2, 4.0, 1, "Burger gà giòn", "Burger Gà", "burgerga.png", true, 40000m, 1 },
                    { 3, 5.0, 2, "Gà chiên cay", "Gà rán", "ga_ran.png", true, 35000m, 1 },
                    { 4, 0.0, 3, "Pizza phô mai", "Pizza Mini", "pizaa.png", true, 60000m, 0 },
                    { 5, 0.0, 4, "Nước ngọt", "Coca Cola", "coca.jpg", true, 15000m, 0 }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "UserId", "Address", "Avatar", "CreatedAt", "Email", "FullName", "GoogleId", "IsActive", "PasswordHash", "Phone", "RoleId" },
                values: new object[,]
                {
                    { 1, "HCM", null, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "admin@ff.com", "Admin", null, true, "123", "090000001", 1 },
                    { 2, "HCM", null, new DateTime(2025, 1, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "a@ff.com", "Nguyen Van A", null, true, "123", "090000002", 2 },
                    { 3, "HN", null, new DateTime(2025, 1, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "b@ff.com", "Tran Van B", null, true, "123", "090000003", 2 },
                    { 4, "DN", null, new DateTime(2025, 1, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), "c@ff.com", "Le Van C", null, true, "123", "090000004", 2 },
                    { 5, "CT", null, new DateTime(2025, 1, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "d@ff.com", "Pham Van D", null, true, "123", "090000005", 2 }
                });

            migrationBuilder.InsertData(
                table: "ComboDetails",
                columns: new[] { "ComboId", "FoodId", "Quantity" },
                values: new object[,]
                {
                    { 1, 1, 1 },
                    { 1, 5, 1 },
                    { 2, 1, 2 },
                    { 3, 2, 2 },
                    { 4, 3, 2 }
                });

            migrationBuilder.InsertData(
                table: "ComboPriceHistories",
                columns: new[] { "ComboPriceHistoryId", "ChangedAt", "ChangedBy", "ComboId", "NewPrice", "Note", "OldPrice" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 1, 89000m, "Tăng giá", 85000m },
                    { 2, new DateTime(2025, 1, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 2, 199000m, "Điều chỉnh", 189000m },
                    { 3, new DateTime(2025, 1, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 3, 129000m, "Tăng giá", 119000m },
                    { 4, new DateTime(2025, 1, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 4, 99000m, "Cập nhật", 95000m },
                    { 5, new DateTime(2025, 1, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 5, 59000m, "Tăng giá", 55000m }
                });

            migrationBuilder.InsertData(
                table: "ComboReviews",
                columns: new[] { "ComboReviewId", "ComboId", "Comment", "CreatedAt", "Rating", "UserId" },
                values: new object[,]
                {
                    { 1, 1, "Rẻ, ngon", new DateTime(2025, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, 2 },
                    { 2, 1, "Ổn áp", new DateTime(2025, 1, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 3 },
                    { 3, 2, "Gia đình rất thích", new DateTime(2025, 1, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, 4 },
                    { 4, 3, "Khá ngon", new DateTime(2025, 1, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 5 },
                    { 5, 4, "Ăn trưa hợp lý", new DateTime(2025, 1, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 2 }
                });

            migrationBuilder.InsertData(
                table: "FoodPriceHistories",
                columns: new[] { "FoodPriceHistoryId", "ChangedAt", "ChangedBy", "FoodId", "NewPrice", "Note", "OldPrice" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 1, 45000m, "Tăng giá", 40000m },
                    { 2, new DateTime(2025, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 2, 40000m, "Điều chỉnh", 38000m },
                    { 3, new DateTime(2025, 1, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 3, 35000m, "Tăng giá", 32000m },
                    { 4, new DateTime(2025, 1, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 4, 60000m, "Tăng giá", 55000m },
                    { 5, new DateTime(2025, 1, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 5, 15000m, "Tăng giá", 12000m }
                });

            migrationBuilder.InsertData(
                table: "FoodReviews",
                columns: new[] { "FoodReviewId", "Comment", "CreatedAt", "FoodId", "Rating", "UserId" },
                values: new object[,]
                {
                    { 1, "Ngon", new DateTime(2025, 1, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 5, 2 },
                    { 2, "Ổn", new DateTime(2025, 1, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 4, 3 },
                    { 3, "Tạm", new DateTime(2025, 1, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, 4, 4 },
                    { 4, "Rất ngon", new DateTime(2025, 1, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 5, 5 },
                    { 5, "Mát", new DateTime(2025, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, 4, 2 }
                });

            migrationBuilder.InsertData(
                table: "Orders",
                columns: new[] { "OrderId", "OrderDate", "Status", "TotalAmount", "UserId" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Completed", 89000m, 2 },
                    { 2, new DateTime(2025, 1, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), "Pending", 199000m, 3 },
                    { 3, new DateTime(2025, 1, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), "Completed", 129000m, 4 },
                    { 4, new DateTime(2025, 1, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "Pending", 99000m, 5 },
                    { 5, new DateTime(2025, 1, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), "Completed", 59000m, 2 }
                });

            migrationBuilder.InsertData(
                table: "OrderDetails",
                columns: new[] { "OrderDetailId", "ComboId", "FoodId", "OrderId", "Price", "Quantity" },
                values: new object[,]
                {
                    { 1, null, 1, 1, 45000m, 1 },
                    { 2, null, 5, 1, 15000m, 1 },
                    { 3, null, 3, 2, 35000m, 2 },
                    { 4, null, 2, 3, 40000m, 2 },
                    { 5, null, 4, 4, 60000m, 1 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_ComboDetails_FoodId",
                table: "ComboDetails",
                column: "FoodId");

            migrationBuilder.CreateIndex(
                name: "IX_ComboPriceHistories_ChangedBy",
                table: "ComboPriceHistories",
                column: "ChangedBy");

            migrationBuilder.CreateIndex(
                name: "IX_ComboPriceHistories_ComboId",
                table: "ComboPriceHistories",
                column: "ComboId");

            migrationBuilder.CreateIndex(
                name: "IX_ComboReviews_ComboId",
                table: "ComboReviews",
                column: "ComboId");

            migrationBuilder.CreateIndex(
                name: "IX_ComboReviews_UserId",
                table: "ComboReviews",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_FoodImages_FoodId",
                table: "FoodImages",
                column: "FoodId");

            migrationBuilder.CreateIndex(
                name: "IX_FoodPriceHistories_ChangedBy",
                table: "FoodPriceHistories",
                column: "ChangedBy");

            migrationBuilder.CreateIndex(
                name: "IX_FoodPriceHistories_FoodId",
                table: "FoodPriceHistories",
                column: "FoodId");

            migrationBuilder.CreateIndex(
                name: "IX_FoodReviews_FoodId",
                table: "FoodReviews",
                column: "FoodId");

            migrationBuilder.CreateIndex(
                name: "IX_FoodReviews_UserId",
                table: "FoodReviews",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Foods_CategoryId",
                table: "Foods",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderDetails_ComboId",
                table: "OrderDetails",
                column: "ComboId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderDetails_FoodId",
                table: "OrderDetails",
                column: "FoodId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderDetails_OrderId",
                table: "OrderDetails",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_UserId",
                table: "Orders",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_RoleId",
                table: "Users",
                column: "RoleId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ComboDetails");

            migrationBuilder.DropTable(
                name: "ComboPriceHistories");

            migrationBuilder.DropTable(
                name: "ComboReviews");

            migrationBuilder.DropTable(
                name: "FoodImages");

            migrationBuilder.DropTable(
                name: "FoodPriceHistories");

            migrationBuilder.DropTable(
                name: "FoodReviews");

            migrationBuilder.DropTable(
                name: "OrderDetails");

            migrationBuilder.DropTable(
                name: "Combos");

            migrationBuilder.DropTable(
                name: "Foods");

            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DropTable(
                name: "Categories");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Roles");
        }
    }
}
