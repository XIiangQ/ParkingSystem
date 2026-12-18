using System;
using System.Data;
using System.Windows.Forms;
using System.Data.SQLite;

namespace ParkingSystem
{
    public partial class 出场收费窗体 : Form
    {
        public 出场收费窗体()
        {
            InitializeComponent();
            this.Load -= 出场收费窗体_Load;
            this.Load += 出场收费窗体_Load;

            btn查询.Click -= btn查询_Click;
            btn查询.Click += btn查询_Click;

            btn修改.Click -= btn修改_Click;
            btn修改.Click += btn修改_Click;

            btn删除.Click -= btn删除_Click;
            btn删除.Click += btn删除_Click;

            btn返回.Click -= btn返回_Click;
            btn返回.Click += btn返回_Click;

            btn结算出场.Click -= btn结算出场_Click;
            btn结算出场.Click += btn结算出场_Click;

            btn统计.Click -= btn统计_Click;
            btn统计.Click += btn统计_Click;

            dataGridView1.CellClick -= dataGridView1_CellContentClick;
            dataGridView1.CellClick += dataGridView1_CellContentClick;
        }

        private void 出场收费窗体_Load(object sender, EventArgs e)
        {
            加载数据();
            统计();
        }

        private void 加载数据(string 关键字 = "")
        {
            string sql = "SELECT charge_id AS 收费号, plate_no AS 车牌号, space_no AS 车位号, exit_time AS 出场时间, duration_hours AS 时长, fee AS 费用, operator_name AS 操作员 FROM charge_record";
            if (关键字 != "") sql += " WHERE plate_no LIKE @k";
            sql += " ORDER BY charge_id DESC";

            SQLiteParameter[] ps = 关键字 != "" ? new[] { new SQLiteParameter("@k", "%" + 关键字 + "%") } : null;
            dataGridView1.DataSource = DbHelper.GetDataTable(sql, ps);
        }

        private void btn查询_Click(object sender, EventArgs e)
        {
            加载数据(txt车牌号.Text.Trim());
        }

        // 出场结算
        private void btn结算出场_Click(object sender, EventArgs e)
        {
            string plate = txt车牌号.Text.Trim();
            if (plate == "")
            {
                MessageBox.Show("请输入车牌号！");
                return;
            }

            try
            {
                // 查找在场记录
                string findSql = "SELECT record_id, space_no, entry_time FROM entry_record WHERE plate_no=@p AND status='在场' ORDER BY record_id DESC LIMIT 1";
                DataTable dt = DbHelper.GetDataTable(findSql, new SQLiteParameter("@p", plate));
                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("未找到该车辆的在场记录！");
                    return;
                }

                int recordId = Convert.ToInt32(dt.Rows[0]["record_id"]);
                string spaceNo = dt.Rows[0]["space_no"].ToString();
                DateTime entryTime = Convert.ToDateTime(dt.Rows[0]["entry_time"]);
                DateTime exitTime = DateTime.Now;

                // 获取该车位类型的费率
                string rateSql = "SELECT IFNULL(st.hourly_rate, 5.00) FROM parking_space ps LEFT JOIN space_type st ON ps.type_id=st.type_id WHERE ps.space_no=@s";
                object rateObj = DbHelper.ExecuteScalar(rateSql, new SQLiteParameter("@s", spaceNo));
                decimal rate = (rateObj == null || rateObj == DBNull.Value) ? 5.00m : Convert.ToDecimal(rateObj);

                // 计算时长（不足1小时按1小时算）
                double hours = (exitTime - entryTime).TotalHours;
                decimal duration = (decimal)Math.Ceiling(hours);
                if (duration <= 0) duration = 1;
                decimal fee = duration * rate;

                // 写入收费记录
                string insertSql = "INSERT INTO charge_record(plate_no, space_no, exit_time, duration_hours, fee, operator_name) VALUES(@p, @s, @t, @d, @f, @o)";
                DbHelper.ExecuteNonQuery(insertSql,
                    new SQLiteParameter("@p", plate),
                    new SQLiteParameter("@s", spaceNo),
                    new SQLiteParameter("@t", exitTime.ToString("yyyy-MM-dd HH:mm:ss")),
                    new SQLiteParameter("@d", duration),
                    new SQLiteParameter("@f", fee),
                    new SQLiteParameter("@o", 主菜单窗体.当前登录用户));

                // 更新入场记录为已出场
                DbHelper.ExecuteNonQuery("UPDATE entry_record SET status='已出场' WHERE record_id=@id",
                    new SQLiteParameter("@id", recordId));

                // 释放车位
                DbHelper.ExecuteNonQuery("UPDATE parking_space SET status='空闲' WHERE space_no=@s",
                    new SQLiteParameter("@s", spaceNo));

                MessageBox.Show($"出场结算成功！\n时长：{duration} 小时\n费用：{fee} 元");
                加载数据();
                统计();
            }
            catch (Exception ex)
            {
                MessageBox.Show("结算失败：" + ex.Message);
            }
        }

        private void btn修改_Click(object sender, EventArgs e)
        {
            if (txt收费号.Text.Trim() == "")
            {
                MessageBox.Show("请先选中一行！");
                return;
            }

            string sql = "UPDATE charge_record SET plate_no=@p, space_no=@s, exit_time=@t, duration_hours=@d, fee=@f WHERE charge_id=@id";
            int n = DbHelper.ExecuteNonQuery(sql,
                new SQLiteParameter("@p", txt车牌号.Text.Trim()),
                new SQLiteParameter("@s", txt车位号.Text.Trim()),
                new SQLiteParameter("@t", txt出场时间.Text.Trim()),
                new SQLiteParameter("@d", txt时长.Text.Trim()),
                new SQLiteParameter("@f", txt费用.Text.Trim()),
                new SQLiteParameter("@id", txt收费号.Text.Trim()));

            MessageBox.Show(n > 0 ? "修改成功！" : "修改失败！");
            加载数据();
            统计();
        }

        private void btn删除_Click(object sender, EventArgs e)
        {
            if (txt收费号.Text.Trim() == "")
            {
                MessageBox.Show("请先选中一行！");
                return;
            }

            if (MessageBox.Show("确定删除该收费记录吗？", "提示", MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;

            int n = DbHelper.ExecuteNonQuery("DELETE FROM charge_record WHERE charge_id=@id",
                new SQLiteParameter("@id", txt收费号.Text.Trim()));

            MessageBox.Show(n > 0 ? "删除成功！" : "删除失败！");
            加载数据();
            统计();
        }

        private void btn统计_Click(object sender, EventArgs e)
        {
            统计();
        }

        private void 统计()
        {
            string sql = "SELECT COUNT(*) AS 次数, IFNULL(SUM(fee), 0) AS 总金额 FROM charge_record";
            DataTable dt = DbHelper.GetDataTable(sql);
            if (dt.Rows.Count > 0)
            {
                lbl统计.Text = $"统计结果：出场总次数 = {dt.Rows[0]["次数"]} 次，收费总金额 = {dt.Rows[0]["总金额"]} 元";
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var r = dataGridView1.Rows[e.RowIndex];
            txt收费号.Text = r.Cells["收费号"].Value.ToString();
            txt车牌号.Text = r.Cells["车牌号"].Value.ToString();
            txt车位号.Text = r.Cells["车位号"].Value.ToString();
            txt出场时间.Text = r.Cells["出场时间"].Value.ToString();
            txt时长.Text = r.Cells["时长"].Value.ToString();
            txt费用.Text = r.Cells["费用"].Value.ToString();
        }

        private void btn返回_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}