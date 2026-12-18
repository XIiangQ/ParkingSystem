using System;
using System.Windows.Forms;
using System.Data.SQLite;

namespace ParkingSystem
{
    public partial class 入场管理窗体 : Form
    {
        public 入场管理窗体()
        {
            InitializeComponent();
			this.Load -= 入场管理窗体_Load;
			this.Load += 入场管理窗体_Load;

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

			dataGridView1.CellClick -= dataGridView1_CellContentClick;
			dataGridView1.CellClick += dataGridView1_CellContentClick;
		}

		private void 入场管理窗体_Load(object sender, EventArgs e)
        {
            加载数据();
        }

        private void 加载数据(string 关键字 = "")
        {
            string sql = "SELECT record_id AS 记录号, plate_no AS 车牌号, space_no AS 车位号, entry_time AS 入场时间, status AS 状态 FROM entry_record";
            if (关键字 != "")
                sql += " WHERE plate_no LIKE @k";
            sql += " ORDER BY record_id DESC";

            SQLiteParameter[] ps = 关键字 != "" ? new[] { new SQLiteParameter("@k", "%" + 关键字 + "%") } : null;
            dataGridView1.DataSource = DbHelper.GetDataTable(sql, ps);
        }

        private void btn查询_Click(object sender, EventArgs e)
        {
            加载数据(txt车牌号.Text.Trim());
        }

        private void btn添加_Click(object sender, EventArgs e)
        {
            if (txt车牌号.Text.Trim() == "" || txt车位号.Text.Trim() == "")
            {
                MessageBox.Show("车牌号和车位号不能为空！");
                return;
            }

            try
            {
                string time = txt入场时间.Text.Trim() == ""
                    ? DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
                    : txt入场时间.Text.Trim();

                string sql = "INSERT INTO entry_record(plate_no, space_no, entry_time, status) VALUES(@p, @s, @t, '在场')";
                DbHelper.ExecuteNonQuery(sql,
                    new SQLiteParameter("@p", txt车牌号.Text.Trim()),
                    new SQLiteParameter("@s", txt车位号.Text.Trim()),
                    new SQLiteParameter("@t", time));

                DbHelper.ExecuteNonQuery("UPDATE parking_space SET status='占用' WHERE space_no=@s",
                    new SQLiteParameter("@s", txt车位号.Text.Trim()));

                MessageBox.Show("入场登记成功！");
                加载数据();
            }
            catch (Exception ex)
            {
                MessageBox.Show("登记失败：" + ex.Message);
            }
        }

        private void btn修改_Click(object sender, EventArgs e)
        {
            if (txt记录号.Text.Trim() == "")
            {
                MessageBox.Show("请先选中一行！");
                return;
            }

            string sql = "UPDATE entry_record SET plate_no=@p, space_no=@s, entry_time=@t, status=@st WHERE record_id=@id";
            int n = DbHelper.ExecuteNonQuery(sql,
                new SQLiteParameter("@p", txt车牌号.Text.Trim()),
                new SQLiteParameter("@s", txt车位号.Text.Trim()),
                new SQLiteParameter("@t", txt入场时间.Text.Trim()),
                new SQLiteParameter("@st", txt状态.Text.Trim()),
                new SQLiteParameter("@id", txt记录号.Text.Trim()));

            MessageBox.Show(n > 0 ? "修改成功！" : "修改失败！");
            加载数据();
        }

        private void btn删除_Click(object sender, EventArgs e)
        {
            if (txt记录号.Text.Trim() == "")
            {
                MessageBox.Show("请先选中一行！");
                return;
            }

            if (MessageBox.Show("确定删除该入场记录吗？", "提示", MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;

            int n = DbHelper.ExecuteNonQuery("DELETE FROM entry_record WHERE record_id=@id",
                new SQLiteParameter("@id", txt记录号.Text.Trim()));

            MessageBox.Show(n > 0 ? "删除成功！" : "删除失败！");
            加载数据();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var r = dataGridView1.Rows[e.RowIndex];
            txt记录号.Text = r.Cells["记录号"].Value.ToString();
            txt车牌号.Text = r.Cells["车牌号"].Value.ToString();
            txt车位号.Text = r.Cells["车位号"].Value.ToString();
            txt入场时间.Text = r.Cells["入场时间"].Value.ToString();
            txt状态.Text = r.Cells["状态"].Value.ToString();
        }

        private void btn返回_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void dgv数据_Load(object sender, EventArgs e)
        {
            // 空着就行
        }
    }
}