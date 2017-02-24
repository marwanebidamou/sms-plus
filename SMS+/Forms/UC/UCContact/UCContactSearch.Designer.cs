namespace SMS_.Forms.UC.UCContact
{
    partial class UCContactSearch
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UCContactSearch));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.cmbIntoSegment = new ns1.BunifuDropdown();
            this.btnSaveIntoSegment = new ns1.BunifuThinButton2();
            this.groubBoxSendBtns = new System.Windows.Forms.GroupBox();
            this.btnSendSMS = new ns1.BunifuThinButton2();
            this.btnSendWhatsApp = new ns1.BunifuThinButton2();
            this.btnSendEmail = new ns1.BunifuThinButton2();
            this.bunifuCustomLabel20 = new ns1.BunifuCustomLabel();
            this.txtSearch = new ns1.BunifuMetroTextbox();
            this.dgvContactSearch = new ns1.BunifuCustomDataGrid();
            this.cmbSegmentSearch = new ns1.BunifuDropdown();
            this.bunifuCustomLabel1 = new ns1.BunifuCustomLabel();
            this.bunifuImageButton2 = new ns1.BunifuImageButton();
            this.groupBox1.SuspendLayout();
            this.groubBoxSendBtns.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvContactSearch)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bunifuImageButton2)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.cmbIntoSegment);
            this.groupBox1.Controls.Add(this.btnSaveIntoSegment);
            this.groupBox1.Font = new System.Drawing.Font("Century Gothic", 12F);
            this.groupBox1.ForeColor = System.Drawing.Color.LightGray;
            this.groupBox1.Location = new System.Drawing.Point(918, 38);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(288, 171);
            this.groupBox1.TabIndex = 34;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Affect Result into Segment";
            this.groupBox1.Enter += new System.EventHandler(this.groupBox1_Enter);
            // 
            // cmbIntoSegment
            // 
            this.cmbIntoSegment.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(49)))), ((int)(((byte)(60)))));
            this.cmbIntoSegment.BorderRadius = 0;
            this.cmbIntoSegment.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.cmbIntoSegment.Font = new System.Drawing.Font("Century Gothic", 9.75F);
            this.cmbIntoSegment.ForeColor = System.Drawing.Color.Silver;
            this.cmbIntoSegment.Items = new string[0];
            this.cmbIntoSegment.Location = new System.Drawing.Point(10, 31);
            this.cmbIntoSegment.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cmbIntoSegment.Name = "cmbIntoSegment";
            this.cmbIntoSegment.NomalColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(49)))), ((int)(((byte)(60)))));
            this.cmbIntoSegment.onHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(177)))), ((int)(((byte)(136)))));
            this.cmbIntoSegment.selectedIndex = -1;
            this.cmbIntoSegment.Size = new System.Drawing.Size(271, 44);
            this.cmbIntoSegment.TabIndex = 38;
            // 
            // btnSaveIntoSegment
            // 
            this.btnSaveIntoSegment.ActiveBorderThickness = 1;
            this.btnSaveIntoSegment.ActiveCornerRadius = 1;
            this.btnSaveIntoSegment.ActiveFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(186)))), ((int)(((byte)(146)))));
            this.btnSaveIntoSegment.ActiveForecolor = System.Drawing.Color.White;
            this.btnSaveIntoSegment.ActiveLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(186)))), ((int)(((byte)(146)))));
            this.btnSaveIntoSegment.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(49)))), ((int)(((byte)(60)))));
            this.btnSaveIntoSegment.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnSaveIntoSegment.BackgroundImage")));
            this.btnSaveIntoSegment.ButtonText = "SAVE RESULT IN SEGMENT";
            this.btnSaveIntoSegment.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSaveIntoSegment.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSaveIntoSegment.ForeColor = System.Drawing.Color.SeaGreen;
            this.btnSaveIntoSegment.IdleBorderThickness = 1;
            this.btnSaveIntoSegment.IdleCornerRadius = 1;
            this.btnSaveIntoSegment.IdleFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(177)))), ((int)(((byte)(136)))));
            this.btnSaveIntoSegment.IdleForecolor = System.Drawing.Color.White;
            this.btnSaveIntoSegment.IdleLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(177)))), ((int)(((byte)(136)))));
            this.btnSaveIntoSegment.Location = new System.Drawing.Point(10, 87);
            this.btnSaveIntoSegment.Margin = new System.Windows.Forms.Padding(5);
            this.btnSaveIntoSegment.Name = "btnSaveIntoSegment";
            this.btnSaveIntoSegment.Size = new System.Drawing.Size(270, 59);
            this.btnSaveIntoSegment.TabIndex = 7;
            this.btnSaveIntoSegment.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnSaveIntoSegment.Click += new System.EventHandler(this.btnSaveIntoSegment_Click);
            // 
            // groubBoxSendBtns
            // 
            this.groubBoxSendBtns.Controls.Add(this.btnSendSMS);
            this.groubBoxSendBtns.Controls.Add(this.btnSendWhatsApp);
            this.groubBoxSendBtns.Controls.Add(this.btnSendEmail);
            this.groubBoxSendBtns.Font = new System.Drawing.Font("Century Gothic", 12F);
            this.groubBoxSendBtns.ForeColor = System.Drawing.Color.LightGray;
            this.groubBoxSendBtns.Location = new System.Drawing.Point(920, 241);
            this.groubBoxSendBtns.Name = "groubBoxSendBtns";
            this.groubBoxSendBtns.Size = new System.Drawing.Size(288, 238);
            this.groubBoxSendBtns.TabIndex = 33;
            this.groubBoxSendBtns.TabStop = false;
            this.groubBoxSendBtns.Text = "Result Operations";
            // 
            // btnSendSMS
            // 
            this.btnSendSMS.ActiveBorderThickness = 1;
            this.btnSendSMS.ActiveCornerRadius = 1;
            this.btnSendSMS.ActiveFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(186)))), ((int)(((byte)(146)))));
            this.btnSendSMS.ActiveForecolor = System.Drawing.Color.White;
            this.btnSendSMS.ActiveLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(186)))), ((int)(((byte)(146)))));
            this.btnSendSMS.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(49)))), ((int)(((byte)(60)))));
            this.btnSendSMS.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnSendSMS.BackgroundImage")));
            this.btnSendSMS.ButtonText = "SEND SMS";
            this.btnSendSMS.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSendSMS.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSendSMS.ForeColor = System.Drawing.Color.SeaGreen;
            this.btnSendSMS.IdleBorderThickness = 1;
            this.btnSendSMS.IdleCornerRadius = 1;
            this.btnSendSMS.IdleFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(177)))), ((int)(((byte)(136)))));
            this.btnSendSMS.IdleForecolor = System.Drawing.Color.White;
            this.btnSendSMS.IdleLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(177)))), ((int)(((byte)(136)))));
            this.btnSendSMS.Location = new System.Drawing.Point(8, 28);
            this.btnSendSMS.Margin = new System.Windows.Forms.Padding(5);
            this.btnSendSMS.Name = "btnSendSMS";
            this.btnSendSMS.Size = new System.Drawing.Size(270, 59);
            this.btnSendSMS.TabIndex = 7;
            this.btnSendSMS.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnSendSMS.Click += new System.EventHandler(this.btnSendSMS_Click);
            // 
            // btnSendWhatsApp
            // 
            this.btnSendWhatsApp.ActiveBorderThickness = 1;
            this.btnSendWhatsApp.ActiveCornerRadius = 1;
            this.btnSendWhatsApp.ActiveFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(186)))), ((int)(((byte)(146)))));
            this.btnSendWhatsApp.ActiveForecolor = System.Drawing.Color.White;
            this.btnSendWhatsApp.ActiveLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(186)))), ((int)(((byte)(146)))));
            this.btnSendWhatsApp.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(49)))), ((int)(((byte)(60)))));
            this.btnSendWhatsApp.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnSendWhatsApp.BackgroundImage")));
            this.btnSendWhatsApp.ButtonText = "SEND WHATSAPP";
            this.btnSendWhatsApp.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSendWhatsApp.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSendWhatsApp.ForeColor = System.Drawing.Color.SeaGreen;
            this.btnSendWhatsApp.IdleBorderThickness = 1;
            this.btnSendWhatsApp.IdleCornerRadius = 1;
            this.btnSendWhatsApp.IdleFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(177)))), ((int)(((byte)(136)))));
            this.btnSendWhatsApp.IdleForecolor = System.Drawing.Color.White;
            this.btnSendWhatsApp.IdleLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(177)))), ((int)(((byte)(136)))));
            this.btnSendWhatsApp.Location = new System.Drawing.Point(8, 158);
            this.btnSendWhatsApp.Margin = new System.Windows.Forms.Padding(5);
            this.btnSendWhatsApp.Name = "btnSendWhatsApp";
            this.btnSendWhatsApp.Size = new System.Drawing.Size(270, 59);
            this.btnSendWhatsApp.TabIndex = 22;
            this.btnSendWhatsApp.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnSendEmail
            // 
            this.btnSendEmail.ActiveBorderThickness = 1;
            this.btnSendEmail.ActiveCornerRadius = 1;
            this.btnSendEmail.ActiveFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(186)))), ((int)(((byte)(146)))));
            this.btnSendEmail.ActiveForecolor = System.Drawing.Color.White;
            this.btnSendEmail.ActiveLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(186)))), ((int)(((byte)(146)))));
            this.btnSendEmail.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(49)))), ((int)(((byte)(60)))));
            this.btnSendEmail.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnSendEmail.BackgroundImage")));
            this.btnSendEmail.ButtonText = "SEND EMAIL";
            this.btnSendEmail.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSendEmail.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSendEmail.ForeColor = System.Drawing.Color.SeaGreen;
            this.btnSendEmail.IdleBorderThickness = 1;
            this.btnSendEmail.IdleCornerRadius = 1;
            this.btnSendEmail.IdleFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(177)))), ((int)(((byte)(136)))));
            this.btnSendEmail.IdleForecolor = System.Drawing.Color.White;
            this.btnSendEmail.IdleLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(177)))), ((int)(((byte)(136)))));
            this.btnSendEmail.Location = new System.Drawing.Point(8, 93);
            this.btnSendEmail.Margin = new System.Windows.Forms.Padding(5);
            this.btnSendEmail.Name = "btnSendEmail";
            this.btnSendEmail.Size = new System.Drawing.Size(270, 59);
            this.btnSendEmail.TabIndex = 21;
            this.btnSendEmail.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // bunifuCustomLabel20
            // 
            this.bunifuCustomLabel20.AutoSize = true;
            this.bunifuCustomLabel20.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bunifuCustomLabel20.ForeColor = System.Drawing.Color.DarkGray;
            this.bunifuCustomLabel20.Location = new System.Drawing.Point(73, 30);
            this.bunifuCustomLabel20.Name = "bunifuCustomLabel20";
            this.bunifuCustomLabel20.Size = new System.Drawing.Size(51, 17);
            this.bunifuCustomLabel20.TabIndex = 32;
            this.bunifuCustomLabel20.Text = "Search";
            // 
            // txtSearch
            // 
            this.txtSearch.BorderColorFocused = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(177)))), ((int)(((byte)(136)))));
            this.txtSearch.BorderColorIdle = System.Drawing.Color.DarkGray;
            this.txtSearch.BorderColorMouseHover = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(177)))), ((int)(((byte)(136)))));
            this.txtSearch.BorderThickness = 2;
            this.txtSearch.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtSearch.Font = new System.Drawing.Font("Century Gothic", 9.75F);
            this.txtSearch.ForeColor = System.Drawing.Color.Silver;
            this.txtSearch.isPassword = false;
            this.txtSearch.Location = new System.Drawing.Point(86, 51);
            this.txtSearch.Margin = new System.Windows.Forms.Padding(4);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(398, 44);
            this.txtSearch.TabIndex = 31;
            this.txtSearch.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtSearch.OnValueChanged += new System.EventHandler(this.txtSearch_OnValueChanged);
            // 
            // dgvContactSearch
            // 
            this.dgvContactSearch.AllowUserToAddRows = false;
            this.dgvContactSearch.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dgvContactSearch.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvContactSearch.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvContactSearch.BackgroundColor = System.Drawing.Color.Gainsboro;
            this.dgvContactSearch.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvContactSearch.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.Gainsboro;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(1)))), ((int)(((byte)(102)))), ((int)(((byte)(207)))));
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvContactSearch.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvContactSearch.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvContactSearch.DoubleBuffered = true;
            this.dgvContactSearch.EnableHeadersVisualStyles = false;
            this.dgvContactSearch.HeaderBgColor = System.Drawing.Color.Gainsboro;
            this.dgvContactSearch.HeaderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(1)))), ((int)(((byte)(102)))), ((int)(((byte)(207)))));
            this.dgvContactSearch.Location = new System.Drawing.Point(14, 105);
            this.dgvContactSearch.MultiSelect = false;
            this.dgvContactSearch.Name = "dgvContactSearch";
            this.dgvContactSearch.ReadOnly = true;
            this.dgvContactSearch.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvContactSearch.Size = new System.Drawing.Size(889, 374);
            this.dgvContactSearch.TabIndex = 30;
            // 
            // cmbSegmentSearch
            // 
            this.cmbSegmentSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(49)))), ((int)(((byte)(60)))));
            this.cmbSegmentSearch.BorderRadius = 0;
            this.cmbSegmentSearch.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.cmbSegmentSearch.Font = new System.Drawing.Font("Century Gothic", 9.75F);
            this.cmbSegmentSearch.ForeColor = System.Drawing.Color.Silver;
            this.cmbSegmentSearch.Items = new string[0];
            this.cmbSegmentSearch.Location = new System.Drawing.Point(535, 51);
            this.cmbSegmentSearch.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cmbSegmentSearch.Name = "cmbSegmentSearch";
            this.cmbSegmentSearch.NomalColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(49)))), ((int)(((byte)(60)))));
            this.cmbSegmentSearch.onHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(177)))), ((int)(((byte)(136)))));
            this.cmbSegmentSearch.selectedIndex = -1;
            this.cmbSegmentSearch.Size = new System.Drawing.Size(368, 44);
            this.cmbSegmentSearch.TabIndex = 36;
            this.cmbSegmentSearch.onItemSelected += new System.EventHandler(this.cmbSegmentSearch_onItemSelected);
            // 
            // bunifuCustomLabel1
            // 
            this.bunifuCustomLabel1.AutoSize = true;
            this.bunifuCustomLabel1.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bunifuCustomLabel1.ForeColor = System.Drawing.Color.DarkGray;
            this.bunifuCustomLabel1.Location = new System.Drawing.Point(532, 30);
            this.bunifuCustomLabel1.Name = "bunifuCustomLabel1";
            this.bunifuCustomLabel1.Size = new System.Drawing.Size(65, 17);
            this.bunifuCustomLabel1.TabIndex = 37;
            this.bunifuCustomLabel1.Text = "Segment";
            this.bunifuCustomLabel1.Click += new System.EventHandler(this.bunifuCustomLabel1_Click);
            // 
            // bunifuImageButton2
            // 
            this.bunifuImageButton2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(49)))), ((int)(((byte)(61)))));
            this.bunifuImageButton2.Image = global::SMS_.Properties.Resources.Recurring_Appointment_48px_1;
            this.bunifuImageButton2.ImageActive = null;
            this.bunifuImageButton2.Location = new System.Drawing.Point(491, 53);
            this.bunifuImageButton2.Name = "bunifuImageButton2";
            this.bunifuImageButton2.Size = new System.Drawing.Size(37, 40);
            this.bunifuImageButton2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.bunifuImageButton2.TabIndex = 35;
            this.bunifuImageButton2.TabStop = false;
            this.bunifuImageButton2.Zoom = 10;
            this.bunifuImageButton2.Click += new System.EventHandler(this.bunifuImageButton2_Click);
            // 
            // UCContactSearch
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(49)))), ((int)(((byte)(60)))));
            this.Controls.Add(this.bunifuCustomLabel1);
            this.Controls.Add(this.cmbSegmentSearch);
            this.Controls.Add(this.bunifuImageButton2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.groubBoxSendBtns);
            this.Controls.Add(this.bunifuCustomLabel20);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.dgvContactSearch);
            this.Name = "UCContactSearch";
            this.Size = new System.Drawing.Size(1255, 508);
            this.Load += new System.EventHandler(this.UCContactSearch_Load);
            this.groupBox1.ResumeLayout(false);
            this.groubBoxSendBtns.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvContactSearch)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bunifuImageButton2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private ns1.BunifuImageButton bunifuImageButton2;
        private System.Windows.Forms.GroupBox groupBox1;
        private ns1.BunifuThinButton2 btnSaveIntoSegment;
        private System.Windows.Forms.GroupBox groubBoxSendBtns;
        private ns1.BunifuThinButton2 btnSendSMS;
        private ns1.BunifuThinButton2 btnSendWhatsApp;
        private ns1.BunifuThinButton2 btnSendEmail;
        private ns1.BunifuCustomLabel bunifuCustomLabel20;
        private ns1.BunifuMetroTextbox txtSearch;
        private ns1.BunifuCustomDataGrid dgvContactSearch;
        private ns1.BunifuDropdown cmbSegmentSearch;
        private ns1.BunifuCustomLabel bunifuCustomLabel1;
        private ns1.BunifuDropdown cmbIntoSegment;
    }
}
