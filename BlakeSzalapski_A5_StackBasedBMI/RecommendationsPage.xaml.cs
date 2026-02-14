namespace BlakeSzalapski_A5_StackBasedBMI
{
    [QueryProperty(nameof(BMI), "BMI")]
    [QueryProperty(nameof(Category), "Category")]
    [QueryProperty(nameof(Gender), "Gender")]
    [QueryProperty(nameof(Weight), "Weight")]
    [QueryProperty(nameof(UserHeight), "Height")]
    public partial class RecommendationsPage : ContentPage
    {
        public double BMI { get; set; }
        public string? Category { get; set; }
        public string? Gender { get; set; }
        public double Weight {  get; set; }
        public double UserHeight {get; set;}

        public RecommendationsPage()
        {
            InitializeComponent();
        }

        //recommendations based on bmi category
        protected override void OnNavigatedTo(NavigatedToEventArgs args)
        {
            base.OnNavigatedTo(args);

            RecommendationLabel.Text = GetRecommendation(Category, Gender);
        }

        
        string GetRecommendation(string? category, string? gender)
        {
            return category switch
            {
                "Underweight" => "Increase calorie intake with nutrient-rich (e.g., nuts, lean protein, whole grains). Incorporate strength training to " +
                "build muscle mass. Consult a nutritionist if needed.",

                "Normal Weight" => "Maintain a balanced diet with proteins, healthy fats, and fiber. Stay physically active with at least 150 minutes " +
                "of exercise per week. Keep regular check-ups to monitor overall health.",

                "Overweight" => "Reduce processed foods and focus on portion control. Engage in regular aerobic exercises (e.g., jogging, swimming) " +
                "and strength training. Drink plenty of water and track your progress.",

                "Obese" => "Consult a doctor for personalized guidance. Start with low-impact exercises (e.g., walking, cycling). " +
                "Follow a structured weight-loss meal plan and consider behavioral therapy for lifestyle changes. " +
                "Avoid sugary drinks and maintain a consistent sleep schedule.",
                _ => ""
            };
        }

        //navigation back to the bmi page with the dictionary items re populated so that the bmi page doesn't show 0 bmi and no category
        async void BackToResult_Clicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("///BMIResultPage", new Dictionary<string, object?>
            {
                { "Weight", Weight },
                { "Height", UserHeight },
                { "Gender", Gender },
                { "BMI", BMI },
                { "Category", Category }
            });
        }

        //navigation back to the main page
        async void BackToInput_Clicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("///MainPage");
        }
    }
}
