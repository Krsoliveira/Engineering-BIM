using System.IO;
using System.Windows.Media.Imaging;

namespace EngineeringBim.Revit.Host.Ribbon;

internal static class RibbonIcons
{
    internal const int LargeSize = 32;
    internal const int SmallSize = 16;

    // Os arquivos têm o dobro de pixels, a 192 dpi, para continuarem nítidos com o zoom do Windows.
    internal static BitmapSource Load(string button, bool dark, int size)
    {
        string resource = $"RibbonIcons.{button}-{(dark ? "dark" : "light")}-{size}.png";
        using var stream = typeof(RibbonIcons).Assembly.GetManifestResourceStream(resource)
            ?? throw new FileNotFoundException("Ícone ausente no plugin.", resource);
        var image = BitmapFrame.Create(stream, BitmapCreateOptions.None, BitmapCacheOption.OnLoad);
        image.Freeze();
        return image;
    }
}
