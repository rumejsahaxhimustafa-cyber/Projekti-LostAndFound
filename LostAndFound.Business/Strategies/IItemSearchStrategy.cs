
namespace LostAndFound.Business.Strategies;

public interface IItemSearchStrategy
{
    bool IsMatch(
        string title,
        string description,
        string location,
        string category,
        string searchTerm);
}
