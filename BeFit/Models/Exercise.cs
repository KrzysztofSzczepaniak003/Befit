using System.ComponentModel.DataAnnotations;

namespace BeFit.Models
{
    public class Exercise
    {
        public int Id { get; set; }

        [Required]
        [Range(0, 500, ErrorMessage = "Obciążenie musi być w zakresie 0–500 kg")]
        [Display(Name = "Obciążenie (kg)")]
        public int Weight { get; set; }

        [Required]
        [Range(1, 20, ErrorMessage = "Liczba serii musi być od 1 do 20")]
        [Display(Name = "Liczba serii")]
        public int NumOfSeries { get; set; }

        [Required]
        [Range(1, 100, ErrorMessage = "Liczba powtórzeń musi być od 1 do 100")]
        [Display(Name = "Liczba powtórzeń")]
        public int NumOfReps { get; set; }

        [Required]
        [Display(Name = "Sesja treningowa")]
        public int SessionId { get; set; }

        public Session? Session { get; set; }

        [Required]
        [Display(Name = "Typ ćwiczenia")]
        public int ExerciseTypeId { get; set; }

        public ExercisType? ExerciseType { get; set; }
    }
}