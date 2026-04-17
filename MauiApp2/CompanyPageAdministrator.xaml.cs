using MauiApp2.Models;
using Microsoft.EntityFrameworkCore;

namespace MauiApp2;

public partial class CompanyPageAdministrator : ContentPage
{
    public CompanyPageAdministrator()
	{
		InitializeComponent();
        LoadCompanies();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        CompanyListView.SelectedItem = null; // Сброс выбора элемента
    }

    private void LoadCompanies()
    {
        var companies = App.DbContext.Companies.Include(c => c.Departments).ToList();
        CompanyListView.ItemsSource = companies;
    }

    private async void OnAddCompanyClicked(object sender, EventArgs e)
    {
        var companyId = App.DbContext.Companies.Count() + 1;
        var company = new Company()
        {
            CompanyId = companyId,
            CompanyName = $"Организация{companyId}"
        };
        App.DbContext.Companies.Add(company);
        await App.DbContext.SaveChangesAsync();
        LoadCompanies();
    }

    private async void OnDeleteCompanyClicked(object sender, EventArgs e)
    {
        var menuItem = sender as MenuFlyoutItem;
        var companyId = (int)menuItem.CommandParameter;
        await DeleteCompanyAsync(companyId);
        LoadCompanies();
    }

    public async Task DeleteCompanyAsync(int companyId)
    {
        var company = await App.DbContext.Companies.FindAsync(companyId);

        if (company != null)
        {
            // Удаление всех отделов компании и их информации
            var departments = await App.DbContext.Departments.Where(d => d.CompanyId == companyId).ToListAsync();
            foreach (var department in departments)
            {
                // Удаление всех сотрудников отдела и их информации
                var employees = await App.DbContext.Employees.Where(e => e.DepartmentId == department.DepartmentId).ToListAsync();
                foreach (var employee in employees)
                {
                    // Удаление информации о ЗП
                    var salary = await App.DbContext.Salaries.FirstOrDefaultAsync(s => s.EmployeeId == employee.EmployeeId);
                    if (salary != null)
                    {
                        App.DbContext.Salaries.Remove(salary);
                    }

                    App.DbContext.Employees.Remove(employee);
                }

                App.DbContext.Departments.Remove(department);
            }

            // Удаление компании
            App.DbContext.Companies.Remove(company);
            await App.DbContext.SaveChangesAsync();
        }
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