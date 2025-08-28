using CleanPainVM2.Adapters.Infrastructure;
using CleanPainVM2.Infrastructure;
namespace CleanPainVM2.Adapters.Features.Dashboard
{

    internal class ValidationPresenter : IValidateTextOutputPort, IViewModelAware<DashboardViewModel>
    {
        private DashboardViewModel? _viewModel;
        private readonly ValidateTextUseCase _validateTextUseCase;
        private readonly ILogger _logger;

        public ValidationPresenter(ValidateTextUseCase validateTextUseCase, ILogger logger)
        {
            _validateTextUseCase = validateTextUseCase;
            _logger = logger;
        }

        public void SetViewModel(DashboardViewModel viewModel) => _viewModel = viewModel;
        public void ValidateText(string text) => _validateTextUseCase.Execute(text, this);
        public void Present(string? error) => _viewModel?.SetError(error);
    }
}