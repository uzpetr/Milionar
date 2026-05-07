using Milionar.Forms;
using Milionar.Managers;
using Milionar.Models;
using Milionar.Services;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace Milionar
{
    public partial class HraForm : Form
    {

        public HraForm()
        {
            InitializeComponent();
        }

        public int AktualniVyhra { get; set; }
        private VyberOtazka aktualniOtazka;
        private HraManager hra;
        private OtazkaManager manager;

        private Random rnd = new Random();
        private Button[] tlacitka;
        private List<int> aktivniOdpovedi = new List<int> { 0, 1, 2, 3 };

        private List<int> castky = new List<int>()
        {
            10000000,
            5000000,
            2500000,
            1250000,
            640000,
            320000,
            160000,
            80000,
            40000,
            20000,
            10000,
            5000,
            3000,
            2000,
            1000
        };

        private void Form1_Load(object sender, EventArgs e)
        {
            for (int i = 0; i < castky.Count; i++)
            {
                int poradi = castky.Count - i;
                lstCastky.Items.Add($"{poradi,2}  {castky[i]:N0} Kč");
            }

            NastavTlacitka();
            lblOtazka.BackColor = Color.FromArgb(150, 0, 0, 0);
            lblNazev.BackColor = Color.FromArgb(150, 0, 0, 0);

            hra = new HraManager();

            var service = new OtazkaService();
            var vsechny = service.NactiOtazky<VyberOtazka>("otazky.json");
            
            manager = new OtazkaManager(vsechny);

            DalsiOtazka();
        }

        private void ZobrazOtazku()
        {
            lblOtazka.Text = aktualniOtazka.Text;

            btnA.Text = aktualniOtazka.Odpovedi[0];
            btnB.Text = aktualniOtazka.Odpovedi[1];
            btnC.Text = aktualniOtazka.Odpovedi[2];
            btnD.Text = aktualniOtazka.Odpovedi[3];
        }

        private void NastavTlacitka()
        {
            tlacitka = new Button[] { btnA, btnB, btnC, btnD };
        }

        private void PovolitTlacitka(bool stav)
        {
            btnA.Enabled = stav;
            btnB.Enabled = stav;
            btnC.Enabled = stav;
            btnD.Enabled = stav;
        }

        private void Odpoved_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            int index = int.Parse(btn.Tag.ToString());

            ZkontrolujOdpoved(index);
        }

        private void ZkontrolujOdpoved(int index)
        {
            PovolitTlacitka(false);

            Button kliknute = tlacitka[index];
            Button spravne = tlacitka[aktualniOtazka.SpravnyIndex];

            kliknute.BackColor = Color.Orange;
            bool blik = false;

            Timer blikaciTimer = new Timer();
            int pocetBlicku = 0;
            int maxBlicku = 6; 

            blikaciTimer.Interval = 300;
            blikaciTimer.Tick += (s, e) =>
            {
                kliknute.BackColor = blik ? Color.Orange : Color.FromArgb(30, 30, 30);
                blik = !blik;

                pocetBlicku++;
                if (pocetBlicku >= maxBlicku)
                {
                    blikaciTimer.Stop();
                    blikaciTimer.Dispose();

                    if (index == aktualniOtazka.SpravnyIndex)
                    {
                        kliknute.BackColor = Color.Green;
                        hra.SpravnaOdpoved();
                        MessageBox.Show($"Správně! Máte {hra.PosledniVyhra} Kč.");
                        DalsiOtazka();

                        if (hra.JeVyhra())
                        {
                            MessageBox.Show("Gratulujeme! Vyhrál jste hlavní cenu a stal jste se novým milionářem!");
                            KonecHry(true);
                            return;
                        }
                    }
                    else
                    {
                        kliknute.BackColor = Color.Red;
                        spravne.BackColor = Color.Green;

                        int castka = hra.VyhraPriChybe();
                        MessageBox.Show($"Špatně! Odcházíte s částkou {castka} Kč.");
                        KonecHry(false);
                    }

                    PovolitTlacitka(true);
                }
            };

            blikaciTimer.Start();
        }

        private void KonecHry(bool dobrovolne)
        {
            if (lstCastky.SelectedIndex < 0)
                return;

            int castka;

            if (dobrovolne)
                castka = hra.VyhraPriOdstoupeni();
            else
                castka = hra.VyhraPriChybe();

            using (var form = new JmenoForm())
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    var vysledek = new VysledekHry(form.ZadaneJmeno, castka);

                    SkoreManager.PridatVysledek(vysledek);
                }
            }

            StartForm menu = new StartForm();
            this.Hide();
            menu.ShowDialog();
            this.Close();
        }

        private void Napoveda_50_50(object sender, EventArgs e)
        {
            List<int> spatne = new List<int>();

            for (int i = 0; i < 4; i++)
            {
                if (i != aktualniOtazka.SpravnyIndex)
                    spatne.Add(i);
            }

            spatne = spatne.OrderBy(x => rnd.Next()).ToList();

            aktivniOdpovedi.Clear();
            aktivniOdpovedi.Add(aktualniOtazka.SpravnyIndex);
            aktivniOdpovedi.Add(spatne[2]); 

            tlacitka[spatne[0]].Enabled = false;
            tlacitka[spatne[1]].Enabled = false;
            tlacitka[spatne[0]].Visible = false;
            tlacitka[spatne[1]].Visible = false;

            btn50_50.Enabled = false;
        }

        private void NapovedaPritel(object sender, EventArgs e)
        {
            var pritel = new PritelForm(aktualniOtazka);
            pritel.ShowDialog();

            btnPritel.Enabled = false;
        }
         
        private void NapovedaPublikum(object sender, EventArgs e)
        {
            var aktivni = ZiskejAktivniOdpovedi(); 

            var logika = new Publikum();
            var procenta = logika.Vypocitej(aktualniOtazka, aktivni);

            var form = new PublikumForm(procenta, aktivni);
            form.ShowDialog();

            btnPublikum.Enabled = false;
        }

        private List<int> ZiskejAktivniOdpovedi()
        {
            return aktivniOdpovedi.ToList();
        }

        private void ZvyrazniCastku()
        {
            int kolo = hra.Kolo;
            int index = castky.Count - kolo;

            if (index >= 0 && index < lstCastky.Items.Count)
            {
                lstCastky.SelectedIndex = index;
                lstCastky.TopIndex = index;
            }
        }

        private void DalsiOtazka()
        {
            ResetTlacitek();

            aktivniOdpovedi = new List<int> { 0, 1, 2, 3 };

            hra.DalsiKolo();

            ZvyrazniCastku();

            var obtiznost = hra.DejObtiznost();
            aktualniOtazka = manager.Dalsi(obtiznost);

            if (aktualniOtazka == null)
            {
                MessageBox.Show("Došly otázky!");
                return;
            }

            ZobrazOtazku();
        }

        private void lstCastky_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) return;

            bool jeGarantovana = (e.Index == 10 || e.Index == 5 || e.Index == 0);

            Color backColor = Color.Black;
            Color textColor = Color.White;

            if ((e.State & DrawItemState.Selected) == DrawItemState.Selected)
                backColor = Color.Orange;

            if (jeGarantovana)
                textColor = Color.Gold;

            using (SolidBrush b = new SolidBrush(backColor))
                e.Graphics.FillRectangle(b, e.Bounds);

            using (SolidBrush b = new SolidBrush(textColor))
                e.Graphics.DrawString(lstCastky.Items[e.Index].ToString(), e.Font, b, e.Bounds);

            e.DrawFocusRectangle();
        }

        private void ResetTlacitek()
        {
            foreach (Button btn in tlacitka)
            {
                btn.Enabled = true;
                btn.Visible = true;
                btn.ForeColor = Color.White;
                btn.BackColor = Color.FromArgb(30, 30, 30);
            }
        }

        private void btnKonec_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show(
                "Opravdu chcete ukončit hru?",
                "Potvrzení",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                KonecHry(true);
            }
        }

        private void VykresliPozadiHry(Graphics g, Rectangle rect)
        {
            using (LinearGradientBrush brush = new LinearGradientBrush(
                rect,
                Color.FromArgb(10, 10, 50),
                Color.Black,
                LinearGradientMode.Vertical))
            {
                g.FillRectangle(brush, rect);
            }

            Rectangle spotlight = new Rectangle(rect.Width / 4, 0, rect.Width / 2, rect.Height / 2);
            using (GraphicsPath path = new GraphicsPath())
            {
                path.AddEllipse(spotlight);
                using (PathGradientBrush pBrush = new PathGradientBrush(path))
                {
                    pBrush.CenterColor = Color.FromArgb(80, 255, 255, 255);
                    pBrush.SurroundColors = new Color[] { Color.Transparent };
                    g.FillEllipse(pBrush, spotlight);
                }
            }
        }

        private void HraForm_Paint(object sender, PaintEventArgs e)
        {
            VykresliPozadiHry(e.Graphics, this.ClientRectangle);
        }
    }
}
