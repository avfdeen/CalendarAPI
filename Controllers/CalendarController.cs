using Google.Apis.Calendar.v3;
using Google.Apis.Calendar.v3.Data;
using Microsoft.AspNetCore.Mvc;
using MeetingRoomAPI.Services;

namespace MeetingRoomAPI.Controllers
{ 
    [ApiController]
    [Route("api/calendar")]
    public class CalendarController : ControllerBase
    {
        private readonly GoogleCalendarService _calendarService;

        public CalendarController(GoogleCalendarService calendarService)
        {
            _calendarService = calendarService;
        }

        [HttpGet("events")]
        public IActionResult GetUpcomingEvents()
        {
            var service = _calendarService.GetCalendarService();

            var request = service.Events.List("primary");
            request.TimeMinDateTimeOffset = DateTime.Now;
            request.ShowDeleted = false;
            request.SingleEvents = true;
            request.MaxResults = 10;
            request.OrderBy = EventsResource.ListRequest.OrderByEnum.StartTime;

            var events = request.Execute();
            return Ok(events.Items);
        }

        public IActionResult BookRoom()
        {
            var service = _calendarService.GetCalendarService();

            var newEvent = new Event
            {
                Summary = "Project Meeting",
                Location = "Meeting Room A",
                Description = "Sprint planning session",
                Start = new EventDateTime
                {
                    DateTimeDateTimeOffset = DateTime.Now.AddHours(1),
                    TimeZone = "Asia/Jakarta"
                },
                End = new EventDateTime
                {
                    DateTimeDateTimeOffset = DateTime.Now.AddHours(2),
                    TimeZone = "Asia/Jakarta"
                }
            };

            var insert = service.Events.Insert(newEvent, "primary");
            var created = insert.Execute();

            return Ok(new { message = "Booking created", id = created.Id });
        }
    }
}