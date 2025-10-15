using Google.Apis.Auth.OAuth2;
using Google.Apis.Calendar.v3;
using Google.Apis.Services;

namespace MeetingRoomAPI.Services
{
    public class GoogleCalendarService
    {
        // _scopes define API permission needs, CalendarService.Scope.Calendar gives full access to read/write events.
        private readonly string[] _scopes = { CalendarService.Scope.Calendar };
        private readonly string _appName = "Meeting Room Booking System API";

        public CalendarService GetCalendarService()
        {
            //Load service account JSON
            var credentialJson = File.ReadAllText("prefab-mile-475104-u3-a2f69ba98230.json");

            // Create ServiceAccountCredential using CredentialFactory
            var credential = Google.Apis.Auth.OAuth2.ServiceAccountCredential
                .FromServiceAccountData(new MemoryStream(System.Text.Encoding.UTF8.GetBytes(credentialJson)))
                .ToGoogleCredential()
                .CreateScoped(_scopes);

            //Initialize CalendarService
            return new CalendarService(new BaseClientService.Initializer
            {
                HttpClientInitializer = credential,
                ApplicationName = _appName
            });
        }
    }
}