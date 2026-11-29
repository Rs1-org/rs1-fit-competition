namespace Competition.Application.Services;

public static class ImageServiceExtensions
{
    /// <summary>
    /// Best-effort delete used for cleanup after a save: a failure only leaves an orphaned file, so it never changes the outcome.
    /// CancellationToken.None on purpose: cleanup should still run when the request was cancelled mid-save.
    /// </summary>
    public static async Task TryDeleteImageAsync(this IImageService imageService, string? imageUrl)
    {
        if (string.IsNullOrEmpty(imageUrl))
            return;

        try
        {
            await imageService.DeleteImageAsync(imageUrl, CancellationToken.None);
        }
        catch (Exception)
        {
            // Swallowed on purpose, see summary.
        }
    }
}
