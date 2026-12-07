namespace Ridgeline.Trips.Dtos
{
    /// <summary>
    /// An activity type returned by the Ridgeline.Sites service
    /// (GET api/ActivityTypes), for example { "id": "KAY", "title": "Kayaking" }.
    /// </summary>
    /// <remarks>
    /// DTOs (Data Transfer Objects) in this folder mirror the JSON that the
    /// Sites service sends and receives. They are NOT stored in this
    /// application's database.
    /// </remarks>
    public class ActivityTypeDto
    {
        /// <summary>Three-letter activity code, for example "KAY".</summary>
        public string Id { get; set; } = string.Empty;

        /// <summary>Display name, for example "Kayaking".</summary>
        public string Title { get; set; } = string.Empty;
    }
}
