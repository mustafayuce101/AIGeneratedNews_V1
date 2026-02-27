using FluentValidation;
using NewsPlatform.Application.DTOs.Article;

namespace NewsPlatform.Application.Validators;

public class CreateArticleValidator : AbstractValidator<CreateArticleRequest>
{
    public CreateArticleValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Title is required.")
            .MaximumLength(200).WithMessage("Title must not exceed 200 characters.");

        RuleFor(x => x.Slug)
            .NotEmpty().WithMessage("Slug is required.")
            .Matches(@"^[a-z0-9]+(?:-[a-z0-9]+)*$").WithMessage("Slug must be lowercase, alphanumeric with hyphens.");

        RuleFor(x => x.CategoryId)
            .NotEmpty().WithMessage("Category is required.");

        RuleFor(x => x.MetaDescription)
            .MaximumLength(160).WithMessage("Meta description must not exceed 160 characters.")
            .When(x => x.MetaDescription != null);

        RuleFor(x => x.MetaTitle)
            .MaximumLength(70).WithMessage("Meta title must not exceed 70 characters.")
            .When(x => x.MetaTitle != null);
    }
}
