using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Milionar.Forms
{
    public partial class JmenoForm : Form
    {
        public JmenoForm()
        {
            InitializeComponent();
        }

        public string ZadaneJmeno { get; private set; }

        private void btn_Ok_Click(object sender, EventArgs e)
        {
            ZadaneJmeno = txtJmeno.Text;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
