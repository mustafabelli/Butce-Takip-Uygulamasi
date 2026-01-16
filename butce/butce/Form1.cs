using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace butce
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            
            if (textBox1.Text != "" && textBox2.Text != "")
            {
                
                if (radioButton1.Checked == true)
                {
                    listBox1.Items.Add(textBox1.Text);
                    listBox2.Items.Add(textBox2.Text);
                }
                
                else if (radioButton2.Checked == true)
                {
                    listBox3.Items.Add(textBox1.Text);
                    listBox4.Items.Add(textBox2.Text);
                }
                else
                {
                    MessageBox.Show("Lütfen Gelir veya Gider seçeneklerin birini işaretleyiniz");
                }
            }
            else
            {
                MessageBox.Show("Lütfen başlık ve tutar giriniz");
            }

            
            double gelirtoplam = 0;
            double gidertoplam = 0;
            double geneltoplam = 0;

            foreach (string i in listBox2.Items)
            {
                gelirtoplam += Convert.ToDouble(i);
            }

            
            foreach (string i in listBox4.Items)
            {
                gidertoplam += Convert.ToDouble(i);
            }

            
            geneltoplam = gelirtoplam - gidertoplam;

           
            label5.Text = gelirtoplam.ToString();
            label6.Text = gidertoplam.ToString();
            label8.Text = geneltoplam.ToString();
        }

        private void button2_Click(object sender, EventArgs e)
        {
           
            if (listBox1.SelectedIndex != -1)
            {
                int secili = listBox1.SelectedIndex;
                listBox1.Items.RemoveAt(secili);
                listBox2.Items.RemoveAt(secili);
            }
           
            else if (listBox3.SelectedIndex != -1)
            {
                int secili = listBox3.SelectedIndex;
                listBox3.Items.RemoveAt(secili);
                listBox4.Items.RemoveAt(secili);
            }
            else
            {
                MessageBox.Show("Lütfen bir öğe seçip ondan sonra silme işlemi yapınız.");
            }

            double gelirtoplam = 0;
            double gidertoplam = 0;
            double geneltoplam = 0;

            foreach (string i in listBox2.Items)
            {
                gelirtoplam += Convert.ToDouble(i);
            }
            foreach (string i in listBox4.Items)
            {
                gidertoplam += Convert.ToDouble(i);
            }

            geneltoplam = gelirtoplam - gidertoplam;
            label5.Text = gelirtoplam.ToString();
            label6.Text = gidertoplam.ToString();
            label8.Text = geneltoplam.ToString();
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            listBox2.SelectedIndex = listBox1.SelectedIndex;
        }

        private void listBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            listBox1.SelectedIndex = listBox2.SelectedIndex;
        }

        private void listBox3_SelectedIndexChanged(object sender, EventArgs e)
        {
            listBox4.SelectedIndex = listBox3.SelectedIndex;
        }

        private void listBox4_SelectedIndexChanged(object sender, EventArgs e)
        {
            listBox3.SelectedIndex = listBox4.SelectedIndex;
        }
    }
}
