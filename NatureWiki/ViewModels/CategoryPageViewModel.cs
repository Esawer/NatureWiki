using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NatureWiki.Models;
using NatureWiki.Services;

namespace NatureWiki.ViewModels
{
    public partial class CategoryPageViewModel : ObservableObject, IQueryAttributable
    {
        private readonly ArticleDatabase _db;

        public ObservableCollection<Article> Articles { get; } = new();

        [ObservableProperty]
        private ArticleType selectedCategory;

        public string SelectedCategoryName => Article.GetArticleTypeName(SelectedCategory);

        public CategoryPageViewModel(ArticleDatabase db)
        {
            _db = db;
        }

        public async void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            if (query.TryGetValue("Category", out var value)
                && value is ArticleType category)
            {
                SelectedCategory = category;
                OnPropertyChanged(nameof(SelectedCategoryName));
                await LoadArticles();
            }
        }

        [RelayCommand]
        private async Task LoadArticles()
        {
            var allArticles = await _db.getAllAsync();

            Articles.Clear();

            foreach (var article in allArticles)
            {
                if (article.type == SelectedCategory)
                {
                    Articles.Add(article);
                }
            }
        }

        [RelayCommand]
        private async Task GoBack()
        {
            if (Shell.Current != null)
            {
                await Shell.Current.GoToAsync("..");
            }
        }

        [RelayCommand]
        private async Task OpenArticle(Article article)
        {
            await Shell.Current.GoToAsync(
                nameof(ArticlePage),
                new ShellNavigationQueryParameters
                {
                    ["Article"] = article
                });
        }
    }
}
