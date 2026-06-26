using System;
using System.Linq;
using System.Windows.Forms;

namespace pir2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            int n = (int)numSize.Value;
            int[] numbers = new int[n];

            Random rng = new Random();
            lstNumbers.Items.Clear();

            for (int i = 0; i < n; i++)
            {
                numbers[i] = rng.Next(1, 101);
                lstNumbers.Items.Add($"[{i}]: {numbers[i]}");
            }

            int maxVal = numbers[0];
            int minVal = numbers[0];
            int maxIndex = 0;
            int minIndex = 0;

            for (int i = 1; i < numbers.Length; i++)
            {
                if (numbers[i] > maxVal)
                {
                    maxVal = numbers[i];
                    maxIndex = i;
                }
                if (numbers[i] < minVal)
                {
                    minVal = numbers[i];
                    minIndex = i;
                }
            }

            lblResult.Text = $"Максимум: {maxVal} (индекс {maxIndex})\n" +
                             $"Минимум: {minVal} (индекс {minIndex})";
        }

        private void lblResult_Click(object sender, EventArgs e)
        {

        }
    }
}