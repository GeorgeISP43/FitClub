using FitClub.Models;
using FitClub.Services;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using SkiaSharp;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace FitClub.Views
{
    public partial class BodyMetricsPage : Page
    {
        private User _currentUser;
        public ObservableCollection<ISeries> Series { get; set; } = new();
        public ObservableCollection<Axis> XAxes { get; set; } = new();
        public ObservableCollection<Axis> YAxes { get; set; } = new();

        public BodyMetricsPage(User user)
        {
            InitializeComponent();
            _currentUser = user;
            DataContext = this;
            LoadDataAsync();
        }

        private async void LoadDataAsync()
        {
            try
            {
                var result = await SupabaseService.Client
                    .From<BodyMetric>()
                    .Filter("user_id", Supabase.Postgrest.Constants.Operator.Equals, _currentUser.Id)
                    .Get();

                var sorted = result.Models
                    .OrderBy(m => m.RecordedAt)
                    .ToList();

                if (sorted.Count == 0)
                {
                    EmptyText.Visibility = Visibility.Visible;
                    return;
                }

                var latest = sorted.Last();
                WeightText.Text = $"{latest.WeightKg} кг";
                WaistText.Text = $"{latest.WaistCm} см";
                ChestText.Text = $"{latest.ChestCm} см";
                HipsText.Text = $"{latest.HipsCm} см";

                if (sorted.Count > 1)
                {
                    var prev = sorted[sorted.Count - 2];
                    double wDiff = latest.WeightKg - prev.WeightKg;
                    double waDiff = latest.WaistCm - prev.WaistCm;
                    double cDiff = latest.ChestCm - prev.ChestCm;
                    double hDiff = latest.HipsCm - prev.HipsCm;

                    WeightDiff.Text = wDiff < 0 ? $"↓ {Math.Abs(wDiff):F1} кг" : $"↑ {wDiff:F1} кг";
                    WaistDiff.Text = waDiff < 0 ? $"↓ {Math.Abs(waDiff):F1} см" : $"↑ {waDiff:F1} см";
                    ChestDiff.Text = cDiff < 0 ? $"↓ {Math.Abs(cDiff):F1} см" : $"↑ {cDiff:F1} см";
                    HipsDiff.Text = hDiff < 0 ? $"↓ {Math.Abs(hDiff):F1} см" : $"↑ {hDiff:F1} см";
                }

                // ИМТ карточка
                if (latest.HeightCm > 0)
                {
                    BmiBorder.Visibility = Visibility.Visible;
                    double bmi = latest.GetBmi();

                    string colorHex = bmi switch
                    {
                        < 18.5 => "#3498DB",
                        < 25 => "#1D9E75",
                        < 30 => "#E67E22",
                        _ => "#C0392B"
                    };

                    var borderColor = (Color)ColorConverter.ConvertFromString(colorHex);
                    BmiBorder.BorderBrush = new SolidColorBrush(borderColor);
                    BmiBorder.BorderThickness = new Thickness(1);
                    BmiBorder.Background = new SolidColorBrush(
                        Color.FromArgb(30, borderColor.R, borderColor.G, borderColor.B));

                    BmiValue.Text = bmi.ToString("F1");
                    BmiCategory.Text = latest.GetBmiCategory();
                    BmiAdvice.Text = latest.GetBmiAdvice();
                }

                // График
                var weights = sorted.Select(m => (double)m.WeightKg).ToArray();
                var labels = sorted.Select(m => m.RecordedAt.ToString("d MMM",
                    new System.Globalization.CultureInfo("ru-RU"))).ToArray();

                Series.Clear();
                Series.Add(new LineSeries<double>
                {
                    Values = weights,
                    Name = "Вес (кг)",
                    Stroke = new SolidColorPaint(SKColor.Parse("#1D9E75")) { StrokeThickness = 3 },
                    Fill = new SolidColorPaint(SKColor.Parse("#1D9E7530")),
                    GeometrySize = 8,
                    GeometryStroke = new SolidColorPaint(SKColor.Parse("#1D9E75")) { StrokeThickness = 2 },
                    GeometryFill = new SolidColorPaint(SKColors.White),
                });

                XAxes.Clear();
                XAxes.Add(new Axis
                {
                    Labels = labels,
                    LabelsPaint = new SolidColorPaint(SKColor.Parse("#9B9FB5")),
                    TicksPaint = new SolidColorPaint(SKColor.Parse("#1E2030")),
                    SeparatorsPaint = new SolidColorPaint(SKColor.Parse("#1E2030")),
                });

                YAxes.Clear();
                YAxes.Add(new Axis
                {
                    LabelsPaint = new SolidColorPaint(SKColor.Parse("#9B9FB5")),
                    TicksPaint = new SolidColorPaint(SKColor.Parse("#1E2030")),
                    SeparatorsPaint = new SolidColorPaint(SKColor.Parse("#1E2030")),
                });

                // История
                var displayList = sorted
                    .OrderByDescending(m => m.RecordedAt)
                    .Select(m => new
                    {
                        Date = m.RecordedAt.ToString("d MMMM yyyy",
                            new System.Globalization.CultureInfo("ru-RU")),
                        Bmi = m.HeightCm > 0 ? $"ИМТ {m.GetBmi()}" : "",
                        Weight = $"{m.WeightKg} кг",
                        Waist = $"Талия: {m.WaistCm} см",
                        Chest = $"Грудь: {m.ChestCm} см",
                        Hips = $"Бёдра: {m.HipsCm} см",
                        Notes = m.Notes
                    }).ToList();

                MetricsList.ItemsSource = displayList;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки: " + ex.Message);
            }
        }

        private void AddMetric_Click(object sender, RoutedEventArgs e)
        {
            var window = new AddBodyMetricWindow(_currentUser);
            window.ShowDialog();
            LoadDataAsync();
        }
    }
}