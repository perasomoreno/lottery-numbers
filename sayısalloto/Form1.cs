using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.OleDb;

namespace sayısalloto
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button4_Click(object sender, EventArgs e)
        {

        }
        Random rnd = new Random();
        int sayi1, sayi2, sayi3, sayi4, sayi5, sayi6;

        private void button7_Click(object sender, EventArgs e)
        {

        }

        OleDbConnection baglanti = new OleDbConnection("Provider=Microsoft.Jet.OLEDB.4.0;Data source=Database3.mdb");
        int sayac = 0;
        private void Btnbaşla_Click(object sender, EventArgs e)
        {
            timer1.Start();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            sayac++;
            if (sayac == 2)
            {
                sayi1 = rnd.Next(1, 55);
                button1.Text = sayi1.ToString();
            }
            if (sayac == 4)
            {
                sayi2 = rnd.Next(1, 55);
                for (int i = 0; i < 1000; i++)
                {
                    if (sayi1 == sayi2)
                    {
                        sayi2 = rnd.Next(1, 55);
                    }
                    else
                    {
                        break;
                    }
                }
                button2.Text = sayi2.ToString();
            }
            if (sayac == 6)
            {
                sayi3 = rnd.Next(1, 55);
                for (int i = 0; i < 1000; i++)
                {
                    if (sayi1 == sayi2 || sayi2 == sayi3)
                    {
                        sayi3 = rnd.Next(1, 55);
                    }
                    else
                    {
                        break;
                    }
                }
                button3.Text = sayi3.ToString();

            }
            if (sayac == 8)
            {
                sayi4 = rnd.Next(1, 55);
                for (int i = 0; i < 1000; i++)
                {
                    if (sayi1 == sayi2 || sayi2 == sayi3 || sayi3 == sayi4)
                    {
                        sayi4 = rnd.Next(1, 55);
                    }
                    else
                    {
                        break;
                    }
                }
                button4.Text = sayi4.ToString();
            }
            if (sayac == 10)
            {
                sayi5 = rnd.Next(1, 55);
                for (int i = 0; i < 1000; i++)
                {
                    if (sayi1 == sayi2 || sayi2 == sayi3 || sayi3 == sayi4 || sayi4 == sayi5)
                    {
                        sayi5 = rnd.Next(1, 55);
                    }
                    else
                    {
                        break;
                    }
                }
                button5.Text = sayi5.ToString();

            }
            if (sayac == 12)
            {
                sayi6 = rnd.Next(1, 55);
                for (int i = 0; i < 1000; i++)
                {
                    if (sayi1 == sayi2 || sayi2 == sayi3 || sayi3 == sayi4 || sayi4 == sayi5 || sayi5 == sayi6)
                    {
                        sayi6 = rnd.Next(1, 55);
                    }
                    else
                    {
                        break;
                    }
                }
                button6.Text = sayi6.ToString();

            }
            if (sayac == 14)
            {
                button1.Text = "";
                button2.Text = "";
                button3.Text = "";
                button4.Text = "";
                button5.Text = "";
                button6.Text = "";
            }
            if (sayac == 16)
            {
                button1.Text = sayi1.ToString();
                button2.Text = sayi2.ToString();
                button3.Text = sayi3.ToString();
                button4.Text = sayi4.ToString();
                button5.Text = sayi5.ToString();
                button6.Text = sayi6.ToString();
            }
            if (sayac == 18)
            {
                button1.Text = "";
                button2.Text = "";
                button3.Text = "";
                button4.Text = "";
                button5.Text = "";
                button6.Text = "";
            }
            if (sayac == 20)
            {
                button1.Text = sayi1.ToString();
                button2.Text = sayi2.ToString();
                button3.Text = sayi3.ToString();
                button4.Text = sayi4.ToString();
                button5.Text = sayi5.ToString();
                button6.Text = sayi6.ToString();
            }
            if (sayac == 21)
            {
                baglanti.Open();
                OleDbCommand komut = new OleDbCommand();
                komut.Connection = baglanti;
                komut.CommandText = "INSERT INTO Tablo1(sayı1,sayı2,sayı3,sayı4,sayı5,sayı6)VALUES('" + button1.Text +
                "','" + button2.Text + "','" + button3.Text + "','" + button4.Text + "','" + button5.Text + "', '" + button6.Text + "')";


                komut.ExecuteNonQuery();
                baglanti.Close();
                MessageBox.Show("sayılar veritabanına kaydedildi...");
            }
            if (sayac == 22)
            {
                listView1.Items.Clear();
                baglanti.Open();
                OleDbCommand komut = new OleDbCommand();
                komut.Connection = baglanti;
                komut.CommandText = ("select*from Tablo1");
                OleDbDataReader oku = komut.ExecuteReader();

                while (oku.Read())
                {
                    ListViewItem ekle = new ListViewItem();
                    ekle.Text = oku["sayı1"].ToString();
                    ekle.SubItems.Add(oku["sayı2"].ToString());
                    ekle.SubItems.Add(oku["sayı3"].ToString());
                    ekle.SubItems.Add(oku["sayı4"].ToString());
                    ekle.SubItems.Add(oku["sayı5"].ToString());
                    ekle.SubItems.Add(oku["sayı6"].ToString());
                    listView1.Items.Add(ekle);
                }
                baglanti.Close();
            }
        }
    } 
}
