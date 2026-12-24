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
            this.components = new System.ComponentModel.Container();
            this.gbFilters = new System.Windows.Forms.GroupBox();
            this.btnFind = new ReaLTaiizor.Controls.HopePictureBox();
            this.btnAddNewPerson = new ReaLTaiizor.Controls.HopePictureBox();
            this.txtFilleterValue = new ReaLTaiizor.Controls.AloneTextBox();
            this.cbFilterBy = new System.Windows.Forms.ComboBox();
            this.bigLabel1 = new ReaLTaiizor.Controls.BigLabel();
            this.ctrlPersonCard1 = new WinFrmDVLDPresentaionLayer.People.Controller.ctrlPersonCard();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.gbFilters.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnFind)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnAddNewPerson)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // gbFilters
            // 
            this.gbFilters.Controls.Add(this.btnFind);
            this.gbFilters.Controls.Add(this.btnAddNewPerson);
            this.gbFilters.Controls.Add(this.txtFilleterValue);
            this.gbFilters.Controls.Add(this.cbFilterBy);
            this.gbFilters.Controls.Add(this.bigLabel1);
            this.gbFilters.Location = new System.Drawing.Point(12, 13);
            this.gbFilters.Name = "gbFilters";
            this.gbFilters.Size = new System.Drawing.Size(791, 96);
            this.gbFilters.TabIndex = 10;
            this.gbFilters.TabStop = false;
            this.gbFilters.Text = "Filter";
            // 
            // btnFind
            // 
            this.btnFind.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(196)))), ((int)(((byte)(204)))));
            this.btnFind.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnFind.Image = global::WinFrmDVLDPresentaionLayer.Properties.Resources.SearchPerson;
            this.btnFind.Location = new System.Drawing.Point(524, 35);
            this.btnFind.Name = "btnFind";
            this.btnFind.PixelOffsetType = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
            this.btnFind.Size = new System.Drawing.Size(41, 45);
            this.btnFind.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.btnFind.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            this.btnFind.TabIndex = 14;
            this.btnFind.TabStop = false;
            this.btnFind.TextRenderingType = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            this.btnFind.Click += new System.EventHandler(this.hopePictureBox2_Click);
            // 
            // btnAddNewPerson
            // 
            this.btnAddNewPerson.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(196)))), ((int)(((byte)(204)))));
            this.btnAddNewPerson.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnAddNewPerson.Image = global::WinFrmDVLDPresentaionLayer.Properties.Resources.Add_Person_40;
            this.btnAddNewPerson.Location = new System.Drawing.Point(611, 35);
            this.btnAddNewPerson.Name = "btnAddNewPerson";
            this.btnAddNewPerson.PixelOffsetType = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
            this.btnAddNewPerson.Size = new System.Drawing.Size(42, 44);
            this.btnAddNewPerson.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.btnAddNewPerson.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            this.btnAddNewPerson.TabIndex = 13;
            this.btnAddNewPerson.TabStop = false;
            this.btnAddNewPerson.TextRenderingType = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            this.btnAddNewPerson.Click += new System.EventHandler(this.btnAddNew_Click);
            // 
            // txtFilleterValue
            // 
            this.txtFilleterValue.BackColor = System.Drawing.Color.Transparent;
            this.txtFilleterValue.EnabledCalc = true;
            this.txtFilleterValue.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtFilleterValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(124)))), ((int)(((byte)(133)))), ((int)(((byte)(142)))));
            this.txtFilleterValue.Location = new System.Drawing.Point(288, 47);
            this.txtFilleterValue.MaxLength = 32767;
            this.txtFilleterValue.MultiLine = false;
            this.txtFilleterValue.Name = "txtFilleterValue";
            this.txtFilleterValue.ReadOnly = false;
            this.txtFilleterValue.Size = new System.Drawing.Size(193, 21);
            this.txtFilleterValue.TabIndex = 12;
            this.txtFilleterValue.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtFilleterValue.UseSystemPasswordChar = false;
            this.txtFilleterValue.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtFilleterValue_KeyPress);
            this.txtFilleterValue.Validating += new System.ComponentModel.CancelEventHandler(this.txtFilleterValue_Validating);
            // 
            // cbFilterBy
            // 
            this.cbFilterBy.FormattingEnabled = true;
            this.cbFilterBy.Items.AddRange(new object[] {
            "Person ID.",
            "National No."});
            this.cbFilterBy.Location = new System.Drawing.Point(133, 47);
            this.cbFilterBy.Name = "cbFilterBy";
            this.cbFilterBy.Size = new System.Drawing.Size(121, 21);
            this.cbFilterBy.TabIndex = 11;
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
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // ctrlPersonCardWithFilter
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.ctrlPersonCard1);
            this.Controls.Add(this.gbFilters);
            this.Name = "ctrlPersonCardWithFilter";
            this.Size = new System.Drawing.Size(807, 461);
            this.Load += new System.EventHandler(this.ctrlPersonCardWithFilter_Load);
            this.gbFilters.ResumeLayout(false);
            this.gbFilters.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnFind)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnAddNewPerson)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox gbFilters;
        private ReaLTaiizor.Controls.HopePictureBox btnFind;
        private ReaLTaiizor.Controls.HopePictureBox btnAddNewPerson;
        private ReaLTaiizor.Controls.AloneTextBox txtFilleterValue;
        private System.Windows.Forms.ComboBox cbFilterBy;
        private ReaLTaiizor.Controls.BigLabel bigLabel1;
        private ctrlPersonCard ctrlPersonCard1;
        private System.Windows.Forms.ErrorProvider errorProvider1;
    }
}
