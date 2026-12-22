
using System.ComponentModel.DataAnnotations;
using TestBeforeAssignment6.Enums;

namespace NQodeAssignment.Models;

public class CustomerRequest
{
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    [MaxLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [MaxLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [MaxLength(150)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [MaxLength(5000)]
    public string Description { get; set; } = string.Empty;

    public DateTimeOffset CreatedAt { get; set; }
        = DateTimeOffset.UtcNow;

    public AIAnalysis? Analysis { get; set; }

    public RequestStatus Status { get; set; }
        = RequestStatus.PendingAnalysis;

    public Department? AssignedDepartment { get; set; }

    public string DecisionReason { get; set; } = string.Empty;
}