using Google.Apis.Calendar.v3;
using Google.Apis.Calendar.v3.Data;
using Microsoft.AspNetCore.Mvc;
using MeetingRoomAPI.Services;
using MeetingRoomAPI.Models;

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
        public async Task<IActionResult> GetUpcomingEvents()
        {
            var service = await _calendarService.GetCalendarServiceAsync();

            var request = service.Events.List("primary");
            request.TimeMinDateTimeOffset = DateTime.Now;
            request.ShowDeleted = false;
            request.SingleEvents = true;
            request.MaxResults = 10;
            request.OrderBy = EventsResource.ListRequest.OrderByEnum.StartTime;

            var events = await request.ExecuteAsync();
            return Ok(events.Items);
        }

        [HttpPost("book")]
        public async Task<IActionResult> BookRoom([FromBody] BookingRequest requestBody)
        {
            var service = await _calendarService.GetCalendarServiceAsync();

            var eventsRequest = service.Events.List(requestBody.CalendarId);
            eventsRequest.TimeMinDateTimeOffset = requestBody.Start;
            eventsRequest.TimeMaxDateTimeOffset = requestBody.End;
            eventsRequest.ShowDeleted = false;
            eventsRequest.SingleEvents = true;

            var existingEvents = await eventsRequest.ExecuteAsync();

            if (existingEvents.Items != null && existingEvents.Items.Any())
            {
                return Conflict(new
                {
                    message = "Room is already booked during this timeslot.",
                    conflicts = existingEvents.Items.Select(e => new
                    {
                        e.Summary,
                        Start = e.Start.DateTimeDateTimeOffset,
                        End = e.End.DateTimeDateTimeOffset
                    })
                });
            }

            var newEvent = new Event
            {
                Summary = requestBody.Summary,
                Description = requestBody.Description,
                Start = new EventDateTime
                {
                    DateTimeDateTimeOffset = requestBody.Start,
                    TimeZone = "Asia/Jakarta"
                },
                End = new EventDateTime
                {
                    DateTimeDateTimeOffset = requestBody.End,
                    TimeZone = "Asia/Jakarta"
                }
            };

            var insertRequest = service.Events.Insert(newEvent, requestBody.CalendarId);
            var createdEvent = await insertRequest.ExecuteAsync();

            return Ok(new
            {
                message = "Booking created successfully",
                id = createdEvent.Id,
                summary = createdEvent.Summary,
                start = createdEvent.Start.DateTimeDateTimeOffset,
                end = createdEvent.End.DateTimeDateTimeOffset
            });
        }
    }
}