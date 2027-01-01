using server.Pantree.Models.DataModels;
using server.Pantree.Models.UserModels;

namespace server.Pantree.Models.RecipeModels;

public class Recipe
{
    public Guid Id { get; set; }
    public String Name { get; set; } = "";
    public int PrepTimeMinutes { get; set; }
    public int CookTimeMinutes { get; set; }
    public int TotalTimeMinutes { get; set; }
    public Guid MealTypeId { get; set; } // Breakfast, Lunch, Dinner, Dessert
    public Guid CuisineTypeId { get; set; } // American, Chinese, Japanese, Mexican
    public Guid DishTypeId { get; set; } // Burger, Taco, Sushi, Salad
    public int Difficulty { get; set; } // 1 - 5
    public string? ImageUrl { get; set; }
    public int Servings { get; set; } // > 0
    public string Description { get; set; } = "";
    public string Notes { get; set; } = "";
    public DateTime CreatedAtTimestamp { get; set; }
    public DateTime UpdatedAtTimestamp { get; set; }
    public Guid UserId { get; set; }
    public User User { get; set; }
}