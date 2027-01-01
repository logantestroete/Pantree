using server.Pantree.Models.UserModels;

namespace server.Pantree.Models.RecipeModels;

public class UserCollectionRecipes
{
    public Guid Id { get; set; }
    public Guid UserCollectionId { get; set; }
    public UserRecipeCollection UserCollection { get; set; }
    public Guid RecipeId { get; set; }
    public Recipe Recipe { get; set; }
    public DateTime AddedToTimestamp { get; set; }
}