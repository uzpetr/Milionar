namespace Milionar.Forms
{
    partial class SkoreForm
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
            this.dataGridViewSkore = new System.Windows.Forms.DataGridView();
            this.btnZpet = new System.Windows.Forms.Button();
            this.lblVysledky = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewSkore)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridViewSkore
            // 
            this.dataGridViewSkore.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewSkore.Location = new System.Drawing.Point(166, 76);
            this.dataGridViewSkore.Name = "dataGridViewSkore";
            this.dataGridViewSkore.Size = new System.Drawing.Size(464, 241);
            this.dataGridViewSkore.TabIndex = 0;
            // 
            // btnZpet
            // 
            this.btnZpet.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.btnZpet.Location = new System.Drawing.Point(699, 413);
            this.btnZpet.Name = "btnZpet";
            this.btnZpet.Size = new System.Drawing.Size(100, 35);
            this.btnZpet.TabIndex = 1;
            this.btnZpet.Text = "Zpět do menu";
            this.btnZpet.UseVisualStyleBackColor = true;
            this.btnZpet.Click += new System.EventHandler(this.btnZpet_Click);
            // 
            // lblVysledky
            // 
            this.lblVysledky.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lblVysledky.ForeColor = System.Drawing.Color.White;
            this.lblVysledky.Location = new System.Drawing.Point(317, 32);
            this.lblVysledky.Name = "lblVysledky";
            this.lblVysledky.Size = new System.Drawing.Size(139, 29);
            this.lblVysledky.TabIndex = 2;
            this.lblVysledky.Text = "VÝSLEDKY";
            this.lblVysledky.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // SkoreForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Navy;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lblVysledky);
            this.Controls.Add(this.btnZpet);
            this.Controls.Add(this.dataGridViewSkore);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "SkoreForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Výsledky";
            this.Load += new System.EventHandler(this.SkoreForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewSkore)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridViewSkore;
        private System.Windows.Forms.Button btnZpet;
        private System.Windows.Forms.Label lblVysledky;
    }
}