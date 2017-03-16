namespace SMS_.Forms.UC
{
    partial class UCSmsMng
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UCSmsMng));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panel1 = new System.Windows.Forms.Panel();
            this.cmbUsers = new System.Windows.Forms.ComboBox();
            this.btnSearch = new ns1.BunifuThinButton2();
            this.bunifuCustomLabel1 = new ns1.BunifuCustomLabel();
            this.txtVal = new ns1.BunifuMetroTextbox();
            this.bunifuCustomLabel3 = new ns1.BunifuCustomLabel();
            this.bunifuCustomLabel20 = new ns1.BunifuCustomLabel();
            this.txtPhoneNumb = new ns1.BunifuMetroTextbox();
            this.dgvContactSearch = new ns1.BunifuCustomDataGrid();
            this.btnSend = new ns1.BunifuThinButton2();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvContactSearch)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.cmbUsers);
            this.panel1.Controls.Add(this.btnSearch);
            this.panel1.Controls.Add(this.bunifuCustomLabel1);
            this.panel1.Controls.Add(this.txtVal);
            this.panel1.Controls.Add(this.bunifuCustomLabel3);
            this.panel1.Controls.Add(this.bunifuCustomLabel20);
            this.panel1.Controls.Add(this.txtPhoneNumb);
            this.panel1.Location = new System.Drawing.Point(63, 22);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(871, 132);
            this.panel1.TabIndex = 0;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // cmbUsers
            // 
            this.cmbUsers.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(49)))), ((int)(((byte)(61)))));
            this.cmbUsers.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbUsers.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbUsers.ForeColor = System.Drawing.Color.Silver;
            this.cmbUsers.FormattingEnabled = true;
            this.cmbUsers.IntegralHeight = false;
            this.cmbUsers.ItemHeight = 21;
            this.cmbUsers.Location = new System.Drawing.Point(593, 35);
            this.cmbUsers.Name = "cmbUsers";
            this.cmbUsers.Size = new System.Drawing.Size(243, 29);
            this.cmbUsers.TabIndex = 78;
            // 
            // btnSearch
            // 
            this.btnSearch.ActiveBorderThickness = 1;
            this.btnSearch.ActiveCornerRadius = 1;
            this.btnSearch.ActiveFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(186)))), ((int)(((byte)(146)))));
            this.btnSearch.ActiveForecolor = System.Drawing.Color.White;
            this.btnSearch.ActiveLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(186)))), ((int)(((byte)(146)))));
            this.btnSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(49)))), ((int)(((byte)(61)))));
            this.btnSearch.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnSearch.BackgroundImage")));
            this.btnSearch.ButtonText = "S E A R C H";
            this.btnSearch.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSearch.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearch.ForeColor = System.Drawing.Color.SeaGreen;
            this.btnSearch.IdleBorderThickness = 1;
            this.btnSearch.IdleCornerRadius = 1;
            this.btnSearch.IdleFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(177)))), ((int)(((byte)(136)))));
            this.btnSearch.IdleForecolor = System.Drawing.Color.White;
            this.btnSearch.IdleLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(177)))), ((int)(((byte)(136)))));
            this.btnSearch.Location = new System.Drawing.Point(35, 76);
            this.btnSearch.Margin = new System.Windows.Forms.Padding(5);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(801, 51);
            this.btnSearch.TabIndex = 77;
            this.btnSearch.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // bunifuCustomLabel1
            // 
            this.bunifuCustomLabel1.AutoSize = true;
            this.bunifuCustomLabel1.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bunifuCustomLabel1.ForeColor = System.Drawing.Color.DarkGray;
            this.bunifuCustomLabel1.Location = new System.Drawing.Point(29, 10);
            this.bunifuCustomLabel1.Name = "bunifuCustomLabel1";
            this.bunifuCustomLabel1.Size = new System.Drawing.Size(181, 17);
            this.bunifuCustomLabel1.TabIndex = 48;
            this.bunifuCustomLabel1.Text = "Filter By Subject or Message";
            // 
            // txtVal
            // 
            this.txtVal.BorderColorFocused = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(177)))), ((int)(((byte)(136)))));
            this.txtVal.BorderColorIdle = System.Drawing.Color.DarkGray;
            this.txtVal.BorderColorMouseHover = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(177)))), ((int)(((byte)(136)))));
            this.txtVal.BorderThickness = 2;
            this.txtVal.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtVal.Font = new System.Drawing.Font("Century Gothic", 9.75F);
            this.txtVal.ForeColor = System.Drawing.Color.Silver;
            this.txtVal.isPassword = false;
            this.txtVal.Location = new System.Drawing.Point(35, 29);
            this.txtVal.Margin = new System.Windows.Forms.Padding(4);
            this.txtVal.Name = "txtVal";
            this.txtVal.Size = new System.Drawing.Size(243, 36);
            this.txtVal.TabIndex = 47;
            this.txtVal.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            // 
            // bunifuCustomLabel3
            // 
            this.bunifuCustomLabel3.AutoSize = true;
            this.bunifuCustomLabel3.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bunifuCustomLabel3.ForeColor = System.Drawing.Color.DarkGray;
            this.bunifuCustomLabel3.Location = new System.Drawing.Point(587, 10);
            this.bunifuCustomLabel3.Name = "bunifuCustomLabel3";
            this.bunifuCustomLabel3.Size = new System.Drawing.Size(83, 17);
            this.bunifuCustomLabel3.TabIndex = 46;
            this.bunifuCustomLabel3.Text = "Filter By User";
            // 
            // bunifuCustomLabel20
            // 
            this.bunifuCustomLabel20.AutoSize = true;
            this.bunifuCustomLabel20.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bunifuCustomLabel20.ForeColor = System.Drawing.Color.DarkGray;
            this.bunifuCustomLabel20.Location = new System.Drawing.Point(312, 12);
            this.bunifuCustomLabel20.Name = "bunifuCustomLabel20";
            this.bunifuCustomLabel20.Size = new System.Drawing.Size(155, 17);
            this.bunifuCustomLabel20.TabIndex = 44;
            this.bunifuCustomLabel20.Text = "Filter By Phone Number";
            // 
            // txtPhoneNumb
            // 
            this.txtPhoneNumb.BorderColorFocused = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(177)))), ((int)(((byte)(136)))));
            this.txtPhoneNumb.BorderColorIdle = System.Drawing.Color.DarkGray;
            this.txtPhoneNumb.BorderColorMouseHover = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(177)))), ((int)(((byte)(136)))));
            this.txtPhoneNumb.BorderThickness = 2;
            this.txtPhoneNumb.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtPhoneNumb.Font = new System.Drawing.Font("Century Gothic", 9.75F);
            this.txtPhoneNumb.ForeColor = System.Drawing.Color.Silver;
            this.txtPhoneNumb.isPassword = false;
            this.txtPhoneNumb.Location = new System.Drawing.Point(317, 31);
            this.txtPhoneNumb.Margin = new System.Windows.Forms.Padding(4);
            this.txtPhoneNumb.Name = "txtPhoneNumb";
            this.txtPhoneNumb.Size = new System.Drawing.Size(243, 36);
            this.txtPhoneNumb.TabIndex = 43;
            this.txtPhoneNumb.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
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
            this.dgvContactSearch.Location = new System.Drawing.Point(49, 170);
            this.dgvContactSearch.MultiSelect = false;
            this.dgvContactSearch.Name = "dgvContactSearch";
            this.dgvContactSearch.ReadOnly = true;
            this.dgvContactSearch.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvContactSearch.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvContactSearch.Size = new System.Drawing.Size(1174, 375);
            this.dgvContactSearch.TabIndex = 75;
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
            this.btnSend.ButtonText = "SEND SMS";
            this.btnSend.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSend.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSend.ForeColor = System.Drawing.Color.SeaGreen;
            this.btnSend.IdleBorderThickness = 1;
            this.btnSend.IdleCornerRadius = 1;
            this.btnSend.IdleFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(177)))), ((int)(((byte)(136)))));
            this.btnSend.IdleForecolor = System.Drawing.Color.White;
            this.btnSend.IdleLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(177)))), ((int)(((byte)(136)))));
            this.btnSend.Location = new System.Drawing.Point(942, 22);
            this.btnSend.Margin = new System.Windows.Forms.Padding(5);
            this.btnSend.Name = "btnSend";
            this.btnSend.Size = new System.Drawing.Size(281, 132);
            this.btnSend.TabIndex = 76;
            this.btnSend.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnSend.Click += new System.EventHandler(this.btnSend_Click);
            // 
            // UCSmsMng
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(49)))), ((int)(((byte)(61)))));
            this.Controls.Add(this.btnSend);
            this.Controls.Add(this.dgvContactSearch);
            this.Controls.Add(this.panel1);
            this.Name = "UCSmsMng";
            this.Size = new System.Drawing.Size(1261, 561);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvContactSearch)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private ns1.BunifuCustomLabel bunifuCustomLabel3;
        private ns1.BunifuCustomLabel bunifuCustomLabel20;
        private ns1.BunifuMetroTextbox txtPhoneNumb;
        private ns1.BunifuCustomDataGrid dgvContactSearch;
        private ns1.BunifuThinButton2 btnSend;
        private ns1.BunifuCustomLabel bunifuCustomLabel1;
        private ns1.BunifuMetroTextbox txtVal;
        private ns1.BunifuThinButton2 btnSearch;
        private System.Windows.Forms.ComboBox cmbUsers;
    }
}
