using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Application.Features.Rentals.Commands.ActivateRental
{
    public record ActivateRentalRequest([Required] Guid RentalId);
}
