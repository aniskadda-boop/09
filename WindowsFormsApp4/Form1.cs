using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace WindowsFormsApp4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Инициализация ListBox
            listBox1.Items.Add("сложить");
            listBox1.Items.Add("вычесть");
            listBox1.Items.Add("умножить");
            listBox1.Items.Add("разделить");
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Получение значений из TextBox1 и TextBox2
            int num1 = int.Parse(textBox1.Text);
            int num2 = int.Parse(textBox2.Text);

            // Выбор операции
            string operation = listBox1.SelectedItem.ToString();

            // Вычисление результата
            int result = 0;
            switch (operation)
            {
                case "сложить":
                    result = num1 + num2;
                    break;
                case "вычесть":
                    result = num1 - num2;
                    break;
                case "умножить":
                    result = num1 * num2;
                    break;
                case "разделить":
                    if (num2 != 0)
                    {
                        result = num1 / num2;
                    }
                    else
                    {
                        MessageBox.Show("Деление на ноль невозможно!");
                        return;
                    }
                    break;
            }

            // Вывод результата в TextBox3
            button1.Text = result.ToString();
        }

        private void listBox1_SelectedIndexChanged_1(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }
    }
}
        
    

