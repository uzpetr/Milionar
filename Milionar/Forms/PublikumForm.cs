using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Milionar.Forms
{
    public partial class PublikumForm : Form
    {
        private Timer timer;
        private int[] cilove;
        private int[] aktualni = new int[4];

        public PublikumForm(int[] procenta, List<int> aktivniOdpovedi)
        {
            InitializeComponent();

            cilove = procenta;

            this.KeyPreview = true;
            this.KeyDown += PublikumForm_KeyDown;

            NastavViditelnost(aktivniOdpovedi);

            SpustAnimaci();
        }

        private void NastavViditelnost(List<int> aktivni)
        {
            progressBarA.Visible = aktivni.Contains(0);
            progressBarB.Visible = aktivni.Contains(1);
            progressBarC.Visible = aktivni.Contains(2);
            progressBarD.Visible = aktivni.Contains(3);

            lblA.Visible = aktivni.Contains(0);
            lblB.Visible = aktivni.Contains(1);
            lblC.Visible = aktivni.Contains(2);
            lblD.Visible = aktivni.Contains(3);
        }

        private void SpustAnimaci()
        {
            timer = new Timer();
            timer.Interval = 20;
            timer.Tick += Timer_Tick;
            timer.Start();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            bool hotovo = true;

            for (int i = 0; i < 4; i++)
            {
                if (aktualni[i] < cilove[i])
                {
                    aktualni[i]++;
                    hotovo = false;
                }
            }

            progressBarA.Value = aktualni[0];
            progressBarB.Value = aktualni[1];
            progressBarC.Value = aktualni[2];
            progressBarD.Value = aktualni[3];

            lblA.Text = aktualni[0] + " %";
            lblB.Text = aktualni[1] + " %";
            lblC.Text = aktualni[2] + " %";
            lblD.Text = aktualni[3] + " %";

            if (hotovo)
            {
                timer.Stop();
            }
        }

        private void btnZavrit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void PublikumForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                this.Close();
            }
        }
    }
}
