namespace Examen
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textusr1.Text == "Brito" && textcontra2.Text == "3")
            {
                this.Hide();
                Form4 app = new Form4();
                app.Show();
            }
            else
            {
                MessageBox.Show("Datos incorrectos");
            }
        }
    }

}
