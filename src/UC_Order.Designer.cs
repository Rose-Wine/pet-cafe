namespace Pet_Cafe
{
    partial class UC_Order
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UC_Order));
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.btnManage = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.btnAvailable = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.uC_Order_add1 = new Pet_Cafe.UC_Order_add();
            this.uC_Order_history1 = new Pet_Cafe.UC_Order_history();
            this.toolStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // toolStrip1
            // 
            this.toolStrip1.BackColor = System.Drawing.Color.AntiqueWhite;
            this.toolStrip1.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.btnManage,
            this.toolStripSeparator1,
            this.btnAvailable,
            this.toolStripSeparator3});
            this.toolStrip1.Location = new System.Drawing.Point(0, 0);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(1189, 39);
            this.toolStrip1.TabIndex = 1;
            this.toolStrip1.Text = "toolStrip1";
            this.toolStrip1.ItemClicked += new System.Windows.Forms.ToolStripItemClickedEventHandler(this.toolStrip1_ItemClicked);
            // 
            // btnManage
            // 
            this.btnManage.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnManage.Image = ((System.Drawing.Image)(resources.GetObject("btnManage.Image")));
            this.btnManage.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnManage.Margin = new System.Windows.Forms.Padding(3);
            this.btnManage.Name = "btnManage";
            this.btnManage.Padding = new System.Windows.Forms.Padding(3);
            this.btnManage.Size = new System.Drawing.Size(122, 33);
            this.btnManage.Text = "Add Order";
            this.btnManage.Click += new System.EventHandler(this.btnManage_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(6, 39);
            // 
            // btnAvailable
            // 
            this.btnAvailable.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnAvailable.Image = ((System.Drawing.Image)(resources.GetObject("btnAvailable.Image")));
            this.btnAvailable.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnAvailable.Margin = new System.Windows.Forms.Padding(3);
            this.btnAvailable.Name = "btnAvailable";
            this.btnAvailable.Size = new System.Drawing.Size(140, 33);
            this.btnAvailable.Text = "Order History";
            this.btnAvailable.Click += new System.EventHandler(this.btnAvailable_Click);
            // 
            // toolStripSeparator3
            // 
            this.toolStripSeparator3.Name = "toolStripSeparator3";
            this.toolStripSeparator3.Size = new System.Drawing.Size(6, 39);
            // 
            // uC_Order_add1
            // 
            this.uC_Order_add1.Location = new System.Drawing.Point(3, 39);
            this.uC_Order_add1.Name = "uC_Order_add1";
            this.uC_Order_add1.Size = new System.Drawing.Size(1186, 646);
            this.uC_Order_add1.TabIndex = 2;
            // 
            // uC_Order_history1
            // 
            this.uC_Order_history1.Location = new System.Drawing.Point(0, 39);
            this.uC_Order_history1.Name = "uC_Order_history1";
            this.uC_Order_history1.Size = new System.Drawing.Size(1186, 646);
            this.uC_Order_history1.TabIndex = 3;
            this.uC_Order_history1.Load += new System.EventHandler(this.uC_Order_history1_Load);
            // 
            // UC_Order
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.uC_Order_history1);
            this.Controls.Add(this.uC_Order_add1);
            this.Controls.Add(this.toolStrip1);
            this.Name = "UC_Order";
            this.Size = new System.Drawing.Size(1189, 688);
            this.Load += new System.EventHandler(this.UC_Order_Load);
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton btnManage;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripButton btnAvailable;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private UC_Order_add uC_Order_add1;
        private UC_Order_history uC_Order_history1;
    }
}
