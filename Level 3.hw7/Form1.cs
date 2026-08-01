using System.Drawing.Drawing2D;
using Guna.UI2.WinForms;

namespace Level_3.hw7
{
    public partial class Form1 : Form
    {
        double firstNumber = 0;
        string operation = "";
        private void OperationButton_MouseDown(object sender, MouseEventArgs e)
        {
            Button btn = (Button)sender;
            btn.BackColor = Color.FromArgb(168, 85, 247); // ÈäÝÓÌí

        }

        private void OperationButton_MouseUp(object sender, MouseEventArgs e)
        {
            Button btn = (Button)sender;
            btn.BackColor = Color.FromArgb(216, 180, 226); // Çááæä ÇáÃÓÇÓí
            btn.ForeColor = Color.FromArgb(80, 25, 105);
        }
        public Form1()
        {
            InitializeComponent();

        }
        private void MakeButtonRounded(Button btn)
        {
            GraphicsPath path = new GraphicsPath();
            int radius = 50;
            path.AddArc(0, 0, radius, radius, 180, 90);
            path.AddArc(btn.Width - radius, btn.Height - radius, radius, radius, 0, 90);
            path.AddArc(0, btn.Height - radius, radius, radius, 90, 90);
            path.CloseFigure();
            btn.Region = new Region(path);

        }
        private void Button_MouseEnter(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            btn.FlatAppearance.BorderSize = 2;
            btn.FlatAppearance.BorderColor = Color.Plum;

        }
        private void Button_MouseLeave(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            btn.FlatAppearance.BorderSize = 0;
        }




        private void Form1_Load(object sender, EventArgs e)
        {
            MakeButtonRounded(button0);
            MakeButtonRounded(button1);
            MakeButtonRounded(button2);
            MakeButtonRounded(button3);
            MakeButtonRounded(button4);
            MakeButtonRounded(button5);
            MakeButtonRounded(button6);
            MakeButtonRounded(button7);
            MakeButtonRounded(button8);
            MakeButtonRounded(button9);
            MakeButtonRounded(button10);
            MakeButtonRounded(button11);
            MakeButtonRounded(button12);
            MakeButtonRounded(button13);
            MakeButtonRounded(button15);
            MakeButtonRounded(button16);
            MakeButtonRounded(button18);
            MakeButtonRounded(button17);
            MakeButtonRounded(button14);


            foreach (Control c in this.Controls)
            {
                if (c is Button)
                {
                    c.MouseEnter += Button_MouseEnter;
                    c.MouseLeave += Button_MouseLeave;

                }
            }



        }

        private void button5_Click(object sender, EventArgs e)
        {
            guna2TextBox1.Text += "4";
        }

        private void button7_Click(object sender, EventArgs e)
        {
            guna2TextBox1.Text += "7";
        }

        private void button9_Click(object sender, EventArgs e)
        {
            guna2TextBox1.Text += "8";
        }

        private void button8_Click(object sender, EventArgs e)
        {
            guna2TextBox1.Text += "9";
        }

        private void button11_Click(object sender, EventArgs e)
        {
            guna2TextBox1.Text += "5";
        }

        private void button13_Click(object sender, EventArgs e)
        {
            guna2TextBox1.Text += "6";
        }

        private void button12_Click(object sender, EventArgs e)
        {
            guna2TextBox1.Text += "3";
        }

        private void button4_Click(object sender, EventArgs e)
        {
            guna2TextBox1.Text += "1";
        }

        private void button10_Click(object sender, EventArgs e)
        {
            guna2TextBox1.Text += "2";
        }

        private void button0_Click(object sender, EventArgs e)
        {
            guna2TextBox1.Text += "0";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            firstNumber = double.Parse(guna2TextBox1.Text);
            operation = "+";
            guna2TextBox1.Clear();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            firstNumber = double.Parse(guna2TextBox1.Text);
            operation = "-";
            guna2TextBox1.Clear();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            firstNumber = double.Parse(guna2TextBox1.Text);
            operation = "*";
            guna2TextBox1.Clear();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            firstNumber = double.Parse(guna2TextBox1.Text);
            operation = "/";
            guna2TextBox1.Clear();
        }

        private void button16_Click(object sender, EventArgs e)
        {
            double secondNumber = double.Parse(guna2TextBox1.Text);
            double result = 0;
            switch (operation)
            {
                case "+":
                    result = firstNumber + secondNumber;
                    break;
                case "-":
                    result = firstNumber - secondNumber;
                    break;
                case "*":
                    result = firstNumber * secondNumber;
                    break;
                case "/":
                    if (secondNumber != 0)
                        result = firstNumber / secondNumber;
                    else
                    {
                        MessageBox.Show("Error,It cannot be divided by zero ");
                        return;
                    }
                    break;


            }
            guna2TextBox1.Text = result.ToString();
        }

        private void button15_Click(object sender, EventArgs e)
        {
            if (!guna2TextBox1.Text.Contains("."))
            {
                guna2TextBox1.Text += ".";


            }
        }

        private void button14_Click(object sender, EventArgs e)
        {
            if (guna2TextBox1.Text.Length > 0)
            {
                guna2TextBox1.Text = guna2TextBox1.Text.Remove(guna2TextBox1.Text.Length - 1);
            }
        }
        private void button17_Click_1(object sender, EventArgs e)
        {
            guna2TextBox1.Clear();
            firstNumber = 0;
            operation = "";
        }
        private void guna2TextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button18_Click(object sender, EventArgs e)
        {
            if (double.TryParse(guna2TextBox1.Text, out double number))
            {
                number = number / 100;
                guna2TextBox1.Text = number.ToString();
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }




}

