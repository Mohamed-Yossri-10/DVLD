namespace WinFrmDVLDPresentaionLayer.People.Controller
{
    partial class ctrlPersonCardWithFilter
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.hopePictureBox2 = new ReaLTaiizor.Controls.HopePictureBox();
            this.hopePictureBox1 = new ReaLTaiizor.Controls.HopePictureBox();
            this.txtFilleter = new ReaLTaiizor.Controls.AloneTextBox();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.bigLabel1 = new ReaLTaiizor.Controls.BigLabel();
            this.ctrlPersonCard1 = new WinFrmDVLDPresentaionLayer.People.Controller.ctrlPersonCard();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.hopePictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.hopePictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.hopePictureBox2);
            this.groupBox1.Controls.Add(this.hopePictureBox1);
            this.groupBox1.Controls.Add(this.txtFilleter);
            this.groupBox1.Controls.Add(this.comboBox1);
            this.groupBox1.Controls.Add(this.bigLabel1);
            this.groupBox1.Location = new System.Drawing.Point(12, 13);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(791, 96);
            this.groupBox1.TabIndex = 10;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Filter";
            // 
            // hopePictureBox2
            // 
            this.hopePictureBox2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(196)))), ((int)(((byte)(204)))));
            this.hopePictureBox2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.hopePictureBox2.Image = global::WinFrmDVLDPresentaionLayer.Properties.Resources.SearchPerson;
            this.hopePictureBox2.Location = new System.Drawing.Point(524, 35);
            this.hopePictureBox2.Name = "hopePictureBox2";
            this.hopePictureBox2.PixelOffsetType = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
            this.hopePictureBox2.Size = new System.Drawing.Size(41, 45);
            this.hopePictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.hopePictureBox2.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            this.hopePictureBox2.TabIndex = 14;
            this.hopePictureBox2.TabStop = false;
            this.hopePictureBox2.TextRenderingType = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            // 
            // hopePictureBox1
            // 
            this.hopePictureBox1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(196)))), ((int)(((byte)(204)))));
            this.hopePictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.hopePictureBox1.Image = global::WinFrmDVLDPresentaionLayer.Properties.Resources.Add_Person_40;
            this.hopePictureBox1.Location = new System.Drawing.Point(611, 35);
            this.hopePictureBox1.Name = "hopePictureBox1";
            this.hopePictureBox1.PixelOffsetType = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
            this.hopePictureBox1.Size = new System.Drawing.Size(42, 44);
            this.hopePictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.hopePictureBox1.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            this.hopePictureBox1.TabIndex = 13;
            this.hopePictureBox1.TabStop = false;
            this.hopePictureBox1.TextRenderingType = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            // 
            // txtFilleter
            // 
            this.txtFilleter.BackColor = System.Drawing.Color.Transparent;
            this.txtFilleter.EnabledCalc = true;
            this.txtFilleter.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtFilleter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(124)))), ((int)(((byte)(133)))), ((int)(((byte)(142)))));
            this.txtFilleter.Location = new System.Drawing.Point(288, 47);
            this.txtFilleter.MaxLength = 32767;
            this.txtFilleter.MultiLine = false;
            this.txtFilleter.Name = "txtFilleter";
            this.txtFilleter.ReadOnly = false;
            this.txtFilleter.Size = new System.Drawing.Size(193, 21);
            this.txtFilleter.TabIndex = 12;
            this.txtFilleter.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtFilleter.UseSystemPasswordChar = false;
            // 
            // comboBox1
            // 
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Items.AddRange(new object[] {
            "ID N.",
            "National No."});
            this.comboBox1.Location = new System.Drawing.Point(133, 47);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(121, 21);
            this.comboBox1.TabIndex = 11;
            // 
            // bigLabel1
            // 
            this.bigLabel1.AutoSize = true;
            this.bigLabel1.BackColor = System.Drawing.Color.Transparent;
            this.bigLabel1.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bigLabel1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.bigLabel1.Location = new System.Drawing.Point(19, 35);
            this.bigLabel1.Name = "bigLabel1";
            this.bigLabel1.Size = new System.Drawing.Size(98, 32);
            this.bigLabel1.TabIndex = 10;
            this.bigLabel1.Text = "Find By:";
            // 
            // ctrlPersonCard1
            // 
            this.ctrlPersonCard1.Location = new System.Drawing.Point(12, 125);
            this.ctrlPersonCard1.Name = "ctrlPersonCard1";
            this.ctrlPersonCard1.Size = new System.Drawing.Size(791, 332);
            this.ctrlPersonCard1.TabIndex = 11;
            // 
            // ctrlPersonCardWithFilter
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.ctrlPersonCard1);
            this.Controls.Add(this.groupBox1);
            this.Name = "ctrlPersonCardWithFilter";
            this.Size = new System.Drawing.Size(807, 461);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.hopePictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.hopePictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private ReaLTaiizor.Controls.HopePictureBox hopePictureBox2;
        private ReaLTaiizor.Controls.HopePictureBox hopePictureBox1;
        private ReaLTaiizor.Controls.AloneTextBox txtFilleter;
        private System.Windows.Forms.ComboBox comboBox1;
        private ReaLTaiizor.Controls.BigLabel bigLabel1;
        private ctrlPersonCard ctrlPersonCard1;
    }
}
