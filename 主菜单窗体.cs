using System;
using System.Windows.Forms;

namespace ParkingSystem
{
    public partial class 主菜单窗体 : Form
    {
        // 保存当前登录用户名，供其他窗体或状态栏使用
        public static string 当前登录用户 = "";

        public 主菜单窗体()
        {
            InitializeComponent();
        }

        private void 主菜单窗体_Load(object sender, EventArgs e)
        {
            status用户.Text = "当前用户：" + 当前登录用户;
            status时间.Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            status提示.Text = "系统就绪";
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            status时间.Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        }

        // 打开子窗体并隐藏主菜单，子窗体关闭后恢复主菜单
        private void 打开子窗体(Form 子窗体)
        {
            this.Hide();
            子窗体.ShowDialog();
            this.Show();
        }

        private void menu账号管理_Click_1(object sender, EventArgs e)
        {
            打开子窗体(new 账号管理窗体());
        }

        private void menu退出_Click_1(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void menu车位类型_Click_1(object sender, EventArgs e)
        {
            打开子窗体(new 车位类型管理窗体());
        }

        private void menu车位_Click_1(object sender, EventArgs e)
        {
            打开子窗体(new 车位管理窗体());
        }

        private void menu车辆_Click_1(object sender, EventArgs e)
        {
            打开子窗体(new 车辆管理窗体());
        }

        private void menu入场_Click_1(object sender, EventArgs e)
        {
            打开子窗体(new 入场管理窗体());
        }

        private void menu出场收费_Click_1(object sender, EventArgs e)
        {
            打开子窗体(new 出场收费窗体());
        }

        // ======= 下面保留旧的不带 _1 方法，防止设计器引用报错 =======

        private void menu账号管理_Click(object sender, EventArgs e)
        {
            打开子窗体(new 账号管理窗体());
        }

        private void menu车位类型_Click(object sender, EventArgs e)
        {
            打开子窗体(new 车位类型管理窗体());
        }

        private void menu车位_Click(object sender, EventArgs e)
        {
            打开子窗体(new 车位管理窗体());
        }

        private void menu车辆_Click(object sender, EventArgs e)
        {
            打开子窗体(new 车辆管理窗体());
        }

        private void menu入场_Click(object sender, EventArgs e)
        {
            打开子窗体(new 入场管理窗体());
        }

        private void menu出场收费_Click(object sender, EventArgs e)
        {
            打开子窗体(new 出场收费窗体());
        }

        private void menu退出_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}