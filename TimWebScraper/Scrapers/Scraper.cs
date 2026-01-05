using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.VisualBasic;

namespace TimWebScraper.Scrapers {
    internal class Scraper {
        public Scraper() { }
        public virtual async Task<List<String>> StartScraping() {
            Console.WriteLine("Starting the web scraping process...");
            // Implementation of web scraping logic goes here
            return new List<String>();
        }
        public virtual String searchField() {
            var title = "Search box";
            var message = "Enter your search term";
            var defaultResponse = "";

            return Interaction.InputBox(message, title, defaultResponse);
        }
        public virtual async Task<List<String>> scrapeResults(Microsoft.Playwright.IPage page) {
            return new List<String>();
        }

        public virtual void enterFilters(Microsoft.Playwright.IPage page) {
        }

        public virtual void enterFilters() {

        }

        public virtual async Task<Microsoft.Playwright.IPage> getRidOfPopUps(Microsoft.Playwright.IPage page) {
            return page;
        }
    }
}
