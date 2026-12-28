namespace Pet_Cafe
{
    partial class PU_Order_Confirm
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
            this.label7 = new System.Windows.Forms.Label();
            this.btnConfirmed = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Elephant", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.Maroon;
            this.label7.Location = new System.Drawing.Point(96, 60);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(432, 35);
            this.label7.TabIndex = 71;
            this.label7.Text = "Your Order is being Confirmed";
            // 
            // btnConfirmed
            // 
            this.btnConfirmed.BackColor = System.Drawing.Color.SaddleBrown;
            this.btnConfirmed.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnConfirmed.Font = new System.Drawing.Font("Century Gothic", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnConfirmed.ForeColor = System.Drawing.Color.White;
            this.btnConfirmed.Location = new System.Drawing.Point(183, 138);
            this.btnConfirmed.Name = "btnConfirmed";
            this.btnConfirmed.Size = new System.Drawing.Size(248, 44);
            this.btnConfirmed.TabIndex = 78;
            this.btnConfirmed.Text = "Generate Bill";
            this.btnConfirmed.UseVisualStyleBackColor = false;
            this.btnConfirmed.Click += new System.EventHandler(this.btnConfirmed_Click);
            // 
            // PU_Order_Confirm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Wheat;
            this.ClientSize = new System.Drawing.Size(639, 257);
            this.Controls.Add(this.btnConfirmed);
            this.Controls.Add(this.label7);
            this.Name = "PU_Order_Confirm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Confirm Order";
            this.Load += new System.EventHandler(this.PU_Order_Confirm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label7;
        public System.Windows.Forms.Button btnConfirmed;
    }
}