using NQodeAssignment.Models;
using TestBeforeAssignment6.Enums;

namespace TestBeforeAssignment6.Interface
{
    public interface IDecisionService
    {
        (RequestStatus Status, Department? AssignedDepartment, string DecisionReason) GetDecision(AIAnalysis? analysis);
    }
}
