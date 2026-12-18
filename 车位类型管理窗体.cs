using System;
using System.Data;
using System.Windows.Forms;
using System.Data.SQLite;

namespace ParkingSystem
{
    public partial class 车位类型管理窗体 : Form
    {
        public 车位类型管理窗体()
        {
            InitializeComponent();
			this.Load -= 车位类型管理窗体_Load;
			this.Load += 车位类型管理窗体_Load;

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

        private void 车位类型管理窗体_Load(object sender, EventArgs e)
        {
            加载数据();
        }

        private void 加载数据(string 关键字 = "")
        {
            string sql = "SELECT type_id AS 类型编号, type_name AS 类型名称, hourly_rate AS 每小时费率, remark AS 备注 FROM space_type";
            if (关键字 != "") sql += " WHERE type_name LIKE @k";
            SQLiteParameter[] ps = 关键字 != "" ? new[] { new SQLiteParameter("@k", "%" + 关键字 + "%") } : null;
            dgv数据.DataSource = DbHelper.GetDataTable(sql, ps);
        }

        private void btn查询_Click(object sender, EventArgs e)
        {
            加载数据(txt类型名称.Text.Trim());
        }

        private void btn添加_Click(object sender, EventArgs e)
        {
            if (txt类型编号.Text.Trim() == "" || txt类型名称.Text.Trim() == "")
            {
                MessageBox.Show("类型编号和名称不能为空！");
                return;
            }
            try
            {
                string sql = "INSERT INTO space_type(type_id, type_name, hourly_rate, remark) VALUES(@id, @name, @rate, @remark)";
                DbHelper.ExecuteNonQuery(sql,
                    new SQLiteParameter("@id", txt类型编号.Text.Trim()),
                    new SQLiteParameter("@name", txt类型名称.Text.Trim()),
                    new SQLiteParameter("@rate", txt费率.Text.Trim()),
                    new SQLiteParameter("@remark", txt备注.Text.Trim()));
                MessageBox.Show("添加成功！");
                加载数据();
            }
            catch (Exception ex) { MessageBox.Show("添加失败：" + ex.Message); }
        }

        private void btn修改_Click(object sender, EventArgs e)
        {
            if (txt类型编号.Text.Trim() == "") { MessageBox.Show("请先选中一行！"); return; }
            string sql = "UPDATE space_type SET type_name=@name, hourly_rate=@rate, remark=@remark WHERE type_id=@id";
            int n = DbHelper.ExecuteNonQuery(sql,
                new SQLiteParameter("@name", txt类型名称.Text.Trim()),
                new SQLiteParameter("@rate", txt费率.Text.Trim()),
                new SQLiteParameter("@remark", txt备注.Text.Trim()),
                new SQLiteParameter("@id", txt类型编号.Text.Trim()));
            MessageBox.Show(n > 0 ? "修改成功！" : "修改失败！");
            加载数据();
        }

        private void btn删除_Click(object sender, EventArgs e)
        {
            if (txt类型编号.Text.Trim() == "") { MessageBox.Show("请先选中一行！"); return; }
            string sql = "DELETE FROM space_type WHERE type_id=@id";
            int n = DbHelper.ExecuteNonQuery(sql, new SQLiteParameter("@id", txt类型编号.Text.Trim()));
            MessageBox.Show(n > 0 ? "删除成功！" : "删除失败！");
            加载数据();
        }

        private void dgv数据_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var r = dgv数据.Rows[e.RowIndex];
            txt类型编号.Text = r.Cells["类型编号"].Value.ToString();
            txt类型名称.Text = r.Cells["类型名称"].Value.ToString();
            txt费率.Text = r.Cells["每小时费率"].Value.ToString();
            txt备注.Text = r.Cells["备注"].Value.ToString();
        }

        private void btn返回_Click(object sender, EventArgs e) { this.Close(); }

        private void label1_Click(object sender, EventArgs e)
        {
            // 空着就行
        }

        private void txt类型名称_TextChanged(object sender, EventArgs e)
        {

        }

        private void dgv数据_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}