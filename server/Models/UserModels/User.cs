

namespace server.Pantree.Models.UserModels;

public class User
{
    public Guid Id { get; set; }
    public String DisplayName { get; set; } = "";
    public DateTime CreatedAtTimestamp { get; set; }
    public DateTime UpdatedAtTimestamp { get; set; }
    public String Email { get; set; } = "";
    public String HashedPassword { get; set; } = "";
    public String FriendCode { get; set; } = "";    
}