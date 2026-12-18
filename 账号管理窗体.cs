using System;
using System.Data;
using System.Windows.Forms;
using System.Data.SQLite;

namespace ParkingSystem
{
	public partial class 账号管理窗体 : Form
	{
		public 账号管理窗体()
		{
			InitializeComponent();

			// 强制绑定事件，绕过设计器
			this.Load -= 账号管理窗体_Load;
			this.Load += 账号管理窗体_Load;

			btn查询.Click -= btn查询_Click;
			btn查询.Click += btn查询_Click;

			btn添加.Click -= btn添加_Click;
			btn添加.Click += btn添加_Click;

			btn修改.Click -= btn修改_Click;
			btn修改.Click += btn修改_Click;

			btn删除.Click -= btn删除_Click;
			btn删除.Click += btn删除_Click;

			btn返回.Click -= btn返回_Click;
			btn返回.Click += btn返回_Click;

			dgv数据.CellClick -= dgv数据_CellContentClick;
			dgv数据.CellClick += dgv数据_CellContentClick;
		}

		private void 账号管理窗体_Load(object sender, EventArgs e)
		{
			加载数据();
		}

		private void 加载数据(string 关键字 = "")
		{
			string sql = "SELECT id AS 编号, username AS 用户名, password AS 密码 FROM account";
			if (关键字 != "") sql += " WHERE username LIKE @k";
			sql += " ORDER BY id";

			SQLiteParameter[] ps = 关键字 != "" ? new[] { new SQLiteParameter("@k", "%" + 关键字 + "%") } : null;
			dgv数据.DataSource = DbHelper.GetDataTable(sql, ps);
		}

		private void btn查询_Click(object sender, EventArgs e)
		{
			加载数据(txt用户名.Text.Trim());
		}

		private void btn添加_Click(object sender, EventArgs e)
		{
			string u = txt用户名.Text.Trim();
			string p = txt密码.Text.Trim();
			if (u == "" || p == "")
			{
				MessageBox.Show("用户名和密码不能为空！");
				return;
			}

			try
			{
				string sql = "INSERT INTO account(username, password) VALUES(@u, @p)";
				DbHelper.ExecuteNonQuery(sql,
					new SQLiteParameter("@u", u),
					new SQLiteParameter("@p", p));
				MessageBox.Show("添加成功！");
				加载数据();
			}
			catch (Exception ex)
			{
				MessageBox.Show("添加失败：" + ex.Message);
			}
		}

		private void btn修改_Click(object sender, EventArgs e)
		{
			if (txt编号.Text.Trim() == "")
			{
				MessageBox.Show("请先选中一行！");
				return;
			}
			string sql = "UPDATE account SET username=@u, password=@p WHERE id=@id";
			int n = DbHelper.ExecuteNonQuery(sql,
				new SQLiteParameter("@u", txt用户名.Text.Trim()),
				new SQLiteParameter("@p", txt密码.Text.Trim()),
				new SQLiteParameter("@id", txt编号.Text.Trim()));
			MessageBox.Show(n > 0 ? "修改成功！" : "修改失败！");
			加载数据();
		}

		private void btn删除_Click(object sender, EventArgs e)
		{
			if (txt编号.Text.Trim() == "")
			{
				MessageBox.Show("请先选中一行！");
				return;
			}
			if (MessageBox.Show("确定删除该账号吗？", "提示", MessageBoxButtons.YesNo) != DialogResult.Yes)
				return;

			string sql = "DELETE FROM account WHERE id=@id";
			int n = DbHelper.ExecuteNonQuery(sql, new SQLiteParameter("@id", txt编号.Text.Trim()));
			MessageBox.Show(n > 0 ? "删除成功！" : "删除失败！");
			加载数据();
		}

		private void dgv数据_CellContentClick(object sender, DataGridViewCellEventArgs e)
		{
			if (e.RowIndex < 0) return;
			DataGridViewRow row = dgv数据.Rows[e.RowIndex];
			txt编号.Text = row.Cells["编号"].Value.ToString();
			txt用户名.Text = row.Cells["用户名"].Value.ToString();
			txt密码.Text = row.Cells["密码"].Value.ToString();
		}

		private void btn返回_Click(object sender, EventArgs e)
		{
			this.Close();
		}

        private void dgv数据_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}