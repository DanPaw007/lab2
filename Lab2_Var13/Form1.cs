using System;
using System.Windows.Forms;

namespace Lab2_Var13
{
    public partial class Form1 : Form
    {
        int[] B = new int[20];
        Random rnd = new Random();

        public Form1()
        {
            InitializeComponent();
        }

        private void btnFill_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
            for (int i = 0; i < B.Length; i++)
            {
                B[i] = rnd.Next(-50, 51);
                listBox1.Items.Add($"B[{i}] = {B[i]}"); 
            }
        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            int count = 0;
            int index = -1;
            int value = 0;

            for (int i = 0; i < B.Length; i++)
            {
                if (B[i] > 0)
                {
                    count++;
                    if (count == 3)
                    {
                        index = i;
                        value = B[i];
                        break;
                    }
                }
            }

            if (index != -1)
            {
                MessageBox.Show($"3-й додатній елемент: {value}\nЙого індекс: {index}",
                                "Результат",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("У масиві немає трьох додатніх елементів!", 
                                "Результат",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
            }
        }
    }
}
