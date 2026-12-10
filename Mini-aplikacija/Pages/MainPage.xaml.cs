using Mini_aplikacija.Models;
using Mini_aplikacija.PageModels;

namespace Mini_aplikacija.Pages
{
    public partial class MainPage : ContentPage
    {
        public MainPage(MainPageModel model)
        {
            InitializeComponent();
            BindingContext = model;
        }
    }
}