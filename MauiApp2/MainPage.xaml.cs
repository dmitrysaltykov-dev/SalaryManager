namespace MauiApp2
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private async void OnLoginClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new CompanyPageAdministrator());
            NavigationPage.SetHasBackButton(new MainPage(), false);
        }
    }

}
