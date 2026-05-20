namespace KalkulatorIleDniZyjesz;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private void OnObliczClicked(object sender, EventArgs e)
    {
        DateTime dataUrodzenia = dataPicker.Date;

        DateTime dzisiaj = DateTime.Today;

        TimeSpan roznica = dzisiaj - dataUrodzenia;

        int liczbaDni = roznica.Days;

        wynikLabel.Text = $"Żyjesz już {liczbaDni} dni!";
    }
}