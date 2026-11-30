using dan2.Views;
using dan2.Temp;
using dan2.Model;
namespace dan2
{
    public partial class App : Application
    {
        public AppUser CurrentUser()
        { 
        }
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {

            //var navPage = new NavigationPage(new SignInPage()); 
            //return new Window(navPage);
            return new Window(new AppShell());
        }
    }
}