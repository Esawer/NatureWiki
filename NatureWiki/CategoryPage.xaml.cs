namespace NatureWiki;

using NatureWiki.ViewModels;
using NatureWiki.Models;

public partial class CategoryPage : ContentPage
{
    public CategoryPage(CategoryPageViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;

    }
}