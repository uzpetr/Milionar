namespace Milionar.Forms
{
    partial class PritelForm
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
            this.components = new System.ComponentModel.Container();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.pictureBox4 = new System.Windows.Forms.PictureBox();
            this.pictureBox5 = new System.Windows.Forms.PictureBox();
            this.btnChatGpt = new System.Windows.Forms.Button();
            this.btnGemini = new System.Windows.Forms.Button();
            this.btnCopilot = new System.Windows.Forms.Button();
            this.btnClaude = new System.Windows.Forms.Button();
            this.btnGrok = new System.Windows.Forms.Button();
            this.rtbChat = new System.Windows.Forms.RichTextBox();
            this.pnlSelection = new System.Windows.Forms.Panel();
            this.psaciTimer = new System.Windows.Forms.Timer(this.components);
            this.btnZpet = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).BeginInit();
            this.pnlSelection.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.label1.Location = new System.Drawing.Point(167, 44);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(160, 29);
            this.label1.TabIndex = 0;
            this.label1.Text = "Vyberte si Přítele AI";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.label2.Location = new System.Drawing.Point(28, 93);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(71, 23);
            this.label2.TabIndex = 1;
            this.label2.Text = "ChatGPT";
            this.label2.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // label3
            // 
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.label3.Location = new System.Drawing.Point(122, 93);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(71, 23);
            this.label3.TabIndex = 2;
            this.label3.Text = "Gemini";
            this.label3.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // label4
            // 
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.label4.Location = new System.Drawing.Point(211, 93);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(71, 20);
            this.label4.TabIndex = 3;
            this.label4.Text = "Copilot";
            this.label4.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // label5
            // 
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.label5.Location = new System.Drawing.Point(308, 93);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(71, 20);
            this.label5.TabIndex = 4;
            this.label5.Text = "Claude";
            this.label5.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // label6
            // 
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.label6.Location = new System.Drawing.Point(406, 93);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(71, 20);
            this.label6.TabIndex = 5;
            this.label6.Text = "Grok";
            this.label6.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::Milionar.Properties.Resources.ChatGPT_logo;
            this.pictureBox1.Location = new System.Drawing.Point(28, 21);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(71, 52);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 6;
            this.pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = global::Milionar.Properties.Resources.Gemini_logo;
            this.pictureBox2.Location = new System.Drawing.Point(122, 21);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(71, 52);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox2.TabIndex = 7;
            this.pictureBox2.TabStop = false;
            // 
            // pictureBox3
            // 
            this.pictureBox3.Image = global::Milionar.Properties.Resources.Copilot_logo;
            this.pictureBox3.Location = new System.Drawing.Point(211, 21);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(71, 52);
            this.pictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox3.TabIndex = 8;
            this.pictureBox3.TabStop = false;
            // 
            // pictureBox4
            // 
            this.pictureBox4.Image = global::Milionar.Properties.Resources.Claude_logo;
            this.pictureBox4.Location = new System.Drawing.Point(308, 21);
            this.pictureBox4.Name = "pictureBox4";
            this.pictureBox4.Size = new System.Drawing.Size(71, 52);
            this.pictureBox4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox4.TabIndex = 9;
            this.pictureBox4.TabStop = false;
            // 
            // pictureBox5
            // 
            this.pictureBox5.Image = global::Milionar.Properties.Resources.Grok_logo;
            this.pictureBox5.Location = new System.Drawing.Point(406, 21);
            this.pictureBox5.Name = "pictureBox5";
            this.pictureBox5.Size = new System.Drawing.Size(71, 52);
            this.pictureBox5.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox5.TabIndex = 10;
            this.pictureBox5.TabStop = false;
            // 
            // btnChatGpt
            // 
            this.btnChatGpt.Location = new System.Drawing.Point(28, 138);
            this.btnChatGpt.Name = "btnChatGpt";
            this.btnChatGpt.Size = new System.Drawing.Size(71, 31);
            this.btnChatGpt.TabIndex = 11;
            this.btnChatGpt.Text = "Poradit";
            this.btnChatGpt.UseVisualStyleBackColor = true;
            this.btnChatGpt.Click += new System.EventHandler(this.OnAiButtonClick);
            // 
            // btnGemini
            // 
            this.btnGemini.Location = new System.Drawing.Point(122, 137);
            this.btnGemini.Name = "btnGemini";
            this.btnGemini.Size = new System.Drawing.Size(71, 31);
            this.btnGemini.TabIndex = 12;
            this.btnGemini.Text = "Poradit";
            this.btnGemini.UseVisualStyleBackColor = true;
            this.btnGemini.Click += new System.EventHandler(this.OnAiButtonClick);
            // 
            // btnCopilot
            // 
            this.btnCopilot.Location = new System.Drawing.Point(211, 138);
            this.btnCopilot.Name = "btnCopilot";
            this.btnCopilot.Size = new System.Drawing.Size(71, 31);
            this.btnCopilot.TabIndex = 13;
            this.btnCopilot.Text = "Poradit";
            this.btnCopilot.UseVisualStyleBackColor = true;
            this.btnCopilot.Click += new System.EventHandler(this.OnAiButtonClick);
            // 
            // btnClaude
            // 
            this.btnClaude.Location = new System.Drawing.Point(308, 138);
            this.btnClaude.Name = "btnClaude";
            this.btnClaude.Size = new System.Drawing.Size(71, 31);
            this.btnClaude.TabIndex = 14;
            this.btnClaude.Text = "Poradit";
            this.btnClaude.UseVisualStyleBackColor = true;
            this.btnClaude.Click += new System.EventHandler(this.OnAiButtonClick);
            // 
            // btnGrok
            // 
            this.btnGrok.Location = new System.Drawing.Point(406, 137);
            this.btnGrok.Name = "btnGrok";
            this.btnGrok.Size = new System.Drawing.Size(71, 31);
            this.btnGrok.TabIndex = 15;
            this.btnGrok.Text = "Poradit";
            this.btnGrok.UseVisualStyleBackColor = true;
            this.btnGrok.Click += new System.EventHandler(this.OnAiButtonClick);
            // 
            // rtbChat
            // 
            this.rtbChat.Location = new System.Drawing.Point(545, 3);
            this.rtbChat.Name = "rtbChat";
            this.rtbChat.Size = new System.Drawing.Size(270, 417);
            this.rtbChat.TabIndex = 17;
            this.rtbChat.Text = "";
            // 
            // pnlSelection
            // 
            this.pnlSelection.Controls.Add(this.pictureBox3);
            this.pnlSelection.Controls.Add(this.label2);
            this.pnlSelection.Controls.Add(this.btnGrok);
            this.pnlSelection.Controls.Add(this.label3);
            this.pnlSelection.Controls.Add(this.btnClaude);
            this.pnlSelection.Controls.Add(this.label4);
            this.pnlSelection.Controls.Add(this.btnCopilot);
            this.pnlSelection.Controls.Add(this.label5);
            this.pnlSelection.Controls.Add(this.btnGemini);
            this.pnlSelection.Controls.Add(this.label6);
            this.pnlSelection.Controls.Add(this.btnChatGpt);
            this.pnlSelection.Controls.Add(this.pictureBox1);
            this.pnlSelection.Controls.Add(this.pictureBox5);
            this.pnlSelection.Controls.Add(this.pictureBox2);
            this.pnlSelection.Controls.Add(this.pictureBox4);
            this.pnlSelection.Location = new System.Drawing.Point(12, 210);
            this.pnlSelection.Name = "pnlSelection";
            this.pnlSelection.Size = new System.Drawing.Size(499, 240);
            this.pnlSelection.TabIndex = 18;
            // 
            // psaciTimer
            // 
            this.psaciTimer.Tick += new System.EventHandler(this.PsaciTimer_Tick);
            // 
            // btnZpet
            // 
            this.btnZpet.Location = new System.Drawing.Point(740, 418);
            this.btnZpet.Name = "btnZpet";
            this.btnZpet.Size = new System.Drawing.Size(75, 32);
            this.btnZpet.TabIndex = 19;
            this.btnZpet.Text = "Zpět";
            this.btnZpet.UseVisualStyleBackColor = true;
            this.btnZpet.Click += new System.EventHandler(this.btnZpet_Click);
            // 
            // PritelForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(816, 450);
            this.Controls.Add(this.btnZpet);
            this.Controls.Add(this.pnlSelection);
            this.Controls.Add(this.rtbChat);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "PritelForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Přítel AI";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).EndInit();
            this.pnlSelection.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.PictureBox pictureBox3;
        private System.Windows.Forms.PictureBox pictureBox4;
        private System.Windows.Forms.PictureBox pictureBox5;
        private System.Windows.Forms.Button btnChatGpt;
        private System.Windows.Forms.Button btnGemini;
        private System.Windows.Forms.Button btnCopilot;
        private System.Windows.Forms.Button btnClaude;
        private System.Windows.Forms.Button btnGrok;
        private System.Windows.Forms.RichTextBox rtbChat;
        private System.Windows.Forms.Panel pnlSelection;
        private System.Windows.Forms.Timer psaciTimer;
        private System.Windows.Forms.Button btnZpet;
    }
}