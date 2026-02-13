using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Lab15WinFormsApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCalculate1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtX1.Text) || string.IsNullOrWhiteSpace(txtY1.Text))
            {
                MessageBox.Show("Заповніть всі поля!", "Помилка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!double.TryParse(txtX1.Text.Replace(',', '.'),
                System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, out double x))
            {
                MessageBox.Show("Введіть коректне число для x!", "Помилка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtX1.Focus();
                txtX1.SelectAll();
                return;
            }

            if (!double.TryParse(txtY1.Text.Replace(',', '.'),
                System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, out double y))
            {
                MessageBox.Show("Введіть коректне число для y!", "Помилка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtY1.Focus();
                txtY1.SelectAll();
                return;
            }

            if (Math.Abs(y + 1) < 1e-10)
            {
                MessageBox.Show("y не може дорівнювати -1 (ділення на нуль)!",
                    "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtY1.Focus();
                return;
            }

            if (Math.Abs(34 + x) < 1e-10)
            {
                MessageBox.Show("x не може дорівнювати -34 (ділення на нуль)!",
                    "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtX1.Focus();
                return;
            }

            double result = (x + y) / (y + 1) - (x * y - 12) / (34 + x);
            lblResult1.Text = $"Результат: {result:F6}";
            lblResult1.ForeColor = Color.DarkBlue;
        }

        private void btnConvert2_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtRadians2.Text))
            {
                MessageBox.Show("Введіть значення кута!", "Помилка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!double.TryParse(txtRadians2.Text.Replace(',', '.'),
                System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, out double radians))
            {
                MessageBox.Show("Введіть коректне числове значення!", "Помилка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtRadians2.Focus();
                return;
            }

            double totalDegrees = radians * 180.0 / Math.PI;

            int sign = totalDegrees < 0 ? -1 : 1;
            totalDegrees = Math.Abs(totalDegrees);

            int degrees = (int)totalDegrees;
            double remainingMinutes = (totalDegrees - degrees) * 60;
            int minutes = (int)remainingMinutes;
            double seconds = (remainingMinutes - minutes) * 60;

            string signStr = sign < 0 ? "-" : "";
            lblResult2.Text = $"{radians:F6} рад = {signStr}{degrees}° {minutes}' {seconds:F2}\"";
            lblResult2.ForeColor = Color.DarkGreen;
        }

        private void btnCheck3_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNumber3.Text))
            {
                MessageBox.Show("Введіть число!", "Помилка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtNumber3.Text, out int number))
            {
                MessageBox.Show("Введіть ціле число!", "Помилка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtNumber3.Focus();
                return;
            }

            if (number < 100 || number > 999)
            {
                MessageBox.Show("Число повинно бути тризначним (100-999)!", "Помилка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtNumber3.Focus();
                return;
            }

            int digit1 = number / 100;           
            int digit2 = (number / 10) % 10;     
            int digit3 = number % 10;            

            int sumOfDigits = digit1 + digit2 + digit3;
            long square = (long)number * number;
            long cubeOfSum = (long)sumOfDigits * sumOfDigits * sumOfDigits;

            bool result = (square == cubeOfSum);

            lblResult3.Text = result ? "true" : "false";
            lblResult3.ForeColor = result ? Color.Green : Color.Red;

            lblDetails3.Text = $"Сума цифр: {digit1}+{digit2}+{digit3} = {sumOfDigits}\n" +
                              $"Квадрат числа: {number}² = {square}\n" +
                              $"Куб суми цифр: {sumOfDigits}³ = {cubeOfSum}";
        }


        private void btnFind4_Click(object sender, EventArgs e)
        {
            TextBox[] nameBoxes = { txtName4_1, txtName4_2, txtName4_3 };
            TextBox[] timeBoxes = { txtTime4_1, txtTime4_2, txtTime4_3 };
            string[] names = new string[3];
            double[] times = new double[3];


            for (int i = 0; i < 3; i++)
            {
                if (string.IsNullOrWhiteSpace(nameBoxes[i].Text))
                {
                    MessageBox.Show($"Введіть ім'я спортсмена {i + 1}!", "Помилка",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    nameBoxes[i].Focus();
                    return;
                }
                names[i] = nameBoxes[i].Text.Trim();
            }

            for (int i = 0; i < 3; i++)
            {
                if (!double.TryParse(timeBoxes[i].Text.Replace(',', '.'),
                    System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture, out times[i]))
                {
                    MessageBox.Show($"Введіть коректний час для спортсмена {i + 1}!", "Помилка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    timeBoxes[i].Focus();
                    return;
                }

                if (times[i] <= 0)
                {
                    MessageBox.Show($"Час спортсмена {i + 1} повинен бути додатним!", "Помилка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    timeBoxes[i].Focus();
                    return;
                }
            }

            int winnerIndex = 0;
            double bestTime = times[0];

            for (int i = 1; i < 3; i++)
            {
                if (times[i] < bestTime)
                {
                    bestTime = times[i];
                    winnerIndex = i;
                }
            }

            lblResult4.Text = $"🏆 ПЕРЕМОЖЕЦЬ ЗАПЛИВУ: {names[winnerIndex]}\n" +
                             $"Результат: {bestTime:F2} секунд";
            lblResult4.ForeColor = Color.DarkGreen;
        }

        private void btnFind5_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
            lblCount5.Text = "";

            if (string.IsNullOrWhiteSpace(txtNumber5.Text))
            {
                MessageBox.Show("Введіть число!", "Помилка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!long.TryParse(txtNumber5.Text, out long n))
            {
                MessageBox.Show("Введіть ціле число!", "Помилка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtNumber5.Focus();
                return;
            }

            if (n <= 0)
            {
                MessageBox.Show("Число повинно бути натуральним (> 0)!", "Помилка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtNumber5.Focus();
                return;
            }

            if (n > 1000000000)
            {
                MessageBox.Show("Число занадто велике! Максимум: 1 000 000 000", "Помилка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            List<long> divisors = new List<long>();

            for (long i = 1; i * i <= n; i++)
            {
                if (n % i == 0)
                {
                    divisors.Add(i);
                    if (i != n / i)
                        divisors.Add(n / i);
                }
            }

            divisors.Sort();

            foreach (long d in divisors)
                listBox1.Items.Add(d);

            lblCount5.Text = $"Кількість дільників: {divisors.Count}";
            lblCount5.ForeColor = Color.DarkBlue;
        }

        private void btnProcess6_Click(object sender, EventArgs e)
        {
            listBox2.Items.Clear();
            lblMin6.Text = "";
            lblMax6.Text = "";

            if (string.IsNullOrWhiteSpace(txtArray6.Text))
            {
                MessageBox.Show("Введіть масив чисел!", "Помилка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string[] parts = txtArray6.Text.Split(new char[] { ' ', ',', ';', '\n' },
                StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length == 0)
            {
                MessageBox.Show("Не знайдено жодного числа!", "Помилка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            List<int> array = new List<int>();

            foreach (string part in parts)
            {
                if (!int.TryParse(part.Trim(), out int num))
                {
                    MessageBox.Show($"'{part}' не є цілим числом!", "Помилка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                array.Add(num);
            }

            if (array.Count < 2)
            {
                MessageBox.Show("Масив повинен містити щонайменше 2 елементи!", "Помилка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int t = array.Min();  
            int M = array.Max();  

            lblMin6.Text = $"Мінімум (t): {t}";
            lblMin6.ForeColor = Color.Blue;
            lblMax6.Text = $"Максимум (M): {M}";
            lblMax6.ForeColor = Color.Red;

            HashSet<int> arraySet = new HashSet<int>(array);

            bool found = false;
            for (int i = t + 1; i < M; i++)
            {
                if (!arraySet.Contains(i))
                {
                    listBox2.Items.Add(i);
                    found = true;
                }
            }

            if (!found)
                listBox2.Items.Add("Усі числа з інтервалу присутні в масиві");
        }

        private void btnCount7_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtInput7.Text))
            {
                MessageBox.Show("Введіть рядок для аналізу!", "Помилка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string text = txtInput7.Text;

            int asterisk = 0;  
            int semicolon = 0;  
            int colon = 0;      

            foreach (char c in text)
            {
                switch (c)
                {
                    case '*': asterisk++; break;
                    case ';': semicolon++; break;
                    case ':': colon++; break;
                }
            }

            int total = asterisk + semicolon + colon;

            lblAsterisk7.Text = $"Символ '*' (зірочка): {asterisk}";
            lblSemicolon7.Text = $"Символ ';' (крапка з комою): {semicolon}";
            lblColon7.Text = $"Символ ':' (двокрапка): {colon}";
            lblTotal7.Text = $"Загалом: {total} символів";
            lblTotal7.ForeColor = Color.DarkMagenta;
        }
    }
}