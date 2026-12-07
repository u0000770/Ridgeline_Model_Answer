using Ridgeline.Sites.Data;

namespace Ridgeline.Sites.Dtos
{
    /// <summary>
    /// DTO for a site. It is nested inside <see cref="PermitGetDto"/> so the
    /// caller gets the site details with the permit in one request.
    /// </summary>
    public class SiteDto
    {
        /// <summary>Five-letter site code, for example "LKMER".</summary>
        public string Code { get; set; } = string.Empty;

        /// <summary>Display name of the site.</summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>Short description of the site.</summary>
        public string Description { get; set; } = string.Empty;

        /// <summary>Maximum number of people the site can hold.</summary>
        public int Capacity { get; set; }

        /// <summary>
        /// Maps a <see cref="Site"/> entity to a DTO.
        /// </summary>
        public static SiteDto FromModel(Site site)
        {
            return new SiteDto
            {
                Code = site.Code,
                Name = site.Name,
                Description = site.Description,
                Capacity = site.Capacity
            };
        }
    }
}
