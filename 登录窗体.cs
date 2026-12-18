using System;
using System.Data;
using System.Windows.Forms;
using System.Data.SQLite;

namespace ParkingSystem
{
    public partial class 登录窗体 : Form
    {
        private string 当前验证码 = "";
        private int 错误次数 = 0;
        private const int 最大错误次数 = 3;

        public 登录窗体()
        {
            InitializeComponent();
        }
       
        // 生成4位验证码
        private void 生成验证码()
        {
            string 字符集 = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
            Random rnd = new Random();
            string code = "";
            for (int i = 0; i < 4; i++)
            {
                code += 字符集[rnd.Next(字符集.Length)];
            }
            当前验证码 = code;
            lbl验证码显示.Text = code;
            txt验证码.Text = "";
        }

        private void 登录窗体_Load(object sender, EventArgs e)
        {
            生成验证码();
            lbl提示.Text = "请输入用户名、密码和验证码";
        }

        private void btn刷新验证码_Click(object sender, EventArgs e)
        {
            生成验证码();
        }

        private void btn退出_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btn登录_Click(object sender, EventArgs e)
        {
            string 用户名 = txt用户名.Text.Trim();
            string 密码 = txt密码.Text.Trim();
            string 输入验证码 = txt验证码.Text.Trim();

            if (用户名 == "" || 密码 == "")
            {
                MessageBox.Show("请输入用户名和密码！");
                return;
            }

            if (输入验证码.ToUpper() != 当前验证码.ToUpper())
            {
                MessageBox.Show("验证码错误！");
                生成验证码();
                return;
            }

            try
            {
                string sql = "SELECT password FROM account WHERE username=@u";
                SQLiteParameter[] ps = {
                    new SQLiteParameter("@u", 用户名)
                };

                DataTable dt = DbHelper.GetDataTable(sql, ps);

                if (dt.Rows.Count == 0)
                {
                    记录失败("用户不存在！");
                }
                else if (dt.Rows[0]["password"].ToString() != 密码)
                {
                    记录失败("密码错误！");
                }
                else
                {
                    MessageBox.Show("登录成功！");
                    主菜单窗体.当前登录用户 = 用户名;

                    this.Hide();
                    主菜单窗体 frm = new 主菜单窗体();
                    frm.ShowDialog();
                    this.Close();
                }
            }


            catch (Exception ex)
            {
                MessageBox.Show("操作数据库出错！" + ex.Message);
            }
        }

        private void 记录失败(string 原因)
        {
            错误次数++;
            int 剩余次数 = 最大错误次数 - 错误次数;

            if (剩余次数 <= 0)
            {
                MessageBox.Show(原因 + "\n错误次数已达3次，登录已锁定！");
                btn登录.Enabled = false;
                txt用户名.Enabled = false;
                txt密码.Enabled = false;
                txt验证码.Enabled = false;
                btn刷新验证码.Enabled = false;
                lbl提示.Text = "已锁定，请重启程序";
            }
            else
            {
                MessageBox.Show(原因 + "\n还剩 " + 剩余次数 + " 次机会");
                lbl提示.Text = "登录失败，剩余次数：" + 剩余次数;
                生成验证码();
            }
        }
        private void lbl标题_Click(object sender, EventArgs e)
        {
            // 空着就行，这个 Label 不需要点击功能
        }
    }
}