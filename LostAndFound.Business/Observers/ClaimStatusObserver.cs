
using LostAndFound.Business.DTOs;

namespace LostAndFound.Business.Observers;

public class ClaimStatusObserver
{
    public Task NotifyStatusChangedAsync(ClaimDto claim)
    {
        Console.WriteLine(
            $"Njoftim për {claim.UserName}: " +
            $"Statusi i kërkesës për '{claim.FoundItemTitle}' " +
            $"është ndryshuar në '{claim.Status}'.");

        return Task.CompletedTask;
    }
}
