using System;

namespace EcoLogist.Models
{
    public class Task
    {
        public int Id { get; set; }
        public string Address { get; set; }
        public DateTime Date { get; set; }
        public string Driver { get; set; }
        public string Status { get; set; }
        public string Notes { get; set; }
        public int FillPercentage { get; set; }
        public string Incident { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? CompletedDate { get; set; }
    }
}