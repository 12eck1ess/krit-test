using Microsoft.VisualBasic;
using System.ComponentModel.DataAnnotations;

namespace Krit_Web_Application.Models
{
    public class Krit
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime Date { get; set; }

        [Required]
        public string Content { get; set; }
    }
}
