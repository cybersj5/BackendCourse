using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Application.Features.Rentals.Commands.ReturnRental
{
    public record ReturnRentalRequest([Required] Guid RentalId);
}
