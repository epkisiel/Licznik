namespace Licznik
{
    public partial class MainPage : ContentPage
    {
        private int count = 0;
        private List<DateTime> clickTimes = new List<DateTime>();

        public MainPage()
        {
            InitializeComponent();
        }

        private void OnCounterClicked(object sender, EventArgs e)
        {
            count++;
            clickTimes.Add(DateTime.Now);
            double averageInterval = CalculateAverageInterval();

            CounterBtn.Text = $"Kliknięto {count} razy\n"+$"Średni czas: {averageInterval:F2}s";

        }
        private double CalculateAverageInterval()
        {
            if (clickTimes.Count < 2)
                return 0;
            double totalSeconds=(clickTimes.Last()-clickTimes.First()).TotalSeconds;
            return totalSeconds / (clickTimes.Count - 1);
        }
    }

}
