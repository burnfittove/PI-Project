using PI_Project_domain.Entities;

namespace PI_Project_domain.Sorting;

// Strategy: svako pravilo prima isti popis oglasa i vraća ga u odabranom redoslijedu.
public interface IListingSortStrategy
{
    IReadOnlyList<GameListing> Sort(IEnumerable<GameListing> listings);
}

public class NearestFirst : IListingSortStrategy
{
    public IReadOnlyList<GameListing> Sort(IEnumerable<GameListing> listings) =>
        listings.OrderBy(ad => ad.DistanceKm).ToList();
}

public class NewestFirst : IListingSortStrategy
{
    public IReadOnlyList<GameListing> Sort(IEnumerable<GameListing> listings) =>
        listings.OrderByDescending(ad => ad.PostedOn).ToList();
}

public class TitleAscending : IListingSortStrategy
{
    public IReadOnlyList<GameListing> Sort(IEnumerable<GameListing> listings) =>
        listings.OrderBy(ad => ad.Title, StringComparer.OrdinalIgnoreCase).ToList();
}
