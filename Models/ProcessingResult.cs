namespace JsonConfigurationExtractor.Models;

public class ProcessingResult
{
    public string FileName { get; set; } = string.Empty;
    public bool Success { get; set; }
    public string? ErrorMessage { get; set; }
    public long OriginalSize { get; set; }
    public long ProcessedSize { get; set; }
    public double CompressionRatio => OriginalSize > 0 ? (double)ProcessedSize / OriginalSize * 100 : 0;
    public TimeSpan ProcessingTime { get; set; }
    public DateTime ProcessedAt { get; set; } = DateTime.Now;
}
