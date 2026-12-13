using System.Collections.ObjectModel;
using NatureWiki.Models;
using NatureWiki.ViewModels;

namespace NatureWiki
{
    public partial class MainPage : ContentPage
    {
        private readonly ArticleViewModel _viewModel;
        public MainPage(ArticleViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = _viewModel = viewModel;
        }
        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await _viewModel.LoadArticlesCommand.ExecuteAsync(null);
        }

    }
}
