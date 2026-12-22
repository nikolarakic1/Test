using NQodeAssignment.Models;
using NQodeAssignment.ViewModels;
using TestBeforeAssignment6.Interface;
namespace TestBeforeAssignment6.Services
{
    public class CustomerRequestService : ICustomerRequestService
    {
        private readonly IAiService _aiService;
        private readonly IDecisionService _decisionService;
        private readonly ILogger<CustomerRequestService> _logger;
        private static readonly List<CustomerRequest> _requests = new();
        private static readonly object _lock = new();


        public CustomerRequestService(IAiService aiService , IDecisionService decisionService , ILogger<CustomerRequestService> logger )
        {
            _aiService = aiService;
            _decisionService = decisionService;
            _logger = logger;
        }

        public async Task<CustomerRequest> CreateRequestAsync(CreateRequestViewModel request, CancellationToken cancellationToken = default)
        {
           if(request is null)
            {
                _logger.LogError("Request is not valid{request}", request);
                throw new ArgumentNullException("Request cant be null");
            }
            var analyzeRequest = await _aiService.AnalyzeRequestAsync(request.Title, request.Description, cancellationToken);

            var decision =  _decisionService.GetDecision(analyzeRequest);

            var customerRequest = new CustomerRequest
            {
                FullName = request.FullName.Trim(),
                Email = request.Email.Trim(),
                Title = request.Title.Trim(),
                Description = request.Description.Trim(),

                Analysis = analyzeRequest,

                Status = decision.Status,
                AssignedDepartment = decision.AssignedDepartment,
                DecisionReason = decision.DecisionReason
            };
            lock (_lock)
            {
                _requests.Add(customerRequest);
            }
            _logger.LogInformation(
                "Customer request {RequestId} created with status {Status}.",
                customerRequest.Id,
                customerRequest.Status);

            return customerRequest;





        }

        public IReadOnlyList<CustomerRequest> GetAllRequests()
        {
            lock (_lock)
            {
                var getAll = _requests.OrderByDescending(x => x.CreatedAt).ToList();
                return getAll;
            }
            
        }

        public CustomerRequest? GetRequestById(Guid id)
        {
            lock (_lock)
            {
                var getById = _requests.FirstOrDefault(x => x.Id == id);
                return getById;
            }
        }   
    }
}
