namespace ZodiacUI
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnLoadSigns = new Button();
            txtDetails = new RichTextBox();
            cmbZodiacs = new ComboBox();
            tbp = new RichTextBox();
            SuspendLayout();
            // 
            // btnLoadSigns
            // 
            btnLoadSigns.Location = new Point(222, 123);
            btnLoadSigns.Name = "btnLoadSigns";
            btnLoadSigns.Size = new Size(94, 29);
            btnLoadSigns.TabIndex = 1;
            btnLoadSigns.Text = "load";
            btnLoadSigns.UseVisualStyleBackColor = true;
            btnLoadSigns.Click += btnLoadSigns_Click;
            // 
            // txtDetails
            // 
            txtDetails.Location = new Point(333, 22);
            txtDetails.Name = "txtDetails";
            txtDetails.ReadOnly = true;
            txtDetails.ScrollBars = RichTextBoxScrollBars.ForcedVertical;
            txtDetails.Size = new Size(597, 464);
            txtDetails.TabIndex = 2;
            txtDetails.Text = "";
            // 
            // cmbZodiacs
            // 
            cmbZodiacs.FormattingEnabled = true;
            cmbZodiacs.Location = new Point(45, 80);
            cmbZodiacs.Name = "cmbZodiacs";
            cmbZodiacs.Size = new Size(271, 28);
            cmbZodiacs.TabIndex = 3;
            cmbZodiacs.SelectedIndexChanged += cmbZodiacs_SelectedIndexChanged;
            // 
            // tbp
            // 
            tbp.Location = new Point(17, 195);
            tbp.Name = "tbp";
            tbp.ReadOnly = true;
            tbp.Size = new Size(301, 286);
            tbp.TabIndex = 4;
            tbp.Text = "";
            tbp.TextChanged += tbp_TextChanged;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(942, 512);
            Controls.Add(tbp);
            Controls.Add(cmbZodiacs);
            Controls.Add(txtDetails);
            Controls.Add(btnLoadSigns);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
        }

        #endregion

        private CheckedListBox lstZodiacs;
        private Button btnLoadSigns;
        private RichTextBox txtDetails;
        private ComboBox cmbZodiacs;
        private RichTextBox tbp;
    }
}
