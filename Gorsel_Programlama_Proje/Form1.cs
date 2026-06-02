using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace Gorsel_Programlama_Proje
{
    public partial class Form1 : Form
    {
        SqlConnection baglanti = new SqlConnection(@"Data Source=AsusKerim\SQLEXPRESS;Initial Catalog=ZeroZeroDB;Integrated Security=True");
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
           
        }

        private void girisBtn_Click(object sender, EventArgs e)
        {
            int sayi;

            bool kontrol = int.TryParse(sifreTxt.Text, out sayi);

            if (kontrol == false)
            {
                MessageBox.Show("Şifre sadece sayılardan oluşmalıdır!");
            }
            else
            {
                baglanti.Open();

                SqlCommand komut = new SqlCommand(
                "SELECT * FROM Kullanicilar WHERE KullaniciAdi=@kadi AND Sifre=@sifre",
                baglanti);

                komut.Parameters.AddWithValue("@kadi", kullaniciAdiTxt.Text);
                komut.Parameters.AddWithValue("@sifre", sifreTxt.Text);

                SqlDataReader dr = komut.ExecuteReader();

                if (dr.Read())
                {
                    Form3 frm = new Form3();
                    frm.Show();

                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Kullanıcı adı veya şifre hatalı!");
                }

                baglanti.Close();
            }
        }
    }
}
