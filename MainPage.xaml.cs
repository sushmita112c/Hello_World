namespace Hello_
{
    public partial class MainPage : ContentPage
    {
 
        public MainPage()
        {
            InitializeComponent();
        }

        private void OnCounterClicked(object sender, EventArgs e)
        {
            string userName = NameEntry.Text;

            if (!string.IsNullOrWhiteSpace(userName))
            {
                GreetingLabel.Text = $"Hello {userName}";
            }
            else
            {
                GreetingLabel.Text = "Hello!";
            }
        }
    }
}