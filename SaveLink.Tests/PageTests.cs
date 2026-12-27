using SaveLink.Services;

namespace SaveLink.Tests;

public class PageTests
{
    private static readonly Uri Page = new("https://example.com/news/today");

    private static string[] Icons(string html) =>
        FaviconService.FindIconLinks(html, Page).OrderByDescending(c => c.Score).Select(c => c.Url?.AbsoluteUri ?? "").ToArray();

    [Theory]
    [InlineData("<title>\n  Tom &amp; Jerry\n  online </title>", "Tom & Jerry online")]
    [InlineData("<TITLE lang=en>x</TITLE>", "x")]
    [InlineData("<title> </title>", null)]
    [InlineData("<p>none</p>", null)]
    public void The_title_is_cleaned_up(string html, string? title) => Assert.Equal(title, FaviconService.ExtractTitle(html));

    [Fact]
    public void The_largest_icon_comes_first() => Assert.Equal(
        ["https://example.com/big.png", "https://example.com/apple.png", "https://cdn.example/f.ico", "https://example.com/news/small.png"],
        Icons("""
            <link rel="icon" sizes="16x16 32x32" href="small.png">
            <link rel='shortcut icon' href='//cdn.example/f.ico'>
            <link rel=apple-touch-icon href=/apple.png>
            <link rel="icon" sizes="192x192" href="/big.png">
            """));

    [Fact]
    public void Links_that_are_not_usable_icons_are_skipped() => Assert.Empty(Icons("""
        <link rel="stylesheet" href="a.css"> <link rel="mask-icon" href="m.png"> <link rel="icon">
        <link rel="icon" href="a.svg"> <link rel="icon" type="image/svg+xml" href="b"> <link rel="icon" href="file:///C:/x.png">
        <link rel="icon" href="data:image/svg+xml;base64,AAAA"> <link rel="icon" href="data:image/png;base64,***">
        """));

    [Fact]
    public void An_icon_inside_the_page_is_decoded() =>
        Assert.Equal([1, 2, 3], Assert.Single(FaviconService.FindIconLinks("""<link rel="icon" href="data:image/png;base64,AQID">""", Page)).Data!);

    [Fact]
    public void The_browser_is_found_in_an_open_command()
    {
        var exe = Path.Combine(Environment.SystemDirectory, "notepad.exe");
        Assert.Equal(exe, BrowserService.ExeFromCommand($"\"{exe}\" -- \"%1\""), ignoreCase: true);
        Assert.Equal(exe, BrowserService.ExeFromCommand($"{exe} %1"), ignoreCase: true);
        Assert.Null(BrowserService.ExeFromCommand(@"C:\no such folder\b.exe"));
        Assert.Null(BrowserService.ExeFromCommand(" "));
    }

    [Fact]
    public void A_browser_that_is_gone_becomes_the_default_browser()
    {
        var edge = new BrowserInfo("Edge", @"C:\msedge.exe");
        var list = BrowserChoice.List(edge, [edge, new("Firefox", @"C:\firefox.exe")]);
        Assert.Equal(["Default browser (Edge)", "Edge", "Firefox"], list.Select(c => c.ToString()));
        Assert.Equal(2, BrowserChoice.IndexOf(list, @"c:\FIREFOX.exe"));
        Assert.Equal(0, BrowserChoice.IndexOf(list, @"C:\gone.exe"));
        Assert.True(edge.SupportsAppWindow);
        Assert.False(list[2].Browser!.SupportsAppWindow);
    }

    [Fact]
    public void Help_text_becomes_rtf_with_special_characters_escaped()
    {
        var rtf = HelpPage.ToRtf("# Title\n\nLead\n\n1. First\n   goes on\n\n- **bold** `x{y}` å");
        Assert.StartsWith(@"{\rtf1", rtf);
        Assert.Contains(@"1.\tab First goes on", rtf);
        Assert.Contains(@"{\f1 bold}", rtf);
        Assert.Contains(@"x\{y\}", rtf);
        Assert.Contains(@"\u229?", rtf);
        Assert.DoesNotContain("å", rtf);
    }
}
