using System;
using System.Threading;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace JiaCu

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
                MessageBox.Show("请先输入中文内容！", "提示");
                return;
            }

            button1.Enabled = false;
            button2.Enabled = false; // 处理中禁用清空按钮
            textBox2.Clear();

            progressBar1.Visible = true;
            progressBar1.Value = 0;
            progressBar1.Maximum = 100;

            // 3秒进度条：30步 × 100ms = 3000ms
            for (int i = 1; i <= 30; i++)
            {
                Thread.Sleep(100);
                progressBar1.Value = i * 100 / 30;
                Application.DoEvents(); // 让UI刷新
            }

            // 显示结果
            textBox2.Text = input + "粗";

            progressBar1.Visible = false;
            progressBar1.Value = 0;
            button1.Enabled = true;
            button2.Enabled = true; // 恢复清空按钮
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox1.Focus(); // 光标回到输入框，方便下次输入
        }
    }
}
