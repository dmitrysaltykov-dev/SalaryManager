using MauiApp2.Models;
using Microsoft.EntityFrameworkCore;

namespace MauiApp2;

public partial class DepartmentPageAdministrator : ContentPage
{
    Company company;
    public DepartmentPageAdministrator(Company company)
    {
        InitializeComponent();
        this.company = company;
        LoadDepartments(company);
        DisplayCompanyInfo();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        DepartmentListView.SelectedItem = null; // Сброс выбора элемента
    }

    private void LoadDepartments(Company company)
    {
        // Загрузка списка отделов для выбранного предприятия
        var departments = App.DbContext.Departments
                                       .Where(d => d.CompanyId == company.CompanyId)
                                       .Include(d => d.Employees)
                                       .ToList();

        DepartmentListView.ItemsSource = departments;
    }

    private async void OnAddDepartmentClicked(object sender, EventArgs e)
    {
        var departmentId = App.DbContext.Departments.Count() + 1;
        var department = new Department()
        {
            DepartmentId = departmentId,
            DepartmentName = $"Отдел{departmentId}",
            CompanyId = company.CompanyId
        };
        App.DbContext.Departments.Add(department);
        await App.DbContext.SaveChangesAsync();
        LoadDepartments(company);
    }

    private async void OnDeleteDepartmentClicked(object sender, EventArgs e)
    {
        var menuItem = sender as MenuFlyoutItem;
        var departmentId = (int)menuItem.CommandParameter;
        await DeleteDepartmentAsync(departmentId);
        LoadDepartments(company);
    }

    public async Task DeleteDepartmentAsync(int departmentId)
    {
        var department = await App.DbContext.Departments.FindAsync(departmentId);

        if (department != null)
        {
            // Удаление всех сотрудников отдела и их информации
            var employees = await App.DbContext.Employees.Where(e => e.DepartmentId == departmentId).ToListAsync();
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

            // Удаление отдела из компании
            var company = await App.DbContext.Companies.FindAsync(department.CompanyId);
            if (company != null)
            {
                company.Departments.Remove(department);
            }

            // Удаление отдела
            App.DbContext.Departments.Remove(department);
            await App.DbContext.SaveChangesAsync();
        }
    }


    private async void OnDepartmentSelected(object sender, SelectedItemChangedEventArgs e)
    {
        var department = e.SelectedItem as Department;
        if (department != null)
        {
            await Navigation.PushAsync(new EmployeePageAdministrator(department));
        }
    }

    private void DisplayCompanyInfo()
    {
        Title = $"{company.CompanyName}";
        CompanyInfoLabel.Text = $"ID: {company.CompanyId}\nОписание: {company.CompanyDescription}\nКоличество отделов: {company.Departments.Count}";
    }

    private void OnEditCompanyClicked(object sender, EventArgs e)
    {
        EditCompanyName.Text = company.CompanyName; 
        EditCompanyDescription.Text = company.CompanyDescription;
        EditCompanyPanel.IsVisible = true; 
        Overlay.IsVisible = true; // Показать затемнение
    } 
    private async void OnSaveCompanyClicked(object sender, EventArgs e) 
    { 
        company.CompanyName = EditCompanyName.Text;
        company.CompanyDescription = EditCompanyDescription.Text;
        App.DbContext.Companies.Update(company); 
        await App.DbContext.SaveChangesAsync(); 
        DisplayCompanyInfo(); 
        EditCompanyPanel.IsVisible = false; 
        Overlay.IsVisible = false; // Скрыть затемнение
    }
}