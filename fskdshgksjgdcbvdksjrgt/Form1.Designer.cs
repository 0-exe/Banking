namespace fskdshgksjgdcbvdksjrgt
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        private Label lblKundeName;
        private Label lblIBAN;
        private ListBox lstProtokoll;
        private NumericUpDown numBetrag;
        private Button btnEinzahlung;
        private Button btnAbhebung;
        private GroupBox grpQuelle;
        private GroupBox grpZiel;
        private RadioButton rbQuelle1;
        private RadioButton rbQuelle2;
        private RadioButton rbQuelle3;
        private RadioButton rbZiel1;
        private RadioButton rbZiel2;
        private RadioButton rbZiel3;
        private Button btnUeberweisen;
        private PictureBox picPfeil;
        private PictureBox picLogo;
        private NumericUpDown numTransfer;
        private Label lblBob;
        private Label lblBobKontostand;
        private Label lblCharlie;
        private Label lblCharlieKontostand;
        private ListBox lstProtokollBob;
        private ListBox lstProtokollHans;
        private Button btnEinzahlenBob;
        private Button btnAbhebenBob;
        private Button btnEinzahlenCharlie;
        private Button btnAbhebenCharlie;
        private NumericUpDown numBetragBob;
        private NumericUpDown numBetragCharlie;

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
            lstProtokoll = new ListBox();
            lblKundeName = new Label();
            lblIBAN = new Label();
            btnEinzahlung = new Button();
            numBetrag = new NumericUpDown();
            btnAbhebung = new Button();
            grpQuelle = new GroupBox();
            rbQuelle3 = new RadioButton();
            rbQuelle2 = new RadioButton();
            rbQuelle1 = new RadioButton();
            grpZiel = new GroupBox();
            rbZiel3 = new RadioButton();
            rbZiel2 = new RadioButton();
            rbZiel1 = new RadioButton();
            btnUeberweisen = new Button();
            picPfeil = new PictureBox();
            picLogo = new PictureBox();
            numTransfer = new NumericUpDown();
            lblBob = new Label();
            lblBobKontostand = new Label();
            lblCharlie = new Label();
            lblCharlieKontostand = new Label();
            lstProtokollBob = new ListBox();
            lstProtokollHans = new ListBox();
            btnEinzahlenBob = new Button();
            btnAbhebenBob = new Button();
            btnEinzahlenCharlie = new Button();
            btnAbhebenCharlie = new Button();
            numBetragBob = new NumericUpDown();
            numBetragCharlie = new NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)numBetrag).BeginInit();
            grpQuelle.SuspendLayout();
            grpZiel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picPfeil).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numTransfer).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numBetragBob).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numBetragCharlie).BeginInit();
            SuspendLayout();
            // 
            // lstProtokoll
            // 
            lstProtokoll.Font = new Font("Segoe UI", 10F);
            lstProtokoll.FormattingEnabled = true;
            lstProtokoll.HorizontalScrollbar = true;
            lstProtokoll.Location = new Point(9, 242);
            lstProtokoll.Name = "lstProtokoll";
            lstProtokoll.Size = new Size(240, 191);
            lstProtokoll.TabIndex = 15;
            lstProtokoll.SelectedIndexChanged += lstProtokoll_SelectedIndexChanged;
            // 
            // lblKundeName
            // 
            lblKundeName.AutoSize = true;
            lblKundeName.Font = new Font("Segoe UI", 26F, FontStyle.Bold);
            lblKundeName.Location = new Point(9, 189);
            lblKundeName.Name = "lblKundeName";
            lblKundeName.Size = new Size(101, 47);
            lblKundeName.TabIndex = 8;
            lblKundeName.Text = "Alice";
            lblKundeName.Click += lblKundeName_Click;
            // 
            // lblIBAN
            // 
            lblIBAN.AutoSize = true;
            lblIBAN.Font = new Font("Segoe UI", 26F, FontStyle.Bold);
            lblIBAN.Location = new Point(139, 189);
            lblIBAN.Name = "lblIBAN";
            lblIBAN.Size = new Size(110, 47);
            lblIBAN.TabIndex = 9;
            lblIBAN.Text = "900 €";
            // 
            // btnEinzahlung
            // 
            btnEinzahlung.BackColor = Color.LightGreen;
            btnEinzahlung.FlatStyle = FlatStyle.Popup;
            btnEinzahlung.Font = new Font("Segoe UI", 11F);
            btnEinzahlung.Location = new Point(9, 445);
            btnEinzahlung.Name = "btnEinzahlung";
            btnEinzahlung.Size = new Size(101, 25);
            btnEinzahlung.TabIndex = 19;
            btnEinzahlung.Text = "Einzahlen";
            btnEinzahlung.UseVisualStyleBackColor = false;
            btnEinzahlung.Click += BtnEinzahlung_Click;
            // 
            // numBetrag
            // 
            numBetrag.Font = new Font("Segoe UI", 21F);
            numBetrag.Location = new Point(116, 451);
            numBetrag.Maximum = new decimal(new int[] { 999999, 0, 0, 0 });
            numBetrag.Name = "numBetrag";
            numBetrag.Size = new Size(133, 45);
            numBetrag.TabIndex = 20;
            numBetrag.TextAlign = HorizontalAlignment.Center;
            numBetrag.Value = new decimal(new int[] { 100, 0, 0, 0 });
            numBetrag.ValueChanged += numBetrag_ValueChanged;
            // 
            // btnAbhebung
            // 
            btnAbhebung.BackColor = Color.LightCoral;
            btnAbhebung.FlatStyle = FlatStyle.Popup;
            btnAbhebung.Font = new Font("Segoe UI", 11F);
            btnAbhebung.Location = new Point(9, 476);
            btnAbhebung.Name = "btnAbhebung";
            btnAbhebung.Size = new Size(101, 24);
            btnAbhebung.TabIndex = 21;
            btnAbhebung.Text = "Abheben";
            btnAbhebung.UseVisualStyleBackColor = false;
            btnAbhebung.Click += BtnAbhebung_Click;
            // 
            // grpQuelle
            // 
            grpQuelle.Controls.Add(rbQuelle3);
            grpQuelle.Controls.Add(rbQuelle2);
            grpQuelle.Controls.Add(rbQuelle1);
            grpQuelle.Location = new Point(9, 47);
            grpQuelle.Name = "grpQuelle";
            grpQuelle.Size = new Size(97, 100);
            grpQuelle.TabIndex = 0;
            grpQuelle.TabStop = false;
            grpQuelle.Text = "Quelle";
            // 
            // rbQuelle3
            // 
            rbQuelle3.AutoSize = true;
            rbQuelle3.Location = new Point(12, 74);
            rbQuelle3.Name = "rbQuelle3";
            rbQuelle3.Size = new Size(42, 19);
            rbQuelle3.TabIndex = 2;
            rbQuelle3.Text = "rb3";
            rbQuelle3.UseVisualStyleBackColor = true;
            // 
            // rbQuelle2
            // 
            rbQuelle2.AutoSize = true;
            rbQuelle2.Checked = true;
            rbQuelle2.Location = new Point(12, 49);
            rbQuelle2.Name = "rbQuelle2";
            rbQuelle2.Size = new Size(42, 19);
            rbQuelle2.TabIndex = 1;
            rbQuelle2.TabStop = true;
            rbQuelle2.Text = "rb2";
            rbQuelle2.UseVisualStyleBackColor = true;
            // 
            // rbQuelle1
            // 
            rbQuelle1.AutoSize = true;
            rbQuelle1.Location = new Point(12, 24);
            rbQuelle1.Name = "rbQuelle1";
            rbQuelle1.Size = new Size(42, 19);
            rbQuelle1.TabIndex = 0;
            rbQuelle1.Text = "rb1";
            rbQuelle1.UseVisualStyleBackColor = true;
            // 
            // grpZiel
            // 
            grpZiel.Controls.Add(rbZiel3);
            grpZiel.Controls.Add(rbZiel2);
            grpZiel.Controls.Add(rbZiel1);
            grpZiel.Location = new Point(364, 47);
            grpZiel.Name = "grpZiel";
            grpZiel.Size = new Size(97, 100);
            grpZiel.TabIndex = 6;
            grpZiel.TabStop = false;
            grpZiel.Text = "Ziel";
            // 
            // rbZiel3
            // 
            rbZiel3.AutoSize = true;
            rbZiel3.Checked = true;
            rbZiel3.Location = new Point(12, 74);
            rbZiel3.Name = "rbZiel3";
            rbZiel3.Size = new Size(42, 19);
            rbZiel3.TabIndex = 2;
            rbZiel3.TabStop = true;
            rbZiel3.Text = "rb3";
            rbZiel3.UseVisualStyleBackColor = true;
            // 
            // rbZiel2
            // 
            rbZiel2.AutoSize = true;
            rbZiel2.Location = new Point(12, 49);
            rbZiel2.Name = "rbZiel2";
            rbZiel2.Size = new Size(42, 19);
            rbZiel2.TabIndex = 1;
            rbZiel2.Text = "rb2";
            rbZiel2.UseVisualStyleBackColor = true;
            // 
            // rbZiel1
            // 
            rbZiel1.AutoSize = true;
            rbZiel1.Location = new Point(12, 24);
            rbZiel1.Name = "rbZiel1";
            rbZiel1.Size = new Size(42, 19);
            rbZiel1.TabIndex = 0;
            rbZiel1.Text = "rb1";
            rbZiel1.UseVisualStyleBackColor = true;
            // 
            // btnUeberweisen
            // 
            btnUeberweisen.FlatAppearance.BorderColor = Color.DodgerBlue;
            btnUeberweisen.FlatAppearance.BorderSize = 2;
            btnUeberweisen.FlatStyle = FlatStyle.Flat;
            btnUeberweisen.Font = new Font("Segoe UI", 24F, FontStyle.Regular, GraphicsUnit.Pixel);
            btnUeberweisen.Location = new Point(163, 39);
            btnUeberweisen.Name = "btnUeberweisen";
            btnUeberweisen.Size = new Size(149, 42);
            btnUeberweisen.TabIndex = 3;
            btnUeberweisen.Text = "überweisen";
            btnUeberweisen.UseVisualStyleBackColor = true;
            // 
            // picPfeil
            // 
            picPfeil.Image = Banking.Properties.Resources.supergraphic;
            picPfeil.Location = new Point(112, 87);
            picPfeil.Name = "picPfeil";
            picPfeil.Size = new Size(245, 33);
            picPfeil.SizeMode = PictureBoxSizeMode.StretchImage;
            picPfeil.TabIndex = 4;
            picPfeil.TabStop = false;
            // 
            // picLogo
            // 
            picLogo.BorderStyle = BorderStyle.FixedSingle;
            picLogo.Image = Banking.Properties.Resources.hausdesgeldes;
            picLogo.Location = new Point(484, 47);
            picLogo.Name = "picLogo";
            picLogo.Size = new Size(313, 115);
            picLogo.SizeMode = PictureBoxSizeMode.Zoom;
            picLogo.TabIndex = 7;
            picLogo.TabStop = false;
            // 
            // numTransfer
            // 
            numTransfer.Font = new Font("Segoe UI", 21F);
            numTransfer.Location = new Point(183, 126);
            numTransfer.Maximum = new decimal(new int[] { 999999, 0, 0, 0 });
            numTransfer.Name = "numTransfer";
            numTransfer.Size = new Size(102, 45);
            numTransfer.TabIndex = 5;
            numTransfer.TextAlign = HorizontalAlignment.Center;
            numTransfer.Value = new decimal(new int[] { 800, 0, 0, 0 });
            numTransfer.ValueChanged += numTransfer_ValueChanged;
            // 
            // lblBob
            // 
            lblBob.AutoSize = true;
            lblBob.Font = new Font("Segoe UI", 26F, FontStyle.Bold);
            lblBob.Location = new Point(287, 189);
            lblBob.Name = "lblBob";
            lblBob.Size = new Size(85, 47);
            lblBob.TabIndex = 10;
            lblBob.Text = "Bob";
            // 
            // lblBobKontostand
            // 
            lblBobKontostand.AutoSize = true;
            lblBobKontostand.Font = new Font("Segoe UI", 26F, FontStyle.Bold);
            lblBobKontostand.Location = new Point(417, 189);
            lblBobKontostand.Name = "lblBobKontostand";
            lblBobKontostand.Size = new Size(110, 47);
            lblBobKontostand.TabIndex = 11;
            lblBobKontostand.Text = "880 €";
            lblBobKontostand.Click += lblBobKontostand_Click;
            // 
            // lblCharlie
            // 
            lblCharlie.AutoSize = true;
            lblCharlie.Font = new Font("Segoe UI", 26F, FontStyle.Bold);
            lblCharlie.Location = new Point(565, 189);
            lblCharlie.Name = "lblCharlie";
            lblCharlie.Size = new Size(102, 47);
            lblCharlie.TabIndex = 12;
            lblCharlie.Text = "Hans";
            lblCharlie.Click += lblCharlie_Click;
            // 
            // lblCharlieKontostand
            // 
            lblCharlieKontostand.AutoSize = true;
            lblCharlieKontostand.Font = new Font("Segoe UI", 26F, FontStyle.Bold);
            lblCharlieKontostand.Location = new Point(687, 189);
            lblCharlieKontostand.Name = "lblCharlieKontostand";
            lblCharlieKontostand.Size = new Size(110, 47);
            lblCharlieKontostand.TabIndex = 13;
            lblCharlieKontostand.Text = "777 €";
            // 
            // lstProtokollBob
            // 
            lstProtokollBob.Font = new Font("Segoe UI", 10F);
            lstProtokollBob.FormattingEnabled = true;
            lstProtokollBob.HorizontalScrollbar = true;
            lstProtokollBob.Location = new Point(287, 242);
            lstProtokollBob.Name = "lstProtokollBob";
            lstProtokollBob.Size = new Size(240, 191);
            lstProtokollBob.TabIndex = 16;
            // 
            // lstProtokollHans
            // 
            lstProtokollHans.Font = new Font("Segoe UI", 10F);
            lstProtokollHans.FormattingEnabled = true;
            lstProtokollHans.HorizontalScrollbar = true;
            lstProtokollHans.Location = new Point(565, 242);
            lstProtokollHans.Name = "lstProtokollHans";
            lstProtokollHans.Size = new Size(232, 191);
            lstProtokollHans.TabIndex = 17;
            // 
            // btnEinzahlenBob
            // 
            btnEinzahlenBob.BackColor = Color.LightGreen;
            btnEinzahlenBob.FlatStyle = FlatStyle.Popup;
            btnEinzahlenBob.Font = new Font("Segoe UI", 11F);
            btnEinzahlenBob.Location = new Point(287, 445);
            btnEinzahlenBob.Name = "btnEinzahlenBob";
            btnEinzahlenBob.Size = new Size(101, 25);
            btnEinzahlenBob.TabIndex = 22;
            btnEinzahlenBob.Text = "Einzahlen";
            btnEinzahlenBob.UseVisualStyleBackColor = false;
            // 
            // btnAbhebenBob
            // 
            btnAbhebenBob.BackColor = Color.LightCoral;
            btnAbhebenBob.FlatStyle = FlatStyle.Popup;
            btnAbhebenBob.Font = new Font("Segoe UI", 11F);
            btnAbhebenBob.Location = new Point(287, 476);
            btnAbhebenBob.Name = "btnAbhebenBob";
            btnAbhebenBob.Size = new Size(101, 24);
            btnAbhebenBob.TabIndex = 23;
            btnAbhebenBob.Text = "Abheben";
            btnAbhebenBob.UseVisualStyleBackColor = false;
            // 
            // btnEinzahlenCharlie
            // 
            btnEinzahlenCharlie.BackColor = Color.LightGreen;
            btnEinzahlenCharlie.FlatStyle = FlatStyle.Popup;
            btnEinzahlenCharlie.Font = new Font("Segoe UI", 11F);
            btnEinzahlenCharlie.Location = new Point(565, 445);
            btnEinzahlenCharlie.Name = "btnEinzahlenCharlie";
            btnEinzahlenCharlie.Size = new Size(101, 25);
            btnEinzahlenCharlie.TabIndex = 25;
            btnEinzahlenCharlie.Text = "Einzahlen";
            btnEinzahlenCharlie.UseVisualStyleBackColor = false;
            // 
            // btnAbhebenCharlie
            // 
            btnAbhebenCharlie.BackColor = Color.LightCoral;
            btnAbhebenCharlie.FlatStyle = FlatStyle.Popup;
            btnAbhebenCharlie.Font = new Font("Segoe UI", 11F);
            btnAbhebenCharlie.Location = new Point(565, 476);
            btnAbhebenCharlie.Name = "btnAbhebenCharlie";
            btnAbhebenCharlie.Size = new Size(101, 24);
            btnAbhebenCharlie.TabIndex = 26;
            btnAbhebenCharlie.Text = "Abheben";
            btnAbhebenCharlie.UseVisualStyleBackColor = false;
            // 
            // numBetragBob
            // 
            numBetragBob.Font = new Font("Segoe UI", 21F);
            numBetragBob.Location = new Point(394, 451);
            numBetragBob.Maximum = new decimal(new int[] { 999999, 0, 0, 0 });
            numBetragBob.Name = "numBetragBob";
            numBetragBob.Size = new Size(133, 45);
            numBetragBob.TabIndex = 24;
            numBetragBob.TextAlign = HorizontalAlignment.Center;
            numBetragBob.Value = new decimal(new int[] { 100, 0, 0, 0 });
            numBetragBob.ValueChanged += numBetragBob_ValueChanged;
            // 
            // numBetragCharlie
            // 
            numBetragCharlie.Font = new Font("Segoe UI", 21F);
            numBetragCharlie.Location = new Point(672, 451);
            numBetragCharlie.Maximum = new decimal(new int[] { 999999, 0, 0, 0 });
            numBetragCharlie.Name = "numBetragCharlie";
            numBetragCharlie.Size = new Size(125, 45);
            numBetragCharlie.TabIndex = 27;
            numBetragCharlie.TextAlign = HorizontalAlignment.Center;
            numBetragCharlie.Value = new decimal(new int[] { 100, 0, 0, 0 });
            numBetragCharlie.ValueChanged += numBetragCharlie_ValueChanged;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(832, 539);
            Controls.Add(numBetragCharlie);
            Controls.Add(numBetragBob);
            Controls.Add(btnAbhebenCharlie);
            Controls.Add(btnEinzahlenCharlie);
            Controls.Add(btnAbhebenBob);
            Controls.Add(btnEinzahlenBob);
            Controls.Add(lstProtokollHans);
            Controls.Add(lstProtokollBob);
            Controls.Add(lblCharlieKontostand);
            Controls.Add(lblCharlie);
            Controls.Add(lblBobKontostand);
            Controls.Add(lblBob);
            Controls.Add(numTransfer);
            Controls.Add(picLogo);
            Controls.Add(picPfeil);
            Controls.Add(btnUeberweisen);
            Controls.Add(grpZiel);
            Controls.Add(grpQuelle);
            Controls.Add(numBetrag);
            Controls.Add(btnAbhebung);
            Controls.Add(btnEinzahlung);
            Controls.Add(lblIBAN);
            Controls.Add(lblKundeName);
            Controls.Add(lstProtokoll);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)numBetrag).EndInit();
            grpQuelle.ResumeLayout(false);
            grpQuelle.PerformLayout();
            grpZiel.ResumeLayout(false);
            grpZiel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picPfeil).EndInit();
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            ((System.ComponentModel.ISupportInitialize)numTransfer).EndInit();
            ((System.ComponentModel.ISupportInitialize)numBetragBob).EndInit();
            ((System.ComponentModel.ISupportInitialize)numBetragCharlie).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
    }
}
