namespace Pet_Cafe
{
    partial class UC_Report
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
            this.dateD = new System.Windows.Forms.DateTimePicker();
            this.label6 = new System.Windows.Forms.Label();
            this.btnDailySale = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // dateD
            // 
            this.dateD.CalendarForeColor = System.Drawing.Color.Maroon;
            this.dateD.CalendarTitleBackColor = System.Drawing.Color.BurlyWood;
            this.dateD.CalendarTitleForeColor = System.Drawing.Color.Maroon;
            this.dateD.CalendarTrailingForeColor = System.Drawing.Color.Maroon;
            this.dateD.Font = new System.Drawing.Font("Century Gothic", 10.8F, System.Drawing.FontStyle.Bold);
            this.dateD.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dateD.Location = new System.Drawing.Point(239, 115);
            this.dateD.Name = "dateD";
            this.dateD.Size = new System.Drawing.Size(199, 30);
            this.dateD.TabIndex = 99;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.Maroon;
            this.label6.Location = new System.Drawing.Point(77, 122);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(56, 23);
            this.label6.TabIndex = 98;
            this.label6.Text = "Date";
            // 
            // btnDailySale
            // 
            this.btnDailySale.BackColor = System.Drawing.Color.SaddleBrown;
            this.btnDailySale.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnDailySale.Font = new System.Drawing.Font("Century Gothic", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDailySale.ForeColor = System.Drawing.Color.White;
            this.btnDailySale.Location = new System.Drawing.Point(81, 186);
            this.btnDailySale.Name = "btnDailySale";
            this.btnDailySale.Size = new System.Drawing.Size(357, 44);
            this.btnDailySale.TabIndex = 101;
            this.btnDailySale.Text = "Generate Daily Sale Report";
            this.btnDailySale.UseVisualStyleBackColor = false;
            this.btnDailySale.Click += new System.EventHandler(this.btnDailySale_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Elephant", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Maroon;
            this.label1.Location = new System.Drawing.Point(74, 46);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(338, 37);
            this.label1.TabIndex = 102;
            this.label1.Text = "Sale Summary by Day";
            // 
            // UC_Report
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnDailySale);
            this.Controls.Add(this.dateD);
            this.Controls.Add(this.label6);
            this.Name = "UC_Report";
            this.Size = new System.Drawing.Size(1189, 688);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DateTimePicker dateD;
        private System.Windows.Forms.Label label6;
        public System.Windows.Forms.Button btnDailySale;
        private System.Windows.Forms.Label label1;
    }
}
