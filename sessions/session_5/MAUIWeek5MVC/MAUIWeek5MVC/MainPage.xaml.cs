using MAUIWeek5MVC.Controllers;

namespace MAUIWeek5MVC
{
    public partial class MainPage : ContentPage
    {
       PersonController controller = new PersonController();

        public MainPage()
        {
            InitializeComponent();
        }

        private void OnCounterClicked(object sender, EventArgs e)
        {
            PeopleList.ItemsSource = null;
            PeopleList.ItemsSource = controller.GetPeople();
        }
    }

}
