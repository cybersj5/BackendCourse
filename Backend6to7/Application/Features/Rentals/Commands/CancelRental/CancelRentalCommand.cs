using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Rentals.Commands.CancelRental
{
    public record CancelRentalCommand(Guid RentalId);
}
