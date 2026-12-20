namespace WinFrmDVLDPresentaionLayer.People.Controller
{
    partial class ctrFilterPerson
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
            this.bigLabel1 = new ReaLTaiizor.Controls.BigLabel();
            this.parrotFormDropShadow1 = new ReaLTaiizor.Controls.ParrotFormDropShadow();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.txtFilleter = new ReaLTaiizor.Controls.AloneTextBox();
            this.hopePictureBox2 = new ReaLTaiizor.Controls.HopePictureBox();
            this.hopePictureBox1 = new ReaLTaiizor.Controls.HopePictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.hopePictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.hopePictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // bigLabel1
            // 
            this.bigLabel1.AutoSize = true;
            this.bigLabel1.BackColor = System.Drawing.Color.Transparent;
            this.bigLabel1.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bigLabel1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.bigLabel1.Location = new System.Drawing.Point(26, 34);
            this.bigLabel1.Name = "bigLabel1";
            this.bigLabel1.Size = new System.Drawing.Size(98, 32);
            this.bigLabel1.TabIndex = 0;
            this.bigLabel1.Text = "Find By:";
            // 
            // parrotFormDropShadow1
            // 
            this.parrotFormDropShadow1.EffectedForm = null;
            this.parrotFormDropShadow1.ShadowAngle = 2;
            // 
            // comboBox1
            // 
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Items.AddRange(new object[] {
            "ID N.",
            "National No."});
            this.comboBox1.Location = new System.Drawing.Point(140, 46);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(121, 21);
            this.comboBox1.TabIndex = 1;
            // 
            // txtFilleter
            // 
            this.txtFilleter.BackColor = System.Drawing.Color.Transparent;
            this.txtFilleter.EnabledCalc = true;
            this.txtFilleter.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtFilleter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(124)))), ((int)(((byte)(133)))), ((int)(((byte)(142)))));
            this.txtFilleter.Location = new System.Drawing.Point(295, 46);
            this.txtFilleter.MaxLength = 32767;
            this.txtFilleter.MultiLine = false;
            this.txtFilleter.Name = "txtFilleter";
            this.txtFilleter.ReadOnly = false;
            this.txtFilleter.Size = new System.Drawing.Size(193, 21);
            this.txtFilleter.TabIndex = 2;
            this.txtFilleter.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtFilleter.UseSystemPasswordChar = false;
            // 
            // hopePictureBox2
            // 
            this.hopePictureBox2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(196)))), ((int)(((byte)(204)))));
            this.hopePictureBox2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.hopePictureBox2.Image = global::WinFrmDVLDPresentaionLayer.Properties.Resources.SearchPerson;
            this.hopePictureBox2.Location = new System.Drawing.Point(531, 34);
            this.hopePictureBox2.Name = "hopePictureBox2";
            this.hopePictureBox2.PixelOffsetType = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
            this.hopePictureBox2.Size = new System.Drawing.Size(41, 45);
            this.hopePictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.hopePictureBox2.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            this.hopePictureBox2.TabIndex = 4;
            this.hopePictureBox2.TabStop = false;
            this.hopePictureBox2.TextRenderingType = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            // 
            // hopePictureBox1
            // 
            this.hopePictureBox1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(196)))), ((int)(((byte)(204)))));
            this.hopePictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.hopePictureBox1.Image = global::WinFrmDVLDPresentaionLayer.Properties.Resources.Add_Person_40;
            this.hopePictureBox1.Location = new System.Drawing.Point(618, 34);
            this.hopePictureBox1.Name = "hopePictureBox1";
            this.hopePictureBox1.PixelOffsetType = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
            this.hopePictureBox1.Size = new System.Drawing.Size(42, 44);
            this.hopePictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.hopePictureBox1.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            this.hopePictureBox1.TabIndex = 3;
            this.hopePictureBox1.TabStop = false;
            this.hopePictureBox1.TextRenderingType = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            // 
            // ctrFilterPerson
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.hopePictureBox2);
            this.Controls.Add(this.hopePictureBox1);
            this.Controls.Add(this.txtFilleter);
            this.Controls.Add(this.comboBox1);
            this.Controls.Add(this.bigLabel1);
            this.Name = "ctrFilterPerson";
            this.Size = new System.Drawing.Size(706, 106);
            ((System.ComponentModel.ISupportInitialize)(this.hopePictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.hopePictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private ReaLTaiizor.Controls.BigLabel bigLabel1;
        private ReaLTaiizor.Controls.ParrotFormDropShadow parrotFormDropShadow1;
        private System.Windows.Forms.ComboBox comboBox1;
        private ReaLTaiizor.Controls.AloneTextBox txtFilleter;
        private ReaLTaiizor.Controls.HopePictureBox hopePictureBox1;
        private ReaLTaiizor.Controls.HopePictureBox hopePictureBox2;
    }
}
