
using FluentValidation;
using UI.Contracts;

namespace UI.Validators
{
    public class CreateMovieRequestValidator : AbstractValidator<CreateMovieRequest>
    {
        public CreateMovieRequestValidator()
        {
            RuleFor(m => m.Name)
                .NotEmpty().WithMessage("Movie name is required.")
                .MaximumLength(100).WithMessage("Movie name cannot exceed 100 characters.");

            RuleFor(m => m.Description)
                .NotEmpty().WithMessage("Description is required.")
                .MaximumLength(2000).WithMessage("Description cannot exceed 2000 characters.");

            RuleFor(m => m.ReleaseYear)
                .GreaterThan(0).WithMessage("Release year must be greater than 0.")
                .LessThanOrEqualTo(DateTime.Now.Year + 1)
                .WithMessage("Release year cannot be more than one year in the future.");

            RuleFor(m => m.Genre)
                .NotEmpty().WithMessage("Genre is required.")
                .MaximumLength(50).WithMessage("Genre cannot exceed 50 characters.");

            RuleFor(m => m.Director)
                .NotEmpty().WithMessage("Director is required.")
                .MaximumLength(100).WithMessage("Director cannot exceed 100 characters.");

            RuleFor(m => m.Keyword)
                .NotEmpty().WithMessage("Keyword is required.")
                .MaximumLength(100).WithMessage("Keyword cannot exceed 100 characters.");

            RuleFor(m => m.Country)
                .NotEmpty().WithMessage("Country is required.")
                .MaximumLength(100).WithMessage("Country cannot exceed 100 characters.");

            RuleFor(m => m.PosterUrl)
                .MaximumLength(500).WithMessage("Poster URL cannot exceed 500 characters.")
                .Must(BeValidUrl).WithMessage("Poster URL must be a valid HTTP or HTTPS link.");

            RuleFor(m => m.MovieUrl)
                .MaximumLength(500).WithMessage("Movie URL cannot exceed 500 characters.")
                .Must(BeValidUrl).WithMessage("Movie URL must be a valid HTTP or HTTPS link.");
        }

        private bool BeValidUrl(string? url)
        {
            if (string.IsNullOrWhiteSpace(url))
                return true;

            return Uri.TryCreate(url, UriKind.Absolute, out var uri)
                && (uri.Scheme == Uri.UriSchemeHttp
                    || uri.Scheme == Uri.UriSchemeHttps);
        }
    }
}
