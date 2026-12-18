namespace ParkingSystem
{
    partial class 出场收费窗体
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.lbl收费号 = new System.Windows.Forms.Label();
            this.txt收费号 = new System.Windows.Forms.TextBox();
            this.lbl车牌号 = new System.Windows.Forms.Label();
            this.txt车牌号 = new System.Windows.Forms.TextBox();
            this.lbl车位号 = new System.Windows.Forms.Label();
            this.txt车位号 = new System.Windows.Forms.TextBox();
            this.lbl出场时间 = new System.Windows.Forms.Label();
            this.txt出场时间 = new System.Windows.Forms.TextBox();
            this.lbl时长 = new System.Windows.Forms.Label();
            this.txt时长 = new System.Windows.Forms.TextBox();
            this.lbl费用 = new System.Windows.Forms.Label();
            this.txt费用 = new System.Windows.Forms.TextBox();
            this.lbl统计 = new System.Windows.Forms.Label();
            this.btn查询 = new System.Windows.Forms.Button();
            this.btn结算出场 = new System.Windows.Forms.Button();
            this.btn修改 = new System.Windows.Forms.Button();
            this.btn删除 = new System.Windows.Forms.Button();
            this.btn统计 = new System.Windows.Forms.Button();
            this.btn返回 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(7, 33);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowHeadersWidth = 62;
            this.dataGridView1.RowTemplate.Height = 30;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.Size = new System.Drawing.Size(854, 122);
            this.dataGridView1.TabIndex = 0;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // lbl收费号
            // 
            this.lbl收费号.AutoSize = true;
            this.lbl收费号.Location = new System.Drawing.Point(28, 226);
            this.lbl收费号.Name = "lbl收费号";
            this.lbl收费号.Size = new System.Drawing.Size(62, 18);
            this.lbl收费号.TabIndex = 1;
            this.lbl收费号.Text = "收费号";
            // 
            // txt收费号
            // 
            this.txt收费号.Location = new System.Drawing.Point(124, 216);
            this.txt收费号.Name = "txt收费号";
            this.txt收费号.Size = new System.Drawing.Size(100, 28);
            this.txt收费号.TabIndex = 2;
            // 
            // lbl车牌号
            // 
            this.lbl车牌号.AutoSize = true;
            this.lbl车牌号.Location = new System.Drawing.Point(28, 290);
            this.lbl车牌号.Name = "lbl车牌号";
            this.lbl车牌号.Size = new System.Drawing.Size(62, 18);
            this.lbl车牌号.TabIndex = 3;
            this.lbl车牌号.Text = "车牌号";
            // 
            // txt车牌号
            // 
            this.txt车牌号.Location = new System.Drawing.Point(124, 290);
            this.txt车牌号.Name = "txt车牌号";
            this.txt车牌号.Size = new System.Drawing.Size(100, 28);
            this.txt车牌号.TabIndex = 4;
            // 
            // lbl车位号
            // 
            this.lbl车位号.AutoSize = true;
            this.lbl车位号.Location = new System.Drawing.Point(28, 363);
            this.lbl车位号.Name = "lbl车位号";
            this.lbl车位号.Size = new System.Drawing.Size(62, 18);
            this.lbl车位号.TabIndex = 5;
            this.lbl车位号.Text = "车位号";
            // 
            // txt车位号
            // 
            this.txt车位号.Location = new System.Drawing.Point(124, 363);
            this.txt车位号.Name = "txt车位号";
            this.txt车位号.Size = new System.Drawing.Size(100, 28);
            this.txt车位号.TabIndex = 6;
            // 
            // lbl出场时间
            // 
            this.lbl出场时间.AutoSize = true;
            this.lbl出场时间.Location = new System.Drawing.Point(28, 424);
            this.lbl出场时间.Name = "lbl出场时间";
            this.lbl出场时间.Size = new System.Drawing.Size(80, 18);
            this.lbl出场时间.TabIndex = 7;
            this.lbl出场时间.Text = "出场时间";
            // 
            // txt出场时间
            // 
            this.txt出场时间.Location = new System.Drawing.Point(124, 421);
            this.txt出场时间.Name = "txt出场时间";
            this.txt出场时间.Size = new System.Drawing.Size(100, 28);
            this.txt出场时间.TabIndex = 8;
            // 
            // lbl时长
            // 
            this.lbl时长.AutoSize = true;
            this.lbl时长.Location = new System.Drawing.Point(28, 486);
            this.lbl时长.Name = "lbl时长";
            this.lbl时长.Size = new System.Drawing.Size(44, 18);
            this.lbl时长.TabIndex = 9;
            this.lbl时长.Text = "时长";
            // 
            // txt时长
            // 
            this.txt时长.Location = new System.Drawing.Point(124, 483);
            this.txt时长.Name = "txt时长";
            this.txt时长.Size = new System.Drawing.Size(100, 28);
            this.txt时长.TabIndex = 10;
            // 
            // lbl费用
            // 
            this.lbl费用.AutoSize = true;
            this.lbl费用.Location = new System.Drawing.Point(28, 544);
            this.lbl费用.Name = "lbl费用";
            this.lbl费用.Size = new System.Drawing.Size(44, 18);
            this.lbl费用.TabIndex = 11;
            this.lbl费用.Text = "费用";
            // 
            // txt费用
            // 
            this.txt费用.Location = new System.Drawing.Point(124, 541);
            this.txt费用.Name = "txt费用";
            this.txt费用.Size = new System.Drawing.Size(100, 28);
            this.txt费用.TabIndex = 12;
            // 
            // lbl统计
            // 
            this.lbl统计.AutoSize = true;
            this.lbl统计.Location = new System.Drawing.Point(12, 12);
            this.lbl统计.Name = "lbl统计";
            this.lbl统计.Size = new System.Drawing.Size(80, 18);
            this.lbl统计.TabIndex = 13;
            this.lbl统计.Text = "统计结果";
            // 
            // btn查询
            // 
            this.btn查询.Location = new System.Drawing.Point(393, 290);
            this.btn查询.Name = "btn查询";
            this.btn查询.Size = new System.Drawing.Size(75, 38);
            this.btn查询.TabIndex = 14;
            this.btn查询.Text = "查询";
            this.btn查询.UseVisualStyleBackColor = true;
            this.btn查询.Click += new System.EventHandler(this.btn查询_Click);
            // 
            // btn结算出场
            // 
            this.btn结算出场.Location = new System.Drawing.Point(733, 290);
            this.btn结算出场.Name = "btn结算出场";
            this.btn结算出场.Size = new System.Drawing.Size(94, 44);
            this.btn结算出场.TabIndex = 15;
            this.btn结算出场.Text = "结算出场";
            this.btn结算出场.UseVisualStyleBackColor = true;
            this.btn结算出场.Click += new System.EventHandler(this.btn结算出场_Click);
            // 
            // btn修改
            // 
            this.btn修改.Location = new System.Drawing.Point(292, 290);
            this.btn修改.Name = "btn修改";
            this.btn修改.Size = new System.Drawing.Size(75, 38);
            this.btn修改.TabIndex = 16;
            this.btn修改.Text = "修改";
            this.btn修改.UseVisualStyleBackColor = true;
            // 
            // btn删除
            // 
            this.btn删除.Location = new System.Drawing.Point(501, 293);
            this.btn删除.Name = "btn删除";
            this.btn删除.Size = new System.Drawing.Size(75, 38);
            this.btn删除.TabIndex = 17;
            this.btn删除.Text = "删除";
            this.btn删除.UseVisualStyleBackColor = true;
            this.btn删除.Click += new System.EventHandler(this.btn删除_Click);
            // 
            // btn统计
            // 
            this.btn统计.Location = new System.Drawing.Point(605, 290);
            this.btn统计.Name = "btn统计";
            this.btn统计.Size = new System.Drawing.Size(75, 38);
            this.btn统计.TabIndex = 18;
            this.btn统计.Text = "统计";
            this.btn统计.UseVisualStyleBackColor = true;
            this.btn统计.Click += new System.EventHandler(this.btn统计_Click);
            // 
            // btn返回
            // 
            this.btn返回.Location = new System.Drawing.Point(501, 404);
            this.btn返回.Name = "btn返回";
            this.btn返回.Size = new System.Drawing.Size(114, 38);
            this.btn返回.TabIndex = 19;
            this.btn返回.Text = "返回主菜单";
            this.btn返回.UseVisualStyleBackColor = true;
            this.btn返回.Click += new System.EventHandler(this.btn返回_Click);
            // 
            // 出场收费窗体
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(865, 1050);
            this.Controls.Add(this.btn返回);
            this.Controls.Add(this.btn统计);
            this.Controls.Add(this.btn删除);
            this.Controls.Add(this.btn修改);
            this.Controls.Add(this.btn结算出场);
            this.Controls.Add(this.btn查询);
            this.Controls.Add(this.lbl统计);
            this.Controls.Add(this.txt费用);
            this.Controls.Add(this.lbl费用);
            this.Controls.Add(this.txt时长);
            this.Controls.Add(this.lbl时长);
            this.Controls.Add(this.txt出场时间);
            this.Controls.Add(this.lbl出场时间);
            this.Controls.Add(this.txt车位号);
            this.Controls.Add(this.lbl车位号);
            this.Controls.Add(this.txt车牌号);
            this.Controls.Add(this.lbl车牌号);
            this.Controls.Add(this.txt收费号);
            this.Controls.Add(this.lbl收费号);
            this.Controls.Add(this.dataGridView1);
            this.Name = "出场收费窗体";
            this.Text = "出场收费窗体";
            this.Load += new System.EventHandler(this.出场收费窗体_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label lbl收费号;
        private System.Windows.Forms.TextBox txt收费号;
        private System.Windows.Forms.Label lbl车牌号;
        private System.Windows.Forms.TextBox txt车牌号;
        private System.Windows.Forms.Label lbl车位号;
        private System.Windows.Forms.TextBox txt车位号;
        private System.Windows.Forms.Label lbl出场时间;
        private System.Windows.Forms.TextBox txt出场时间;
        private System.Windows.Forms.Label lbl时长;
        private System.Windows.Forms.TextBox txt时长;
        private System.Windows.Forms.Label lbl费用;
        private System.Windows.Forms.TextBox txt费用;
        private System.Windows.Forms.Label lbl统计;
        private System.Windows.Forms.Button btn查询;
        private System.Windows.Forms.Button btn结算出场;
        private System.Windows.Forms.Button btn修改;
        private System.Windows.Forms.Button btn删除;
        private System.Windows.Forms.Button btn统计;
        private System.Windows.Forms.Button btn返回;
    }
}