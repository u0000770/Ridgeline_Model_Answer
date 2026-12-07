using Microsoft.AspNetCore.Mvc.Rendering;
using Ridgeline.Trips.Dtos;

namespace Ridgeline.Trips.Services
{
    /// <summary>
    /// Handles ALL communication with the Ridgeline.Sites web service
    /// (the Service Layer pattern). Page models never use HttpClient directly -
    /// they call the methods on this class instead.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The service URLs are read from configuration (the "SitesApi" section of
    /// appsettings.Development.json), so they can change between environments
    /// without changing any code.
    /// </para>
    /// <para>
    /// If the Sites service cannot be reached, the HttpClient methods throw an
    /// <see cref="HttpRequestException"/>. That exception is deliberately NOT
    /// caught here - each page model catches it and shows a friendly message,
    /// because only the page knows what the user should be told.
    /// </para>
    /// </remarks>
    public class SiteService
    {
        private readonly HttpClient _httpClient;
        private readonly string _activityTypesUrl;
        private readonly string _availabilityUrl;
        private readonly string _permitsUrl;

        /// <summary>
        /// Both parameters are supplied by Dependency Injection. The HttpClient
        /// comes from IHttpClientFactory because the service is registered with
        /// AddHttpClient&lt;SiteService&gt;() in Program.cs.
        /// </summary>
        public SiteService(HttpClient httpClient, IConfiguration config)
        {
            _httpClient = httpClient;

            // Build the full URL of each endpoint from the configuration values
            var baseUrl = config["SitesApi:BaseUrl"] ?? string.Empty;
            _activityTypesUrl = baseUrl + config["SitesApi:Endpoints:ActivityTypes"];
            _availabilityUrl = baseUrl + config["SitesApi:Endpoints:Availability"];
            _permitsUrl = baseUrl + config["SitesApi:Endpoints:Permits"];
        }

        /// <summary>
        /// GET api/ActivityTypes - every activity type Ridgeline runs.
        /// </summary>
        /// <exception cref="HttpRequestException">The service could not be reached or returned an error.</exception>
        public async Task<List<ActivityTypeDto>> GetActivityTypesAsync()
        {
            // GetFromJsonAsync sends the request, checks for a success status code
            // (throwing HttpRequestException if not) and converts the JSON to objects.
            var activityTypes = await _httpClient.GetFromJsonAsync<List<ActivityTypeDto>>(_activityTypesUrl);
            return activityTypes ?? [];
        }

        /// <summary>
        /// The activity types converted to a list of options for a drop down
        /// (&lt;select&gt;) on a Razor page.
        /// </summary>
        public async Task<List<SelectListItem>> GetActivityTypeSelectListAsync()
        {
            var activityTypes = await GetActivityTypesAsync();

            return activityTypes.Select(a => new SelectListItem
            {
                Value = a.Id,      // the value posted back, e.g. "KAY"
                Text = a.Title     // the text the user sees, e.g. "Kayaking"
            }).ToList();
        }

        /// <summary>
        /// Looks up the title of an activity type from its code, for example
        /// "KAY" becomes "Kayaking". If the code is not found, the code itself
        /// is returned so the page still shows something sensible.
        /// </summary>
        public async Task<string> GetActivityTitleAsync(string activityTypeId)
        {
            var activityTypes = await GetActivityTypesAsync();
            return activityTypes.FirstOrDefault(a => a.Id == activityTypeId)?.Title ?? activityTypeId;
        }

        /// <summary>
        /// GET api/Availability?activityType=KAY&amp;beginDate=...&amp;endDate=...
        /// - the sites that are suitable for the activity and free between the two dates.
        /// </summary>
        /// <exception cref="HttpRequestException">The service could not be reached or returned an error.</exception>
        public async Task<List<AvailabilityDto>> GetAvailabilityAsync(string activityTypeId, DateTime beginDate, DateTime endDate)
        {
            // Dates are sent in the unambiguous ISO format yyyy-MM-dd
            var url = $"{_availabilityUrl}?activityType={Uri.EscapeDataString(activityTypeId)}" +
                      $"&beginDate={beginDate:yyyy-MM-dd}&endDate={endDate:yyyy-MM-dd}";

            var availability = await _httpClient.GetFromJsonAsync<List<AvailabilityDto>>(url);
            return availability ?? [];
        }

        /// <summary>
        /// GET api/Permits/{reference} - the details of a permit and its site.
        /// </summary>
        /// <returns>The permit, or null if the service does not know the reference.</returns>
        /// <exception cref="HttpRequestException">The service could not be reached.</exception>
        public async Task<PermitDto?> GetPermitAsync(string reference)
        {
            var response = await _httpClient.GetAsync($"{_permitsUrl}/{Uri.EscapeDataString(reference)}");

            // 404 Not Found (or any other error) means there is no such permit
            if (!response.IsSuccessStatusCode)
            {
                return null;
            }

            return await response.Content.ReadFromJsonAsync<PermitDto>();
        }

        /// <summary>
        /// POST api/Permits - reserves a site for a trip date.
        /// </summary>
        /// <returns>The new permit, or null if the site is no longer free on that date.</returns>
        /// <exception cref="HttpRequestException">The service could not be reached.</exception>
        public async Task<PermitDto?> RequestPermitAsync(string siteCode, DateTime tripDate)
        {
            var request = new PermitPostDto
            {
                SiteCode = siteCode,
                // Kind "Unspecified" means the date is sent without a time zone
                // offset, so it cannot be shifted to the day before or after.
                TripDate = DateTime.SpecifyKind(tripDate.Date, DateTimeKind.Unspecified)
            };

            var response = await _httpClient.PostAsJsonAsync(_permitsUrl, request);

            // 400 Bad Request means the site has been taken since the user searched
            if (!response.IsSuccessStatusCode)
            {
                return null;
            }

            return await response.Content.ReadFromJsonAsync<PermitDto>();
        }

        /// <summary>
        /// DELETE api/Permits/{reference} - cancels a permit so the site is free again.
        /// </summary>
        /// <exception cref="HttpRequestException">The service could not be reached or returned an error.</exception>
        public async Task ReleasePermitAsync(string reference)
        {
            var response = await _httpClient.DeleteAsync($"{_permitsUrl}/{Uri.EscapeDataString(reference)}");

            // 404 Not Found is fine - the permit has already gone, which is what we wanted
            if (response.StatusCode != System.Net.HttpStatusCode.NotFound)
            {
                response.EnsureSuccessStatusCode();
            }
        }
    }
}
