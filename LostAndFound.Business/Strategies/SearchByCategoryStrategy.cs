
namespace LostAndFound.Business.Strategies;

public class SearchByCategoryStrategy : IItemSearchStrategy
{
    public bool IsMatch(
        string title,
        string description,
        string location,
        string category,
        string searchTerm)
    {
        return category.Contains(
            searchTerm,
            StringComparison.OrdinalIgnoreCase);
    }
}
