using System.Text;
using System.Windows.Forms;
using SaveLink.Services;

namespace SaveLink.Tests;

public sealed class UrlAndFileNameTests : IDisposable
{
    private readonly TempFolder _temp = new();
    public void Dispose() => _temp.Dispose();

    [Theory]
    [InlineData("example.com", "https://example.com/")]
    [InlineData("  <https://example.com/a b>  ", "https://example.com/a%20b")]
    [InlineData("\"http://example.com\"", "http://example.com/")]
    [InlineData("\r\nexample.com/x\r\nmore text", "https://example.com/x")]
    public void Pasted_text_becomes_an_address(string input, string expected)
    {
        Assert.True(UrlHelper.TryNormalize(input, out var uri));
        Assert.Equal(expected, uri.AbsoluteUri);
    }

    [Theory]
    [InlineData(null)]
    [InlineData(" \r\n ")]
    [InlineData("hello")]
    [InlineData("see example.com")]
    [InlineData("ftp://example.com")]
    [InlineData("file:///C:/Windows")]
    [InlineData("javascript://example.com/%0aalert(1)")]
    public void Anything_else_is_refused(string? input) => Assert.False(UrlHelper.TryNormalize(input, out _));

    [Theory]
    [InlineData("News: a/b? \"c\"", "News ab c")]
    [InlineData("Ends with dots... ", "Ends with dots")]
    [InlineData("con", "con_")]
    [InlineData("???", "Website")]
    [InlineData(null, "Website")]
    public void File_names_are_made_safe(string? name, string expected) => Assert.Equal(expected, FileNames.Sanitize(name));

    [Fact]
    public void Long_names_are_cut() => Assert.Equal(80, FileNames.Sanitize(new string('x', 200)).Length);

    [Fact]
    public void An_existing_file_is_never_reused()
    {
        File.WriteAllText(_temp.File("a.url"), "");
        File.WriteAllText(_temp.File("a (2).url"), "");
        Assert.Equal(_temp.File("a (3).url"), FileNames.Unique(_temp.Path, "a", ".url"));
    }

    [Fact]
    public void A_url_shortcut_holds_the_address_and_icon()
    {
        var url = new Uri("https://example.com/a?b=1");
        var first = ShortcutService.CreateUrlFile(url, "My: page", _temp.Path, @"C:\i.ico");
        Assert.Equal(_temp.File("My page.url"), first);
        Assert.Equal(["[InternetShortcut]", "URL=https://example.com/a?b=1", "IconIndex=0", @"IconFile=C:\i.ico"], File.ReadAllLines(first));

        var second = ShortcutService.CreateUrlFile(url, "My: page", _temp.Path, null);
        Assert.NotEqual(first, second);
        Assert.DoesNotContain("Icon", File.ReadAllText(second));
    }

    [Fact]
    public void Dropped_links_files_and_text_are_understood()
    {
        var link = new DataObject();
        link.SetData("UniformResourceLocatorW", new MemoryStream(Encoding.Unicode.GetBytes("https://a.example/\0")));
        Assert.True(UrlHelper.HasUrlData(link));
        Assert.Equal("https://a.example/", UrlHelper.ExtractUrl(link));

        var file = ShortcutService.CreateUrlFile(new Uri("https://b.example/"), "b", _temp.Path, null);
        var drop = new DataObject(DataFormats.FileDrop, new[] { _temp.File("x.txt"), file });
        Assert.Equal("https://b.example/", UrlHelper.ExtractUrl(drop));

        Assert.Equal("c.example", UrlHelper.ExtractUrl(new DataObject(DataFormats.UnicodeText, "c.example")));
        Assert.Null(UrlHelper.ExtractUrl(new DataObject()));
        Assert.False(UrlHelper.HasUrlData(new DataObject(DataFormats.FileDrop, new[] { "x.txt" })));
    }

    [Fact]
    public void Saved_settings_come_back_and_a_damaged_file_gives_the_defaults()
    {
        var file = _temp.File(@"new\settings.json");
        new AppSettings { IconFolder = @"D:\icons", AppWindow = true }.Save(file);
        var loaded = AppSettings.Load(file);
        Assert.Equal((@"D:\icons", true, null), (loaded.EffectiveIconFolder, loaded.AppWindow, loaded.BrowserExe));

        File.WriteAllText(file, "{ not json");
        Assert.Equal(AppSettings.DefaultIconFolder, AppSettings.Load(file).EffectiveIconFolder);
    }
}
