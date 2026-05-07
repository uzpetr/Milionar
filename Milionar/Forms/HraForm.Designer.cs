namespace Milionar
{
    partial class HraForm
    {
        /// <summary>
        /// Vyžaduje se proměnná návrháře.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Uvolněte všechny používané prostředky.
        /// </summary>
        /// <param name="disposing">hodnota true, když by se měl spravovaný prostředek odstranit; jinak false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Kód generovaný Návrhářem Windows Form

        /// <summary>
        /// Metoda vyžadovaná pro podporu Návrháře - neupravovat
        /// obsah této metody v editoru kódu.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnA = new System.Windows.Forms.Button();
            this.btnB = new System.Windows.Forms.Button();
            this.btnC = new System.Windows.Forms.Button();
            this.btnD = new System.Windows.Forms.Button();
            this.lblOtazka = new System.Windows.Forms.Label();
            this.lstCastky = new System.Windows.Forms.ListBox();
            this.btn50_50 = new System.Windows.Forms.Button();
            this.btnPritel = new System.Windows.Forms.Button();
            this.btnPublikum = new System.Windows.Forms.Button();
            this.btnKonec = new System.Windows.Forms.Button();
            this.lblNazev = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnA
            // 
            this.btnA.Location = new System.Drawing.Point(216, 308);
            this.btnA.Name = "btnA";
            this.btnA.Size = new System.Drawing.Size(119, 41);
            this.btnA.TabIndex = 0;
            this.btnA.Tag = "0";
            this.btnA.Text = "A";
            this.btnA.UseVisualStyleBackColor = true;
            this.btnA.Click += new System.EventHandler(this.Odpoved_Click);
            // 
            // btnB
            // 
            this.btnB.Location = new System.Drawing.Point(367, 308);
            this.btnB.Name = "btnB";
            this.btnB.Size = new System.Drawing.Size(111, 41);
            this.btnB.TabIndex = 1;
            this.btnB.Tag = "1";
            this.btnB.Text = "B";
            this.btnB.UseVisualStyleBackColor = true;
            this.btnB.Click += new System.EventHandler(this.Odpoved_Click);
            // 
            // btnC
            // 
            this.btnC.Location = new System.Drawing.Point(216, 370);
            this.btnC.Name = "btnC";
            this.btnC.Size = new System.Drawing.Size(119, 37);
            this.btnC.TabIndex = 2;
            this.btnC.Tag = "2";
            this.btnC.Text = "C";
            this.btnC.UseVisualStyleBackColor = true;
            this.btnC.Click += new System.EventHandler(this.Odpoved_Click);
            // 
            // btnD
            // 
            this.btnD.Location = new System.Drawing.Point(367, 370);
            this.btnD.Name = "btnD";
            this.btnD.Size = new System.Drawing.Size(111, 37);
            this.btnD.TabIndex = 3;
            this.btnD.Tag = "3";
            this.btnD.Text = "D";
            this.btnD.UseVisualStyleBackColor = true;
            this.btnD.Click += new System.EventHandler(this.Odpoved_Click);
            // 
            // lblOtazka
            // 
            this.lblOtazka.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.lblOtazka.BackColor = System.Drawing.SystemColors.Control;
            this.lblOtazka.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblOtazka.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lblOtazka.ForeColor = System.Drawing.Color.White;
            this.lblOtazka.Location = new System.Drawing.Point(157, 235);
            this.lblOtazka.Name = "lblOtazka";
            this.lblOtazka.Size = new System.Drawing.Size(369, 60);
            this.lblOtazka.TabIndex = 4;
            this.lblOtazka.Text = "Otazka";
            this.lblOtazka.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lstCastky
            // 
            this.lstCastky.BackColor = System.Drawing.Color.White;
            this.lstCastky.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.lstCastky.Enabled = false;
            this.lstCastky.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lstCastky.ForeColor = System.Drawing.Color.Black;
            this.lstCastky.FormattingEnabled = true;
            this.lstCastky.ItemHeight = 16;
            this.lstCastky.Location = new System.Drawing.Point(594, -1);
            this.lstCastky.Name = "lstCastky";
            this.lstCastky.Size = new System.Drawing.Size(208, 244);
            this.lstCastky.TabIndex = 5;
            this.lstCastky.DrawItem += new System.Windows.Forms.DrawItemEventHandler(this.lstCastky_DrawItem);
            // 
            // btn50_50
            // 
            this.btn50_50.Location = new System.Drawing.Point(665, 275);
            this.btn50_50.Name = "btn50_50";
            this.btn50_50.Size = new System.Drawing.Size(64, 33);
            this.btn50_50.TabIndex = 6;
            this.btn50_50.Text = "50:50";
            this.btn50_50.UseVisualStyleBackColor = true;
            this.btn50_50.Click += new System.EventHandler(this.Napoveda_50_50);
            // 
            // btnPritel
            // 
            this.btnPritel.Location = new System.Drawing.Point(665, 314);
            this.btnPritel.Name = "btnPritel";
            this.btnPritel.Size = new System.Drawing.Size(64, 33);
            this.btnPritel.TabIndex = 7;
            this.btnPritel.Text = "Pritel AI";
            this.btnPritel.UseVisualStyleBackColor = true;
            this.btnPritel.Click += new System.EventHandler(this.NapovedaPritel);
            // 
            // btnPublikum
            // 
            this.btnPublikum.Location = new System.Drawing.Point(665, 353);
            this.btnPublikum.Name = "btnPublikum";
            this.btnPublikum.Size = new System.Drawing.Size(64, 33);
            this.btnPublikum.TabIndex = 8;
            this.btnPublikum.Text = "Publikum";
            this.btnPublikum.UseVisualStyleBackColor = true;
            this.btnPublikum.Click += new System.EventHandler(this.NapovedaPublikum);
            // 
            // btnKonec
            // 
            this.btnKonec.Location = new System.Drawing.Point(731, 431);
            this.btnKonec.Name = "btnKonec";
            this.btnKonec.Size = new System.Drawing.Size(71, 30);
            this.btnKonec.TabIndex = 9;
            this.btnKonec.Text = "Konec";
            this.btnKonec.UseVisualStyleBackColor = true;
            this.btnKonec.Click += new System.EventHandler(this.btnKonec_Click);
            // 
            // lblNazev
            // 
            this.lblNazev.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lblNazev.ForeColor = System.Drawing.Color.White;
            this.lblNazev.Location = new System.Drawing.Point(157, 40);
            this.lblNazev.Name = "lblNazev";
            this.lblNazev.Size = new System.Drawing.Size(369, 42);
            this.lblNazev.TabIndex = 10;
            this.lblNazev.Text = "CHCETE BÝT MILIONÁŘEM";
            this.lblNazev.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // HraForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.ClientSize = new System.Drawing.Size(804, 461);
            this.Controls.Add(this.lblNazev);
            this.Controls.Add(this.btnKonec);
            this.Controls.Add(this.btnPublikum);
            this.Controls.Add(this.btnPritel);
            this.Controls.Add(this.btn50_50);
            this.Controls.Add(this.lstCastky);
            this.Controls.Add(this.lblOtazka);
            this.Controls.Add(this.btnD);
            this.Controls.Add(this.btnC);
            this.Controls.Add(this.btnB);
            this.Controls.Add(this.btnA);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "HraForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Chcete být milionářem";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.Paint += new System.Windows.Forms.PaintEventHandler(this.HraForm_Paint);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnA;
        private System.Windows.Forms.Button btnB;
        private System.Windows.Forms.Button btnC;
        private System.Windows.Forms.Button btnD;
        private System.Windows.Forms.Label lblOtazka;
        private System.Windows.Forms.ListBox lstCastky;
        private System.Windows.Forms.Button btn50_50;
        private System.Windows.Forms.Button btnPritel;
        private System.Windows.Forms.Button btnPublikum;
        private System.Windows.Forms.Button btnKonec;
        private System.Windows.Forms.Label lblNazev;
    }
}

