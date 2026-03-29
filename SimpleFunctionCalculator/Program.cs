
namespace SimpleFunctionCalculator
{
    using System;
    using System.Drawing;
    using System.Windows.Forms;

    namespace SimpleFunctionCalculator
    {
        public  class Form1 : Form
        {
            public TextBox txtInput;
            public Button btnCalculate;
            public Label lblResult;

            public Form1()
            {

                CreateForm();
            }

            public void CreateForm()
            {
                // Настройка формы
                this.Text = "Калькулятор";
                this.Size = new Size(400, 200);
                this.StartPosition = FormStartPosition.CenterScreen;

                // Заголовок
                Label lblTitle = new Label
                {
                    Text = "f(x) = 3x⁷ + ¼x⁵",
                    Location = new Point(20, 20),
                    Size = new Size(350, 30),
                    Font = new Font("Arial", 14, FontStyle.Bold),
                    TextAlign = ContentAlignment.MiddleCenter
                };

                // Поле ввода с меткой
                Label lblInput = new Label
                {
                    Text = "Введите x (от -4 до 4):",
                    Location = new Point(20, 60),
                    Size = new Size(150, 25)
                };

                txtInput = new TextBox
                {
                    Location = new Point(180, 60),
                    Size = new Size(80, 25),
                    Text = "0"
                };

                // Кнопка вычисления
                btnCalculate = new Button
                {
                    Text = "Вычислить",
                    Location = new Point(270, 60),
                    Size = new Size(100, 25)
                };
                btnCalculate.Click += Calculate;

                // Поле результата
                lblResult = new Label
                {
                    Text = "",
                    Location = new Point(20, 100),
                    Size = new Size(350, 50),
                    Font = new Font("Arial", 11, FontStyle.Bold),
                    BorderStyle = BorderStyle.FixedSingle,
                    TextAlign = ContentAlignment.MiddleCenter
                };

                // Добавление элементов
                this.Controls.Add(lblTitle);
                this.Controls.Add(lblInput);
                this.Controls.Add(txtInput);
                this.Controls.Add(btnCalculate);
                this.Controls.Add(lblResult);

                // Автовычисление при запуске
                Calculate(null, null);
            }

            public void Calculate(object sender, EventArgs e)
            {
                try
                {
                    string input = txtInput.Text.Replace('.', ',');

                    if (double.TryParse(input, out double x))
                    {
                        if (x < -2 || x > 2)
                        {
                            lblResult.Text = "Ошибка: x должен быть от -2 до 2";
                            lblResult.ForeColor = Color.Red;
                            return;
                        }

                        // f(x) = 3x⁷ + ¼x⁵
                        double result = 3 * Math.Pow(x, 7) + 0.25 * Math.Pow(x, 5);

                        if (result >= -2 && result <= 2)
                        {
                            lblResult.Text = $"f({x:F2}) = {result:F4} (в диапазоне)";
                            lblResult.ForeColor = Color.Green;
                        }
                        else
                        {
                            lblResult.Text = $"f({x:F2}) = {result:F4} (вне диапазона)";
                            lblResult.ForeColor = Color.Orange;
                        }
                    }
                    else
                    {
                        lblResult.Text = "Ошибка: введите число";
                        lblResult.ForeColor = Color.Red;
                    }
                }
                catch
                {
                    lblResult.Text = "Ошибка вычисления";
                    lblResult.ForeColor = Color.Red;
                }
            }

            [STAThread]
            static void Main()
            {
                Application.Run(new Form1());
            }

            private void InitializeComponent()
            {
            this.SuspendLayout();
            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(284, 261);
            this.Name = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);

            }

            private void Form1_Load(object sender, EventArgs e)
            {

            }
        }
    }
}