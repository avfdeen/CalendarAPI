using System.Threading.Tasks;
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

        public async Task<CalendarService> GetCalendarServiceAsync()
        {
            GoogleCredential credential = await GoogleCredential
                .GetApplicationDefaultAsync()
                .ConfigureAwait(false);

            //Initialize CalendarService
            return new CalendarService(new BaseClientService.Initializer
            {
                HttpClientInitializer = credential,
                ApplicationName = _appName
            });
        }
    }
}