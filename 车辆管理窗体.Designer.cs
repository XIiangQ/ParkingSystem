namespace ParkingSystem
{
    partial class 车辆管理窗体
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
            this.dgv数据 = new System.Windows.Forms.DataGridView();
            this.lbl车牌号 = new System.Windows.Forms.Label();
            this.txt车牌号 = new System.Windows.Forms.TextBox();
            this.lbl车主 = new System.Windows.Forms.Label();
            this.txt车主 = new System.Windows.Forms.TextBox();
            this.lbl电话 = new System.Windows.Forms.Label();
            this.txt电话 = new System.Windows.Forms.TextBox();
            this.lbl颜色 = new System.Windows.Forms.Label();
            this.txt颜色 = new System.Windows.Forms.TextBox();
            this.btn查询 = new System.Windows.Forms.Button();
            this.btn添加 = new System.Windows.Forms.Button();
            this.btn修改 = new System.Windows.Forms.Button();
            this.btn删除 = new System.Windows.Forms.Button();
            this.btn返回 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgv数据)).BeginInit();
            this.SuspendLayout();
            // 
            // dgv数据
            // 
            this.dgv数据.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv数据.Location = new System.Drawing.Point(2, 0);
            this.dgv数据.Name = "dgv数据";
            this.dgv数据.ReadOnly = true;
            this.dgv数据.RowHeadersWidth = 62;
            this.dgv数据.RowTemplate.Height = 30;
            this.dgv数据.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv数据.Size = new System.Drawing.Size(545, 143);
            this.dgv数据.TabIndex = 0;
            this.dgv数据.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv数据_CellContentClick);
            // 
            // lbl车牌号
            // 
            this.lbl车牌号.AutoSize = true;
            this.lbl车牌号.Location = new System.Drawing.Point(8, 177);
            this.lbl车牌号.Name = "lbl车牌号";
            this.lbl车牌号.Size = new System.Drawing.Size(62, 18);
            this.lbl车牌号.TabIndex = 1;
            this.lbl车牌号.Text = "车牌号";
            // 
            // txt车牌号
            // 
            this.txt车牌号.Location = new System.Drawing.Point(169, 177);
            this.txt车牌号.Name = "txt车牌号";
            this.txt车牌号.Size = new System.Drawing.Size(100, 28);
            this.txt车牌号.TabIndex = 2;
            // 
            // lbl车主
            // 
            this.lbl车主.AutoSize = true;
            this.lbl车主.Location = new System.Drawing.Point(8, 240);
            this.lbl车主.Name = "lbl车主";
            this.lbl车主.Size = new System.Drawing.Size(44, 18);
            this.lbl车主.TabIndex = 3;
            this.lbl车主.Text = "车主";
            // 
            // txt车主
            // 
            this.txt车主.Location = new System.Drawing.Point(169, 240);
            this.txt车主.Name = "txt车主";
            this.txt车主.Size = new System.Drawing.Size(100, 28);
            this.txt车主.TabIndex = 4;
            // 
            // lbl电话
            // 
            this.lbl电话.AutoSize = true;
            this.lbl电话.Location = new System.Drawing.Point(8, 313);
            this.lbl电话.Name = "lbl电话";
            this.lbl电话.Size = new System.Drawing.Size(44, 18);
            this.lbl电话.TabIndex = 5;
            this.lbl电话.Text = "电话";
            // 
            // txt电话
            // 
            this.txt电话.Location = new System.Drawing.Point(169, 310);
            this.txt电话.Name = "txt电话";
            this.txt电话.Size = new System.Drawing.Size(100, 28);
            this.txt电话.TabIndex = 6;
            // 
            // lbl颜色
            // 
            this.lbl颜色.AutoSize = true;
            this.lbl颜色.Location = new System.Drawing.Point(8, 387);
            this.lbl颜色.Name = "lbl颜色";
            this.lbl颜色.Size = new System.Drawing.Size(44, 18);
            this.lbl颜色.TabIndex = 7;
            this.lbl颜色.Text = "颜色";
            // 
            // txt颜色
            // 
            this.txt颜色.Location = new System.Drawing.Point(169, 387);
            this.txt颜色.Name = "txt颜色";
            this.txt颜色.Size = new System.Drawing.Size(100, 28);
            this.txt颜色.TabIndex = 8;
            // 
            // btn查询
            // 
            this.btn查询.Location = new System.Drawing.Point(307, 177);
            this.btn查询.Name = "btn查询";
            this.btn查询.Size = new System.Drawing.Size(75, 34);
            this.btn查询.TabIndex = 9;
            this.btn查询.Text = "查询";
            this.btn查询.UseVisualStyleBackColor = true;
            this.btn查询.Click += new System.EventHandler(this.btn查询_Click);
            // 
            // btn添加
            // 
            this.btn添加.Location = new System.Drawing.Point(428, 177);
            this.btn添加.Name = "btn添加";
            this.btn添加.Size = new System.Drawing.Size(75, 34);
            this.btn添加.TabIndex = 10;
            this.btn添加.Text = "添加";
            this.btn添加.UseVisualStyleBackColor = true;
            // 
            // btn修改
            // 
            this.btn修改.Location = new System.Drawing.Point(307, 262);
            this.btn修改.Name = "btn修改";
            this.btn修改.Size = new System.Drawing.Size(75, 34);
            this.btn修改.TabIndex = 11;
            this.btn修改.Text = "修改";
            this.btn修改.UseVisualStyleBackColor = true;
            this.btn修改.Click += new System.EventHandler(this.btn修改_Click);
            // 
            // btn删除
            // 
            this.btn删除.Location = new System.Drawing.Point(438, 265);
            this.btn删除.Name = "btn删除";
            this.btn删除.Size = new System.Drawing.Size(75, 28);
            this.btn删除.TabIndex = 12;
            this.btn删除.Text = "删除";
            this.btn删除.UseVisualStyleBackColor = true;
            this.btn删除.Click += new System.EventHandler(this.btn删除_Click);
            // 
            // btn返回
            // 
            this.btn返回.Location = new System.Drawing.Point(340, 377);
            this.btn返回.Name = "btn返回";
            this.btn返回.Size = new System.Drawing.Size(163, 28);
            this.btn返回.TabIndex = 13;
            this.btn返回.Text = "返回主菜单";
            this.btn返回.UseVisualStyleBackColor = true;
            this.btn返回.Click += new System.EventHandler(this.btn返回_Click);
            // 
            // 车辆管理窗体
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(605, 969);
            this.Controls.Add(this.btn返回);
            this.Controls.Add(this.btn删除);
            this.Controls.Add(this.btn修改);
            this.Controls.Add(this.btn添加);
            this.Controls.Add(this.btn查询);
            this.Controls.Add(this.txt颜色);
            this.Controls.Add(this.lbl颜色);
            this.Controls.Add(this.txt电话);
            this.Controls.Add(this.lbl电话);
            this.Controls.Add(this.txt车主);
            this.Controls.Add(this.lbl车主);
            this.Controls.Add(this.txt车牌号);
            this.Controls.Add(this.lbl车牌号);
            this.Controls.Add(this.dgv数据);
            this.Name = "车辆管理窗体";
            this.Text = "车辆管理窗体";
            this.Load += new System.EventHandler(this.车辆管理窗体_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgv数据)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgv数据;
        private System.Windows.Forms.Label lbl车牌号;
        private System.Windows.Forms.TextBox txt车牌号;
        private System.Windows.Forms.Label lbl车主;
        private System.Windows.Forms.TextBox txt车主;
        private System.Windows.Forms.Label lbl电话;
        private System.Windows.Forms.TextBox txt电话;
        private System.Windows.Forms.Label lbl颜色;
        private System.Windows.Forms.TextBox txt颜色;
        private System.Windows.Forms.Button btn查询;
        private System.Windows.Forms.Button btn添加;
        private System.Windows.Forms.Button btn修改;
        private System.Windows.Forms.Button btn删除;
        private System.Windows.Forms.Button btn返回;
    }
}