using System;
using System.Collections.Generic;

namespace MMDocumentTracking.Models;

public partial class Document
{
    public int Id { get; set; }

    public string FromMinistryOrCompany { get; set; } = null!;

    public string? FromPersonFromMinistryOrCompany { get; set; }

    public string TransactionNumber { get; set; } = null!;

    public DateTime TransferDate { get; set; }

    public DateTime ReplyDate { get; set; }

    public string Status { get; set; } = null!;

    public string Instraction { get; set; }  // يمكن أن تكون null



    //public string? Notes { get; set; }
    public string? EntityNotes { get; set; }


    public string DocumentTopic { get; set; } = null!;

    public string Classification { get; set; } = null!; // وارد أو صادر

    public string ImportanceClassification { get; set; } = null!; // سري /عاجل/عادي
    public string? ToMinistryOrCompany { get; set; }

    public string? ToPersonFromMinistryOrCompany { get; set; }

    public string? TransferredToPerson { get; set; }

    // الخصائص الجديدة للشارت التفصيلي
    public string? ServiceDirectorate { get; set; }
    public string? PresidentOfficeDepartment { get; set; }
    public string? CentralDirectorate { get; set; }

    public ICollection<Comments> Comments { get; set; } = new List<Comments>();
    public ICollection<DocumentMinistry> DocumentMinistries { get; set; } = new List<DocumentMinistry>();
    public ICollection<Classification> Classifications { get; set; } = new List<Classification>();
    
    public ICollection<Direction> Directions { get; set; } = new List<Direction>();
}


