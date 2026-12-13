
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NatureWiki.Models;
using NatureWiki.Services;

namespace NatureWiki.ViewModels
{
    public partial class ArticleViewModel : ObservableObject
    {
        public ObservableCollection<Article> Articles { get; } = new();

        [ObservableProperty]
        private Article? featuredArticle;

        private readonly ArticleDatabase _db;

        public ArticleViewModel(ArticleDatabase baza)
        {
            _db = baza;
        }

        [RelayCommand]
        private async Task LoadArticles()
        {
            var articleList = await _db.getAllAsync();

            Articles.Clear();

            foreach (var art in articleList)
            {
                Articles.Add(art);
            }


            if (Articles.Count > 0)
            {
                FeaturedArticle = Articles[Random.Shared.Next(Articles.Count)];
            }
            else
            {
                FeaturedArticle = null;
            }
        }

        [RelayCommand]
        private async Task SelectCategory(ArticleType category)
        {
            await Shell.Current.GoToAsync(
                nameof(CategoryPage),
                new ShellNavigationQueryParameters
                {
                    ["Category"] = category
                });
        }
    }
}
