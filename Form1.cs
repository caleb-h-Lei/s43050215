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
        int[] sum1 = new int[4] { 15, 20, 10, 10 };//基膀计ㄒ:15(俯)*2(狹) = 30じ
        int[] sum2 = new int[3] { 2, 3, 4 };//基计ㄒ:15(俯)*2(狹) = 30じ
        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)

        {
            string[] name = new string[] { "俯", "κ狦", "イ", "イナ" };//都嘿
            string[] size = new string[] { "狹", "い狹", "狹" };//都甧秖
            label1.Text = "计秖";
            button1.Text = "睰";
            button2.Text = "睲埃";
            button3.Text = "参璸";
            groupBox1.Text = "";
            checkBox1.Text = "痌";
            checkBox2.Text = "瑿狦";
            checkBox3.Text = "穦";
            comboBox1.Items.AddRange(name);//旧sum1皚(匡都摸)
            comboBox2.Items.AddRange(size);//旧sum2皚(匡都甧秖)
            comboBox1.SelectedIndex = 0;//箇砞皚0(箇砞匡材都俯)
            comboBox2.SelectedIndex = 0;//箇砞皚0(箇砞匡材甧秖狹)
            textBox1.Text = "1";//箇砞计秖1
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int sum = 0, total = 0, d = 0;//sum虫狹基,total羆基,d基(ノ硚:羆基=虫狹基+基)
            string s = "";//承硑﹃つ匡
            if (checkBox1.Checked == true)//耞琌つ匡
            {
                s += $"{checkBox1.Text}+10じ ";//盢嘿s﹃
                d += 10;//盢基d跑计
            }
            if (checkBox2.Checked == true)//耞琌つ匡
            {
                s += $"{checkBox2.Text}+10じ ";//盢嘿s﹃
                d += 10;//盢基d跑计
            }
            if (checkBox3.Checked == true)//耞琌つ匡
            {
                s += $"{checkBox3.Text}+50じ ";//盢嘿s﹃
                d += 50;//  盢基d跑计
            }
            sum = sum1[comboBox1.SelectedIndex] * sum2[comboBox2.SelectedIndex] + d;//基膀计*狹秖ぇ癸莱计+基
            total = sum * Convert.ToInt32(textBox1.Text);//羆基=虫狹基*计秖
            listBox1.Items.Add($"{comboBox1.Text} {comboBox2.Text} {s} {textBox1.Text} 狹");//盢都嘿甧秖计秖listBox1
            msg += $"{comboBox1.Text} {comboBox2.Text} {s} {sum}じ {textBox1.Text} 狹 {total}じ\n";//盢都嘿甧秖虫狹基计秖羆基msg﹃
            total1 += total;//盢羆基total1跑计
        }

        private void button2_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();//睲埃listBox1柑ず甧
            msg = "";//埃﹃ず甧
            total1 = 0;//盢total1跑计竚0Ω璸基
        }

        private void button3_Click(object sender, EventArgs e)
        {
            msg += $"璸{total1}じ";//羆基峨﹃
            MessageBox.Show(msg, "参璸");//盢﹃ず甧陪ボMessageBox,既氨硂˙,絋粄磅︽˙
            msg = "";//睲﹃ず甧
            total1 = 0;//盢total1跑计竚0
            listBox1.Items.Clear();//睲埃listBox1柑ず甧
        }
    }
}
