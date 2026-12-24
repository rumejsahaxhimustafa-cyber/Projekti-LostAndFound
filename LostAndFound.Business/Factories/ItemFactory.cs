
namespace LostAndFound.Business.Factories;

public abstract class ItemFactory<T> where T : class
{
    public T CreateItem(
        string title,
        string description,
        string location,
        string imageUrl,
        DateTime itemDate,
        int userId,
        int categoryId)
    {
        return CreateSpecificItem(
            title,
            description,
            location,
            imageUrl,
            itemDate,
            userId,
            categoryId);
    }

    protected abstract T CreateSpecificItem(
        string title,
        string description,
        string location,
        string imageUrl,
        DateTime itemDate,
        int userId,
        int categoryId);
}
