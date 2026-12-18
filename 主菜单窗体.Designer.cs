namespace ParkingSystem
{
    partial class 主菜单窗体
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
            this.components = new System.ComponentModel.Container();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.系统管理ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menu账号管理 = new System.Windows.Forms.ToolStripMenuItem();
            this.menu退出 = new System.Windows.Forms.ToolStripMenuItem();
            this.基础管理ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menu车位类型 = new System.Windows.Forms.ToolStripMenuItem();
            this.menu车位 = new System.Windows.Forms.ToolStripMenuItem();
            this.menu车辆 = new System.Windows.Forms.ToolStripMenuItem();
            this.业务管理ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menu入场 = new System.Windows.Forms.ToolStripMenuItem();
            this.menu出场收费 = new System.Windows.Forms.ToolStripMenuItem();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.status用户 = new System.Windows.Forms.ToolStripStatusLabel();
            this.status时间 = new System.Windows.Forms.ToolStripStatusLabel();
            this.status提示 = new System.Windows.Forms.ToolStripStatusLabel();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.menuStrip1.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.GripMargin = new System.Windows.Forms.Padding(2, 2, 0, 2);
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.系统管理ToolStripMenuItem,
            this.基础管理ToolStripMenuItem,
            this.业务管理ToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(800, 32);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
//            this.menuStrip1.ItemClicked += new System.Windows.Forms.ToolStripItemClickedEventHandler(this.menuStrip1_ItemClicked);
            // 
            // 系统管理ToolStripMenuItem
            // 
            this.系统管理ToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menu账号管理,
            this.menu退出});
            this.系统管理ToolStripMenuItem.Name = "系统管理ToolStripMenuItem";
            this.系统管理ToolStripMenuItem.Size = new System.Drawing.Size(98, 28);
            this.系统管理ToolStripMenuItem.Text = "系统管理";
            // 
            // menu账号管理
            // 
            this.menu账号管理.Name = "menu账号管理";
            this.menu账号管理.Size = new System.Drawing.Size(270, 34);
            this.menu账号管理.Text = "账号管理";
            this.menu账号管理.Click += new System.EventHandler(this.menu账号管理_Click_1);
            // 
            // menu退出
            // 
            this.menu退出.Name = "menu退出";
            this.menu退出.Size = new System.Drawing.Size(270, 34);
            this.menu退出.Text = "退出系统";
            this.menu退出.Click += new System.EventHandler(this.menu退出_Click_1);
            // 
            // 基础管理ToolStripMenuItem
            // 
            this.基础管理ToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menu车位类型,
            this.menu车位,
            this.menu车辆});
            this.基础管理ToolStripMenuItem.Name = "基础管理ToolStripMenuItem";
            this.基础管理ToolStripMenuItem.Size = new System.Drawing.Size(98, 28);
            this.基础管理ToolStripMenuItem.Text = "基础管理";
            // 
            // menu车位类型
            // 
            this.menu车位类型.Name = "menu车位类型";
            this.menu车位类型.Size = new System.Drawing.Size(270, 34);
            this.menu车位类型.Text = "车位类型管理";
            this.menu车位类型.Click += new System.EventHandler(this.menu车位类型_Click_1);
            // 
            // menu车位
            // 
            this.menu车位.Name = "menu车位";
            this.menu车位.Size = new System.Drawing.Size(270, 34);
            this.menu车位.Text = "车位管理";
            this.menu车位.Click += new System.EventHandler(this.menu车位_Click_1);
            // 
            // menu车辆
            // 
            this.menu车辆.Name = "menu车辆";
            this.menu车辆.Size = new System.Drawing.Size(270, 34);
            this.menu车辆.Text = "车辆管理";
            this.menu车辆.Click += new System.EventHandler(this.menu车辆_Click_1);
            // 
            // 业务管理ToolStripMenuItem
            // 
            this.业务管理ToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menu入场,
            this.menu出场收费});
            this.业务管理ToolStripMenuItem.Name = "业务管理ToolStripMenuItem";
            this.业务管理ToolStripMenuItem.Size = new System.Drawing.Size(98, 28);
            this.业务管理ToolStripMenuItem.Text = "业务管理";
            // 
            // menu入场
            // 
            this.menu入场.Name = "menu入场";
            this.menu入场.Size = new System.Drawing.Size(270, 34);
            this.menu入场.Text = "入场管理";
            this.menu入场.Click += new System.EventHandler(this.menu入场_Click_1);
            // 
            // menu出场收费
            // 
            this.menu出场收费.Name = "menu出场收费";
            this.menu出场收费.Size = new System.Drawing.Size(270, 34);
            this.menu出场收费.Text = "出场与收费管理";
            this.menu出场收费.Click += new System.EventHandler(this.menu出场收费_Click_1);
            // 
            // statusStrip1
            // 
            this.statusStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.status用户,
            this.status时间,
            this.status提示});
            this.statusStrip1.Location = new System.Drawing.Point(0, 419);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(800, 31);
            this.statusStrip1.TabIndex = 1;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // status用户
            // 
            this.status用户.Name = "status用户";
            this.status用户.Size = new System.Drawing.Size(82, 24);
            this.status用户.Text = "当前用户";
            // 
            // status时间
            // 
            this.status时间.Name = "status时间";
            this.status时间.Size = new System.Drawing.Size(0, 24);
            // 
            // status提示
            // 
            this.status提示.Name = "status提示";
            this.status提示.Size = new System.Drawing.Size(82, 24);
            this.status提示.Text = "系统就绪";
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Interval = 1000;
            // 
            // 主菜单窗体
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "主菜单窗体";
            this.Text = "主菜单窗体";
            this.Load += new System.EventHandler(this.主菜单窗体_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem 系统管理ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem menu账号管理;
        private System.Windows.Forms.ToolStripMenuItem menu退出;
        private System.Windows.Forms.ToolStripMenuItem 基础管理ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem menu车位类型;
        private System.Windows.Forms.ToolStripMenuItem menu车位;
        private System.Windows.Forms.ToolStripMenuItem menu车辆;
        private System.Windows.Forms.ToolStripMenuItem 业务管理ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem menu入场;
        private System.Windows.Forms.ToolStripMenuItem menu出场收费;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel status用户;
        private System.Windows.Forms.ToolStripStatusLabel status时间;
        private System.Windows.Forms.ToolStripStatusLabel status提示;
        private System.Windows.Forms.Timer timer1;
    }
}