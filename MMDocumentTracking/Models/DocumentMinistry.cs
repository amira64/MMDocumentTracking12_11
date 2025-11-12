namespace MMDocumentTracking.Models
{
    public class DocumentMinistry
    {
        public int Id { get; set; }

        public int DocumentId { get; set; }
        public Document Document { get; set; } = null!;

        public string MinistryName { get; set; } = null!;

        public string? PersonFromMinistry { get; set; }

        public DateTime? TransferDate { get; set; }

        public DateTime? ReplyDate { get; set; }

        public string? Status { get; set; }

        public string? EntityNotes { get; set; }

        public ICollection<Comments> Comments { get; set; } = new List<Comments>();
    }
}
