namespace Projects.Models.Pages
{
    using EPiServer.Core;
    using EPiServer.DataAnnotations;
    using System;
    using System.ComponentModel.DataAnnotations;

    [AvailableContentTypes(
    Availability = Availability.Specific,
    IncludeOn = [typeof(StartPage)]
)]
    [SiteContentType(
        DisplayName = "Team Page",
        GUID = "A3F2C8E9-4D71-4B5E-9F3C-6D2B8A91C7E4",
        Description = "Lists team members filtered by role",
        GroupName = Globals.GroupNames.Specialized
    )]
    [SiteImageUrl]
    public class TeamListingPage : SitePageData
    {
        [Display(
            Name = "Role",
            Description = "Role to filter contacts by",
            GroupName = SystemTabNames.Content,
            Order = 10)]
        public virtual string Role { get; set; }
    }
}
