namespace KasirSederhana
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
        int total = 0;

        private void button1_Click(object sender, EventArgs e)
        {
            string nama = textBoxNama.Text;

            int harga = int.Parse(textBoxHarga.Text);
            int jumlah = int.Parse(textBoxJumlah.Text);
            int subtotal = harga * jumlah;
            total += subtotal;

            listBox1.Items.Add(nama + " Subtotal: " + subtotal);


        }

        private void button2_Click(object sender, EventArgs e)
        {
            labelTotal.Text = "Total: " + total.ToString();
            listBox1.Items.Clear();

        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            labelTotal.Text = "";
        }
    }
}
