
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using TestBeforeAssignment6.Enums;

namespace NQodeAssignment.Models;

public class AIAnalysis
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    [EnumDataType(typeof(RequestCategory))]
    public required RequestCategory Category { get; set; }

    [JsonConverter(typeof(JsonStringEnumConverter))]
    [EnumDataType(typeof(RequestPriority))]
    public required RequestPriority Priority { get; set; }

    [JsonConverter(typeof(JsonStringEnumConverter))]
    [EnumDataType(typeof(Sentiment))]
    public required Sentiment Sentiment { get; set; }

    [JsonConverter(typeof(JsonStringEnumConverter))]
    [EnumDataType(typeof(Department))]
    public required Department RecommendedDepartment { get; set; }

    [Required]
    [MaxLength(200)]
    public string Summary { get; set; } = string.Empty;

    [Required]
    [MaxLength(500)]
    public string SuggestedAction { get; set; } = string.Empty;

    [Range(0.0, 1.0)]
    public required decimal ConfidenceScore { get; set; }
}
