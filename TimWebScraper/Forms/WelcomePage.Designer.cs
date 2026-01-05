namespace TimWebScraper.Forms {
    partial class WelcomePage {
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
            btnWelcome = new Button();
            SuspendLayout();
            // 
            // btnWelcome
            // 
            btnWelcome.Location = new Point(306, 180);
            btnWelcome.Name = "btnWelcome";
            btnWelcome.Size = new Size(94, 29);
            btnWelcome.TabIndex = 0;
            btnWelcome.Text = "Welcome";
            btnWelcome.UseVisualStyleBackColor = true;
            btnWelcome.Click += btnWelcome_Click;
            // 
            // WelcomePage
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnWelcome);
            Name = "WelcomePage";
            Text = "WelcomePage";
            ResumeLayout(false);
        }

        #endregion

        private Button btnWelcome;
    }
}