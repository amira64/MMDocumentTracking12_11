using System;
using System.Collections.Generic;

namespace MMDocumentTracking.Models;

public partial class Person
{
    public int Id { get; set; }

    public string FullName { get; set; } = null!;

    public int MinistryId { get; set; }

    public virtual Ministry Ministry { get; set; } = null!;
}
