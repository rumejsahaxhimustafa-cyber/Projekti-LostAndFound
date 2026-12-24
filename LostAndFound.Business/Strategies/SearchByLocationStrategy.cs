
namespace LostAndFound.Business.Strategies;

public class SearchByLocationStrategy : IItemSearchStrategy
{
    public bool IsMatch(
        string title,
        string description,
        string location,
        string category,
        string searchTerm)
    {
        return location.Contains(
            searchTerm,
            StringComparison.OrdinalIgnoreCase);
    }
}
