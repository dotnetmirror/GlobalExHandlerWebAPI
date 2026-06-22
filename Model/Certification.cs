using System.ComponentModel;

namespace GlobalExHandlerWebAPI.Model
{
    public class Certification
    {
        public int Id { get; set; }
        [Description("The name of the certification (e.g., 'Azure Fundamentals').")]
        public string Name { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public decimal Fee { get; set; }
        public int AvailableSlots { get; set; }
    }
}
