using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentValidation;
using Library.Application.DTOs.Books;

namespace Library.Application.Validators
{
    public class CreateBookValidator : AbstractValidator<CreateBookDto>
    {
        public CreateBookValidator()
        {
            RuleFor(b => b.Title)
                .NotEmpty().MaximumLength(500);
            RuleFor(b => b.ISBN)
                .NotEmpty().MaximumLength(20);
            RuleFor(b => b.PublicationYear)
                .InclusiveBetween(1450, DateTime.UtcNow.Year)
                .When(b => b.PublicationYear.HasValue);
        }
    }

    public class UpdateBookValidator : AbstractValidator<UpdateBookDto>
    {
        public UpdateBookValidator()
        {
            Include(new CreateBookValidator());
            RuleFor(b => b.Id).NotEmpty();
        }
    }
}

