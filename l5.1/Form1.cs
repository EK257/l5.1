namespace l5._1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Book book1 = new Book("Война и мир", 1200);
            Book book2 = new Book("1984", 300);
            Book book3 = new Book
            {
                pages = 500
            };

            label4.Text = book1.getInfo() + "\n" + book2.getInfo() + "\n" + book3.getInfo();
        }
    }
}
