namespace ParkingSystem
{
    partial class 入场管理窗体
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
            this.lbl记录号 = new System.Windows.Forms.Label();
            this.txt记录号 = new System.Windows.Forms.TextBox();
            this.lbl车牌号 = new System.Windows.Forms.Label();
            this.txt车牌号 = new System.Windows.Forms.TextBox();
            this.lbl车位号 = new System.Windows.Forms.Label();
            this.txt车位号 = new System.Windows.Forms.TextBox();
            this.lbl入场时间 = new System.Windows.Forms.Label();
            this.txt入场时间 = new System.Windows.Forms.TextBox();
            this.lbl状态 = new System.Windows.Forms.Label();
            this.txt状态 = new System.Windows.Forms.TextBox();
            this.btn查询 = new System.Windows.Forms.Button();
            this.btn添加 = new System.Windows.Forms.Button();
            this.btn修改 = new System.Windows.Forms.Button();
            this.btn删除 = new System.Windows.Forms.Button();
            this.btn返回 = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // lbl记录号
            // 
            this.lbl记录号.AutoSize = true;
            this.lbl记录号.Location = new System.Drawing.Point(19, 188);
            this.lbl记录号.Name = "lbl记录号";
            this.lbl记录号.Size = new System.Drawing.Size(62, 18);
            this.lbl记录号.TabIndex = 1;
            this.lbl记录号.Text = "记录号";
            // 
            // txt记录号
            // 
            this.txt记录号.Location = new System.Drawing.Point(127, 185);
            this.txt记录号.Name = "txt记录号";
            this.txt记录号.Size = new System.Drawing.Size(100, 28);
            this.txt记录号.TabIndex = 2;
            // 
            // lbl车牌号
            // 
            this.lbl车牌号.AutoSize = true;
            this.lbl车牌号.Location = new System.Drawing.Point(19, 263);
            this.lbl车牌号.Name = "lbl车牌号";
            this.lbl车牌号.Size = new System.Drawing.Size(62, 18);
            this.lbl车牌号.TabIndex = 3;
            this.lbl车牌号.Text = "车牌号";
            // 
            // txt车牌号
            // 
            this.txt车牌号.Location = new System.Drawing.Point(127, 263);
            this.txt车牌号.Name = "txt车牌号";
            this.txt车牌号.Size = new System.Drawing.Size(100, 28);
            this.txt车牌号.TabIndex = 4;
            // 
            // lbl车位号
            // 
            this.lbl车位号.AutoSize = true;
            this.lbl车位号.Location = new System.Drawing.Point(19, 341);
            this.lbl车位号.Name = "lbl车位号";
            this.lbl车位号.Size = new System.Drawing.Size(62, 18);
            this.lbl车位号.TabIndex = 5;
            this.lbl车位号.Text = "车位号";
            // 
            // txt车位号
            // 
            this.txt车位号.Location = new System.Drawing.Point(127, 341);
            this.txt车位号.Name = "txt车位号";
            this.txt车位号.Size = new System.Drawing.Size(100, 28);
            this.txt车位号.TabIndex = 6;
            // 
            // lbl入场时间
            // 
            this.lbl入场时间.AutoSize = true;
            this.lbl入场时间.Location = new System.Drawing.Point(19, 422);
            this.lbl入场时间.Name = "lbl入场时间";
            this.lbl入场时间.Size = new System.Drawing.Size(80, 18);
            this.lbl入场时间.TabIndex = 7;
            this.lbl入场时间.Text = "入场时间";
            // 
            // txt入场时间
            // 
            this.txt入场时间.Location = new System.Drawing.Point(127, 412);
            this.txt入场时间.Name = "txt入场时间";
            this.txt入场时间.Size = new System.Drawing.Size(100, 28);
            this.txt入场时间.TabIndex = 8;
            // 
            // lbl状态
            // 
            this.lbl状态.AutoSize = true;
            this.lbl状态.Location = new System.Drawing.Point(19, 489);
            this.lbl状态.Name = "lbl状态";
            this.lbl状态.Size = new System.Drawing.Size(44, 18);
            this.lbl状态.TabIndex = 9;
            this.lbl状态.Text = "状态";
            // 
            // txt状态
            // 
            this.txt状态.Location = new System.Drawing.Point(127, 486);
            this.txt状态.Name = "txt状态";
            this.txt状态.Size = new System.Drawing.Size(100, 28);
            this.txt状态.TabIndex = 10;
            // 
            // btn查询
            // 
            this.btn查询.Location = new System.Drawing.Point(264, 198);
            this.btn查询.Name = "btn查询";
            this.btn查询.Size = new System.Drawing.Size(75, 39);
            this.btn查询.TabIndex = 11;
            this.btn查询.Text = "查询";
            this.btn查询.UseVisualStyleBackColor = true;
            this.btn查询.Click += new System.EventHandler(this.btn查询_Click);
            // 
            // btn添加
            // 
            this.btn添加.Location = new System.Drawing.Point(403, 198);
            this.btn添加.Name = "btn添加";
            this.btn添加.Size = new System.Drawing.Size(75, 39);
            this.btn添加.TabIndex = 12;
            this.btn添加.Text = "添加";
            this.btn添加.UseVisualStyleBackColor = true;
            this.btn添加.Click += new System.EventHandler(this.btn添加_Click);
            // 
            // btn修改
            // 
            this.btn修改.Location = new System.Drawing.Point(532, 198);
            this.btn修改.Name = "btn修改";
            this.btn修改.Size = new System.Drawing.Size(75, 39);
            this.btn修改.TabIndex = 13;
            this.btn修改.Text = "修改";
            this.btn修改.UseVisualStyleBackColor = true;
            this.btn修改.Click += new System.EventHandler(this.btn修改_Click);
            // 
            // btn删除
            // 
            this.btn删除.Location = new System.Drawing.Point(651, 198);
            this.btn删除.Name = "btn删除";
            this.btn删除.Size = new System.Drawing.Size(86, 39);
            this.btn删除.TabIndex = 14;
            this.btn删除.Text = "删除";
            this.btn删除.UseVisualStyleBackColor = true;
            this.btn删除.Click += new System.EventHandler(this.btn删除_Click);
            // 
            // btn返回
            // 
            this.btn返回.Location = new System.Drawing.Point(412, 320);
            this.btn返回.Name = "btn返回";
            this.btn返回.Size = new System.Drawing.Size(116, 39);
            this.btn返回.TabIndex = 15;
            this.btn返回.Text = "返回主菜单";
            this.btn返回.UseVisualStyleBackColor = true;
            this.btn返回.Click += new System.EventHandler(this.btn返回_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(0, -2);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 62;
            this.dataGridView1.RowTemplate.Height = 30;
            this.dataGridView1.Size = new System.Drawing.Size(823, 134);
            this.dataGridView1.TabIndex = 16;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // 入场管理窗体
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(821, 776);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.btn返回);
            this.Controls.Add(this.btn删除);
            this.Controls.Add(this.btn修改);
            this.Controls.Add(this.btn添加);
            this.Controls.Add(this.btn查询);
            this.Controls.Add(this.txt状态);
            this.Controls.Add(this.lbl状态);
            this.Controls.Add(this.txt入场时间);
            this.Controls.Add(this.lbl入场时间);
            this.Controls.Add(this.txt车位号);
            this.Controls.Add(this.lbl车位号);
            this.Controls.Add(this.txt车牌号);
            this.Controls.Add(this.lbl车牌号);
            this.Controls.Add(this.txt记录号);
            this.Controls.Add(this.lbl记录号);
            this.Name = "入场管理窗体";
            this.Text = "入场管理窗体";
            this.Load += new System.EventHandler(this.dgv数据_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label lbl记录号;
        private System.Windows.Forms.TextBox txt记录号;
        private System.Windows.Forms.Label lbl车牌号;
        private System.Windows.Forms.TextBox txt车牌号;
        private System.Windows.Forms.Label lbl车位号;
        private System.Windows.Forms.TextBox txt车位号;
        private System.Windows.Forms.Label lbl入场时间;
        private System.Windows.Forms.TextBox txt入场时间;
        private System.Windows.Forms.Label lbl状态;
        private System.Windows.Forms.TextBox txt状态;
        private System.Windows.Forms.Button btn查询;
        private System.Windows.Forms.Button btn添加;
        private System.Windows.Forms.Button btn修改;
        private System.Windows.Forms.Button btn删除;
        private System.Windows.Forms.Button btn返回;
        private System.Windows.Forms.DataGridView dataGridView1;
    }
}