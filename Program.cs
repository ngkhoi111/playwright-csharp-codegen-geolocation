using Microsoft.Playwright;
using System;
using System.Threading.Tasks;

using var playwright = await Playwright.CreateAsync();
await using var browser = await playwright.Chromium.LaunchAsync(new()
{
    Channel = "chrome",
    Headless = false,
});
var context = await browser.NewContextAsync(new()
{
    Geolocation = new()
    {
        Latitude = 37.819722m,
        Longitude = -122.478611m,
    },
    Permissions = new[] { "geolocation" },
});

var page = await context.NewPageAsync();
await page.GotoAsync("about:blank");
await page.CloseAsync();
