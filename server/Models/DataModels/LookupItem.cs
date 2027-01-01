
namespace server.Pantree.Models.DataModels;

public class LookupItem
{
    public Guid Id { get; set; }
    public String Name { get; set; } = "";
    public String Description { get; set; } = "";
    public String ItemType { get; set; } = "";
    public String Abbreviation { get; set; } = "";
    public DateTime CreatedAtTimestamp { get; set; }
    public DateTime UpdatedAtTimestamp { get; set; }
}