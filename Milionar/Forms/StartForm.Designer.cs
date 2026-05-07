namespace Milionar
{
    partial class StartForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblUvod = new System.Windows.Forms.Label();
            this.btnHra = new System.Windows.Forms.Button();
            this.btnPravidla = new System.Windows.Forms.Button();
            this.btnKonec = new System.Windows.Forms.Button();
            this.lblSkore = new System.Windows.Forms.Label();
            this.btnVysledky = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblUvod
            // 
            this.lblUvod.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lblUvod.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.lblUvod.Location = new System.Drawing.Point(140, 61);
            this.lblUvod.Name = "lblUvod";
            this.lblUvod.Size = new System.Drawing.Size(483, 46);
            this.lblUvod.TabIndex = 0;
            this.lblUvod.Text = "Vítejte ve hře CHCETE BÝT MILIONÁŘEM";
            this.lblUvod.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // btnHra
            // 
            this.btnHra.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.btnHra.Location = new System.Drawing.Point(319, 277);
            this.btnHra.Name = "btnHra";
            this.btnHra.Size = new System.Drawing.Size(118, 36);
            this.btnHra.TabIndex = 1;
            this.btnHra.Text = "Hrát hru";
            this.btnHra.UseVisualStyleBackColor = true;
            this.btnHra.Click += new System.EventHandler(this.btnHra_Click);
            // 
            // btnPravidla
            // 
            this.btnPravidla.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.btnPravidla.Location = new System.Drawing.Point(319, 178);
            this.btnPravidla.Name = "btnPravidla";
            this.btnPravidla.Size = new System.Drawing.Size(118, 33);
            this.btnPravidla.TabIndex = 2;
            this.btnPravidla.Text = "Pravidla hry";
            this.btnPravidla.UseVisualStyleBackColor = true;
            this.btnPravidla.Click += new System.EventHandler(this.btnPravidla_Click);
            // 
            // btnKonec
            // 
            this.btnKonec.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.btnKonec.Location = new System.Drawing.Point(319, 329);
            this.btnKonec.Name = "btnKonec";
            this.btnKonec.Size = new System.Drawing.Size(118, 33);
            this.btnKonec.TabIndex = 3;
            this.btnKonec.Tag = "";
            this.btnKonec.Text = "Konec";
            this.btnKonec.UseVisualStyleBackColor = true;
            this.btnKonec.Click += new System.EventHandler(this.btnKonec_Click);
            // 
            // lblSkore
            // 
            this.lblSkore.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lblSkore.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.lblSkore.Location = new System.Drawing.Point(271, 125);
            this.lblSkore.Name = "lblSkore";
            this.lblSkore.Size = new System.Drawing.Size(220, 34);
            this.lblSkore.TabIndex = 4;
            this.lblSkore.Text = "High score: 0";
            this.lblSkore.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnVysledky
            // 
            this.btnVysledky.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.btnVysledky.Location = new System.Drawing.Point(319, 228);
            this.btnVysledky.Name = "btnVysledky";
            this.btnVysledky.Size = new System.Drawing.Size(118, 33);
            this.btnVysledky.TabIndex = 5;
            this.btnVysledky.Text = "Výsledky";
            this.btnVysledky.UseVisualStyleBackColor = true;
            this.btnVysledky.Click += new System.EventHandler(this.btnVysledky_Click);
            // 
            // StartForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(4)))), ((int)(((byte)(183)))));
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnVysledky);
            this.Controls.Add(this.lblSkore);
            this.Controls.Add(this.btnKonec);
            this.Controls.Add(this.btnPravidla);
            this.Controls.Add(this.btnHra);
            this.Controls.Add(this.lblUvod);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "StartForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Milionar - Menu";
            this.Load += new System.EventHandler(this.StartForm_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblUvod;
        private System.Windows.Forms.Button btnHra;
        private System.Windows.Forms.Button btnPravidla;
        private System.Windows.Forms.Button btnKonec;
        private System.Windows.Forms.Label lblSkore;
        private System.Windows.Forms.Button btnVysledky;
    }
}