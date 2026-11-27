namespace toli__bicheg
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            dataGridView1.Rows.Clear();
            dataGridView1.Rows.Add(1, "one", "нэг", "один");
            dataGridView1.Rows.Add(2, "two", "хоёр", "два");
            dataGridView1.Rows.Add(3, "three", "гурав", "три");
            dataGridView1.Rows.Add(4, "four", "дөрөв", "четыре");
            dataGridView1.Rows.Add(5, "five", "тав", "пять");
            dataGridView1.Rows.Add(6, "six", "зургаа", "шесть");
            dataGridView1.Rows.Add(7, "seven", "долоо", "семь");
            dataGridView1.Rows.Add(8, "eight", "найм", "восемь");
            dataGridView1.Rows.Add(9, "nine", "ес", "девять");
            dataGridView1.Rows.Add(10, "ten", "арав", "десять");
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null) return;

            string en = dataGridView1.CurrentRow.Cells[1].Value?.ToString() ?? "";
            string mn = dataGridView1.CurrentRow.Cells[2].Value?.ToString() ?? "";
            string ru = dataGridView1.CurrentRow.Cells[3].Value?.ToString() ?? "";

            string ug = $"{en} - {mn} - {ru}".Trim(' ', '-');
            if (!string.IsNullOrEmpty(ug) && dataGridView2 != null)
            {
                dataGridView2.Rows.Add(ug);
            }
        }
    }
}




