using MauiApp2.Models;
using System.Globalization;
using PdfSharp.Pdf;
using PdfSharp.Drawing;

namespace MauiApp2;

public partial class EmployeeDetailPage : ContentPage
{
    private Employee employee;
    private DateTime startDate;

    public EmployeeDetailPage(Employee employee)
    {
        InitializeComponent();
        this.employee = employee;
        DisplayEmployeeInfo();
        LoadSalaryInfo();
        InitializeReportSpecificPicker();
    }

    private void DisplayEmployeeInfo()
    {
        EmployeeInfoLabel.Text = $"ID: {employee.EmployeeId}\nФИО: {employee.EmployeeName}\nВозраст: {employee.EmployeeAge}\nДолжность: {employee.EmployeePosition}\nСтаж: {employee.EmployeeExperience}\nОписание: {employee.EmployeeDescription}";
    }

    private void LoadSalaryInfo()
    {
        var salary = App.DbContext.Salaries.FirstOrDefault(s => s.EmployeeId == employee.EmployeeId); 
        if (salary != null)
        {
            PaymentType.SelectedItem = salary.PaymentType ?? "Оклад"; // Установить значение по умолчанию, если не указано
            PaymentAmount.Text = salary.BaseSalary.ToString(); 
            BonusType.SelectedItem = salary.BonusType ?? "Премия фиксированная"; // Установить значение по умолчанию, если не указано
            BonusAmount.Text = salary.Bonuses.ToString(); 
            WorkDays.Text = salary.WorkDays.ToString(); 
            OffDays.Text = salary.OffDays.ToString(); 
            DailyWorkHours.Text = salary.DailyWorkHours.ToString(); 
            startDate = salary.StartDate; 
            SalaryInfoLabel.Text = $"Тип оплаты: {salary.PaymentType}\n" + 
                                   $"Сумма оплаты: {salary.BaseSalary}\n" + 
                                   $"Тип премии: {salary.BonusType}\n" + 
                                   $"Сумма премии: {salary.Bonuses}\n" + 
                                   $"Рабочий график: {salary.WorkDays} / {salary.OffDays}\n" + 
                                   $"Рабочие часы в день: {salary.DailyWorkHours}\n" + 
                                   $"Дата начала работы: {startDate.ToString("d")}"; 
        } 
        else 
        { 
            SalaryInfoLabel.Text = "Нет информации о зарплате"; 
        } 
    }

    private void OnEditEmployeeClicked(object sender, EventArgs e) 
    { 
        EditEmployeeName.Text = employee.EmployeeName; 
        EditEmployeeAge.Text = employee.EmployeeAge.ToString();
        EditEmployeePosition.Text = employee.EmployeePosition; 
        EditEmployeeExperience.Text = employee.EmployeeExperience.ToString();
        EditEmployeeDescription.Text = employee.EmployeeDescription;
        EditEmployeePanel.IsVisible = true; 
        Overlay.IsVisible = true; // Показать затемнение
    } 

    private async void OnSaveEmployeeClicked(object sender, EventArgs e) 
    { 
        employee.EmployeeName = EditEmployeeName.Text;
        employee.EmployeeAge = Convert.ToInt16(EditEmployeeAge.Text);
        employee.EmployeePosition = EditEmployeePosition.Text;
        employee.EmployeeExperience = Convert.ToInt16(EditEmployeeExperience.Text);
        employee.EmployeeDescription = EditEmployeeDescription.Text;
        App.DbContext.Employees.Update(employee); 
        await App.DbContext.SaveChangesAsync(); 
        DisplayEmployeeInfo(); 
        EditEmployeePanel.IsVisible = false; 
        Overlay.IsVisible = false; // Скрыть затемнение
    } 

    private void OnConfigureSalaryClicked(object sender, EventArgs e) 
    { 
        LoadSalaryInfo(); 
        EditSalaryPanel.IsVisible = true; 
        Overlay.IsVisible = true; // Показать затемнение
    }
    private async void OnSaveSalaryClicked(object sender, EventArgs e)
    {
        var salary = App.DbContext.Salaries.FirstOrDefault(s => s.EmployeeId == employee.EmployeeId); 
        if (salary == null) 
        { 
            salary = new Salary 
            { 
                EmployeeId = employee.EmployeeId 
            }; 
            App.DbContext.Salaries.Add(salary); 
        }
        salary.PaymentType = PaymentType.SelectedItem?.ToString() ?? "Оклад"; // Установить значение по умолчанию, если не указано
        salary.BaseSalary = Convert.ToDecimal(PaymentAmount.Text); 
        salary.BonusType = BonusType.SelectedItem?.ToString() ?? "Премия фиксированная"; // Установить значение по умолчанию, если не указано
        salary.Bonuses = Convert.ToDecimal(BonusAmount.Text); 
        salary.WorkDays = Convert.ToInt32(WorkDays.Text); 
        salary.OffDays = Convert.ToInt32(OffDays.Text); 
        salary.DailyWorkHours = Convert.ToInt32(DailyWorkHours.Text); 
        salary.StartDate = startDate; // Сохранить дату начала работы
        await App.DbContext.SaveChangesAsync(); 
        EditSalaryPanel.IsVisible = false; 
        Overlay.IsVisible = false; // Скрыть затемнение
        LoadSalaryInfo(); // Обновить информацию о ЗП после сохранения
    }

    private void DateSelected(object sender, DateChangedEventArgs e) 
    { 
        startDate = e.NewDate; 
        if (label != null) 
        { 
            label.Text = $"Дата начала работы {e.NewDate.ToString("d")}"; 
        } 
    }

    private void OnReportPeriodChanged(object sender, EventArgs e)
    {
        InitializeReportSpecificPicker();
    }

    private void InitializeReportSpecificPicker()
    {
        ReportSpecificPicker.Items.Clear();
        if (ReportPeriodPicker.SelectedItem?.ToString() == "Год")
        {
            for (int year = DateTime.Now.Year - 10; year <= DateTime.Now.Year + 10; year++)
            {
                ReportSpecificPicker.Items.Add(year.ToString());
            }
            ReportSpecificPicker.SelectedItem = DateTime.Now.Year.ToString();
        }
        else
        {
            for (int month = 1; month <= 12; month++)
            {
                ReportSpecificPicker.Items.Add(new DateTime(DateTime.Now.Year, month, 1).ToString("MMMM", CultureInfo.InvariantCulture));
            }
            ReportSpecificPicker.SelectedItem = DateTime.Now.ToString("MMMM", CultureInfo.InvariantCulture);
        }
    }

    private void OnCloseReportPanelClicked(object sender, EventArgs e)
    {
        ReportPanel.IsVisible = false;
        Overlay.IsVisible = false; // Скрыть затемнение
    }

    private void OnCreateReportClicked(object sender, EventArgs e)
    {
        // Подготовка данных для отчета
        var period = ReportPeriodPicker.SelectedItem?.ToString() ?? "Месяц";
        var specificPeriod = ReportSpecificPicker.SelectedItem?.ToString();
        DateTime beginDate, endDate;

        if (period == "Год")
        {
            var year = int.Parse(specificPeriod);
            beginDate = new DateTime(year, 1, 1);
            endDate = new DateTime(year, 12, 31);
        }
        else
        {
            var month = DateTime.ParseExact(specificPeriod, "MMMM", CultureInfo.InvariantCulture).Month;
            beginDate = new DateTime(DateTime.Now.Year, month, 1);
            endDate = new DateTime(DateTime.Now.Year, month, DateTime.DaysInMonth(DateTime.Now.Year, month));
        }

        // Учитывается дата начала работы сотрудника и текущая дата
        if (beginDate < startDate)
        {
            beginDate = startDate;
        }
        if (endDate > DateTime.Now)
        {
            endDate = DateTime.Now;
        }

        var reportContent = GenerateReportContent(employee, beginDate, endDate, period, specificPeriod);
        ReportContent.Text = reportContent;

        // Показать окно отчета
        ReportPanel.IsVisible = true;
        Overlay.IsVisible = true; // Показать затемнение
    }

    private string GenerateReportContent(Employee employee, DateTime startDate, DateTime endDate, string period, string specificPeriod)
    {
        // Логика генерации контента отчета на основе данных сотрудника и выбранного периода
        var salary = App.DbContext.Salaries.FirstOrDefault(s => s.EmployeeId == employee.EmployeeId);
        if (salary == null) return "Нет данных о зарплате";

        var totalIncome = CalculateTotalIncome(salary, startDate, endDate);
        var totalNetIncome = Decimal.Multiply(totalIncome, Decimal.Parse("0,86"));

        return $"Отчет о доходах за период: {period} ({specificPeriod})\n\n" +
               $"ФИО сотрудника: {employee.EmployeeName}\n" +
               $"Возраст: {employee.EmployeeAge}\n" +
               $"Позиция: {employee.EmployeePosition}\n" +
               $"Стаж: {employee.EmployeeExperience}\n" +
               $"Описание: {employee.EmployeeDescription}\n" +
               $"Тип оплаты: {salary.PaymentType}\n" +
               $"Сумма оплаты: {salary.BaseSalary}\n" +
               $"Тип премии: {salary.BonusType}\n" +
               $"Сумма премии: {salary.Bonuses}\n" +
               $"Рабочий график: {salary.WorkDays} / {salary.OffDays}\n" +
               $"Рабочие часы в день: {salary.DailyWorkHours}\n\n" +
               $"Общий доход за период до вычета налогов: {totalIncome}\n" +
               $"Общий доход за период после вычета налогов: {totalNetIncome}";
    }

    private decimal CalculateTotalIncome(Salary salary, DateTime startDate, DateTime endDate)
    {
        // Логика расчета общего дохода за период времени
        decimal totalIncome = 0;
        var totalDays = (endDate - startDate).Days;
        var workDaysInPeriod = totalDays / (salary.WorkDays + salary.OffDays) * salary.WorkDays;

        if (salary.PaymentType == "Оклад")
        {
            if (salary.BonusType == "Премия фиксированная")
            {
                totalIncome = salary.BaseSalary + salary.Bonuses;
            }
            else if (salary.BonusType == "Премия множитель")
            {
                totalIncome = salary.BaseSalary + (salary.Bonuses * salary.BaseSalary);
            }
        }
        else if (salary.PaymentType == "Почасовая оплата")
        {
            if (salary.BonusType == "Премия фиксированная")
            {
                totalIncome = salary.BaseSalary * salary.DailyWorkHours * workDaysInPeriod;
            }
            else if (salary.BonusType == "Премия множитель")
            {
                totalIncome = salary.BaseSalary * salary.DailyWorkHours * workDaysInPeriod + salary.BaseSalary * salary.DailyWorkHours * workDaysInPeriod * salary.Bonuses;
            }
        }

        return totalIncome > 0? totalIncome : 0;
    }


    private async void OnDownloadReportClicked(object sender, EventArgs e)
    {
        var reportContent = ReportContent.Text.Split(new[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);

        var pdf = new PdfDocument();
        var page = pdf.AddPage();
        var gfx = XGraphics.FromPdfPage(page);
        var fontTitle = new XFont("Verdana", 14);
        var fontRegular = new XFont("Verdana", 12);

        double yPosition = 20;
        const double lineHeight = 20;

        // Заголовок отчета
        gfx.DrawString("Отчет о доходах", fontTitle, XBrushes.Black, new XRect(20, yPosition, page.Width - 40, lineHeight), XStringFormats.TopCenter);
        yPosition += lineHeight;

        // Содержимое отчета
        foreach (var line in reportContent)
        {
            gfx.DrawString(line, fontRegular, XBrushes.Black, new XRect(20, yPosition, page.Width - 40, lineHeight), XStringFormats.TopLeft);
            yPosition += lineHeight;
        }

        var fileName = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "report.pdf");
        pdf.Save(fileName);

        await DisplayAlert("Отчет", "Отчет успешно сохранен.", "OK");

        ReportPanel.IsVisible = false;
        Overlay.IsVisible = false; // Скрыть затемнение
    }
}
