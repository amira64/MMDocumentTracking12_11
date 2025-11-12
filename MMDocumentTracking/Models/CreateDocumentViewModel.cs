using Microsoft.AspNetCore.Mvc.Rendering;

namespace MMDocumentTracking.Models
{
    public class CreateDocumentViewModel
    {
        public Document Document { get; set; } = new Document();
        public Comments Comments { get; set; } = new Comments();

        public List<int> SelectedMinistryIds { get; set; } = new List<int>();

        public List<Ministry> AllMinistries { get; set; } = new List<Ministry>();


        public List<SelectListItem> Classification { get; set; } = new List<SelectListItem>();
        public List<SelectListItem> ImportanceClassification { get; set; } = new List<SelectListItem>();
        public List<SelectListItem> Instractions { get; set; } = new List<SelectListItem>();
    }
}
