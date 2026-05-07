using Milionar.Managers;
using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace Milionar.Forms
{
    public partial class SkoreForm : Form
    {
        public SkoreForm()
        {
            InitializeComponent();
        }

        private void SkoreForm_Load(object sender, EventArgs e)
        {
            var skore = SkoreManager.NactiSkore();

            var serazene = skore
                .OrderByDescending(v => v.Castka) 
                .ThenByDescending(v => v.DatumCas) 
                .Select((v, index) => new
                {
                    Pořadí = index + 1,
                    v.JmenoHrace,
                    v.Castka,
                    v.DatumCas
                })
                .ToList();

            dataGridViewSkore.DataSource = serazene;

            dataGridViewSkore.Columns["JmenoHrace"].HeaderText = "Jméno";
            dataGridViewSkore.Columns["Castka"].HeaderText = "Výhra";
            dataGridViewSkore.Columns["Castka"].DefaultCellStyle.Format = "N0";
            dataGridViewSkore.Columns["DatumCas"].HeaderText = "Datum";
            dataGridViewSkore.Columns["DatumCas"].DefaultCellStyle.Format = "yyyy-MM-dd HH:mm";

            this.CancelButton = btnZpet;
        }

        private void btnZpet_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
