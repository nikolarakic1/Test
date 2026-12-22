using NQodeAssignment.Models;
using System.CodeDom;
using TestBeforeAssignment6.Enums;
using TestBeforeAssignment6.Interface;

namespace TestBeforeAssignment6.Services
{
    public class DecisionService : IDecisionService
    {
        private readonly ILogger<DecisionService> _logger;
        public DecisionService(ILogger<DecisionService> logger)
        {
            _logger = logger;
        }

        public (RequestStatus Status, Department? AssignedDepartment, string DecisionReason) GetDecision(AIAnalysis? analysis)
        {
            if (analysis is null)
            {
                _logger.LogWarning("AI analysis is unavailable.");

                return (RequestStatus.PendingAnalysis,
                        null,
                        "AI analysis is unavailable.");
            }

            if (analysis.ConfidenceScore < 0.70m)
            {
                _logger.LogInformation("Confidence score is below 0.70.");

                return (RequestStatus.ManualReview,
                        null,
                        "Low AI confidence.");
            }
            if (analysis.Category == RequestCategory.Other)
            {
                _logger.LogInformation("Kategorija je nepoznata");
                return (RequestStatus.ManualReview, null, "Kategorija nije poznata");
            }
            if(analysis.Priority == RequestPriority.Critical || analysis.Priority == RequestPriority.High)
            {
                _logger.LogInformation("Velik prioritet ili  viseg znacaja");
                return (RequestStatus.Escalated, analysis.RecommendedDepartment, "Request asigned successfully");
            }
            return (RequestStatus.Assigned,
           analysis.RecommendedDepartment,
           "Request assigned successfully.");
        }
    }
}
