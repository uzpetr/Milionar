using Milionar.Models;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Milionar.Forms
{
    public partial class PritelForm : Form
    {
        private string textOtazky;
        private string[] moznosti;
        private int spravnyIndex;
        private int obtiznost;

        private List<AIPomocnik> chatboti;
        private string celaZprava = "";
        private int aktualniPozice = 0;
        private Color aktualniBarvaAi;

        private static Random rnd = new Random();

        public PritelForm(VyberOtazka aktualni)
        {
            InitializeComponent();
            textOtazky = aktualni.Text;
            moznosti = aktualni.Odpovedi;
            spravnyIndex = aktualni.SpravnyIndex;
            obtiznost = (int)aktualni.Obtiznost;

            InicializujChatboti();
            PripravUI();
        }

        private string[] uvody = new[]
        {
           "Dobrý den, jak vám mohu pomoci?",
           "Zdravím, podíváme se na to.",
           "Hmm, zajímavá otázka.",
           "Rád poradím.",
           "Podle mě je to takhle:"
        };

        private void InicializujChatboti()
        {
            chatboti = new List<AIPomocnik>
            {
                new AIPomocnik("ChatGPT", 0.95, "Upovídaný", Color.FromArgb(16, 163, 127)),
                new AIPomocnik("Gemini", 0.90, "Stručný", Color.FromArgb(66, 133, 244)),
                new AIPomocnik("Copilot", 0.88, "Technický", Color.FromArgb(0, 120, 212)),
                new AIPomocnik("Claude", 0.92, "Zdvořilý", Color.FromArgb(217, 119, 87)),
                new AIPomocnik("Grok", 0.85, "Sarkastický", Color.FromArgb(255, 255, 255))
            };
        }

        private void PripravUI()
        {
            rtbChat.BackColor = Color.FromArgb(30, 30, 30);
            rtbChat.ForeColor = Color.White;
            rtbChat.ReadOnly = true;

            psaciTimer.Interval = 25;
            psaciTimer.Tick += PsaciTimer_Tick;

            btnChatGpt.Tag = chatboti[0];
            btnGemini.Tag = chatboti[1];
            btnCopilot.Tag = chatboti[2];
            btnClaude.Tag = chatboti[3];
            btnGrok.Tag = chatboti[4];
        }

        private void OnAiButtonClick(object sender, EventArgs e)
        {
            Button kliknuteTlacitko = (Button)sender;
            AIPomocnik vybraneAi = (AIPomocnik)kliknuteTlacitko.Tag;

            pnlSelection.Enabled = false;

            string odpoved = vybraneAi.VytvorOdpoved(textOtazky, moznosti, spravnyIndex, obtiznost);

            ZacniPsat(odpoved, vybraneAi.Jmeno, vybraneAi.BarvaChatu);
        }

        private void ZacniPsat(string zprava, string jmeno, Color barva)
        {
            string uvod = uvody[rnd.Next(uvody.Length)];

            aktualniBarvaAi = barva;
            celaZprava = $"{jmeno}:\n {uvod}\n\n{zprava}";
            aktualniPozice = 0;
            rtbChat.Clear();

            rtbChat.SelectionStart = rtbChat.TextLength;
            rtbChat.SelectionFont = new Font(rtbChat.Font, FontStyle.Bold);
            rtbChat.SelectionColor = barva;

            psaciTimer.Start();
        }

        private void PsaciTimer_Tick(object sender, EventArgs e)
        {
            if (aktualniPozice < celaZprava.Length)
            {
                if (celaZprava[aktualniPozice] == ':' && aktualniPozice < 10)
                {
                    rtbChat.AppendText(":");
                    rtbChat.SelectionColor = Color.White;
                    rtbChat.SelectionFont = new Font(rtbChat.Font, FontStyle.Regular);
                }
                else
                {
                    rtbChat.AppendText(celaZprava[aktualniPozice].ToString());
                }

                aktualniPozice++;
                rtbChat.ScrollToCaret();
            }
            else
            {
                psaciTimer.Stop();
            }
        }

        private void btnZpet_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
