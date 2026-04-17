using MauiApp2.Models;

namespace MauiApp2;

public partial class UserMainPage : ContentPage 
{ 
    public UserMainPage() 
    { 
        InitializeComponent(); 
        LoadCompanies(); 
    } 
    
    private void LoadCompanies() 
    { 
    } 
    
    private async void OnCompanySelected(object sender, SelectedItemChangedEventArgs e) 
    { 
        var company = e.SelectedItem as Company; 
        if (company != null) 
        { 
            await Navigation.PushAsync(new DepartmentPageAdministrator(company)); 
        } 
    } 
}