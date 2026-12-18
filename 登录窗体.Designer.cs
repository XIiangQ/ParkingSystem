namespace ParkingSystem
{
    partial class 登录窗体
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
            this.lbl标题 = new System.Windows.Forms.Label();
            this.lbl用户名 = new System.Windows.Forms.Label();
            this.txt用户名 = new System.Windows.Forms.TextBox();
            this.lbl密码 = new System.Windows.Forms.Label();
            this.txt密码 = new System.Windows.Forms.TextBox();
            this.lbl验证码 = new System.Windows.Forms.Label();
            this.txt验证码 = new System.Windows.Forms.TextBox();
            this.lbl验证码显示 = new System.Windows.Forms.Label();
            this.btn登录 = new System.Windows.Forms.Button();
            this.btn刷新验证码 = new System.Windows.Forms.Button();
            this.btn退出 = new System.Windows.Forms.Button();
            this.lbl提示 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lbl标题
            // 
            this.lbl标题.AutoSize = true;
            this.lbl标题.Location = new System.Drawing.Point(447, 28);
            this.lbl标题.Name = "lbl标题";
            this.lbl标题.Size = new System.Drawing.Size(170, 18);
            this.lbl标题.TabIndex = 0;
            this.lbl标题.Text = "停车场收费管理系统";
            this.lbl标题.Click += new System.EventHandler(this.lbl标题_Click);
            // 
            // lbl用户名
            // 
            this.lbl用户名.AutoSize = true;
            this.lbl用户名.Location = new System.Drawing.Point(316, 133);
            this.lbl用户名.Name = "lbl用户名";
            this.lbl用户名.Size = new System.Drawing.Size(62, 18);
            this.lbl用户名.TabIndex = 1;
            this.lbl用户名.Text = "用户名";
            // 
            // txt用户名
            // 
            this.txt用户名.Location = new System.Drawing.Point(467, 123);
            this.txt用户名.Name = "txt用户名";
            this.txt用户名.Size = new System.Drawing.Size(100, 28);
            this.txt用户名.TabIndex = 2;
            // 
            // lbl密码
            // 
            this.lbl密码.AutoSize = true;
            this.lbl密码.Location = new System.Drawing.Point(316, 212);
            this.lbl密码.Name = "lbl密码";
            this.lbl密码.Size = new System.Drawing.Size(44, 18);
            this.lbl密码.TabIndex = 3;
            this.lbl密码.Text = "密码";
            // 
            // txt密码
            // 
            this.txt密码.Location = new System.Drawing.Point(467, 202);
            this.txt密码.Name = "txt密码";
            this.txt密码.PasswordChar = '*';
            this.txt密码.Size = new System.Drawing.Size(100, 28);
            this.txt密码.TabIndex = 4;
            this.txt密码.Text = "\r\n";
            // 
            // lbl验证码
            // 
            this.lbl验证码.AutoSize = true;
            this.lbl验证码.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbl验证码.Font = new System.Drawing.Font("宋体", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lbl验证码.Location = new System.Drawing.Point(319, 289);
            this.lbl验证码.Name = "lbl验证码";
            this.lbl验证码.Size = new System.Drawing.Size(113, 35);
            this.lbl验证码.TabIndex = 5;
            this.lbl验证码.Text = "验证码";
            // 
            // txt验证码
            // 
            this.txt验证码.Location = new System.Drawing.Point(467, 299);
            this.txt验证码.Name = "txt验证码";
            this.txt验证码.Size = new System.Drawing.Size(100, 28);
            this.txt验证码.TabIndex = 6;
            // 
            // lbl验证码显示
            // 
            this.lbl验证码显示.AutoSize = true;
            this.lbl验证码显示.Location = new System.Drawing.Point(689, 312);
            this.lbl验证码显示.Name = "lbl验证码显示";
            this.lbl验证码显示.Size = new System.Drawing.Size(125, 18);
            this.lbl验证码显示.TabIndex = 7;
            this.lbl验证码显示.Text = "显示4位验证码";
            // 
            // btn登录
            // 
            this.btn登录.Location = new System.Drawing.Point(277, 462);
            this.btn登录.Name = "btn登录";
            this.btn登录.Size = new System.Drawing.Size(75, 44);
            this.btn登录.TabIndex = 8;
            this.btn登录.Text = "登录";
            this.btn登录.UseVisualStyleBackColor = true;
            this.btn登录.Click += new System.EventHandler(this.btn登录_Click);
            // 
            // btn刷新验证码
            // 
            this.btn刷新验证码.Location = new System.Drawing.Point(467, 462);
            this.btn刷新验证码.Name = "btn刷新验证码";
            this.btn刷新验证码.Size = new System.Drawing.Size(135, 44);
            this.btn刷新验证码.TabIndex = 9;
            this.btn刷新验证码.Text = "刷新验证码";
            this.btn刷新验证码.UseVisualStyleBackColor = true;
            this.btn刷新验证码.Click += new System.EventHandler(this.btn刷新验证码_Click);
            // 
            // btn退出
            // 
            this.btn退出.Location = new System.Drawing.Point(709, 462);
            this.btn退出.Name = "btn退出";
            this.btn退出.Size = new System.Drawing.Size(105, 44);
            this.btn退出.TabIndex = 10;
            this.btn退出.Text = "退出";
            this.btn退出.UseVisualStyleBackColor = true;
            this.btn退出.Click += new System.EventHandler(this.btn退出_Click);
            // 
            // lbl提示
            // 
            this.lbl提示.AutoSize = true;
            this.lbl提示.Location = new System.Drawing.Point(137, 83);
            this.lbl提示.Name = "lbl提示";
            this.lbl提示.Size = new System.Drawing.Size(134, 18);
            this.lbl提示.TabIndex = 11;
            this.lbl提示.Text = "请输入信息登录";
            // 
            // 登录窗体
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1086, 814);
            this.Controls.Add(this.lbl提示);
            this.Controls.Add(this.btn退出);
            this.Controls.Add(this.btn刷新验证码);
            this.Controls.Add(this.btn登录);
            this.Controls.Add(this.lbl验证码显示);
            this.Controls.Add(this.txt验证码);
            this.Controls.Add(this.lbl验证码);
            this.Controls.Add(this.txt密码);
            this.Controls.Add(this.lbl密码);
            this.Controls.Add(this.txt用户名);
            this.Controls.Add(this.lbl用户名);
            this.Controls.Add(this.lbl标题);
            this.Name = "登录窗体";
            this.Text = "登录窗体";
            this.Load += new System.EventHandler(this.登录窗体_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbl标题;
        private System.Windows.Forms.Label lbl用户名;
        private System.Windows.Forms.TextBox txt用户名;
        private System.Windows.Forms.Label lbl密码;
        private System.Windows.Forms.TextBox txt密码;
        private System.Windows.Forms.Label lbl验证码;
        private System.Windows.Forms.TextBox txt验证码;
        private System.Windows.Forms.Label lbl验证码显示;
        private System.Windows.Forms.Button btn登录;
        private System.Windows.Forms.Button btn刷新验证码;
        private System.Windows.Forms.Button btn退出;
        private System.Windows.Forms.Label lbl提示;
    }
}