namespace Projects.Controllers
{
    using EPiServer;
    using EPiServer.Core;
    using EPiServer.Web.Mvc;
    using Microsoft.AspNetCore.Mvc;
    using Projects.Models.Pages;
    using Projects.Models.ViewModels;
    using Projects.ViewModels;
    using System.Linq;

    public class TeamListingPageController : PageController<TeamListingPage>
    {
        private readonly IContentLoader _contentLoader;

        public TeamListingPageController(IContentLoader contentLoader)
        {
            _contentLoader = contentLoader;
        }

        public IActionResult Index(TeamListingPage currentPage)
        {
            var contactRefs = _contentLoader.GetDescendents(ContentReference.StartPage);

            var contacts = _contentLoader
                .GetItems(contactRefs, LanguageSelector.AutoDetect())
                .OfType<ContactPage>()
                .Where(x => x.Role == currentPage.Role)
                .ToList();


            var model = new TeamListingPageViewModel(currentPage)
            {
                Contacts = contacts
            };


            return View("TeamListingPageView", model);
        }
    }
}
