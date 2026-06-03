using fast.models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace fast
{
    public partial class SpisokTovarov : Form
    {
        Users user;
        public SpisokTovarov( Users user = null)
        {
            InitializeComponent();
            this.user = user;
        }
        string connectionString = @"Data Source=DESKTOP-SQAR689;Initial Catalog=demoDB;Integrated Security=True;Trust Server Certificate=True";

        private void button1_Click(object sender, EventArgs e)
        {
            auth auth = new auth();
            auth.Show();
            this.Hide();

        }

        private void SpisokTovarov_Load(object sender, EventArgs e)
        {
            flowLayoutPanel1.Controls.Clear();

            var card = new TovarCard();

            foreach ()
        }
    }
}
