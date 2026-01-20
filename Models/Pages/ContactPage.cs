using EPiServer.Shell.ObjectEditing;
using EPiServer.Web;
using Projects.Business.Rendering;
using Projects.Business.SelectionFactories;
using System.ComponentModel.DataAnnotations;

namespace Projects.Models.Pages;

/// <summary>
/// Represents contact details for a contact person
/// </summary>
[SiteContentType(
    GUID = "F8D47655-7B50-4319-8646-3369BA9AF05B",
    GroupName = Globals.GroupNames.Specialized)]
[SiteImageUrl(Globals.StaticGraphicsFolderPath + "page-type-thumbnail-contact.png")]
public class ContactPage : SitePageData, IContainerPage
{
    [Display(GroupName = Globals.GroupNames.Contact)]
    [UIHint(UIHint.Image)]
    public virtual ContentReference Image { get; set; }

    [Display(GroupName = Globals.GroupNames.Contact)]
    public virtual string Phone { get; set; }

    [Display(GroupName = Globals.GroupNames.Contact)]
    [EmailAddress]
    public virtual string Email { get; set; }

    [Display(
           Name = "Main Content Area",
           Description = "Content area for blocks",
           GroupName = Globals.GroupNames.Contact,
           Order = 50)]
    public virtual ContentArea MainContentArea { get; set; }

    [Display(
    Name = "Team",
    Description = "Team the person belongs to",
    GroupName = SystemTabNames.Content,
    Order = 30)]
    [SelectOne(SelectionFactoryType = typeof(TeamSelectionFactory))]
    public virtual string Team { get; set; }

    [Display(
    Name = "Role",
    Description = "Role of the person",
    GroupName = SystemTabNames.Content,
    Order = 20
)]
    public virtual string Role { get; set; }
}
