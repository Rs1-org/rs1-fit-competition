using Competition.Application.Helpers;
using FluentValidation;
using Microsoft.AspNetCore.Http;

namespace Competition.Application.Common.Validation;

/// <summary>
/// Shared image rule for every upload (gallery, country flag, stadium picture).
/// Wraps <see cref="GalleryRules.EnsurePicture"/> so size, magic bytes and declared type are checked in one place.
/// </summary>
public static class PictureRules
{
    /// <param name="required">When false, a missing picture passes (flag and stadium picture are optional).</param>
    public static IRuleBuilderOptionsConditions<T, IFormFile?> MustBeValidPicture<T>(
        this IRuleBuilder<T, IFormFile?> rule, bool required = false) =>
        rule.Custom((file, context) =>
        {
            if (file is null && !required)
                return;

            try
            {
                GalleryRules.EnsurePicture(file);
            }
            catch (ValidationException exception)
            {
                foreach (var failure in exception.Errors)
                    context.AddFailure(failure);
            }
        });
}
