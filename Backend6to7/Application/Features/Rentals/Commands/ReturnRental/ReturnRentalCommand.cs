using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Rentals.Commands.ReturnRental
{
    public record ReturnRentalCommand(Guid RentalId);
}
