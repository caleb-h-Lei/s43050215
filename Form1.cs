namespace s43050215
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        string msg;
        int total1 = 0;
        int[] sum1 = new int[4] { 15, 20, 10, 10 };//價格基數。例如:15(金萱茶)*2(小杯) = 30元
        int[] sum2 = new int[3] { 2, 3, 4 };//價格倍數。例如:15(金萱茶)*2(小杯) = 30元
        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)

        {
            string[] name = new string[] { "金萱茶", "百香果茶", "奶茶", "牛奶冬瓜茶" };//飲料名稱
            string[] size = new string[] { "小杯", "中杯", "大杯" };//飲料容量
            label1.Text = "數量";
            button1.Text = "添加";
            button2.Text = "清除";
            button3.Text = "統計";
            groupBox1.Text = "小料";
            checkBox1.Text = "珍珠";
            checkBox2.Text = "耶果";
            checkBox3.Text = "會員制小料";
            comboBox1.Items.AddRange(name);//導入sum1陣列(選取飲料類型)
            comboBox2.Items.AddRange(size);//導入sum2陣列(選取飲料容量)
            comboBox1.SelectedIndex = 0;//預設陣列0(預設選取第一個飲料金萱茶)
            comboBox2.SelectedIndex = 0;//預設陣列0(預設選取第一個容量小杯)
            textBox1.Text = "1";//預設數量為1
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int sum = 0, total = 0, d = 0;//sum為單杯價格,total為總價格,d為小料價格(用途:總價=單杯價格+小料價格)
            string s = "";//創造字串以放入勾選小料
            if (checkBox1.Checked == true)//判斷是否勾選小料
            {
                s += $"{checkBox1.Text}+10元 ";//將小料名稱加入s字串
                d += 10;//將小料價格加入d變數
            }
            if (checkBox2.Checked == true)//判斷是否勾選小料
            {
                s += $"{checkBox2.Text}+10元 ";//將小料名稱加入s字串
                d += 10;//將小料價格加入d變數
            }
            if (checkBox3.Checked == true)//判斷是否勾選小料
            {
                s += $"{checkBox3.Text}+50元 ";//將小料名稱加入s字串
                d += 50;//  將小料價格加入d變數
            }
            sum = sum1[comboBox1.SelectedIndex] * sum2[comboBox2.SelectedIndex] + d;//
            total = sum * Convert.ToInt32(textBox1.Text);
            listBox1.Items.Add($"{comboBox1.Text} {comboBox2.Text} {s} {textBox1.Text} 杯");
            msg += $"{comboBox1.Text} {comboBox2.Text} {s} {sum}元 {textBox1.Text} 杯 共{total}元\n";
            total1 += total;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
            msg = "";
            total1 = 0;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            msg += $"共計{total1}元";
            MessageBox.Show(msg, "統計");
            msg = "";
            total1 = 0;
            listBox1.Items.Clear();
        }
    }
}
