namespace Tickect_system
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string s1 = comboBox1.Text;
            string s2 = comboBox2.Text;
            string tarix = maskedTextBox1.Text;
            string saat = maskedTextBox2.Text;
            string yer = textBox1.Text;
            string ad = textBox1.Text;
            string fin = textBox2.Text;
            string email = textBox3.Text;

            if (s1 == "" || s2 == "" || !maskedTextBox1.MaskFull || !maskedTextBox2.MaskFull || yer == "" || ad == "" || fin == "" || email == "" || !maskedTextBox3.MaskFull)
            {
                MessageBox.Show("Zəhmət olmasa, biletin alınması üçün bütün sahələri (Marşrut və Sərnişin) tam doldurun! ", "Info");
                return;
            }

            string info = s1 + " -> " + s2 + " | " + tarix + " | " + saat + " | " + yer;
            listBox1.Items.Add(info);


        }

        private void button2_Click(object sender, EventArgs e)
        {
            string s = comboBox1.Text;
            comboBox1.Text = comboBox2.Text;
            comboBox2.Text = s;
        }

        private void button3_Click(object sender, EventArgs e)
        {

            if (listBox1.SelectedItem != null)
            {
                listBox1.Items.Remove(listBox1.SelectedItem);
            }
            else
            {
                if (listBox1.Items.Count > 0)
                {
                    MessageBox.Show("Zəhmət olmasa, siyahıdan silmək istədiyiniz bilet elementinin üzərinə klikləyin.", "Seçim Olunmayıb");
                }
                else
                {
                    MessageBox.Show("Siyahıda silinəcək heç bir bilet yoxdur.", "Boş Siyahı");
                }
            }
            
        }
    }
}
