namespace Milionar
{
    partial class RozstrelForm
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
            this.btnA = new System.Windows.Forms.Button();
            this.btnB = new System.Windows.Forms.Button();
            this.btnC = new System.Windows.Forms.Button();
            this.btnD = new System.Windows.Forms.Button();
            this.lblOtazka = new System.Windows.Forms.Label();
            this.btnPotvrdit = new System.Windows.Forms.Button();
            this.lblCas = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnA
            // 
            this.btnA.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.btnA.Location = new System.Drawing.Point(237, 237);
            this.btnA.Name = "btnA";
            this.btnA.Size = new System.Drawing.Size(129, 34);
            this.btnA.TabIndex = 0;
            this.btnA.Tag = "0";
            this.btnA.Text = "A";
            this.btnA.UseVisualStyleBackColor = true;
            this.btnA.Click += new System.EventHandler(this.Odpoved_Click);
            // 
            // btnB
            // 
            this.btnB.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.btnB.Location = new System.Drawing.Point(398, 237);
            this.btnB.Name = "btnB";
            this.btnB.Size = new System.Drawing.Size(123, 34);
            this.btnB.TabIndex = 1;
            this.btnB.Tag = "1";
            this.btnB.Text = "B";
            this.btnB.UseVisualStyleBackColor = true;
            this.btnB.Click += new System.EventHandler(this.Odpoved_Click);
            // 
            // btnC
            // 
            this.btnC.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.btnC.Location = new System.Drawing.Point(237, 293);
            this.btnC.Name = "btnC";
            this.btnC.Size = new System.Drawing.Size(129, 34);
            this.btnC.TabIndex = 2;
            this.btnC.Tag = "2";
            this.btnC.Text = "C";
            this.btnC.UseVisualStyleBackColor = true;
            this.btnC.Click += new System.EventHandler(this.Odpoved_Click);
            // 
            // btnD
            // 
            this.btnD.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.btnD.Location = new System.Drawing.Point(398, 293);
            this.btnD.Name = "btnD";
            this.btnD.Size = new System.Drawing.Size(123, 34);
            this.btnD.TabIndex = 3;
            this.btnD.Tag = "3";
            this.btnD.Text = "D";
            this.btnD.UseVisualStyleBackColor = true;
            this.btnD.Click += new System.EventHandler(this.Odpoved_Click);
            // 
            // lblOtazka
            // 
            this.lblOtazka.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lblOtazka.ForeColor = System.Drawing.Color.White;
            this.lblOtazka.Location = new System.Drawing.Point(198, 151);
            this.lblOtazka.Name = "lblOtazka";
            this.lblOtazka.Size = new System.Drawing.Size(375, 64);
            this.lblOtazka.TabIndex = 4;
            this.lblOtazka.Text = "Otazka";
            this.lblOtazka.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnPotvrdit
            // 
            this.btnPotvrdit.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.btnPotvrdit.Location = new System.Drawing.Point(342, 365);
            this.btnPotvrdit.Name = "btnPotvrdit";
            this.btnPotvrdit.Size = new System.Drawing.Size(83, 33);
            this.btnPotvrdit.TabIndex = 5;
            this.btnPotvrdit.Text = "Potvrdit";
            this.btnPotvrdit.UseVisualStyleBackColor = true;
            this.btnPotvrdit.Click += new System.EventHandler(this.btnPotvrdit_Click);
            // 
            // lblCas
            // 
            this.lblCas.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lblCas.Location = new System.Drawing.Point(326, 67);
            this.lblCas.Name = "lblCas";
            this.lblCas.Size = new System.Drawing.Size(116, 35);
            this.lblCas.TabIndex = 6;
            this.lblCas.Text = "Čas: 10";
            this.lblCas.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // RozstrelForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(804, 461);
            this.Controls.Add(this.lblCas);
            this.Controls.Add(this.btnPotvrdit);
            this.Controls.Add(this.lblOtazka);
            this.Controls.Add(this.btnD);
            this.Controls.Add(this.btnC);
            this.Controls.Add(this.btnB);
            this.Controls.Add(this.btnA);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "RozstrelForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Rozstřel";
            this.Load += new System.EventHandler(this.RozstrelForm_Load);
            this.Paint += new System.Windows.Forms.PaintEventHandler(this.RozstrelForm_Paint);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnA;
        private System.Windows.Forms.Button btnB;
        private System.Windows.Forms.Button btnC;
        private System.Windows.Forms.Button btnD;
        private System.Windows.Forms.Label lblOtazka;
        private System.Windows.Forms.Button btnPotvrdit;
        private System.Windows.Forms.Label lblCas;
    }
}