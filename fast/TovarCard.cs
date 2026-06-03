using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace fast
{
    public partial class TovarCard : UserControl
    {
        public TovarCard()
        {
            InitializeComponent();
            ClickReg(this);
        }
       


        private void TovarCard_Load(object sender, EventArgs e)
        {

        }

        public void setData (string article, string name, string description, double count, double skidka)
        {
            labelName.Text = "Название: " + name;
            labelArt.Text = "Артикул: " + article;
            labelCount.Text = "Цена: " + count;
            labelDesc.Text = "Описание: " + description;
            labelDesc.Text = "Скидка: " + skidka;
            if (skidka > 0)
            {
                panelSkidka.BackColor = ColorTranslator.FromHtml("#FFFFFF");
            }

        }

        public void ClickReg(Control parent)
        {
            foreach (Control control in parent.Controls) 
            {
                control.Click += ClickCard;
                if (control.HasChildren)
                {
                    ClickReg(control);
                }


            }

        }

        public void ClickCard(object sender, EventArgs e)
        {
            this.OnClick(e);

        }

    }
}
