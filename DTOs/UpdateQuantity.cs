using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace GlobalExHandlerWebAPI.DTOs
{
    public class UpdateSlotQuantity
    {
        [Range(0, 1000, ErrorMessage = "Slot quantity must be between 0 and 1000.")]
        [Description("The new quantity of available slots for the certification. Must be a non-negative integer.")]
        public int NewQuantity { get; set; }
    }
}
