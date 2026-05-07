using Milionar.Models;
using Milionar.Services;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Milionar
{
    public partial class RozstrelForm : Form
    {
        public RozstrelForm()
        {
            InitializeComponent();
        }

        private List<RozstrelOtazka> otazky;
        private RozstrelOtazka aktualniOtazka;

        private List<int> poradiHrace = new List<int>();

        private int pokusy = 0;
        private const int MAX_POKUSU = 3;
        private int cas = 10;

        private readonly Random rnd = new Random();
        private Button[] tlacitka;
        private Timer casTimer;

        private void RozstrelForm_Load(object sender, EventArgs e)
        {
            NactiOtazky();
            NactiOtazku();
            SpustTimer();

            PripravTlacitka();
            lblOtazka.BackColor = Color.FromArgb(150, 0, 0, 0);
        }

        private void PripravTlacitka() 
        {
            tlacitka = new Button[] { btnA, btnB, btnC, btnD };
            ResetTlacitek();
        }

        private void NactiOtazky()
        {
            var service = new OtazkaService();
            otazky = service.NactiOtazky<RozstrelOtazka>("rozstrel.json");
        }

        private void NactiOtazku()
        {
            aktualniOtazka = otazky[0];
            otazky.RemoveAt(0);

            lblOtazka.Text = aktualniOtazka.Text;

            btnA.Text = aktualniOtazka.Odpovedi[0];
            btnB.Text = aktualniOtazka.Odpovedi[1];
            btnC.Text = aktualniOtazka.Odpovedi[2];
            btnD.Text = aktualniOtazka.Odpovedi[3];

            poradiHrace.Clear();

            cas = 10;
            lblCas.Text = $"Čas: {cas}";
        }

        private void SpustTimer()
        {
            casTimer = new Timer();
            casTimer.Interval = 1000;

            casTimer.Tick += (s, e) =>
            {
                cas--;
                lblCas.Text = $"Čas: {cas}";

                if (cas <= 0)
                {
                    casTimer.Stop();
                    KonecPokusu();
                }
            };

            casTimer.Start();
        }

        private void Odpoved_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            btn.BackColor = Color.Orange;
            int index = int.Parse(btn.Tag.ToString());

            if (poradiHrace.Count < 4)
            {
                poradiHrace.Add(index);
                btn.Enabled = false;
            }
        }

        private void btnPotvrdit_Click(object sender, EventArgs e)
        {
            if (poradiHrace.Count != 4)
            {
                MessageBox.Show("Musíte seřadit všechny odpovědi.");
                return;
            }

            casTimer.Stop();

            bool spravne = true;

            for (int i = 0; i < 4; i++)
            {
                if (poradiHrace[i] != aktualniOtazka.SpravnePoradi[i])
                {
                    spravne = false;
                    break;
                }
            }

            if (spravne)
            {
                MessageBox.Show("Správně! Postupujete do hry.");

                HraForm hra = new HraForm();
                this.Hide();
                hra.ShowDialog();
                this.Close();
            }
            else
            {
                KonecPokusu();
            }
        }

        private void KonecPokusu()
        {
            pokusy++;

            if (pokusy >= MAX_POKUSU)
            {
                MessageBox.Show("Neuspěli jste v rozstřelu. Konec hry.");

                StartForm menu = new StartForm();
                this.Hide();
                menu.ShowDialog();
                this.Close();
            }
            else
            {
                MessageBox.Show($"Špatně. Pokus {pokusy} z {MAX_POKUSU}");

                ResetTlacitek();
                NactiOtazku();
                SpustTimer();
            }
        }

        private void ResetTlacitek()
        {
            foreach (Button btn in tlacitka) 
            {
                btn.Enabled = true;
                StyleButton(btn);
            }
        }

        private void VykresliPozadi(Graphics g, Rectangle rect)
        {
            using (LinearGradientBrush brush = new LinearGradientBrush(
                rect,
                Color.FromArgb(30, 30, 30),
                Color.Black,
                LinearGradientMode.Vertical))
            {
                g.FillRectangle(brush, rect);
            }

            using (Pen pen = new Pen(Color.FromArgb(50, 255, 100, 0), 3))
            {
                int step = 40;
                for (int y = 0; y < rect.Height; y += step)
                {
                    g.DrawLine(pen, 0, y, rect.Width, y);
                }
            }
        }

        private void RozstrelForm_Paint(object sender, PaintEventArgs e)
        {
            VykresliPozadi(e.Graphics, this.ClientRectangle);
        }

        private void StyleButton(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.BackColor = Color.White;
            btn.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            btn.FlatAppearance.MouseOverBackColor = Color.Orange; 
        }
    }
}
