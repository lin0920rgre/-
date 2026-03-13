using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace 點餐
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string input = textBox1.Text.Trim();
            if (string.IsNullOrEmpty(input))
            {
                MessageBox.Show("請輸入餐點名稱！", "警告", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else if (textBox1.Text == "漢堡")
            {
                MessageBox.Show("漢堡賣完了，要不要試試薯條？");
            }
            else
            {
                MessageBox.Show($"好的，正在為您準備 {textBox1.Text}...");
            }

        }
    }
}
