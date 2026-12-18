namespace ParkingSystem
{
    partial class 账号管理窗体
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
            this.txt编号 = new System.Windows.Forms.TextBox();
            this.txt用户名 = new System.Windows.Forms.TextBox();
            this.txt密码 = new System.Windows.Forms.TextBox();
            this.btn查询 = new System.Windows.Forms.Button();
            this.btn添加 = new System.Windows.Forms.Button();
            this.btn修改 = new System.Windows.Forms.Button();
            this.btn删除 = new System.Windows.Forms.Button();
            this.btn返回 = new System.Windows.Forms.Button();
            this.lbl用户名 = new System.Windows.Forms.Label();
            this.lbl密码 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgv数据)).BeginInit();
            this.SuspendLayout();
            // 
            // dgv数据
            // 
            this.dgv数据.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv数据.Location = new System.Drawing.Point(0, 0);
            this.dgv数据.Name = "dgv数据";
            this.dgv数据.RowHeadersWidth = 62;
            this.dgv数据.RowTemplate.Height = 30;
            this.dgv数据.Size = new System.Drawing.Size(462, 157);
            this.dgv数据.TabIndex = 0;
            this.dgv数据.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv数据_CellContentClick_1);
            // 
            // txt编号
            // 
            this.txt编号.Location = new System.Drawing.Point(119, 193);
            this.txt编号.Name = "txt编号";
            this.txt编号.Size = new System.Drawing.Size(209, 28);
            this.txt编号.TabIndex = 1;
            this.txt编号.Text = "账号ID";
            // 
            // txt用户名
            // 
            this.txt用户名.Location = new System.Drawing.Point(119, 249);
            this.txt用户名.Name = "txt用户名";
            this.txt用户名.Size = new System.Drawing.Size(100, 28);
            this.txt用户名.TabIndex = 2;
            // 
            // txt密码
            // 
            this.txt密码.Location = new System.Drawing.Point(119, 328);
            this.txt密码.Name = "txt密码";
            this.txt密码.Size = new System.Drawing.Size(100, 28);
            this.txt密码.TabIndex = 3;
            // 
            // btn查询
            // 
            this.btn查询.Location = new System.Drawing.Point(339, 249);
            this.btn查询.Name = "btn查询";
            this.btn查询.Size = new System.Drawing.Size(75, 43);
            this.btn查询.TabIndex = 4;
            this.btn查询.Text = "查询";
            this.btn查询.UseVisualStyleBackColor = true;
            // 
            // btn添加
            // 
            this.btn添加.Location = new System.Drawing.Point(484, 249);
            this.btn添加.Name = "btn添加";
            this.btn添加.Size = new System.Drawing.Size(75, 43);
            this.btn添加.TabIndex = 5;
            this.btn添加.Text = "添加";
            this.btn添加.UseVisualStyleBackColor = true;
            // 
            // btn修改
            // 
            this.btn修改.Location = new System.Drawing.Point(629, 249);
            this.btn修改.Name = "btn修改";
            this.btn修改.Size = new System.Drawing.Size(75, 42);
            this.btn修改.TabIndex = 6;
            this.btn修改.Text = "修改";
            this.btn修改.UseVisualStyleBackColor = true;
            // 
            // btn删除
            // 
            this.btn删除.Location = new System.Drawing.Point(778, 249);
            this.btn删除.Name = "btn删除";
            this.btn删除.Size = new System.Drawing.Size(75, 42);
            this.btn删除.TabIndex = 7;
            this.btn删除.Text = "删除";
            this.btn删除.UseVisualStyleBackColor = true;
            // 
            // btn返回
            // 
            this.btn返回.Location = new System.Drawing.Point(894, 334);
            this.btn返回.Name = "btn返回";
            this.btn返回.Size = new System.Drawing.Size(75, 42);
            this.btn返回.TabIndex = 8;
            this.btn返回.Text = "返回";
            this.btn返回.UseVisualStyleBackColor = true;
            // 
            // lbl用户名
            // 
            this.lbl用户名.AutoSize = true;
            this.lbl用户名.Location = new System.Drawing.Point(16, 252);
            this.lbl用户名.Name = "lbl用户名";
            this.lbl用户名.Size = new System.Drawing.Size(62, 18);
            this.lbl用户名.TabIndex = 9;
            this.lbl用户名.Text = "用户名";
            // 
            // lbl密码
            // 
            this.lbl密码.AutoSize = true;
            this.lbl密码.Location = new System.Drawing.Point(16, 331);
            this.lbl密码.Name = "lbl密码";
            this.lbl密码.Size = new System.Drawing.Size(44, 18);
            this.lbl密码.TabIndex = 10;
            this.lbl密码.Text = "密码";
            // 
            // 账号管理窗体
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1078, 462);
            this.Controls.Add(this.lbl密码);
            this.Controls.Add(this.lbl用户名);
            this.Controls.Add(this.btn返回);
            this.Controls.Add(this.btn删除);
            this.Controls.Add(this.btn修改);
            this.Controls.Add(this.btn添加);
            this.Controls.Add(this.btn查询);
            this.Controls.Add(this.txt密码);
            this.Controls.Add(this.txt用户名);
            this.Controls.Add(this.txt编号);
            this.Controls.Add(this.dgv数据);
            this.Name = "账号管理窗体";
            this.Text = "账号管理窗体";
            this.Load += new System.EventHandler(this.账号管理窗体_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgv数据)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgv数据;
        private System.Windows.Forms.TextBox txt编号;
        private System.Windows.Forms.TextBox txt用户名;
        private System.Windows.Forms.TextBox txt密码;
        private System.Windows.Forms.Button btn查询;
        private System.Windows.Forms.Button btn添加;
        private System.Windows.Forms.Button btn修改;
        private System.Windows.Forms.Button btn删除;
        private System.Windows.Forms.Button btn返回;
        private System.Windows.Forms.Label lbl用户名;
        private System.Windows.Forms.Label lbl密码;
    }
}