
namespace server.Pantree.Models.UserModels;

public class UserRecipeCollection
{
    public Guid Id { get; set; }
    public String Name { get; set; }
    public Guid UserId { get; set; }
    public User User { get; }
    public bool IsPrivate { get; set; }
    public string? ImageUrl { get; set; }
    public DateTime CreateAtTimestamp { get; set; }
    public DateTime UpdatedAtTimestamp { get; set; }
}