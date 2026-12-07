namespace Ridgeline.Trips
{
    /// <summary>
    /// The names of the ASP.NET Core Identity roles used by the application.
    /// </summary>
    /// <remarks>
    /// Keeping the names as constants in one place avoids typing the same
    /// "magic strings" on many pages, where a typo would silently break
    /// authorisation. Constants can be used inside attributes, for example
    /// <c>[Authorize(Roles = Roles.Manager)]</c>.
    /// </remarks>
    public static class Roles
    {
        /// <summary>
        /// Managers can do everything, including creating and editing instructors.
        /// </summary>
        public const string Manager = "Manager";

        /// <summary>
        /// Senior instructors can assign instructors to trips and anonymise participants.
        /// </summary>
        public const string SeniorInstructor = "SeniorInstructor";

        /// <summary>
        /// Either role - for use in <c>[Authorize(Roles = ...)]</c>, where a
        /// comma-separated list means "any one of these roles".
        /// </summary>
        public const string ManagerOrSeniorInstructor = Manager + "," + SeniorInstructor;
    }
}
