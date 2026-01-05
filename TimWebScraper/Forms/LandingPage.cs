using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TimWebScraper.Scrapers;

namespace TimWebScraper.Forms {
    public partial class LandingPage : Form {
        public LandingPage() {
            InitializeComponent();
        }

        private async void btnScrape_Click(object sender, EventArgs e) {
            rTxtBxResults.Text = "starting scraper";
            
            BobShopScraper bobShopScraper = new BobShopScraper();
            List<String> searchResultList = await bobShopScraper.StartScraping();

            rTxtBxResults.Text = "";
            foreach (var result in searchResultList) {
                rTxtBxResults.AppendText($"{result}\n");
            }
            
        }
    }
}
