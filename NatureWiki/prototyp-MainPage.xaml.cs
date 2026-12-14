// Prototype page is kept for reference only and is intentionally disabled.
// It declared the same `partial class MainPage` as MainPage.xaml.cs, which produced
// duplicate InitializeComponent / constructor errors (CS0111). The matching
// prototyp-MainPage.xaml is commented out as well.
// Uncomment only after removing or renaming MainPage.xaml + MainPage.xaml.cs.

//using System.Collections.ObjectModel;
//using NatureWiki.Models;
//using NatureWiki.ViewModels;

//namespace NatureWiki
//{
//    public partial class MainPage : ContentPage
//    {
//        private readonly ArticleViewModel _viewModel;
//        public MainPage(ArticleViewModel viewModel)
//        {
//            InitializeComponent();
//            BindingContext = _viewModel = viewModel;
//        }
//        protected override async void OnAppearing()
//        {
//            base.OnAppearing();
//            await _viewModel.LoadArticlesCommand.ExecuteAsync(null);
//        }

//    }
//}
