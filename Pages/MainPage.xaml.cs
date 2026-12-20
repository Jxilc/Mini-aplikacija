namespace Mini_aplikacija.Pages;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private async void OnIzracunajClicked(object sender, EventArgs e)
    {
        if (double.TryParse(udaljenostEntry.Text, out double udaljenost) &&
            double.TryParse(vrijemeEntry.Text, out double vrijeme) &&
            udaljenost >= 0 && vrijeme > 0)
        {
            double brzina = udaljenost / vrijeme;
            rezultatLabel.Text = $"{brzina:F2} km/h";
        }
        else
        {
            await DisplayAlert("Greška", "Unesite ispravnu udaljenost i vrijeme.", "U redu");
        }
    }
}