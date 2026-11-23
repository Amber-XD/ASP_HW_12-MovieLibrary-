
using FluentValidation;
using UI.Contracts;

namespace UI.Validators
{
    public class UpdateMovieCommentRequestValidator : AbstractValidator<UpdateMovieCommentRequest>
    {
        public UpdateMovieCommentRequestValidator()
        {
            RuleFor(x => x.AuthorName)
                .NotEmpty().WithMessage("Author name is required.")
                .MaximumLength(100)
                .WithMessage("Author name cannot exceed 100 characters.");

            RuleFor(x => x.Text)
                .NotEmpty().WithMessage("Comment text is required.")
                .MaximumLength(2000)
                .WithMessage("Comment cannot exceed 2000 characters.");
        }
    }
}
