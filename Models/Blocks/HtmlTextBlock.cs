using EPiServer.Core;
using EPiServer.DataAnnotations;
using EPiServer.Shell.ObjectEditing;
using EPiServer.SpecializedProperties;
using Projects.Business.SelectionFactories;
using System.ComponentModel.DataAnnotations;

namespace Projects.Models.Blocks
{
    [ContentType(
       DisplayName = "HTML Text Block",
       GUID = "B3D2E0C4-9C16-4B6E-8F8B-1C8E9F7F1234",
       Description = "Block to render HTML content")]
    public class HtmlTextBlock : BlockData
    {
        [Display(
            Name = "HTML Content",
            Description = "Rich HTML content",
            GroupName = SystemTabNames.Content,
            Order = 10)]
        public virtual XhtmlString HtmlContent { get; set; }

        [Display(
            Name = "Team",
            Description = "Select the team",
            GroupName = SystemTabNames.Content,
            Order = 20)]
        [SelectOne(SelectionFactoryType = typeof(TeamSelectionFactory))]
        public virtual string Team { get; set; }
    }
}
