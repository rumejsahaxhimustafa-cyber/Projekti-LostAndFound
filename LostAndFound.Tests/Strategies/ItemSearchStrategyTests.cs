using LostAndFound.Business.Strategies;

namespace LostAndFound.Tests.Strategies;

public class ItemSearchStrategyTests
{
    [Theory]
    [InlineData("iPhone 13", "iphone", true)]
    [InlineData("Çantë shkolle", "telefon", false)]
    public void SearchByTitle_MatchesWithoutCaseSensitivity(string title, string term, bool expected)
    {
        var strategy = new SearchByTitleStrategy();

        var result = strategy.IsMatch(title, "Përshkrim", "Prishtinë", "Telefona", term);

        Assert.Equal(expected, result);
    }

    [Fact]
    public void SearchByLocation_MatchesLocation()
    {
        var strategy = new SearchByLocationStrategy();

        Assert.True(strategy.IsMatch("Çelësa", "Përshkrim", "Prishtinë", "Çelësa", "prishtinë"));
    }

    [Fact]
    public void SearchByCategory_MatchesCategory()
    {
        var strategy = new SearchByCategoryStrategy();

        Assert.True(strategy.IsMatch("Telefon", "Përshkrim", "Prizren", "Telefona", "telefon"));
    }
}
