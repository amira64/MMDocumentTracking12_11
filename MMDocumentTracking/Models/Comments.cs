
using System.ComponentModel.DataAnnotations.Schema;

namespace MMDocumentTracking.Models
{
    public class Comments
    {
        public int Id { get; set; }  // PK, Identity
        public int DocumentId { get; set; }  // FK
        public DateTime Date { get; set; } = DateTime.Now;
        public string Notes { get; set; } = string.Empty;

        [ForeignKey("User")]
        public int? UserId { get; set; }
        public User User { get; set; }

        public Document Document { get; set; } = null!;


        public int? DocumentMinistryId { get; set; }  
        public DocumentMinistry? DocumentMinistry { get; set; }


    }
}
