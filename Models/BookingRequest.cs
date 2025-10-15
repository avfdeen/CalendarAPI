namespace MeetingRoomAPI.Models
{
    public class BookingRequest
    {
        public string Summary { get; set; } = default!;
        public string Description { get; set; } = default!;
        public DateTime Start { get; set; }
        public DateTime End { get; set; }
        public string BookedBy { get; set; } = default!;
        public string CalendarId { get; set; } = "primary"; // can be a specific room calendar
    }
}