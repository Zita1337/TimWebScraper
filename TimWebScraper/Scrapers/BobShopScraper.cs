using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using TimWebScraper.StaticTypes;
using static System.Windows.Forms.Design.AxImporter;

namespace TimWebScraper.Scrapers {
    internal class BobShopScraper : Scraper {
        public BobShopScraper() {
        }

        public override async Task<List<String>> StartScraping() {
            Console.WriteLine("Starting the BobShop web scraping process...");

            using var playwright = await Playwright.CreateAsync();
            await using var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions {
                Headless = false
            });
            var page = await browser.NewPageAsync();
            Console.WriteLine("loading page");
            await page.GotoAsync("https://www.bobshop.co.za", new PageGotoOptions {
                Timeout = 1000000
            });

            page = await getRidOfPopUps(page);

            enterFilters(page);
            var searchBar = page.GetByRole(AriaRole.Banner).Locator(BobShopStaticType.locatorSearchBar);
            await searchBar.ClickAsync();

            var inputField = searchField();
            Console.WriteLine("looking up " + inputField);
            await searchBar.FillAsync(inputField);
            
            await page.Locator(BobShopStaticType.locatorSearchButton).ClickAsync();
            await page.WaitForLoadStateAsync(LoadState.Load, new PageWaitForLoadStateOptions { 
                Timeout = 1000000 
            });

            List<string> scrapeResultsList = new List<string>();
            int searchDepthLimit = 6;
            
            var totalPages = await page.Locator(BobShopStaticType.locatorTotalPagesBar).Locator(BobShopStaticType.locatorSearchDept).AllAsync();
            //var totalPages = await page.Locator(BobShopStaticType.locatorSearchDept).AllAsync();
            int searchDepth = 0;

            foreach (var item in totalPages) {
                MessageBox.Show(await item.InnerTextAsync());
            }

            MessageBox.Show($"totalPages count: {totalPages.Count}");

            if (totalPages.Count > 0) {
                if (searchDepthLimit < int.Parse(await totalPages.Last().InnerTextAsync())) {
                    searchDepth = searchDepthLimit;
                } else {
                    searchDepth = int.Parse(await totalPages.Last().InnerTextAsync());
                }
            }
               

            MessageBox.Show($"Total pages to scrape: {searchDepth}");

            for (int i = 0; i < searchDepth; i++) {
                scrapeResultsList.AddRange(await scrapeResults(page));
                if (i + 1 < searchDepth) {
                    var nextPageElement = page.Locator($"{BobShopStaticType.locatorSearchDept}:has-text('{i + 2}')").First.Locator("a");
                    string targetUrl = nextPageElement.GetAttributeAsync("href").Result;

                    if (targetUrl != null) {
                        await page.GotoAsync(targetUrl, new PageGotoOptions {
                            Timeout = 1000000
                        });
                    } else {
                        MessageBox.Show("targeturl was empty breaking loop");
                        break;
                    }

                    await page.WaitForLoadStateAsync(LoadState.Load);
                }
            }

            return scrapeResultsList;
        }

        public override async Task<Microsoft.Playwright.IPage> getRidOfPopUps(Microsoft.Playwright.IPage page) {
            if (page.Locator(BobShopStaticType.locatorNewsLetterPopup) != null) {
                if (page.Locator(BobShopStaticType.locatorNewsLetterPopup).GetByRole(AriaRole.Button, new() { Name = BobShopStaticType.locatorCloseButtonName }) != null
                    && await page.Locator(BobShopStaticType.locatorNewsLetterPopup).GetByRole(AriaRole.Button, new() { Name = BobShopStaticType.locatorCloseButtonName }).IsVisibleAsync()) {
                    await page.Locator(BobShopStaticType.locatorNewsLetterPopup).GetByRole(AriaRole.Button, new() { Name = BobShopStaticType.locatorCloseButtonName }).ClickAsync();
                }
            }

            await page.WaitForTimeoutAsync(500);

            if (page.Locator(BobShopStaticType.locatorNotificationPopup) != null) {
                if (page.Locator(BobShopStaticType.locatorNotificationPopup).GetByRole(AriaRole.Button, new() { Name = BobShopStaticType.locatorCloseButtonName }) != null
                    && await page.Locator(BobShopStaticType.locatorNotificationPopup).GetByRole(AriaRole.Button, new() { Name = BobShopStaticType.locatorCloseButtonName }).IsVisibleAsync()) {
                    await page.Locator(BobShopStaticType.locatorNotificationPopup).GetByRole(AriaRole.Button, new() { Name = BobShopStaticType.locatorCloseButtonName }).ClickAsync();
                }
            }

            await page.WaitForTimeoutAsync(500);
            return page;
        }
        public override void enterFilters(Microsoft.Playwright.IPage page) {

        }
        public override async Task<List<String>> scrapeResults(Microsoft.Playwright.IPage page) {
            var allResults = await page.Locator(BobShopStaticType.locatorSearchResults).AllAsync();

            MessageBox.Show($"{allResults.Count} results found");

            List<String> productsList = new List<String>();
            foreach (var result in allResults) {
                await result.ScrollIntoViewIfNeededAsync();
                await page.WaitForTimeoutAsync(500);


                var name = await result.Locator(BobShopStaticType.locatorProductName).InnerTextAsync();
                var seller = await result.Locator(BobShopStaticType.locatorSellerName).InnerTextAsync();

                var response = $"Product: {name} sold by: {seller}";
                productsList.Add(response);
            }

            String output = "";
            foreach (var product in productsList) {
                output = output + product + "\n";
            }

            MessageBox.Show(output);

            return productsList;
        }
    }
}
