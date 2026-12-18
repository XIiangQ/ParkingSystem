namespace ParkingSystem
{
    partial class 车位管理窗体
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
            this.llbl车位号 = new System.Windows.Forms.Label();
            this.txt车位号 = new System.Windows.Forms.TextBox();
            this.lbl类型编号 = new System.Windows.Forms.Label();
            this.txt类型编号 = new System.Windows.Forms.TextBox();
            this.lbl状态 = new System.Windows.Forms.Label();
            this.txt状态 = new System.Windows.Forms.TextBox();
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
            this.dgv数据.Location = new System.Drawing.Point(0, 12);
            this.dgv数据.Name = "dgv数据";
            this.dgv数据.ReadOnly = true;
            this.dgv数据.RowHeadersWidth = 62;
            this.dgv数据.RowTemplate.Height = 30;
            this.dgv数据.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv数据.Size = new System.Drawing.Size(573, 211);
            this.dgv数据.TabIndex = 0;
            this.dgv数据.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv数据_CellContentClick);
            // 
            // llbl车位号
            // 
            this.llbl车位号.AutoSize = true;
            this.llbl车位号.Location = new System.Drawing.Point(5, 254);
            this.llbl车位号.Name = "llbl车位号";
            this.llbl车位号.Size = new System.Drawing.Size(62, 18);
            this.llbl车位号.TabIndex = 1;
            this.llbl车位号.Text = "车位号";
            // 
            // txt车位号
            // 
            this.txt车位号.Location = new System.Drawing.Point(161, 251);
            this.txt车位号.Name = "txt车位号";
            this.txt车位号.Size = new System.Drawing.Size(100, 28);
            this.txt车位号.TabIndex = 2;
            // 
            // lbl类型编号
            // 
            this.lbl类型编号.AutoSize = true;
            this.lbl类型编号.Location = new System.Drawing.Point(5, 333);
            this.lbl类型编号.Name = "lbl类型编号";
            this.lbl类型编号.Size = new System.Drawing.Size(80, 18);
            this.lbl类型编号.TabIndex = 3;
            this.lbl类型编号.Text = "类型编号";
            // 
            // txt类型编号
            // 
            this.txt类型编号.Location = new System.Drawing.Point(161, 330);
            this.txt类型编号.Name = "txt类型编号";
            this.txt类型编号.Size = new System.Drawing.Size(100, 28);
            this.txt类型编号.TabIndex = 4;
            // 
            // lbl状态
            // 
            this.lbl状态.AutoSize = true;
            this.lbl状态.Location = new System.Drawing.Point(5, 415);
            this.lbl状态.Name = "lbl状态";
            this.lbl状态.Size = new System.Drawing.Size(44, 18);
            this.lbl状态.TabIndex = 5;
            this.lbl状态.Text = "状态";
            // 
            // txt状态
            // 
            this.txt状态.Location = new System.Drawing.Point(161, 405);
            this.txt状态.Name = "txt状态";
            this.txt状态.Size = new System.Drawing.Size(100, 28);
            this.txt状态.TabIndex = 6;
            this.txt状态.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // btn查询
            // 
            this.btn查询.Location = new System.Drawing.Point(282, 278);
            this.btn查询.Name = "btn查询";
            this.btn查询.Size = new System.Drawing.Size(87, 39);
            this.btn查询.TabIndex = 7;
            this.btn查询.Text = "查询";
            this.btn查询.UseVisualStyleBackColor = true;
            this.btn查询.Click += new System.EventHandler(this.btn查询_Click);
            // 
            // btn添加
            // 
            this.btn添加.Location = new System.Drawing.Point(282, 359);
            this.btn添加.Name = "btn添加";
            this.btn添加.Size = new System.Drawing.Size(75, 39);
            this.btn添加.TabIndex = 8;
            this.btn添加.Text = "添加";
            this.btn添加.UseVisualStyleBackColor = true;
            this.btn添加.Click += new System.EventHandler(this.btn添加_Click);
            // 
            // btn修改
            // 
            this.btn修改.Location = new System.Drawing.Point(395, 278);
            this.btn修改.Name = "btn修改";
            this.btn修改.Size = new System.Drawing.Size(75, 39);
            this.btn修改.TabIndex = 9;
            this.btn修改.Text = "修改";
            this.btn修改.UseVisualStyleBackColor = true;
            this.btn修改.Click += new System.EventHandler(this.btn修改_Click);
            // 
            // btn删除
            // 
            this.btn删除.Location = new System.Drawing.Point(395, 359);
            this.btn删除.Name = "btn删除";
            this.btn删除.Size = new System.Drawing.Size(75, 39);
            this.btn删除.TabIndex = 10;
            this.btn删除.Text = "删除";
            this.btn删除.UseVisualStyleBackColor = true;
            this.btn删除.Click += new System.EventHandler(this.btn删除_Click);
            // 
            // btn返回
            // 
            this.btn返回.Location = new System.Drawing.Point(331, 415);
            this.btn返回.Name = "btn返回";
            this.btn返回.Size = new System.Drawing.Size(115, 39);
            this.btn返回.TabIndex = 11;
            this.btn返回.Text = "返回主菜单";
            this.btn返回.UseVisualStyleBackColor = true;
            // 
            // 车位管理窗体
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(579, 1034);
            this.Controls.Add(this.btn返回);
            this.Controls.Add(this.btn删除);
            this.Controls.Add(this.btn修改);
            this.Controls.Add(this.btn添加);
            this.Controls.Add(this.btn查询);
            this.Controls.Add(this.txt状态);
            this.Controls.Add(this.lbl状态);
            this.Controls.Add(this.txt类型编号);
            this.Controls.Add(this.lbl类型编号);
            this.Controls.Add(this.txt车位号);
            this.Controls.Add(this.llbl车位号);
            this.Controls.Add(this.dgv数据);
            this.Name = "车位管理窗体";
            this.Text = "车位管理窗体";
            ((System.ComponentModel.ISupportInitialize)(this.dgv数据)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgv数据;
        private System.Windows.Forms.Label llbl车位号;
        private System.Windows.Forms.TextBox txt车位号;
        private System.Windows.Forms.Label lbl类型编号;
        private System.Windows.Forms.TextBox txt类型编号;
        private System.Windows.Forms.Label lbl状态;
        private System.Windows.Forms.TextBox txt状态;
        private System.Windows.Forms.Button btn查询;
        private System.Windows.Forms.Button btn添加;
        private System.Windows.Forms.Button btn修改;
        private System.Windows.Forms.Button btn删除;
        private System.Windows.Forms.Button btn返回;
    }
}