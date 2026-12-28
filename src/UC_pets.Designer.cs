namespace Pet_Cafe
{
    partial class UC_pets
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UC_pets));
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.btnManage = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.btnAvailable = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.btnProfile = new System.Windows.Forms.ToolStripButton();
            this.panel1 = new System.Windows.Forms.Panel();
            this.uC_pets_profile1 = new Pet_Cafe.UC_pets_profile();
            this.uC_pets_Health1 = new Pet_Cafe.UC_pets_Health();
            this.toolStrip1.SuspendLayout();
            this.panel1.SuspendLayout();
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
            this.toolStripSeparator3,
            this.btnProfile});
            this.toolStrip1.Location = new System.Drawing.Point(0, 0);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(1189, 39);
            this.toolStrip1.TabIndex = 0;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // btnManage
            // 
            this.btnManage.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnManage.Image = ((System.Drawing.Image)(resources.GetObject("btnManage.Image")));
            this.btnManage.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnManage.Margin = new System.Windows.Forms.Padding(3);
            this.btnManage.Name = "btnManage";
            this.btnManage.Padding = new System.Windows.Forms.Padding(3);
            this.btnManage.Size = new System.Drawing.Size(147, 33);
            this.btnManage.Text = "Manage Pets";
            this.btnManage.Click += new System.EventHandler(this.toolStripButton1_Click);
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
            this.btnAvailable.Size = new System.Drawing.Size(197, 33);
            this.btnAvailable.Text = "Health & Availability";
            this.btnAvailable.Click += new System.EventHandler(this.btnAvailable_Click);
            // 
            // toolStripSeparator3
            // 
            this.toolStripSeparator3.Name = "toolStripSeparator3";
            this.toolStripSeparator3.Size = new System.Drawing.Size(6, 39);
            // 
            // btnProfile
            // 
            this.btnProfile.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnProfile.Image = ((System.Drawing.Image)(resources.GetObject("btnProfile.Image")));
            this.btnProfile.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnProfile.Name = "btnProfile";
            this.btnProfile.Size = new System.Drawing.Size(118, 36);
            this.btnProfile.Text = "Pets Profile";
            this.btnProfile.Click += new System.EventHandler(this.btnProfile_Click);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.uC_pets_profile1);
            this.panel1.Controls.Add(this.uC_pets_Health1);
            this.panel1.Location = new System.Drawing.Point(3, 42);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1186, 646);
            this.panel1.TabIndex = 1;
            // 
            // uC_pets_profile1
            // 
            this.uC_pets_profile1.Location = new System.Drawing.Point(-3, 3);
            this.uC_pets_profile1.Name = "uC_pets_profile1";
            this.uC_pets_profile1.Size = new System.Drawing.Size(1186, 646);
            this.uC_pets_profile1.TabIndex = 1;
            // 
            // uC_pets_Health1
            // 
            this.uC_pets_Health1.Location = new System.Drawing.Point(-3, 3);
            this.uC_pets_Health1.Name = "uC_pets_Health1";
            this.uC_pets_Health1.Size = new System.Drawing.Size(1186, 646);
            this.uC_pets_Health1.TabIndex = 0;
            // 
            // UC_pets
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.toolStrip1);
            this.Name = "UC_pets";
            this.Size = new System.Drawing.Size(1189, 688);
            this.Load += new System.EventHandler(this.UC_pets_Load);
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton btnManage;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripButton btnAvailable;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private System.Windows.Forms.ToolStripButton btnProfile;
        private System.Windows.Forms.Panel panel1;
        private UC_pets_Health uC_pets_Health1;
        private UC_pets_profile uC_pets_profile1;
    }
}
