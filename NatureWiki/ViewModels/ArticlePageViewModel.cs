
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NatureWiki.Models;

namespace NatureWiki.ViewModels
{
    public partial class ArticlePageViewModel : ObservableObject, IQueryAttributable
    {
        [ObservableProperty]
        private Article? article;

        public void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            if (query.TryGetValue("Article", out var value)
                && value is Article selectedArticle)
            {
                Article = selectedArticle;
            }
        }

        [RelayCommand]
        private async Task GoBack()
        {
            await Shell.Current.GoToAsync("..");
        }
    }
}
