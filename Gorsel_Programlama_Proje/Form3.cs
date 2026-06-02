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
    public partial class Form3 : Form
    {
        SqlConnection baglanti = new SqlConnection(@"Data Source=AsusKerim\SQLEXPRESS;Initial Catalog=ZeroZeroDB;Integrated Security=True");
        void Listele()
        {
            SqlDataAdapter da = new SqlDataAdapter(
            "SELECT * FROM Plaklar", baglanti);

            DataTable dt = new DataTable();

            da.Fill(dt);

            dataGridView1.DataSource = dt;
        }
        public Form3()
        {
            InitializeComponent();
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            baglanti.Open();

            SqlCommand komut = new SqlCommand(
            "INSERT INTO Plaklar (PlakAdi,Sanatci,Tur,Yil,Fiyat,Stok) VALUES (@p1,@p2,@p3,@p4,@p5,@p6)",
            baglanti);

            komut.Parameters.AddWithValue("@p1", plakAdiTxt.Text);
            komut.Parameters.AddWithValue("@p2", sanatciTxt.Text);
            komut.Parameters.AddWithValue("@p3", turCmb.Text);
            komut.Parameters.AddWithValue("@p4", yilNud.Value);
            komut.Parameters.AddWithValue("@p5", fiyatNud.Value);
            komut.Parameters.AddWithValue("@p6", stokNud.Value);

            komut.ExecuteNonQuery();

            baglanti.Close();

            MessageBox.Show("Plak eklendi");

            Listele();
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            // TODO: Bu kod satırı 'zeroZeroDBDataSet2.Plaklar' tablosuna veri yükler. Bunu gerektiği şekilde taşıyabilir, veya kaldırabilirsiniz.
            this.plaklarTableAdapter.Fill(this.zeroZeroDBDataSet2.Plaklar);
            turCmb.Items.Add("Rock");
            turCmb.Items.Add("Pop");
            turCmb.Items.Add("Hip Hop");
            turCmb.Items.Add("Electronic");
            turCmb.Items.Add("Jazz");
            turCmb.Items.Add("Alternative");
            turCmb.Items.Add("R&B");

            Listele();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                string id = dataGridView1.SelectedRows[0].Cells[0].Value.ToString();

                baglanti.Open();

                SqlCommand komut = new SqlCommand(
                "UPDATE Plaklar SET PlakAdi=@p1, Sanatci=@p2, Tur=@p3, Yil=@p4, Fiyat=@p5, Stok=@p6 WHERE PlakID=@id",
                baglanti);

                komut.Parameters.AddWithValue("@p1", plakAdiTxt.Text);
                komut.Parameters.AddWithValue("@p2", sanatciTxt.Text);
                komut.Parameters.AddWithValue("@p3", turCmb.Text);
                komut.Parameters.AddWithValue("@p4", yilNud.Value);
                komut.Parameters.AddWithValue("@p5", fiyatNud.Value);
                komut.Parameters.AddWithValue("@p6", stokNud.Value);

                komut.Parameters.AddWithValue("@id", id);

                komut.ExecuteNonQuery();

                baglanti.Close();

                MessageBox.Show("Plak güncellendi");

                Listele();
            }
        }

        private void sanatciTxt_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                string id = dataGridView1.SelectedRows[0].Cells[0].Value.ToString();

                baglanti.Open();

                SqlCommand komut = new SqlCommand(
                "DELETE FROM Plaklar WHERE PlakID=@p1",
                baglanti);

                komut.Parameters.AddWithValue("@p1", id);

                komut.ExecuteNonQuery();

                baglanti.Close();

                MessageBox.Show("Plak silindi");

                Listele();
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            plakAdiTxt.Clear();
            sanatciTxt.Clear();

            turCmb.SelectedIndex = -1;

            yilNud.Value = 1950;
            fiyatNud.Value = 0;
            stokNud.Value = 0;
        }
    }
}
