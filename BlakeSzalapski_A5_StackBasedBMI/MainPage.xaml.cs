namespace BlakeSzalapski_A5_StackBasedBMI
{
    public partial class MainPage : ContentPage
    {
        string selectedGender = "";

        public MainPage()
        {
            InitializeComponent();
        }

        void SliderChanged(object sender, ValueChangedEventArgs e)
        {
            WeightLabel.Text = $"Weight: {WeightSlider.Value:F0} lbs";
            HeightLabel.Text = $"Height: {HeightSlider.Value:F0} in";
        }

        // male and female images clicked and outlined
        void Male_Tapped(object sender, EventArgs e)
        {
            selectedGender = "Male";
            MaleBorder.Stroke = Colors.Blue;
            FemaleBorder.Stroke = Colors.Transparent;
        }

        void Female_Tapped(object sender, EventArgs e)
        {
            selectedGender = "Female";
            FemaleBorder.Stroke = Colors.Pink;
            MaleBorder.Stroke = Colors.Transparent;
        }

        async void GoToResult_Clicked(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(selectedGender))
            {
                await DisplayAlert("Error", "Please select a gender.", "OK");
                return;
            }

            double weight = WeightSlider.Value;
            double height = HeightSlider.Value;

            double bmi = (weight / (height * height)) * 703;

            string category = GetCategory(bmi, selectedGender);

            // navigation dictionary and path to send the user to the BMI screen with all relavent data to calculate the bmi
            var navParams = new Dictionary<string, object>
            {
                { "Weight", weight },
                { "Height", height },
                { "Gender", selectedGender },
                { "BMI", bmi },
                { "Category", category }
            };

            await Shell.Current.GoToAsync("///BMIResultPage", navParams);
        }

        //category determination based on bmi result
        string GetCategory(double bmi, string gender)
        {
            if (gender == "Male")
            {
                if (bmi < 18.5) return "Underweight";
                if (bmi < 25) return "Normal Weight";
                if (bmi < 30) return "Overweight";
                return "Obese";
            }
            else
            {
                if (bmi < 18) return "Underweight";
                if (bmi < 24) return "Normal Weight";
                if (bmi < 29) return "Overweight";
                return "Obese";
            }
        }


    }

}
