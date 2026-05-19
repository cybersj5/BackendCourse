using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Rentals.Commands.ActivateRental
{
    public record ActivateRentalCommand(Guid RentalId);

}
