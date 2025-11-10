using HalloMVC.Models;
using HalloMVC.Views;

namespace HalloMVC.Controllers
{
    public class GreetingController
    {
        private readonly Person _person = new();

        public void Run()
        {
            GreetingView.ShowWelcome();
            _person.Name = GreetingView.GetNameInput();
            GreetingView.ShowGreeting(_person);
        }
    }
}
