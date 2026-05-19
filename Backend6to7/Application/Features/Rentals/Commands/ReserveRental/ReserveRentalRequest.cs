using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Application.Features.Rentals.Commands.ReserveRental
{
    public record ReserveRentalRequest(
        [Required] Guid ScooterId,
        [Required] Guid UserId,
        [Required] DateOnly StartDate,
        [Required] DateOnly EndDate);
}
