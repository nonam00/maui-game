using Game.ViewModels;

namespace Game;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
        BindingContext = new GameViewModel();
    }
}