using Domain.Entity;

namespace Infrastructure.Data;
public static class DataSeeding
{
    public static void SeedInitialData(ApplicationDbContext context)
    {
        // Seed only if table is empty
        if (context.Attendees.Any()) return;

        var attendees = new List<AttendeeEntity>
        {
            new()
            {
                Title = "Past Activity 1",
                Date = DateTime.Now.AddMonths(-2),
                Description = "Activity 2 months ago",
                Category = "drinks",
                City = "London",
                Venue = "The Lamb and Flag",
                Latitude = 51.51171665,
                Longitude = -0.1256611057818921,
            },
            new()
            {
                Title = "Future Activity 1",
                Date = DateTime.Now.AddMonths(1),
                Description = "Activity 1 month in future",
                Category = "culture",
                City = "London",
                Venue = "Natural History Museum",
                Latitude = 51.4965109,
                Longitude = -0.1760019
            }
        };

        context.Attendees.AddRange(attendees);
        context.SaveChanges(); // IMPORTANT
    }
}
