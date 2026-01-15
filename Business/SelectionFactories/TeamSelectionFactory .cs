using EPiServer.Shell.ObjectEditing;

namespace Projects.Business.SelectionFactories
{
    public class TeamSelectionFactory : ISelectionFactory
    {
        public IEnumerable<ISelectItem> GetSelections(ExtendedMetadata metadata)
        {
            return new List<ISelectItem>
            {
                new SelectItem { Text = "Alpha", Value = "Alpha" },
                new SelectItem { Text = "Bravo", Value = "Bravo" },
                new SelectItem { Text = "Charlie", Value = "Charlie" }
            };
        }
    }
}
