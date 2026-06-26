using System;
using System.Linq;
using System.Windows.Forms;

namespace pir6
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // Этот метод вызывается при загрузке формы. 
        // Мы оставили его, чтобы дизайнер (Designer.cs) не выдавал ошибку.
        private void Form1_Load(object sender, EventArgs e)
        {
            // Здесь можно ничего не писать
        }

        private void btnCount_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. Считываем ввод пользователя из TextBox
                string[] parts = txtInput.Text.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

                if (parts.Length < 10)
                {
                    MessageBox.Show("Пожалуйста, введите как минимум 10 чисел через пробел.");
                    return;
                }

                // Создаем массив и заполняем его числами
                int[] numbers = new int[10];
                for (int i = 0; i < 10; i++)
                {
                    numbers[i] = int.Parse(parts[i]);
                }

                // Очищаем ListBox перед новым выводом
                // ВАЖНО: В дизайнере элемент lstResults должен быть типом ListBox!
                lstResults.Items.Clear();

                // 2. Алгоритм подсчета через вложенные циклы
                // Массив-флаг помогает не считать одно и то же число дважды
                bool[] counted = new bool[10];

                for (int i = 0; i < numbers.Length; i++)
                {
                    if (counted[i]) continue; // Если число уже посчитано, идем дальше

                    int count = 1; // Текущее число встретилось минимум 1 раз

                    for (int j = i + 1; j < numbers.Length; j++)
                    {
                        if (numbers[i] == numbers[j])
                        {
                            count++;
                            counted[j] = true; // Помечаем дубликат как обработанный
                        }
                    }

                    // 3. Добавляем результат в ListBox
                    lstResults.Items.Add($"Число {numbers[i]} встречается {count} раз(а)");
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Ошибка: вводите только целые числа!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Произошла непредвиденная ошибка: " + ex.Message);
            }
        }
    }
}