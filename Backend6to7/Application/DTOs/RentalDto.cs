using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs
{
    public class RentalDto
    {
        public Guid Id { get; set; }
        public Guid ScooterId { get; set; }
        public Guid UserId { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public decimal TotalPrice { get; set; }
        public decimal DepositAmount { get; set; }
        public RentalStatus Status { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime? ReturnedOn { get; set; }
        public DateTime? CancelledOn { get; set; }
    }
}

