using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Application.Features.Rentals.Commands.CancelRental
{
    public record CancelRentalRequest([Required] Guid RentalId);
}
