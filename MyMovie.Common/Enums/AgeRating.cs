using System.ComponentModel.DataAnnotations;

namespace MyMovie.Common.Enums
{
    /// <summary>
    /// Возрастной рейтинг (для фильмов)
    /// </summary>
    public enum AgeRating
    {
        [Display(Name = "0+")]
        G = 0,      // General audiences
        [Display(Name = "6+")]
        PG6 = 6,    // Parental guidance 6
        [Display(Name = "12+")]
        PG12 = 12,  // Parental guidance 12
        [Display(Name = "16+")]
        PG16 = 16,  // Parental guidance 16
        [Display(Name = "18+")]
        R18 = 18    // Restricted 18
    }

    public static class AgeRatingExtensions
    {
        public static string GetDisplayName(this AgeRating rating)
        {
            return rating switch
            {
                AgeRating.G => "0+",
                AgeRating.PG6 => "6+",
                AgeRating.PG12 => "12+",
                AgeRating.PG16 => "16+",
                AgeRating.R18 => "18+",
                _ => "0+"
            };
        }

        public static string GetColor(this AgeRating rating)
        {
            return rating switch
            {
                AgeRating.G => "#32CD32",      // зеленый
                AgeRating.PG6 => "#FFA500",     // оранжевый
                AgeRating.PG12 => "#FF8C00",    // темно-оранжевый
                AgeRating.PG16 => "#FF4500",    // оранжево-красный
                AgeRating.R18 => "#FF4444",      // красный
                _ => "#32CD32"
            };
        }

        public static AgeRating FromString(string? rating)
        {
            if (string.IsNullOrEmpty(rating)) return AgeRating.G;

            return rating.ToLower() switch
            {
                "0+" or "g" => AgeRating.G,
                "6+" or "pg6" => AgeRating.PG6,
                "12+" or "pg12" => AgeRating.PG12,
                "16+" or "pg16" => AgeRating.PG16,
                "18+" or "r18" => AgeRating.R18,
                _ => AgeRating.G
            };
        }
    }
}