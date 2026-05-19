using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Rentals.Commands.ReserveRental
{
    public record ReserveRentalCommand(
        Guid ScooterId, 
        Guid UserId, 
        DateOnly StartDate, 
        DateOnly EndDate);
}
