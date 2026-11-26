using dan2.Views;
using dan2.Temp;
namespace dan2
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            var navPage = new NavigationPage(new SignInPage()); 
            return new Window(navPage);
            //return new Window(new SignInPage2());
        }
    }
}