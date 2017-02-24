namespace SMS_.Forms.UC.UCContact
{
    partial class UCSendWhatsApp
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UCSendWhatsApp));
            this.SlideA = new System.Windows.Forms.Panel();
            this.bunifuCustomLabel1 = new ns1.BunifuCustomLabel();
            this.txtSubject = new ns1.BunifuMetroTextbox();
            this.txtMsg = new System.Windows.Forms.TextBox();
            this.bunifuCustomLabel2 = new ns1.BunifuCustomLabel();
            this.bunifuCustomLabel3 = new ns1.BunifuCustomLabel();
            this.cmbSeg = new ns1.BunifuDropdown();
            this.dgvSend = new ns1.BunifuCustomDataGrid();
            this.bunifuCustomLabel20 = new ns1.BunifuCustomLabel();
            this.txtSearch = new ns1.BunifuMetroTextbox();
            this.dgvContactSearch = new ns1.BunifuCustomDataGrid();
            this.btnRemoveOne = new ns1.BunifuImageButton();
            this.btnRemoveAll = new ns1.BunifuImageButton();
            this.btnSendAll = new ns1.BunifuImageButton();
            this.btnSendOne = new ns1.BunifuImageButton();
            this.btnSend = new ns1.BunifuThinButton2();
            this.txtStatut = new ns1.BunifuCustomLabel();
            this.btnRefresh = new ns1.BunifuImageButton();
            this.SlideA.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSend)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvContactSearch)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnRemoveOne)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnRemoveAll)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnSendAll)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnSendOne)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnRefresh)).BeginInit();
            this.SuspendLayout();
            // 
            // SlideA
            // 
            this.SlideA.Controls.Add(this.bunifuCustomLabel1);
            this.SlideA.Controls.Add(this.txtSubject);
            this.SlideA.Controls.Add(this.txtMsg);
            this.SlideA.Controls.Add(this.bunifuCustomLabel2);
            this.SlideA.ForeColor = System.Drawing.Color.DarkGray;
            this.SlideA.Location = new System.Drawing.Point(296, 22);
            this.SlideA.Name = "SlideA";
            this.SlideA.Size = new System.Drawing.Size(713, 248);
            this.SlideA.TabIndex = 57;
            // 
            // bunifuCustomLabel1
            // 
            this.bunifuCustomLabel1.AutoSize = true;
            this.bunifuCustomLabel1.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bunifuCustomLabel1.ForeColor = System.Drawing.Color.DarkGray;
            this.bunifuCustomLabel1.Location = new System.Drawing.Point(18, 9);
            this.bunifuCustomLabel1.Name = "bunifuCustomLabel1";
            this.bunifuCustomLabel1.Size = new System.Drawing.Size(52, 17);
            this.bunifuCustomLabel1.TabIndex = 9;
            this.bunifuCustomLabel1.Text = "Object";
            // 
            // txtSubject
            // 
            this.txtSubject.BorderColorFocused = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(177)))), ((int)(((byte)(136)))));
            this.txtSubject.BorderColorIdle = System.Drawing.Color.DarkGray;
            this.txtSubject.BorderColorMouseHover = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(177)))), ((int)(((byte)(136)))));
            this.txtSubject.BorderThickness = 2;
            this.txtSubject.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtSubject.Font = new System.Drawing.Font("Century Gothic", 9.75F);
            this.txtSubject.ForeColor = System.Drawing.Color.Silver;
            this.txtSubject.isPassword = false;
            this.txtSubject.Location = new System.Drawing.Point(21, 30);
            this.txtSubject.Margin = new System.Windows.Forms.Padding(4);
            this.txtSubject.Name = "txtSubject";
            this.txtSubject.Size = new System.Drawing.Size(676, 44);
            this.txtSubject.TabIndex = 8;
            this.txtSubject.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtSubject.OnValueChanged += new System.EventHandler(this.txtObject_OnValueChanged);
            // 
            // txtMsg
            // 
            this.txtMsg.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(49)))), ((int)(((byte)(61)))));
            this.txtMsg.Font = new System.Drawing.Font("Century Gothic", 9.75F);
            this.txtMsg.ForeColor = System.Drawing.Color.DarkGray;
            this.txtMsg.Location = new System.Drawing.Point(21, 98);
            this.txtMsg.Multiline = true;
            this.txtMsg.Name = "txtMsg";
            this.txtMsg.Size = new System.Drawing.Size(676, 131);
            this.txtMsg.TabIndex = 7;
            // 
            // bunifuCustomLabel2
            // 
            this.bunifuCustomLabel2.AutoSize = true;
            this.bunifuCustomLabel2.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bunifuCustomLabel2.ForeColor = System.Drawing.Color.DarkGray;
            this.bunifuCustomLabel2.Location = new System.Drawing.Point(18, 78);
            this.bunifuCustomLabel2.Name = "bunifuCustomLabel2";
            this.bunifuCustomLabel2.Size = new System.Drawing.Size(63, 17);
            this.bunifuCustomLabel2.TabIndex = 2;
            this.bunifuCustomLabel2.Text = "Message";
            // 
            // bunifuCustomLabel3
            // 
            this.bunifuCustomLabel3.AutoSize = true;
            this.bunifuCustomLabel3.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bunifuCustomLabel3.ForeColor = System.Drawing.Color.DarkGray;
            this.bunifuCustomLabel3.Location = new System.Drawing.Point(333, 273);
            this.bunifuCustomLabel3.Name = "bunifuCustomLabel3";
            this.bunifuCustomLabel3.Size = new System.Drawing.Size(65, 17);
            this.bunifuCustomLabel3.TabIndex = 64;
            this.bunifuCustomLabel3.Text = "Segment";
            // 
            // cmbSeg
            // 
            this.cmbSeg.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(49)))), ((int)(((byte)(61)))));
            this.cmbSeg.BorderRadius = 3;
            this.cmbSeg.Font = new System.Drawing.Font("Century Gothic", 9.75F);
            this.cmbSeg.ForeColor = System.Drawing.Color.Silver;
            this.cmbSeg.Items = new string[0];
            this.cmbSeg.Location = new System.Drawing.Point(334, 292);
            this.cmbSeg.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cmbSeg.Name = "cmbSeg";
            this.cmbSeg.NomalColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(32)))), ((int)(((byte)(39)))));
            this.cmbSeg.onHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(177)))), ((int)(((byte)(136)))));
            this.cmbSeg.selectedIndex = -1;
            this.cmbSeg.Size = new System.Drawing.Size(243, 36);
            this.cmbSeg.TabIndex = 63;
            this.cmbSeg.onItemSelected += new System.EventHandler(this.cmbSeg_onItemSelected);
            // 
            // dgvSend
            // 
            this.dgvSend.AllowUserToAddRows = false;
            this.dgvSend.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dgvSend.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvSend.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSend.BackgroundColor = System.Drawing.Color.Gainsboro;
            this.dgvSend.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvSend.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.Gainsboro;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(1)))), ((int)(((byte)(102)))), ((int)(((byte)(207)))));
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvSend.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvSend.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSend.DoubleBuffered = true;
            this.dgvSend.EnableHeadersVisualStyles = false;
            this.dgvSend.HeaderBgColor = System.Drawing.Color.Gainsboro;
            this.dgvSend.HeaderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(1)))), ((int)(((byte)(102)))), ((int)(((byte)(207)))));
            this.dgvSend.Location = new System.Drawing.Point(652, 349);
            this.dgvSend.MultiSelect = false;
            this.dgvSend.Name = "dgvSend";
            this.dgvSend.ReadOnly = true;
            this.dgvSend.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvSend.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSend.Size = new System.Drawing.Size(600, 200);
            this.dgvSend.TabIndex = 62;
            // 
            // bunifuCustomLabel20
            // 
            this.bunifuCustomLabel20.AutoSize = true;
            this.bunifuCustomLabel20.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bunifuCustomLabel20.ForeColor = System.Drawing.Color.DarkGray;
            this.bunifuCustomLabel20.Location = new System.Drawing.Point(45, 273);
            this.bunifuCustomLabel20.Name = "bunifuCustomLabel20";
            this.bunifuCustomLabel20.Size = new System.Drawing.Size(51, 17);
            this.bunifuCustomLabel20.TabIndex = 61;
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
            this.txtSearch.Location = new System.Drawing.Point(40, 292);
            this.txtSearch.Margin = new System.Windows.Forms.Padding(4);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(243, 36);
            this.txtSearch.TabIndex = 60;
            this.txtSearch.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtSearch.OnValueChanged += new System.EventHandler(this.txtSearch_OnValueChanged);
            // 
            // dgvContactSearch
            // 
            this.dgvContactSearch.AllowUserToAddRows = false;
            this.dgvContactSearch.AllowUserToDeleteRows = false;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dgvContactSearch.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle3;
            this.dgvContactSearch.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvContactSearch.BackgroundColor = System.Drawing.Color.Gainsboro;
            this.dgvContactSearch.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvContactSearch.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.Gainsboro;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(1)))), ((int)(((byte)(102)))), ((int)(((byte)(207)))));
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvContactSearch.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.dgvContactSearch.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvContactSearch.DoubleBuffered = true;
            this.dgvContactSearch.EnableHeadersVisualStyles = false;
            this.dgvContactSearch.HeaderBgColor = System.Drawing.Color.Gainsboro;
            this.dgvContactSearch.HeaderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(1)))), ((int)(((byte)(102)))), ((int)(((byte)(207)))));
            this.dgvContactSearch.Location = new System.Drawing.Point(9, 349);
            this.dgvContactSearch.MultiSelect = false;
            this.dgvContactSearch.Name = "dgvContactSearch";
            this.dgvContactSearch.ReadOnly = true;
            this.dgvContactSearch.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvContactSearch.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvContactSearch.Size = new System.Drawing.Size(600, 200);
            this.dgvContactSearch.TabIndex = 59;
            // 
            // btnRemoveOne
            // 
            this.btnRemoveOne.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(49)))), ((int)(((byte)(61)))));
            this.btnRemoveOne.Image = global::SMS_.Properties.Resources.Chevron_Left_48px_1;
            this.btnRemoveOne.ImageActive = null;
            this.btnRemoveOne.Location = new System.Drawing.Point(612, 495);
            this.btnRemoveOne.Name = "btnRemoveOne";
            this.btnRemoveOne.Size = new System.Drawing.Size(37, 40);
            this.btnRemoveOne.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.btnRemoveOne.TabIndex = 68;
            this.btnRemoveOne.TabStop = false;
            this.btnRemoveOne.Zoom = 10;
            this.btnRemoveOne.Click += new System.EventHandler(this.bunifuImageButton4_Click);
            // 
            // btnRemoveAll
            // 
            this.btnRemoveAll.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(49)))), ((int)(((byte)(61)))));
            this.btnRemoveAll.Image = global::SMS_.Properties.Resources.Double_Left_48px;
            this.btnRemoveAll.ImageActive = null;
            this.btnRemoveAll.Location = new System.Drawing.Point(612, 449);
            this.btnRemoveAll.Name = "btnRemoveAll";
            this.btnRemoveAll.Size = new System.Drawing.Size(37, 40);
            this.btnRemoveAll.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.btnRemoveAll.TabIndex = 67;
            this.btnRemoveAll.TabStop = false;
            this.btnRemoveAll.Zoom = 10;
            this.btnRemoveAll.Click += new System.EventHandler(this.bunifuImageButton3_Click);
            // 
            // btnSendAll
            // 
            this.btnSendAll.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(49)))), ((int)(((byte)(61)))));
            this.btnSendAll.Image = global::SMS_.Properties.Resources.Double_Right_48px;
            this.btnSendAll.ImageActive = null;
            this.btnSendAll.Location = new System.Drawing.Point(612, 403);
            this.btnSendAll.Name = "btnSendAll";
            this.btnSendAll.Size = new System.Drawing.Size(37, 40);
            this.btnSendAll.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.btnSendAll.TabIndex = 66;
            this.btnSendAll.TabStop = false;
            this.btnSendAll.Zoom = 10;
            this.btnSendAll.Click += new System.EventHandler(this.bunifuImageButton1_Click);
            // 
            // btnSendOne
            // 
            this.btnSendOne.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(49)))), ((int)(((byte)(61)))));
            this.btnSendOne.Image = global::SMS_.Properties.Resources.Chevron_Right_48px;
            this.btnSendOne.ImageActive = null;
            this.btnSendOne.Location = new System.Drawing.Point(612, 357);
            this.btnSendOne.Name = "btnSendOne";
            this.btnSendOne.Size = new System.Drawing.Size(37, 40);
            this.btnSendOne.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.btnSendOne.TabIndex = 65;
            this.btnSendOne.TabStop = false;
            this.btnSendOne.Zoom = 10;
            this.btnSendOne.Click += new System.EventHandler(this.bunifuImageButton2_Click);
            // 
            // btnSend
            // 
            this.btnSend.ActiveBorderThickness = 1;
            this.btnSend.ActiveCornerRadius = 1;
            this.btnSend.ActiveFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(186)))), ((int)(((byte)(146)))));
            this.btnSend.ActiveForecolor = System.Drawing.Color.White;
            this.btnSend.ActiveLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(186)))), ((int)(((byte)(146)))));
            this.btnSend.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(49)))), ((int)(((byte)(61)))));
            this.btnSend.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnSend.BackgroundImage")));
            this.btnSend.ButtonText = "SEND WHATSAPP MESSAGE";
            this.btnSend.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSend.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSend.ForeColor = System.Drawing.Color.SeaGreen;
            this.btnSend.IdleBorderThickness = 1;
            this.btnSend.IdleCornerRadius = 1;
            this.btnSend.IdleFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(177)))), ((int)(((byte)(136)))));
            this.btnSend.IdleForecolor = System.Drawing.Color.White;
            this.btnSend.IdleLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(177)))), ((int)(((byte)(136)))));
            this.btnSend.Location = new System.Drawing.Point(736, 278);
            this.btnSend.Margin = new System.Windows.Forms.Padding(5);
            this.btnSend.Name = "btnSend";
            this.btnSend.Size = new System.Drawing.Size(441, 59);
            this.btnSend.TabIndex = 58;
            this.btnSend.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnSend.Click += new System.EventHandler(this.btnSend_Click);
            // 
            // txtStatut
            // 
            this.txtStatut.AutoSize = true;
            this.txtStatut.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtStatut.ForeColor = System.Drawing.Color.DarkGray;
            this.txtStatut.Location = new System.Drawing.Point(1073, 52);
            this.txtStatut.Name = "txtStatut";
            this.txtStatut.Size = new System.Drawing.Size(46, 17);
            this.txtStatut.TabIndex = 69;
            this.txtStatut.Text = "Status";
            // 
            // btnRefresh
            // 
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(49)))), ((int)(((byte)(61)))));
            this.btnRefresh.Image = global::SMS_.Properties.Resources.Recurring_Appointment_48px_1;
            this.btnRefresh.ImageActive = null;
            this.btnRefresh.Location = new System.Drawing.Point(290, 288);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(37, 40);
            this.btnRefresh.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.btnRefresh.TabIndex = 70;
            this.btnRefresh.TabStop = false;
            this.btnRefresh.Zoom = 10;
            this.btnRefresh.Click += new System.EventHandler(this.bunifuImageButton5_Click);
            // 
            // UCSendWhatsApp
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(49)))), ((int)(((byte)(61)))));
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.txtStatut);
            this.Controls.Add(this.SlideA);
            this.Controls.Add(this.btnRemoveOne);
            this.Controls.Add(this.btnRemoveAll);
            this.Controls.Add(this.btnSendAll);
            this.Controls.Add(this.btnSendOne);
            this.Controls.Add(this.bunifuCustomLabel3);
            this.Controls.Add(this.cmbSeg);
            this.Controls.Add(this.btnSend);
            this.Controls.Add(this.dgvSend);
            this.Controls.Add(this.bunifuCustomLabel20);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.dgvContactSearch);
            this.Name = "UCSendWhatsApp";
            this.Size = new System.Drawing.Size(1261, 561);
            this.Load += new System.EventHandler(this.UCSendWhatsApp_Load);
            this.SlideA.ResumeLayout(false);
            this.SlideA.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSend)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvContactSearch)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnRemoveOne)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnRemoveAll)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnSendAll)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnSendOne)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnRefresh)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel SlideA;
        private ns1.BunifuCustomLabel bunifuCustomLabel1;
        private ns1.BunifuMetroTextbox txtSubject;
        private System.Windows.Forms.TextBox txtMsg;
        private ns1.BunifuCustomLabel bunifuCustomLabel2;
        private ns1.BunifuImageButton btnRemoveOne;
        private ns1.BunifuImageButton btnRemoveAll;
        private ns1.BunifuImageButton btnSendAll;
        private ns1.BunifuImageButton btnSendOne;
        private ns1.BunifuCustomLabel bunifuCustomLabel3;
        private ns1.BunifuDropdown cmbSeg;
        private ns1.BunifuThinButton2 btnSend;
        private ns1.BunifuCustomDataGrid dgvSend;
        private ns1.BunifuCustomLabel bunifuCustomLabel20;
        private ns1.BunifuMetroTextbox txtSearch;
        private ns1.BunifuCustomDataGrid dgvContactSearch;
        private ns1.BunifuCustomLabel txtStatut;
        private ns1.BunifuImageButton btnRefresh;
    }
}
