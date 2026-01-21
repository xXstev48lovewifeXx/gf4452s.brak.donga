namespace gf4452s
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            this.Width = 700;
            this.Height = 400;
            this.CenterToScreen();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }
        private void button2_Click(object sender, EventArgs e)
        {
            
            double a, b, x, EUR, MXN, LUF, PLN;
            int c, d;
            a = Convert.ToDouble(textBox1.Text);
            EUR = 1.00;
            MXN = 20.43;
            LUF = 40.34;
            PLN = 4.21;
            c = comboBox1.SelectedIndex;
            d = comboBox2.SelectedIndex;

            if (c == 0 && d == 0)
            {
                b = a * EUR;
                label5.Text = b.ToString("N2") + " €";
            }
            else if (c == 0 && d == 1)
            {
                b = a * EUR * MXN;
                label5.Text = b.ToString("N2") + " $";
            }
            else if (c == 0 && d == 2)
            {
                b = a * EUR * LUF;
                label5.Text = b.ToString("N2") + " F";
            }
            else if (c == 0 && d == 3)
            {
                b = a * EUR * PLN;
                label5.Text = b.ToString("N2") + " Z£";
            }
            else if (c == 1 && d == 0)
            {
                b = a * EUR / MXN;
                label5.Text = b.ToString("N2") + " €";
            }
            else if (c == 1 && d == 1)
            {
                b = a * MXN;
                label5.Text = b.ToString("N2") + " $";
            }
            else if (c == 1 && d == 2)
            {
                b = a * EUR / MXN;
                x = b * LUF;
                label5.Text = x.ToString("N2") + " F";
            }
            else if (c == 1 && d == 3)
            {
                b = a * EUR / MXN;
                x = b * PLN;
                label5.Text = x.ToString("N2") + " Z£";
            }
            else if (c == 2 && d == 0)
            {
                b = a * EUR / LUF;
                label5.Text = b.ToString("N2") + " €";
            }
            else if (c == 2 && d == 1)
            {
                b = a * EUR / LUF;
                x = b * MXN;
                label5.Text = x.ToString("N2") + " $";
            }
            else if (c == 2 && d == 2)
            {
                b = a * EUR / LUF;
                label5.Text = b.ToString("N2") + " F";
            }
            else if (c == 2 && d == 3)
            {
                b = a * EUR / MXN;
                x = b * PLN;
                label5.Text = x.ToString("N2") + " Z£";
            }
            else if (c == 3 && d == 0)
            {
                b = a * EUR / PLN;
                label5.Text = b.ToString("N2") + " €";
            }
            else if (c == 3 && d == 1)
            {
                b = a * EUR / PLN;
                x = b * MXN;
                label5.Text = x.ToString("N2") + " $";
            }
            else if (c == 3 && d == 2)
            {
                b = a * EUR / PLN;
                x = b * LUF;
                label5.Text = x.ToString("N2") + " F";
            }
            else if (c == 3 && d == 3)
            {
                b = a * PLN;
                label5.Text = b.ToString("N2") + " Z£";
            }
        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) &&
        (e.KeyChar != ','))
            {
                e.Handled = true;
            }
            if ((e.KeyChar == ',') && ((sender as TextBox).Text.IndexOf(',') > -1))
            {
                e.Handled = true;
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
