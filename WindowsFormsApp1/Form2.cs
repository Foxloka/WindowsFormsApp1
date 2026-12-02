using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form3 form3 =  new Form3();
            form3.ShowDialog();
        }

        private void Selection_tarif(object sender, EventArgs e)
        {
            switch (comboBox1.SelectedItem.ToString())
            {
                case "Базовый":
                    textBox1.Text = Repozitories.Tarifs[0].Price_month.ToString();
                    textBox2.Text = Repozitories.Tarifs[0].Count_vissits.ToString();
                    textBox3.Text = "";
                    textBox4.Text = "";
                    textBox5.Text = "";
                    textBox6.Text = "";
                    checkBox1.Checked = false;
                    checkBox2.Checked = false;
                    checkBox3.Checked = false;
                    break;
                case "Стандартный":
                    textBox1.Text = Repozitories.Tarifs[1].Price_month.ToString();
                    textBox2.Text = Repozitories.Tarifs[1].Count_vissits.ToString();
                    textBox3.Text = Repozitories.Tarifs[1].Price_group.ToString();
                    textBox4.Text = Repozitories.Tarifs[1].Price_pool.ToString();
                    textBox5.Text = Repozitories.Tarifs[1].Price_sauna.ToString();
                    textBox6.Text = "";
                    break;
                case "Премиум":
                    textBox1.Text = Repozitories.Tarifs[2].Price_month.ToString();
                    textBox2.Text = Repozitories.Tarifs[2].Count_vissits.ToString();
                    textBox3.Text = Repozitories.Tarifs[2].Price_group.ToString();
                    textBox4.Text = Repozitories.Tarifs[2].Price_pool.ToString();
                    textBox5.Text = Repozitories.Tarifs[2].Price_sauna.ToString();
                    textBox6.Text = "";
                    break;
            }
            refresh_sum();
        }

        private void Lenght_tarifs(object sender, EventArgs e)
        {
            refresh_sum();
        }
        private void refresh_sum()
        {

            double sum = 0;
            sum += checkBox1.Checked ? Convert.ToInt32(textBox3.Text) : 0;
            sum += checkBox2.Checked ? Convert.ToInt32(textBox4.Text) : 0;
            sum += checkBox3.Checked ? Convert.ToInt32(textBox5.Text) : 0;
            switch (comboBox2.SelectedItem.ToString())
            {
                case "1 месяц":
                    sum += Convert.ToInt32(textBox1.Text);

                    break;
                case "3 месяца":
                    sum += (Convert.ToInt32(textBox1.Text) * 3);
                    break;
                case "6 месяцов":
                    sum += (Convert.ToInt32(textBox1.Text) * 6);
                    break;
                case "1 год":
                    sum += (Convert.ToInt32(textBox1.Text) * 12);
                    sum *= 0.9;
                    break;

            }
            textBox6.Text = sum.ToString();
        }

        private void Select_dop_uslug(object sender, EventArgs e)
        {
            refresh_sum();
        }
    }
}
