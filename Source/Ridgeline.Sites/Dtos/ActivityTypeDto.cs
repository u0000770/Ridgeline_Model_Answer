using Ridgeline.Sites.Data;

namespace Ridgeline.Sites.Dtos
{
    /// <summary>
    /// Data Transfer Object (DTO) for an activity type, returned by
    /// GET api/ActivityTypes.
    /// </summary>
    /// <remarks>
    /// DTOs decouple what the web service sends from how the data is stored,
    /// and stop navigation properties causing object cycles when serialised.
    /// </remarks>
    public class ActivityTypeDto
    {
        /// <summary>Three-letter activity code, for example "KAY".</summary>
        public string Id { get; set; } = string.Empty;

        /// <summary>Display name, for example "Kayaking".</summary>
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// Maps (copies) an <see cref="ActivityType"/> entity to a DTO.
        /// </summary>
        public static ActivityTypeDto FromModel(ActivityType activityType)
        {
            return new ActivityTypeDto
            {
                Id = activityType.Id,
                Title = activityType.Title
            };
        }
    }
}
