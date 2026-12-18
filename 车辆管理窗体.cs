using System;
using System.Windows.Forms;
using System.Data.SQLite;

namespace ParkingSystem
{
    public partial class 车辆管理窗体 : Form
    {
        public 车辆管理窗体()
        {
            InitializeComponent();
			this.Load -= 车辆管理窗体_Load;
			this.Load += 车辆管理窗体_Load;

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

        private void 车辆管理窗体_Load(object sender, EventArgs e)
        {
            加载数据();
        }

        private void 加载数据(string 关键字 = "")
        {
            string sql = "SELECT plate_no AS 车牌号, owner_name AS 车主, phone AS 电话, car_color AS 颜色 FROM vehicle";
            if (关键字 != "")
                sql += " WHERE plate_no LIKE @k";
            sql += " ORDER BY plate_no";

            SQLiteParameter[] ps = 关键字 != "" ? new[] { new SQLiteParameter("@k", "%" + 关键字 + "%") } : null;
            dgv数据.DataSource = DbHelper.GetDataTable(sql, ps);
        }

        private void btn查询_Click(object sender, EventArgs e)
        {
            加载数据(txt车牌号.Text.Trim());
        }

        private void btn添加_Click(object sender, EventArgs e)
        {
            if (txt车牌号.Text.Trim() == "")
            {
                MessageBox.Show("车牌号不能为空！");
                return;
            }

            try
            {
                string sql = "INSERT INTO vehicle(plate_no, owner_name, phone, car_color) VALUES(@p, @o, @ph, @c)";
                DbHelper.ExecuteNonQuery(sql,
                    new SQLiteParameter("@p", txt车牌号.Text.Trim()),
                    new SQLiteParameter("@o", txt车主.Text.Trim()),
                    new SQLiteParameter("@ph", txt电话.Text.Trim()),
                    new SQLiteParameter("@c", txt颜色.Text.Trim()));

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
            if (txt车牌号.Text.Trim() == "")
            {
                MessageBox.Show("请先选中一行！");
                return;
            }

            string sql = "UPDATE vehicle SET owner_name=@o, phone=@ph, car_color=@c WHERE plate_no=@p";
            int n = DbHelper.ExecuteNonQuery(sql,
                new SQLiteParameter("@o", txt车主.Text.Trim()),
                new SQLiteParameter("@ph", txt电话.Text.Trim()),
                new SQLiteParameter("@c", txt颜色.Text.Trim()),
                new SQLiteParameter("@p", txt车牌号.Text.Trim()));

            MessageBox.Show(n > 0 ? "修改成功！" : "修改失败！");
            加载数据();
        }

        private void btn删除_Click(object sender, EventArgs e)
        {
            if (txt车牌号.Text.Trim() == "")
            {
                MessageBox.Show("请先选中一行！");
                return;
            }

            if (MessageBox.Show("确定删除该车辆吗？", "提示", MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;

            int n = DbHelper.ExecuteNonQuery("DELETE FROM vehicle WHERE plate_no=@p",
                new SQLiteParameter("@p", txt车牌号.Text.Trim()));

            MessageBox.Show(n > 0 ? "删除成功！" : "删除失败！");
            加载数据();
        }

        private void dgv数据_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var r = dgv数据.Rows[e.RowIndex];
            txt车牌号.Text = r.Cells["车牌号"].Value.ToString();
            txt车主.Text = r.Cells["车主"].Value.ToString();
            txt电话.Text = r.Cells["电话"].Value.ToString();
            txt颜色.Text = r.Cells["颜色"].Value.ToString();
        }

        private void btn返回_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}