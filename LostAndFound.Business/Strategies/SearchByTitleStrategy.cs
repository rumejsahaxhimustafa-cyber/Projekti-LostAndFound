
namespace LostAndFound.Business.Strategies;

public class SearchByTitleStrategy : IItemSearchStrategy
{
    public bool IsMatch(
        string title,
        string description,
        string location,
        string category,
        string searchTerm)
    {
        return title.Contains(
            searchTerm,
            StringComparison.OrdinalIgnoreCase);
    }
}
