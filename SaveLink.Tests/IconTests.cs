using System.Drawing;
using SaveLink.Services;

namespace SaveLink.Tests;

public sealed class IconTests : IDisposable
{
    private readonly TempFolder _temp = new();
    public void Dispose() => _temp.Dispose();

    private static int[] FrameSizes(byte[] ico) => Enumerable.Range(0, BitConverter.ToUInt16(ico, 4))
        .Select(i => ico[6 + 16 * i] == 0 ? 256 : ico[6 + 16 * i]).ToArray();

    [Fact]
    public void An_icon_file_has_all_sizes_and_can_be_read_again()
    {
        using var tile = IconTools.CreateFallback("www.example.com");
        var path = IconTools.SaveIco(tile, _temp.Path, "example.com");
        var bytes = File.ReadAllBytes(path);
        Assert.Equal([16, 32, 48, 64, 128, 256], FrameSizes(bytes));

        using var decoded = IconTools.TryDecode(bytes);
        Assert.Equal(new Size(256, 256), decoded!.Size);
        Assert.Equal(0, decoded.GetPixel(0, 0).A);            // rounded corner
        Assert.Equal(255, decoded.GetPixel(128, 20).A);
    }

    [Fact]
    public void Small_images_are_not_blown_up()
    {
        using var small = new Bitmap(32, 32);
        IconTools.WriteIco(small, _temp.File("s.ico"));
        Assert.Equal([16, 32, 48], FrameSizes(File.ReadAllBytes(_temp.File("s.ico"))));
    }

    [Fact]
    public void Different_icons_for_one_site_get_different_files()
    {
        using var a = IconTools.CreateFallback("a.example");
        using var b = IconTools.CreateFallback("b.example");
        Assert.NotEqual(IconTools.SaveIco(a, _temp.Path, "x"), IconTools.SaveIco(b, _temp.Path, "x"));
        Assert.Equal(IconTools.SaveIco(a, _temp.Path, "x"), IconTools.SaveIco(a, _temp.Path, "x"));
    }

    [Fact]
    public void A_wide_image_is_centred_without_being_stretched()
    {
        using var wide = new Bitmap(100, 50);
        using (var g = Graphics.FromImage(wide)) g.Clear(Color.Red);
        using var icon = IconTools.Render(wide, 64);
        Assert.Equal(0, icon.GetPixel(32, 4).A);
        Assert.Equal(Color.Red.ToArgb(), icon.GetPixel(32, 32).ToArgb());
    }

    [Fact]
    public void Damaged_images_give_nothing()
    {
        Assert.Null(IconTools.TryDecode([]));
        Assert.Null(IconTools.TryDecode("<svg xmlns='http://www.w3.org/2000/svg'/>"u8.ToArray()));
        Assert.Null(IconTools.TryDecode([0, 0, 1, 0, 5, 0, .. new byte[40]]));
    }
}
