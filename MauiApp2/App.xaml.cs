using MauiApp2.Data;

namespace MauiApp2
{
    public partial class App : Application
    {
        public static ApplicationDbContext? DbContext { get; private set; }
        public App()
        {
            InitializeComponent();
            DbContext = new ApplicationDbContext();
            DbContext.Database.EnsureCreated(); // Создание базы данных, если она не существует
            //DbContext.Database.EnsureDeleted();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }
    }
}