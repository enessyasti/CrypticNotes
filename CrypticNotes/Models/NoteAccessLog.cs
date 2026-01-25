using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SecureNotePlatform.Models
{
    public class NoteAccessLog
    {
        [Key]
        public int Id { get; set; }

        public int NoteId { get; set; }

        [ForeignKey("NoteId")]
        public Note Note { get; set; }

        public DateTime AccessTime { get; set; } = DateTime.UtcNow;

        public bool IsSuccess { get; set; }

        public string IpAddress { get; set; }
    }
}