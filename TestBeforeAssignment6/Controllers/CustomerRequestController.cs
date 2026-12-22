using Microsoft.AspNetCore.Mvc;
using NQodeAssignment.ViewModels;
using TestBeforeAssignment6.Interface;

namespace TestBeforeAssignment6.Controllers
{
    public class CustomerRequestController : Controller
    {
        private readonly ICustomerRequestService _customerRequestService;
        private readonly ILogger<CustomerRequestController> _logger;

        public CustomerRequestController(
            ICustomerRequestService customerRequestService,
            ILogger<CustomerRequestController> logger)
        {
            _customerRequestService = customerRequestService;
            _logger = logger;
        }

        // GET: CustomerRequest/Index
        [HttpGet]
        public IActionResult Index()
        {
            var requests = _customerRequestService.GetAllRequests();

            return View(requests);
        }

        // GET: CustomerRequest/Create
        [HttpGet]
        public IActionResult Create()
        {
            return View(new CreateRequestViewModel());
        }

        // POST: CustomerRequest/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            CreateRequestViewModel model,
            CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                var request = await _customerRequestService
                    .CreateRequestAsync(model, cancellationToken);

                _logger.LogInformation(
                    "Request {RequestId} created successfully.",
                    request.Id);

                return RedirectToAction(
                    nameof(Details),
                    new { id = request.Id });
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to create request.");

                ModelState.AddModelError(
                    string.Empty,
                    "An unexpected error occurred. Please try again.");

                return View(model);
            }
        }

        // GET: CustomerRequest/Details/{id}
        [HttpGet]
        public IActionResult Details(Guid id)
        {
            var request = _customerRequestService.GetRequestById(id);

            if (request is null)
            {
                return NotFound();
            }

            return View(request);
        }
    }
}