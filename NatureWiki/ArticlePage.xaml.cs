namespace NatureWiki;

using NatureWiki.ViewModels;
using NatureWiki.Models;

public partial class ArticlePage : ContentPage
{
	public ArticlePage(ArticlePageViewModel viewModel)
	{
		InitializeComponent();
        BindingContext = viewModel;
    }
}