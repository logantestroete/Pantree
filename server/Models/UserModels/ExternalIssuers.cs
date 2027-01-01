

namespace server.Pantree.Models.UserModels;

public class ExternalIssuers
{
    public Guid Id { get; set; }
    public String Provider { get; set; } = "";
    public String ProviderKey { get; set; } = "";
    public Guid UserId { get; set; }
    public User User { get; set; }
}