using Milionar.Forms;
using Milionar.Managers;
using System;
using System.Windows.Forms;

namespace Milionar
{
    public partial class StartForm : Form
    {
        public StartForm()
        {
            InitializeComponent();
        }

        private void StartForm_Load(object sender, EventArgs e)
        {
            int highScore = SkoreManager.ZiskejHighScore();
            lblSkore.Text = $"High Score: {highScore} Kč";
        }

        private void btnHra_Click(object sender, EventArgs e)
        {
            RozstrelForm hra = new RozstrelForm();
            this.Hide();
            hra.ShowDialog();
            this.Close();
        }

        private void btnPravidla_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Pravidla hry:\n\n" +
                "1. Dostanete otázku a čtyři možné odpovědi.\n" + 
                "2. Pouze jedna odpověď je správná.\n" +
                "3. Za každou správnou odpověď získáte více peněz.\n" +
                "4. K dispozici jsou 3 nápovědy, každá lze použít pouze jednou za hru.\n" +
                "5. Když odpovíte špatně, hra končí nebo získáváte částku záchytného bodu.\n\n" +
                "Hodně štěstí!",
                "Pravidla hry",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information
            );
        }

        private void btnKonec_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show(
                "Opravdu chcete ukončit aplikaci?",
                "Potvrzení",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void btnVysledky_Click(object sender, EventArgs e)
        {
            var vysledkyHry = new SkoreForm();
            vysledkyHry.ShowDialog();
        }
    }
}
