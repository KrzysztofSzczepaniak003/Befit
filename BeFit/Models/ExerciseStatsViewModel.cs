namespace BeFit.Models
{
    public class ExerciseStatsViewModel
    {
        public string ExerciseName { get; set; } = string.Empty;

        public int TimesPerformed { get; set; }

        public int TotalRepetitions { get; set; }

        public double AverageWeight { get; set; }

        public int MaxWeight { get; set; }
    }
}