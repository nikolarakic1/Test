using NQodeAssignment.Models;
using NQodeAssignment.ViewModels;

namespace TestBeforeAssignment6.Interface
{
    public interface ICustomerRequestService
    {
        public Task<CustomerRequest> CreateRequestAsync(CreateRequestViewModel request, CancellationToken cancellationToken = default);
        public IReadOnlyList<CustomerRequest> GetAllRequests();
        public CustomerRequest? GetRequestById(Guid id);
    }
}
