using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace server.Migrations
{
    /// <inheritdoc />
    public partial class RecipesAndIngredients : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                table: "Users",
                newName: "UpdatedAtTimestamp");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAtTimestamp",
                table: "Users",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "FriendCode",
                table: "Users",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ProviderKey",
                table: "ExternalIssuers",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "LookupMap",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Description = table.Column<string>(type: "text", nullable: false),
                    ItemType = table.Column<string>(type: "text", nullable: false),
                    Abbreviation = table.Column<string>(type: "text", nullable: false),
                    CreatedAtTimestamp = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAtTimestamp = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LookupMap", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Recipes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    PrepTimeMinutes = table.Column<int>(type: "integer", nullable: false),
                    CookTimeMinutes = table.Column<int>(type: "integer", nullable: false),
                    TotalTimeMinutes = table.Column<int>(type: "integer", nullable: false),
                    MealTypeId = table.Column<Guid>(type: "uuid", nullable: false),
                    CuisineTypeId = table.Column<Guid>(type: "uuid", nullable: false),
                    DishTypeId = table.Column<Guid>(type: "uuid", nullable: false),
                    Difficulty = table.Column<int>(type: "integer", nullable: false),
                    ImageUrl = table.Column<string>(type: "text", nullable: true),
                    Servings = table.Column<int>(type: "integer", nullable: false),
                    Description = table.Column<string>(type: "text", nullable: false),
                    Notes = table.Column<string>(type: "text", nullable: false),
                    CreatedAtTimestamp = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAtTimestamp = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Recipes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Recipes_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Ingredients",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    IngrediantTypeId = table.Column<Guid>(type: "uuid", nullable: false),
                    IngredientTypeId = table.Column<Guid>(type: "uuid", nullable: false),
                    MeasurementTypeId = table.Column<Guid>(type: "uuid", nullable: false),
                    StorageTypeId = table.Column<Guid>(type: "uuid", nullable: false),
                    ShelfLife = table.Column<int>(type: "integer", nullable: false),
                    Description = table.Column<string>(type: "text", nullable: false),
                    ImageUrl = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ingredients", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Ingredients_LookupMap_IngredientTypeId",
                        column: x => x.IngredientTypeId,
                        principalTable: "LookupMap",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Ingredients_LookupMap_MeasurementTypeId",
                        column: x => x.MeasurementTypeId,
                        principalTable: "LookupMap",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Ingredients_LookupMap_StorageTypeId",
                        column: x => x.StorageTypeId,
                        principalTable: "LookupMap",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Ingredients_IngredientTypeId",
                table: "Ingredients",
                column: "IngredientTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Ingredients_MeasurementTypeId",
                table: "Ingredients",
                column: "MeasurementTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Ingredients_StorageTypeId",
                table: "Ingredients",
                column: "StorageTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Recipes_UserId",
                table: "Recipes",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Ingredients");

            migrationBuilder.DropTable(
                name: "Recipes");

            migrationBuilder.DropTable(
                name: "LookupMap");

            migrationBuilder.DropColumn(
                name: "CreatedAtTimestamp",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "FriendCode",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "ProviderKey",
                table: "ExternalIssuers");

            migrationBuilder.RenameColumn(
                name: "UpdatedAtTimestamp",
                table: "Users",
                newName: "CreatedAt");
        }
    }
}
