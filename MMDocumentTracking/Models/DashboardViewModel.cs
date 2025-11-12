
using System;
using System.Collections.Generic;

namespace MMDocumentTracking.Models;
public class DashboardViewModel
{
    public string? GroupFilter { get; set; }

    public int CompletedDocuments { get; set; }
    public int CancelledDocuments { get; set; }
    public int WaitingDocuments { get; set; }
    public int UnderProcessingDocuments { get; set; }

    // للشارت التفصيلي
    public List<string> Labels { get; set; } = new List<string>();
    public List<int> CompletedCounts { get; set; } = new List<int>();
    public List<int> CancelledCounts { get; set; } = new List<int>();
    public List<int> WaitingCounts { get; set; } = new List<int>();
    public List<int> UnderProcessingCounts { get; set; } = new List<int>();

    public Dictionary<string, int> ServiceDirectoratesCounts { get; set; } = new Dictionary<string, int>();

    // خيارات الرسم
    public int ChartWidth { get; set; } = 500;
    public int ChartHeight { get; set; } = 300;

    public string ChartImageBase64 { get; set; } = string.Empty;
}
