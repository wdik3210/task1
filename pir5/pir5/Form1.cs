using System;
using System.Linq;
using System.Windows.Forms;

namespace pir5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnShift_Click(object sender, EventArgs e)
        {
            try
            {
                string[] parts = txtInput.Text.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

                if (parts.Length == 0)
                {
                    MessageBox.Show("Массив пуст");
                    return;
                }

                int[] numbers = parts.Select(int.Parse).ToArray();
                lblOriginal.Text = "До: [" + string.Join(", ", numbers) + "]";

                if (numbers.Length > 1)
                {
                    int lastElement = numbers[numbers.Length - 1];

                    for (int i = numbers.Length - 1; i > 0; i--)
                    {
                        numbers[i] = numbers[i - 1];
                    }
                    numbers[0] = lastElement;
                }
                lblResult.Text = "После: [" + string.Join(", ", numbers) + "]";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка ввода: " + ex.Message);
            }
        }
    }
}