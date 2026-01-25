namespace SecureNotePlatform.Models
{
    public class DashboardViewModel
    {
        public int TotalNotes { get; set; }
        public int TotalAccessAttempts { get; set; }
        public int SuccessfulAccesses { get; set; }
        public int FailedAccesses { get; set; }
        public List<NoteStat> TopViewedNotes { get; set; }
    }

    public class NoteStat
    {
        public int NoteId { get; set; }
        public int AccessCount { get; set; }
    }
}