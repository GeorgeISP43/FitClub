using System.Net;
using System.Net.Http;
using System.Windows;
using FitClub.Services;

namespace FitClub
{
    public partial class App : Application
    {
        protected override async void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            ServicePointManager.SecurityProtocol =
                SecurityProtocolType.Tls12 |
                SecurityProtocolType.Tls13;

            ServicePointManager.ServerCertificateValidationCallback =
                (sender, certificate, chain, errors) => true;

            await SupabaseService.InitAsync();
        }
    }
}