using System;
using System.Windows.Forms;

namespace pir3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnAnalyze_Click(object sender, EventArgs e)
        {
            int[] numbers = new int[15];
            Random rng = new Random();

            lstNumbers.Items.Clear();
            int evenCount = 0;
            int oddCount = 0;

            for (int i = 0; i < numbers.Length; i++)
            {
                numbers[i] = rng.Next(10, 51);
                lstNumbers.Items.Add(numbers[i]);
            }

            foreach (int num in numbers)
            {
                if (num % 2 == 0)
                {
                    evenCount++;
                }
                else
                {
                    oddCount++;
                }
            }
            lblResult.Text = $"Четных чисел: {evenCount}\nНечетных чисел: {oddCount}";
        }
    }
}