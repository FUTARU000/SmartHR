
namespace SmartHR.ViewModels
{
    public class UniversalTableViewModel
    {
        public string Title { get; set; } = "Data";
        public string Description { get; set; } = "";
        public string ControllerName { get; set; } = "";

        public List<string> Columns { get; set; } = new();

        public List<UniversalTableRow> Rows { get; set; } = new();
    }

    public class UniversalTableRow
    {
        public string Id { get; set; } = "";

        public List<string> Cells { get; set; } = new();
    }
}
