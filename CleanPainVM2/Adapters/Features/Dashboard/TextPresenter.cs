using CleanPainVM2.Adapters.Infrastructure;
using CleanPainVM2.Infrastructure;

namespace CleanPainVM2.Adapters.Features.Dashboard
{

    internal class TextPresenter : ILoadTextOutputPort, IViewModelAware<DashboardViewModel>
    {
        private DashboardViewModel? _viewModel;
        private readonly LoadTextUseCase _loadTextUseCase;
        private readonly ILogger _logger;

        public TextPresenter(LoadTextUseCase loadTextUseCase, ILogger logger)
        {
            _loadTextUseCase = loadTextUseCase;
            _logger = logger;
        }

        public void SetViewModel(DashboardViewModel viewModel) => _viewModel = viewModel;
        public void LoadText() => _loadTextUseCase.Execute(this);
        public void Present(string text) => _viewModel?.SetText(text);
    }
}