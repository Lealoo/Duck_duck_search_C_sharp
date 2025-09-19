using System.Text.RegularExpressions;
using Microsoft.Playwright;
using Microsoft.Playwright.Xunit;

namespace Duck_duck_search_C_sharp;


public class Tests : PageTest
{
    [Fact]
    
    public async Task DuckDuckSearch()
    {
        await Page.GotoAsync("https://duckduckgo.com/");

        ILocator SearchField = Page.Locator("[id='searchbox_input']");
        ILocator SearchIcon = Page.Locator("[aria-label='Search']");
        

        await Expect(Page).ToHaveTitleAsync(new Regex("DuckDuckGo"));

        await SearchField.ClickAsync();
        await SearchField.FillAsync("playwright documentation c#");
        await SearchIcon.ClickAsync();

        try
        {
            await Page.GetByText("sweet potatoes").ClickAsync();
        }
        catch (Exception ex) 
        {
            Console.WriteLine("Did not find sweet potatoes :(");
            Console.WriteLine(ex.Message);
        }
        finally
        {
            await Page.GetByText("Installation | Playwright .NET").ClickAsync();
        }

        await Expect(Page.GetByText("Playwright for .NET")).ToBeVisibleAsync();

        Thread.Sleep(8000);

        

    }

}