using FluentValidation;

namespace GICCinemas.Service.Queries.Book.CheckBooking
{
    public class CheckBookingQueryValidator : AbstractValidator<CheckBookingQuery>
    {
        public CheckBookingQueryValidator()
        {
            RuleFor(x => x.BookingId)
                .NotEmpty().WithMessage("BookingId is required.");
        }
    }
}
