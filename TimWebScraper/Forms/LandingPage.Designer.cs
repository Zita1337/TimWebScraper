namespace TimWebScraper.Forms {
    partial class LandingPage {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing) {
            if (disposing && (components != null)) {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent() {
            btnScrape = new Button();
            rTxtBxResults = new RichTextBox();
            SuspendLayout();
            // 
            // btnScrape
            // 
            btnScrape.Location = new Point(348, 104);
            btnScrape.Name = "btnScrape";
            btnScrape.Size = new Size(94, 29);
            btnScrape.TabIndex = 0;
            btnScrape.Text = "scrape";
            btnScrape.UseVisualStyleBackColor = true;
            btnScrape.Click += btnScrape_Click;
            // 
            // rTxtBxResults
            // 
            rTxtBxResults.Location = new Point(95, 153);
            rTxtBxResults.Name = "rTxtBxResults";
            rTxtBxResults.Size = new Size(584, 263);
            rTxtBxResults.TabIndex = 1;
            rTxtBxResults.Text = "";
            // 
            // LandingPage
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(rTxtBxResults);
            Controls.Add(btnScrape);
            Name = "LandingPage";
            Text = "LandingPage";
            ResumeLayout(false);
        }

        #endregion

        private Button btnScrape;
        private RichTextBox rTxtBxResults;
    }
}