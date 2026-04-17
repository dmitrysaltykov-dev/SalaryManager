using MauiApp2.Models;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace MauiApp2;

public partial class EmployeePageAdministrator : ContentPage
{
    Department department;
    public EmployeePageAdministrator(Department department)
    {
        InitializeComponent();
        this.department = department;
        LoadEmployees(department);
        DisplayDepartmentInfo();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing(); 
        EmployeeListView.SelectedItem = null; // Сброс выбора элемента
    }

    private void LoadEmployees(Department department)
    {
        // Загрузка списка сотрудников для выбранного отдела
        var employees = App.DbContext.Employees
                                     .Where(e => e.Department.DepartmentId == department.DepartmentId)
                                     .ToList();

        EmployeeListView.ItemsSource = employees;
    }

    private async void OnAddEmployeeClicked(object sender, EventArgs e)
    {
        var employeeId = App.DbContext.Employees.Count() + 1;
        var employee = new Employee()
        {
            EmployeeId = employeeId,
            EmployeeName = $"Сотрудник{employeeId}",
            EmployeePosition = "Должность",
            DepartmentId = department.DepartmentId,
            Department = department
        };
        try
        {
            App.DbContext.Employees.Add(employee);
            await App.DbContext.SaveChangesAsync();
            LoadEmployees(department);
        }
        catch (DbUpdateException ex)
        {
            Debug.WriteLine("Error: " + ex.Message);
            await DisplayAlert("Ошибка", "Не удалось сохранить изменения: " + ex.InnerException?.Message, "OK");
        }
    }

    private async void OnDeleteEmployeeClicked(object sender, EventArgs e)
    {
        var menuItem = sender as MenuFlyoutItem;
        var employeeId = (int)menuItem.CommandParameter;
        await DeleteEmployeeAsync(employeeId);
        LoadEmployees(department);
    }

    public async Task DeleteEmployeeAsync(int employeeId)
    {
        var employee = await App.DbContext.Employees.FindAsync(employeeId);

        if (employee != null)
        {
            // Удаление информации о ЗП сотрудника
            var salary = await App.DbContext.Salaries.FirstOrDefaultAsync(s => s.EmployeeId == employeeId);
            if (salary != null)
            {
                App.DbContext.Salaries.Remove(salary);
            }

            // Удаление сотрудника из отдела
            var department = await App.DbContext.Departments.FindAsync(employee.DepartmentId);
            if (department != null)
            {
                department.Employees.Remove(employee);
            }

            // Удаление сотрудника
            App.DbContext.Employees.Remove(employee);
            await App.DbContext.SaveChangesAsync();
        }
    }


    private async void OnEmployeeSelected(object sender, SelectedItemChangedEventArgs e) 
    { 
        var employee = e.SelectedItem as Employee; 
        if (employee != null) 
        { 
            await Navigation.PushAsync(new EmployeeDetailPage(employee)); 
        } 
    }

    private void DisplayDepartmentInfo() 
    {
        Title = $"{department.Company.CompanyName}";
        DepartmentInfoLabel.Text = $"ID: {department.DepartmentId}\nНазвание отдела: {department.DepartmentName}\nОписание отдела: {department.DepartmentDescription}\nID Организации: {department.CompanyId}\nКоличество сотрудников в отделе: {department.Employees.Count}"; 
    }

    private void OnEditDepartmentClicked(object sender, EventArgs e)
    {
        EditDepartmentName.Text = department.DepartmentName;
        EditDepartmentDescription.Text = department.DepartmentDescription;
        EditDepartmentPanel.IsVisible = true; 
        Overlay.IsVisible = true; // Показать затемнение
    } 
    private async void OnSaveDepartmentClicked(object sender, EventArgs e) 
    { 
        department.DepartmentName = EditDepartmentName.Text; 
        department.DepartmentDescription = EditDepartmentDescription.Text;
        App.DbContext.Departments.Update(department); 
        await App.DbContext.SaveChangesAsync(); 
        DisplayDepartmentInfo(); 
        EditDepartmentPanel.IsVisible = false; 
        Overlay.IsVisible = false; // Скрыть затемнение
    }
}