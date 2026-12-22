using NQodeAssignment.Models;

namespace TestBeforeAssignment6.Interface
{
    public interface IAiService
    {
        public Task<AIAnalysis?> AnalyzeRequestAsync(string title,string description, CancellationToken cancellationToken = default);
    }
}
