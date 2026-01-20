namespace Projects.ViewModels
{
    using Projects.Models.Pages;
    using Projects.Models.ViewModels;
    using System.Collections.Generic;

    public class TeamListingPageViewModel : PageViewModel<TeamListingPage>
    {
        public TeamListingPageViewModel(TeamListingPage currentPage)
            : base(currentPage)
        {
        }

        public IEnumerable<ContactPage> Contacts { get; set; }
    }
}
