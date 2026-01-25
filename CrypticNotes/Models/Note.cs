using System;
using System.ComponentModel.DataAnnotations;

namespace SecureNotePlatform.Models
{
    public class Note
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string OwnerId { get; set; }

        [Required]
        public string EncryptedContent { get; set; }

        [Required]
        public string PasswordHash { get; set; }

        [Required]
        public string InitializationVector { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? ExpirationDate { get; set; }
        public bool DeleteAfterRead { get; set; } = false;
    }
}