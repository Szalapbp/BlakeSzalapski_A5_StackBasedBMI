namespace BlakeSzalapski_A5_StackBasedBMI
{
    [QueryProperty(nameof(Weight), "Weight")]
    [QueryProperty(nameof(UserHeight), "Height")]
    [QueryProperty(nameof(Gender), "Gender")]
    [QueryProperty(nameof(BMI), "BMI")]
    [QueryProperty(nameof(Category), "Category")]
    public partial class BMIResultPage : ContentPage
    {
        public double Weight { get; set; }
        public double UserHeight { get; set; }
        public string? Gender { get; set; }
        public double BMI { get; set; }
        public string? Category { get; set; }

        public BMIResultPage()
        {
            InitializeComponent();
        }

        //BMI page display for bmi calculation and category
        protected override void OnNavigatedTo(NavigatedToEventArgs args)
        {
            base.OnNavigatedTo(args);

            
            BmiLabel.Text = $"Your BMI: {BMI:F1}";
            CategoryLabel.Text = $"Category: {Category}";
        }
        //nav to the recommendations page carrying the values from the calculation and selections
        async void GoToRecommendations_Clicked(object sender, EventArgs e)
        {
            var navParams = new Dictionary<string, object?>
            {
                { "BMI", BMI },
                { "Category", Category },
                { "Gender", Gender }
            };

            await Shell.Current.GoToAsync("///RecommendationsPage", navParams);
        }

        //navigation back to the main page from the bmi page
        async void BackToInput_Clicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("///MainPage");
        }
    }
}
