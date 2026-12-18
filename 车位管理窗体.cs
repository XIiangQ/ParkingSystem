using System;
using System.Windows.Forms;
using System.Data.SQLite;

namespace ParkingSystem
{
    public partial class 车位管理窗体 : Form
    {
        public 车位管理窗体() { InitializeComponent();
			this.Load -= 车位管理窗体_Load;
			this.Load += 车位管理窗体_Load;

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


        private void 车位管理窗体_Load(object sender, EventArgs e)
        {
            加载数据();
        }

        private void 加载数据(string 关键字 = "")
        {
            string sql = "SELECT space_no AS 车位号, type_id AS 类型编号, status AS 状态 FROM parking_space";
            if (关键字 != "") sql += " WHERE space_no LIKE @k";
            SQLiteParameter[] ps = 关键字 != "" ? new[] { new SQLiteParameter("@k", "%" + 关键字 + "%") } : null;
            dgv数据.DataSource = DbHelper.GetDataTable(sql, ps);
        }

        private void btn查询_Click(object sender, EventArgs e)
        {
            加载数据(txt车位号.Text.Trim());
        }

        private void btn添加_Click(object sender, EventArgs e)
        {
            if (txt车位号.Text.Trim() == "")
            {
                MessageBox.Show("车位号不能为空！");
                return;
            }
            try
            {
                string sql = "INSERT INTO parking_space(space_no, type_id, status) VALUES(@no, @tid, @st)";
                DbHelper.ExecuteNonQuery(sql,
                    new SQLiteParameter("@no", txt车位号.Text.Trim()),
                    new SQLiteParameter("@tid", txt类型编号.Text.Trim()),
                    new SQLiteParameter("@st", txt状态.Text.Trim() == "" ? "空闲" : txt状态.Text.Trim()));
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
            if (txt车位号.Text.Trim() == "")
            {
                MessageBox.Show("请先选中一行！");
                return;
            }
            string sql = "UPDATE parking_space SET type_id=@tid, status=@st WHERE space_no=@no";
            int n = DbHelper.ExecuteNonQuery(sql,
                new SQLiteParameter("@tid", txt类型编号.Text.Trim()),
                new SQLiteParameter("@st", txt状态.Text.Trim()),
                new SQLiteParameter("@no", txt车位号.Text.Trim()));
            MessageBox.Show(n > 0 ? "修改成功！" : "修改失败！");
            加载数据();
        }

        private void btn删除_Click(object sender, EventArgs e)
        {
            if (txt车位号.Text.Trim() == "")
            {
                MessageBox.Show("请先选中一行！");
                return;
            }
            int n = DbHelper.ExecuteNonQuery("DELETE FROM parking_space WHERE space_no=@no",
                new SQLiteParameter("@no", txt车位号.Text.Trim()));
            MessageBox.Show(n > 0 ? "删除成功！" : "删除失败！");
            加载数据();
        }

        // 这里直接用你界面已经绑定的 CellContentClick
        private void dgv数据_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var r = dgv数据.Rows[e.RowIndex];
            txt车位号.Text = r.Cells["车位号"].Value.ToString();
            txt类型编号.Text = r.Cells["类型编号"].Value.ToString();
            txt状态.Text = r.Cells["状态"].Value.ToString();
        }

        private void btn返回_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // 你截图里多出来的空方法，留着不碍事，也可以删掉
        private void textBox1_TextChanged(object sender, EventArgs e)
        {
        }
    }
}