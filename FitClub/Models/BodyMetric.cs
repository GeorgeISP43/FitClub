using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace FitClub.Models
{
    [Table("body_metrics")]
    public class BodyMetric : BaseModel
    {
        [PrimaryKey("id")]
        public string Id { get; set; } = "";

        [Column("user_id")]
        public string UserId { get; set; } = "";

        [Column("recorded_at")]
        public DateTime RecordedAt { get; set; }

        [Column("height_cm")]
        public double HeightCm { get; set; }

        [Column("weight_kg")]
        public double WeightKg { get; set; }

        [Column("waist_cm")]
        public double WaistCm { get; set; }

        [Column("chest_cm")]
        public double ChestCm { get; set; }

        [Column("hips_cm")]
        public double HipsCm { get; set; }

        [Column("notes")]
        public string Notes { get; set; } = "";

        // Вычисляем ИМТ отдельным методом
        public double GetBmi() => HeightCm > 0
            ? Math.Round(WeightKg / Math.Pow(HeightCm / 100.0, 2), 1)
            : 0;

        public string GetBmiCategory()
        {
            double bmi = GetBmi();
            return bmi switch
            {
                < 16 => "Выраженный дефицит",
                < 18.5 => "Дефицит массы",
                < 25 => "Норма ✓",
                < 30 => "Избыточная масса",
                < 35 => "Ожирение I",
                < 40 => "Ожирение II",
                _ => "Ожирение III"
            };
        }

        public string GetBmiAdvice()
        {
            double bmi = GetBmi();
            return bmi switch
            {
                < 16 => "Срочно обратитесь к врачу. Рекомендуем ЛФК и питательную диету.",
                < 18.5 => "Рекомендуем силовые тренировки и увеличить калорийность питания.",
                < 25 => "Отличный результат! Поддерживайте текущий режим тренировок.",
                < 30 => "Рекомендуем кардио и аэробику для снижения веса.",
                < 35 => "Рекомендуем аквааэробику и консультацию с врачом.",
                < 40 => "Необходима консультация врача. Подойдут ЛФК и аквааэробика.",
                _ => "Срочно обратитесь к врачу. Только ЛФК под наблюдением специалиста."
            };
        }
    }
}