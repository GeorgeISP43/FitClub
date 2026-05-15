using FitClub.Models;
using Supabase;

namespace FitClub.Services
{
    public static class SupabaseService
    {
        private const string URL = "https://iipawpyhudocigfkwril.supabase.co";
        private const string KEY = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJpc3MiOiJzdXBhYmFzZSIsInJlZiI6ImlpcGF3cHlodWRvY2lnZmt3cmlsIiwicm9sZSI6ImFub24iLCJpYXQiOjE3NzgyMzIzOTgsImV4cCI6MjA5MzgwODM5OH0.uEgap0wbaO1YMuJoNZNdM0KHx2uycDZ6PXZIL_5MREY";

        private static Client? _client;

        public static Client Client
        {
            get
            {
                if (_client == null)
                    throw new Exception("Supabase не инициализирован!");
                return _client;
            }
        }

        public static List<Class> Classes { get; private set; } = new();
        public static List<Trainer> Trainers { get; private set; } = new();
        public static List<Schedule> Schedules { get; private set; } = new();

        public static async Task InitAsync()
        {
            var options = new SupabaseOptions
            {
                AutoConnectRealtime = false
            };

            _client = new Client(URL, KEY, options);
            await _client.InitializeAsync();
            await PreloadDataAsync();
        }

        public static async Task PreloadDataAsync()
        {
            try
            {
                var classesResult = await _client!.From<Class>().Get();
                Classes = classesResult.Models;

                var trainersResult = await _client.From<Trainer>().Get();
                Trainers = trainersResult.Models;

                await RefreshSchedulesAsync();
            }
            catch { }
        }

        public static async Task RefreshSchedulesAsync()
        {
            try
            {
                var schedulesResult = await _client!.From<Schedule>().Get();
                Schedules = schedulesResult.Models;
            }
            catch { }
        }
    }
}