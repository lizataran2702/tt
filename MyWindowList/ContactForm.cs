namespace MyWindowList
{
    public partial class ContactForm : Form
    {
        public ContactForm()
        {
            InitializeComponent();
        }
        private void ContactForm_Load(object sender, EventArgs e)
        {
            pbImage.Image = Image.FromFile("images/logo.jpg");
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

    }

}
