using System;
using System.Windows.Forms;

namespace pir
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            int[] numbers = new int[10];
            string input = txtInput.Text;
            string[] parts = input.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            int sum = 0;

            if (parts.Length < 10)
            {
                MessageBox.Show("Dведите не менее 10 чисел через пробел", "Внимание");
                return;
            }

            try
            {
                for (int i = 0; i < 10; i++)
                {
                    numbers[i] = int.Parse(parts[i]);
                    sum += numbers[i];
                }
                lblResult.Text = "Сумма элементов: " + sum.ToString();
            }
            catch (FormatException)
            {
                MessageBox.Show("Ошибка: вводите только целые числа!", "Ошибка формата");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Произошла ошибка: " + ex.Message);
            }
        }
    }
}