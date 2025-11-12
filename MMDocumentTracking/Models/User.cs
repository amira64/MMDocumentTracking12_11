using System.ComponentModel.DataAnnotations;

namespace MMDocumentTracking.Models
{
    
        public class User
        {
            public int Id { get; set; }

            [Required]
            public string Username { get; set; }

            [Required]
            [DataType(DataType.Password)]
            public string PasswordHash { get; set; }

            [EmailAddress]
            public string Email { get; set; }

            public string Role { get; set; }

            public DateTime CreatedAt { get; set; } = DateTime.Now;

            // ✅ جديد
            [Required(ErrorMessage = "يرجى اختيار المؤسسة")]
            public string Institution { get; set; }

            [Required(ErrorMessage = "يرجى اختيار الدائرة")]
            public string Department { get; set; }
        public ICollection<Comments> Comments { get; set; }
    }
    }
