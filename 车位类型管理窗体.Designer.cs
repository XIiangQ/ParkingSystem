namespace ParkingSystem
{
    partial class 车位类型管理窗体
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
            this.lbl类型编号 = new System.Windows.Forms.Label();
            this.txt类型编号 = new System.Windows.Forms.TextBox();
            this.lbl类型名称 = new System.Windows.Forms.Label();
            this.txt类型名称 = new System.Windows.Forms.TextBox();
            this.lbl费率 = new System.Windows.Forms.Label();
            this.txt费率 = new System.Windows.Forms.TextBox();
            this.lbl备注 = new System.Windows.Forms.Label();
            this.txt备注 = new System.Windows.Forms.TextBox();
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
            this.dgv数据.Location = new System.Drawing.Point(12, 120);
            this.dgv数据.Name = "dgv数据";
            this.dgv数据.ReadOnly = true;
            this.dgv数据.RowHeadersWidth = 62;
            this.dgv数据.RowTemplate.Height = 30;
            this.dgv数据.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv数据.Size = new System.Drawing.Size(685, 188);
            this.dgv数据.TabIndex = 0;
            this.dgv数据.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv数据_CellContentClick);
            this.dgv数据.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv数据_CellContentClick_1);
            // 
            // lbl类型编号
            // 
            this.lbl类型编号.AutoSize = true;
            this.lbl类型编号.Location = new System.Drawing.Point(80, 421);
            this.lbl类型编号.Name = "lbl类型编号";
            this.lbl类型编号.Size = new System.Drawing.Size(80, 18);
            this.lbl类型编号.TabIndex = 1;
            this.lbl类型编号.Text = "类型编号";
            // 
            // txt类型编号
            // 
            this.txt类型编号.Location = new System.Drawing.Point(214, 411);
            this.txt类型编号.Name = "txt类型编号";
            this.txt类型编号.Size = new System.Drawing.Size(100, 28);
            this.txt类型编号.TabIndex = 2;
            // 
            // lbl类型名称
            // 
            this.lbl类型名称.AutoSize = true;
            this.lbl类型名称.Location = new System.Drawing.Point(79, 490);
            this.lbl类型名称.Name = "lbl类型名称";
            this.lbl类型名称.Size = new System.Drawing.Size(80, 18);
            this.lbl类型名称.TabIndex = 3;
            this.lbl类型名称.Text = "类型名称";
            // 
            // txt类型名称
            // 
            this.txt类型名称.Location = new System.Drawing.Point(214, 480);
            this.txt类型名称.Name = "txt类型名称";
            this.txt类型名称.Size = new System.Drawing.Size(100, 28);
            this.txt类型名称.TabIndex = 4;
            this.txt类型名称.TextChanged += new System.EventHandler(this.txt类型名称_TextChanged);
            // 
            // lbl费率
            // 
            this.lbl费率.AutoSize = true;
            this.lbl费率.Location = new System.Drawing.Point(80, 551);
            this.lbl费率.Name = "lbl费率";
            this.lbl费率.Size = new System.Drawing.Size(98, 18);
            this.lbl费率.TabIndex = 5;
            this.lbl费率.Text = "每小时费率";
            this.lbl费率.Click += new System.EventHandler(this.label1_Click);
            // 
            // txt费率
            // 
            this.txt费率.Location = new System.Drawing.Point(214, 551);
            this.txt费率.Name = "txt费率";
            this.txt费率.Size = new System.Drawing.Size(100, 28);
            this.txt费率.TabIndex = 6;
            // 
            // lbl备注
            // 
            this.lbl备注.AutoSize = true;
            this.lbl备注.Location = new System.Drawing.Point(80, 638);
            this.lbl备注.Name = "lbl备注";
            this.lbl备注.Size = new System.Drawing.Size(44, 18);
            this.lbl备注.TabIndex = 7;
            this.lbl备注.Text = "备注";
            // 
            // txt备注
            // 
            this.txt备注.Location = new System.Drawing.Point(214, 629);
            this.txt备注.Name = "txt备注";
            this.txt备注.Size = new System.Drawing.Size(100, 28);
            this.txt备注.TabIndex = 8;
            // 
            // btn查询
            // 
            this.btn查询.Location = new System.Drawing.Point(380, 466);
            this.btn查询.Name = "btn查询";
            this.btn查询.Size = new System.Drawing.Size(100, 42);
            this.btn查询.TabIndex = 9;
            this.btn查询.Text = "查询";
            this.btn查询.UseVisualStyleBackColor = true;
            this.btn查询.Click += new System.EventHandler(this.btn查询_Click);
            // 
            // btn添加
            // 
            this.btn添加.Location = new System.Drawing.Point(532, 466);
            this.btn添加.Name = "btn添加";
            this.btn添加.Size = new System.Drawing.Size(98, 42);
            this.btn添加.TabIndex = 10;
            this.btn添加.Text = "添加";
            this.btn添加.UseVisualStyleBackColor = true;
            this.btn添加.Click += new System.EventHandler(this.btn添加_Click);
            // 
            // btn修改
            // 
            this.btn修改.Location = new System.Drawing.Point(678, 466);
            this.btn修改.Name = "btn修改";
            this.btn修改.Size = new System.Drawing.Size(94, 42);
            this.btn修改.TabIndex = 11;
            this.btn修改.Text = "修改";
            this.btn修改.UseVisualStyleBackColor = true;
            this.btn修改.Click += new System.EventHandler(this.btn修改_Click);
            // 
            // btn删除
            // 
            this.btn删除.Location = new System.Drawing.Point(380, 527);
            this.btn删除.Name = "btn删除";
            this.btn删除.Size = new System.Drawing.Size(94, 42);
            this.btn删除.TabIndex = 12;
            this.btn删除.Text = "删除";
            this.btn删除.UseVisualStyleBackColor = true;
            this.btn删除.Click += new System.EventHandler(this.btn删除_Click);
            // 
            // btn返回
            // 
            this.btn返回.Location = new System.Drawing.Point(532, 527);
            this.btn返回.Name = "btn返回";
            this.btn返回.Size = new System.Drawing.Size(190, 46);
            this.btn返回.TabIndex = 13;
            this.btn返回.Text = "返回主菜单";
            this.btn返回.UseVisualStyleBackColor = true;
            this.btn返回.Click += new System.EventHandler(this.btn返回_Click);
            // 
            // 车位类型管理窗体
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(781, 998);
            this.Controls.Add(this.btn返回);
            this.Controls.Add(this.btn删除);
            this.Controls.Add(this.btn修改);
            this.Controls.Add(this.btn添加);
            this.Controls.Add(this.btn查询);
            this.Controls.Add(this.txt备注);
            this.Controls.Add(this.lbl备注);
            this.Controls.Add(this.txt费率);
            this.Controls.Add(this.lbl费率);
            this.Controls.Add(this.txt类型名称);
            this.Controls.Add(this.lbl类型名称);
            this.Controls.Add(this.txt类型编号);
            this.Controls.Add(this.lbl类型编号);
            this.Controls.Add(this.dgv数据);
            this.Name = "车位类型管理窗体";
            this.Text = "车位类型管理窗体";
            ((System.ComponentModel.ISupportInitialize)(this.dgv数据)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgv数据;
        private System.Windows.Forms.Label lbl类型编号;
        private System.Windows.Forms.TextBox txt类型编号;
        private System.Windows.Forms.Label lbl类型名称;
        private System.Windows.Forms.TextBox txt类型名称;
        private System.Windows.Forms.Label lbl费率;
        private System.Windows.Forms.TextBox txt费率;
        private System.Windows.Forms.Label lbl备注;
        private System.Windows.Forms.TextBox txt备注;
        private System.Windows.Forms.Button btn查询;
        private System.Windows.Forms.Button btn添加;
        private System.Windows.Forms.Button btn修改;
        private System.Windows.Forms.Button btn删除;
        private System.Windows.Forms.Button btn返回;
    }
}