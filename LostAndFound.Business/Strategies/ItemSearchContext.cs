
namespace LostAndFound.Business.Strategies;

public class ItemSearchContext
{
    private IItemSearchStrategy _strategy;

    public ItemSearchContext(IItemSearchStrategy strategy)
    {
        _strategy = strategy;
    }

    public void SetStrategy(IItemSearchStrategy strategy)
    {
        _strategy = strategy;
    }

    public bool Search(
        string title,
        string description,
        string location,
        string category,
        string searchTerm)
    {
        return _strategy.IsMatch(
            title,
            description,
            location,
            category,
            searchTerm);
    }
}
