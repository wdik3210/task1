using System;
using System.Windows.Forms;

namespace pir4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnReverse_Click(object sender, EventArgs e)
        {
            try
            {
                string input = txtInput.Text;
                string[] parts = input.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

                if (parts.Length < 5)
                {
                    MessageBox.Show("Введите как минимум 5 чисел");
                    return;
                }

                int[] originalArray = new int[5];
                for (int i = 0; i < 5; i++)
                {
                    originalArray[i] = int.Parse(parts[i]);
                }

                int[] reversedArray = new int[5];
                for (int i = 0; i < 5; i++)
                {
                    reversedArray[i] = originalArray[4 - i];
                }
                lblOriginal.Text = "Исходный: " + string.Join(", ", originalArray);
                lblResult.Text = "Новый: " + string.Join(", ", reversedArray);
            }
            catch (FormatException)
            {
                MessageBox.Show("Ошибка! Вводите только целые числа.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Произошла ошибка: " + ex.Message);
            }
        }
    }
}