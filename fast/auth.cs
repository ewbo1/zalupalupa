using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace fast.models
{
    public partial class auth : Form
    {
        public auth()
        {
            InitializeComponent();
        }
        string connectionString = @"Data Source=DESKTOP-SQAR689;Initial Catalog=demoDB;Integrated Security=True;Trust Server Certificate=True";

        private void button1_Click(object sender, EventArgs e)
        {
            SpisokTovarov Tovar = new SpisokTovarov();
            Tovar.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(textBoxLogin.Text) && !string.IsNullOrWhiteSpace(textBoxPassword.Text))
                {
                    string login = textBoxLogin.Text.Trim();
                    string password = textBoxPassword.Text.Trim();
                    string sql = "select * from [dbo].Users$ where Login = @login and Password = @password";
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
                        using (SqlCommand cmd = new SqlCommand(sql, conn))
                        {
                            cmd.Parameters.AddWithValue("@login", login);
                            cmd.Parameters.AddWithValue("@password", password);
                            using (var r = cmd.ExecuteReader())
                            {
                                if (r.Read())
                                {
                                    Users user = new Users((string)r[1], (string)r[2], (string)r[3], (string)r[4]);
                                     
                                    SpisokTovarov Tovar = new SpisokTovarov(user);
                                    Tovar.Show();
                                    this.Hide();

                                }
                                else MessageBox.Show("Ошибка: неверный логин/пароль", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
                else MessageBox.Show("Ошибка: введите логин/пароль", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex) {
                MessageBox.Show("Ошибка" + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
