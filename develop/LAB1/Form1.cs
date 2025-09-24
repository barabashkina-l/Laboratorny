namespace LAB1
{
    public partial class Form1 : Form
    {
        public Form1() //вариант 8
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {

            richTextBox1.Clear();

            double x, y, z;
            try
            {
                x = double.Parse(textBox1.Text);
                y = double.Parse(textBox2.Text);
                z = double.Parse(textBox3.Text);
            } catch(FormatException) {
                MessageBox.Show("Ошибка! Попробуйте ввести другие числа");
                return;
            }
            

           
            double numerator = Math.Exp(Math.Abs(x - y)) * Math.Pow(Math.Abs(x - y), x + y); //числитель
            double denominator = Math.Atan(x) + Math.Atan(z);   //знаменатель
            double cubeRoot = Math.Pow(Math.Pow(x, 6) + Math.Pow(Math.Log(y), 2), 1.0 / 3.0); //кубический корень

            double result = numerator / denominator + cubeRoot;

            richTextBox1.Text = $"x = {x}\n" + $"y = {y}\n" + $"z = {z}\n" + $"result = {result}\n";
        }
    }
}
