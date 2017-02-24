namespace SMS_.Forms.UC.UCContact
{
    partial class UCContactUpdateDelete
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UCContactUpdateDelete));
            this.bunifuCustomLabel21 = new ns1.BunifuCustomLabel();
            this.txtSearch = new ns1.BunifuMetroTextbox();
            this.dgv = new ns1.BunifuCustomDataGrid();
            this.bunifuSeparator3 = new ns1.BunifuSeparator();
            this.btnRefresh = new ns1.BunifuImageButton();
            this.btnDelete = new ns1.BunifuThinButton2();
            this.panelForm = new System.Windows.Forms.Panel();
            this.bunifuCustomLabel11 = new ns1.BunifuCustomLabel();
            this.bunifuCustomLabel12 = new ns1.BunifuCustomLabel();
            this.dtpBirthday = new ns1.BunifuDatepicker();
            this.bunifuCustomLabel13 = new ns1.BunifuCustomLabel();
            this.txtCountry = new ns1.BunifuMetroTextbox();
            this.bunifuCustomLabel14 = new ns1.BunifuCustomLabel();
            this.txtCity = new ns1.BunifuMetroTextbox();
            this.bunifuCustomLabel15 = new ns1.BunifuCustomLabel();
            this.txtAddress = new ns1.BunifuMetroTextbox();
            this.bunifuCustomLabel16 = new ns1.BunifuCustomLabel();
            this.txtPhone = new ns1.BunifuMetroTextbox();
            this.bunifuCustomLabel17 = new ns1.BunifuCustomLabel();
            this.txtEmail = new ns1.BunifuMetroTextbox();
            this.bunifuCustomLabel18 = new ns1.BunifuCustomLabel();
            this.txtLName = new ns1.BunifuMetroTextbox();
            this.bunifuCustomLabel19 = new ns1.BunifuCustomLabel();
            this.txtFName = new ns1.BunifuMetroTextbox();
            this.btnUpdate = new ns1.BunifuThinButton2();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnRefresh)).BeginInit();
            this.panelForm.SuspendLayout();
            this.SuspendLayout();
            // 
            // bunifuCustomLabel21
            // 
            this.bunifuCustomLabel21.AutoSize = true;
            this.bunifuCustomLabel21.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bunifuCustomLabel21.ForeColor = System.Drawing.Color.DarkGray;
            this.bunifuCustomLabel21.Location = new System.Drawing.Point(523, 40);
            this.bunifuCustomLabel21.Name = "bunifuCustomLabel21";
            this.bunifuCustomLabel21.Size = new System.Drawing.Size(51, 17);
            this.bunifuCustomLabel21.TabIndex = 51;
            this.bunifuCustomLabel21.Text = "Search";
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
            this.txtSearch.Location = new System.Drawing.Point(550, 56);
            this.txtSearch.Margin = new System.Windows.Forms.Padding(4);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(399, 44);
            this.txtSearch.TabIndex = 50;
            this.txtSearch.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtSearch.OnValueChanged += new System.EventHandler(this.txtSearch_OnValueChanged);
            // 
            // dgv
            // 
            this.dgv.AllowUserToAddRows = false;
            this.dgv.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dgv.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgv.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv.BackgroundColor = System.Drawing.Color.Gainsboro;
            this.dgv.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgv.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.Gainsboro;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(1)))), ((int)(((byte)(102)))), ((int)(((byte)(207)))));
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv.DoubleBuffered = true;
            this.dgv.EnableHeadersVisualStyles = false;
            this.dgv.HeaderBgColor = System.Drawing.Color.Gainsboro;
            this.dgv.HeaderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(1)))), ((int)(((byte)(102)))), ((int)(((byte)(207)))));
            this.dgv.Location = new System.Drawing.Point(461, 107);
            this.dgv.MultiSelect = false;
            this.dgv.Name = "dgv";
            this.dgv.ReadOnly = true;
            this.dgv.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
            this.dgv.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv.Size = new System.Drawing.Size(787, 287);
            this.dgv.TabIndex = 39;
            this.dgv.AllowUserToAddRowsChanged += new System.EventHandler(this.dgv_AllowUserToAddRowsChanged);
            this.dgv.SelectionChanged += new System.EventHandler(this.dgv_SelectionChanged);
            // 
            // bunifuSeparator3
            // 
            this.bunifuSeparator3.BackColor = System.Drawing.Color.Transparent;
            this.bunifuSeparator3.ForeColor = System.Drawing.Color.Gainsboro;
            this.bunifuSeparator3.LineColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(220)))), ((int)(((byte)(220)))));
            this.bunifuSeparator3.LineThickness = 1;
            this.bunifuSeparator3.Location = new System.Drawing.Point(448, 19);
            this.bunifuSeparator3.Name = "bunifuSeparator3";
            this.bunifuSeparator3.Size = new System.Drawing.Size(11, 441);
            this.bunifuSeparator3.TabIndex = 48;
            this.bunifuSeparator3.Transparency = 255;
            this.bunifuSeparator3.Vertical = true;
            // 
            // btnRefresh
            // 
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(49)))), ((int)(((byte)(61)))));
            this.btnRefresh.Image = global::SMS_.Properties.Resources.Recurring_Appointment_48px_1;
            this.btnRefresh.ImageActive = null;
            this.btnRefresh.Location = new System.Drawing.Point(956, 60);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(37, 40);
            this.btnRefresh.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.btnRefresh.TabIndex = 53;
            this.btnRefresh.TabStop = false;
            this.btnRefresh.Zoom = 10;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.ActiveBorderThickness = 1;
            this.btnDelete.ActiveCornerRadius = 1;
            this.btnDelete.ActiveFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(186)))), ((int)(((byte)(146)))));
            this.btnDelete.ActiveForecolor = System.Drawing.Color.White;
            this.btnDelete.ActiveLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(186)))), ((int)(((byte)(146)))));
            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(49)))), ((int)(((byte)(60)))));
            this.btnDelete.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnDelete.BackgroundImage")));
            this.btnDelete.ButtonText = "DELETE";
            this.btnDelete.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDelete.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDelete.ForeColor = System.Drawing.Color.SeaGreen;
            this.btnDelete.IdleBorderThickness = 1;
            this.btnDelete.IdleCornerRadius = 1;
            this.btnDelete.IdleFillColor = System.Drawing.Color.Tomato;
            this.btnDelete.IdleForecolor = System.Drawing.Color.White;
            this.btnDelete.IdleLineColor = System.Drawing.Color.Tomato;
            this.btnDelete.Location = new System.Drawing.Point(858, 402);
            this.btnDelete.Margin = new System.Windows.Forms.Padding(5);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(372, 59);
            this.btnDelete.TabIndex = 52;
            this.btnDelete.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // panelForm
            // 
            this.panelForm.Controls.Add(this.bunifuCustomLabel11);
            this.panelForm.Controls.Add(this.bunifuCustomLabel12);
            this.panelForm.Controls.Add(this.dtpBirthday);
            this.panelForm.Controls.Add(this.bunifuCustomLabel13);
            this.panelForm.Controls.Add(this.txtCountry);
            this.panelForm.Controls.Add(this.bunifuCustomLabel14);
            this.panelForm.Controls.Add(this.txtCity);
            this.panelForm.Controls.Add(this.bunifuCustomLabel15);
            this.panelForm.Controls.Add(this.txtAddress);
            this.panelForm.Controls.Add(this.bunifuCustomLabel16);
            this.panelForm.Controls.Add(this.txtPhone);
            this.panelForm.Controls.Add(this.bunifuCustomLabel17);
            this.panelForm.Controls.Add(this.txtEmail);
            this.panelForm.Controls.Add(this.bunifuCustomLabel18);
            this.panelForm.Controls.Add(this.txtLName);
            this.panelForm.Controls.Add(this.bunifuCustomLabel19);
            this.panelForm.Controls.Add(this.txtFName);
            this.panelForm.Location = new System.Drawing.Point(32, 31);
            this.panelForm.Name = "panelForm";
            this.panelForm.Size = new System.Drawing.Size(410, 440);
            this.panelForm.TabIndex = 54;
            // 
            // bunifuCustomLabel11
            // 
            this.bunifuCustomLabel11.AutoSize = true;
            this.bunifuCustomLabel11.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bunifuCustomLabel11.ForeColor = System.Drawing.Color.DimGray;
            this.bunifuCustomLabel11.Location = new System.Drawing.Point(237, 416);
            this.bunifuCustomLabel11.Name = "bunifuCustomLabel11";
            this.bunifuCustomLabel11.Size = new System.Drawing.Size(164, 17);
            this.bunifuCustomLabel11.TabIndex = 66;
            this.bunifuCustomLabel11.Text = "* indicates required field";
            this.bunifuCustomLabel11.Click += new System.EventHandler(this.bunifuCustomLabel11_Click);
            // 
            // bunifuCustomLabel12
            // 
            this.bunifuCustomLabel12.AutoSize = true;
            this.bunifuCustomLabel12.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bunifuCustomLabel12.ForeColor = System.Drawing.Color.DarkGray;
            this.bunifuCustomLabel12.Location = new System.Drawing.Point(9, 341);
            this.bunifuCustomLabel12.Name = "bunifuCustomLabel12";
            this.bunifuCustomLabel12.Size = new System.Drawing.Size(59, 17);
            this.bunifuCustomLabel12.TabIndex = 65;
            this.bunifuCustomLabel12.Text = "Birthday";
            // 
            // dtpBirthday
            // 
            this.dtpBirthday.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(49)))), ((int)(((byte)(60)))));
            this.dtpBirthday.BorderRadius = 0;
            this.dtpBirthday.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.dtpBirthday.ForeColor = System.Drawing.Color.White;
            this.dtpBirthday.Format = System.Windows.Forms.DateTimePickerFormat.Long;
            this.dtpBirthday.FormatCustom = null;
            this.dtpBirthday.Location = new System.Drawing.Point(12, 360);
            this.dtpBirthday.Margin = new System.Windows.Forms.Padding(4);
            this.dtpBirthday.Name = "dtpBirthday";
            this.dtpBirthday.Size = new System.Drawing.Size(387, 44);
            this.dtpBirthday.TabIndex = 64;
            this.dtpBirthday.Value = new System.DateTime(2017, 2, 13, 1, 55, 59, 693);
            // 
            // bunifuCustomLabel13
            // 
            this.bunifuCustomLabel13.AutoSize = true;
            this.bunifuCustomLabel13.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bunifuCustomLabel13.ForeColor = System.Drawing.Color.DarkGray;
            this.bunifuCustomLabel13.Location = new System.Drawing.Point(213, 276);
            this.bunifuCustomLabel13.Name = "bunifuCustomLabel13";
            this.bunifuCustomLabel13.Size = new System.Drawing.Size(59, 17);
            this.bunifuCustomLabel13.TabIndex = 63;
            this.bunifuCustomLabel13.Text = "Country";
            // 
            // txtCountry
            // 
            this.txtCountry.BorderColorFocused = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(177)))), ((int)(((byte)(136)))));
            this.txtCountry.BorderColorIdle = System.Drawing.Color.DarkGray;
            this.txtCountry.BorderColorMouseHover = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(177)))), ((int)(((byte)(136)))));
            this.txtCountry.BorderThickness = 2;
            this.txtCountry.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtCountry.Font = new System.Drawing.Font("Century Gothic", 9.75F);
            this.txtCountry.ForeColor = System.Drawing.Color.Silver;
            this.txtCountry.isPassword = false;
            this.txtCountry.Location = new System.Drawing.Point(216, 293);
            this.txtCountry.Margin = new System.Windows.Forms.Padding(4);
            this.txtCountry.Name = "txtCountry";
            this.txtCountry.Size = new System.Drawing.Size(183, 44);
            this.txtCountry.TabIndex = 62;
            this.txtCountry.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            // 
            // bunifuCustomLabel14
            // 
            this.bunifuCustomLabel14.AutoSize = true;
            this.bunifuCustomLabel14.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bunifuCustomLabel14.ForeColor = System.Drawing.Color.DarkGray;
            this.bunifuCustomLabel14.Location = new System.Drawing.Point(11, 276);
            this.bunifuCustomLabel14.Name = "bunifuCustomLabel14";
            this.bunifuCustomLabel14.Size = new System.Drawing.Size(33, 17);
            this.bunifuCustomLabel14.TabIndex = 61;
            this.bunifuCustomLabel14.Text = "City";
            // 
            // txtCity
            // 
            this.txtCity.BorderColorFocused = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(177)))), ((int)(((byte)(136)))));
            this.txtCity.BorderColorIdle = System.Drawing.Color.DarkGray;
            this.txtCity.BorderColorMouseHover = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(177)))), ((int)(((byte)(136)))));
            this.txtCity.BorderThickness = 2;
            this.txtCity.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtCity.Font = new System.Drawing.Font("Century Gothic", 9.75F);
            this.txtCity.ForeColor = System.Drawing.Color.Silver;
            this.txtCity.isPassword = false;
            this.txtCity.Location = new System.Drawing.Point(14, 293);
            this.txtCity.Margin = new System.Windows.Forms.Padding(4);
            this.txtCity.Name = "txtCity";
            this.txtCity.Size = new System.Drawing.Size(183, 44);
            this.txtCity.TabIndex = 60;
            this.txtCity.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            // 
            // bunifuCustomLabel15
            // 
            this.bunifuCustomLabel15.AutoSize = true;
            this.bunifuCustomLabel15.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bunifuCustomLabel15.ForeColor = System.Drawing.Color.DarkGray;
            this.bunifuCustomLabel15.Location = new System.Drawing.Point(11, 207);
            this.bunifuCustomLabel15.Name = "bunifuCustomLabel15";
            this.bunifuCustomLabel15.Size = new System.Drawing.Size(65, 17);
            this.bunifuCustomLabel15.TabIndex = 59;
            this.bunifuCustomLabel15.Text = "Addresse";
            // 
            // txtAddress
            // 
            this.txtAddress.AutoSize = true;
            this.txtAddress.BorderColorFocused = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(177)))), ((int)(((byte)(136)))));
            this.txtAddress.BorderColorIdle = System.Drawing.Color.DarkGray;
            this.txtAddress.BorderColorMouseHover = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(177)))), ((int)(((byte)(136)))));
            this.txtAddress.BorderThickness = 2;
            this.txtAddress.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtAddress.Font = new System.Drawing.Font("Century Gothic", 9.75F);
            this.txtAddress.ForeColor = System.Drawing.Color.Silver;
            this.txtAddress.isPassword = false;
            this.txtAddress.Location = new System.Drawing.Point(12, 226);
            this.txtAddress.Margin = new System.Windows.Forms.Padding(4);
            this.txtAddress.Name = "txtAddress";
            this.txtAddress.Size = new System.Drawing.Size(387, 44);
            this.txtAddress.TabIndex = 58;
            this.txtAddress.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            // 
            // bunifuCustomLabel16
            // 
            this.bunifuCustomLabel16.AutoSize = true;
            this.bunifuCustomLabel16.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bunifuCustomLabel16.ForeColor = System.Drawing.Color.DarkGray;
            this.bunifuCustomLabel16.Location = new System.Drawing.Point(11, 140);
            this.bunifuCustomLabel16.Name = "bunifuCustomLabel16";
            this.bunifuCustomLabel16.Size = new System.Drawing.Size(49, 17);
            this.bunifuCustomLabel16.TabIndex = 57;
            this.bunifuCustomLabel16.Text = "Phone";
            // 
            // txtPhone
            // 
            this.txtPhone.BorderColorFocused = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(177)))), ((int)(((byte)(136)))));
            this.txtPhone.BorderColorIdle = System.Drawing.Color.DarkGray;
            this.txtPhone.BorderColorMouseHover = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(177)))), ((int)(((byte)(136)))));
            this.txtPhone.BorderThickness = 2;
            this.txtPhone.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtPhone.Font = new System.Drawing.Font("Century Gothic", 9.75F);
            this.txtPhone.ForeColor = System.Drawing.Color.Silver;
            this.txtPhone.isPassword = false;
            this.txtPhone.Location = new System.Drawing.Point(12, 159);
            this.txtPhone.Margin = new System.Windows.Forms.Padding(4);
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.Size = new System.Drawing.Size(387, 44);
            this.txtPhone.TabIndex = 56;
            this.txtPhone.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            // 
            // bunifuCustomLabel17
            // 
            this.bunifuCustomLabel17.AutoSize = true;
            this.bunifuCustomLabel17.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bunifuCustomLabel17.ForeColor = System.Drawing.Color.DarkGray;
            this.bunifuCustomLabel17.Location = new System.Drawing.Point(11, 74);
            this.bunifuCustomLabel17.Name = "bunifuCustomLabel17";
            this.bunifuCustomLabel17.Size = new System.Drawing.Size(43, 17);
            this.bunifuCustomLabel17.TabIndex = 55;
            this.bunifuCustomLabel17.Text = "Email";
            // 
            // txtEmail
            // 
            this.txtEmail.BorderColorFocused = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(177)))), ((int)(((byte)(136)))));
            this.txtEmail.BorderColorIdle = System.Drawing.Color.DarkGray;
            this.txtEmail.BorderColorMouseHover = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(177)))), ((int)(((byte)(136)))));
            this.txtEmail.BorderThickness = 2;
            this.txtEmail.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtEmail.Font = new System.Drawing.Font("Century Gothic", 9.75F);
            this.txtEmail.ForeColor = System.Drawing.Color.Silver;
            this.txtEmail.isPassword = false;
            this.txtEmail.Location = new System.Drawing.Point(12, 92);
            this.txtEmail.Margin = new System.Windows.Forms.Padding(4);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(387, 44);
            this.txtEmail.TabIndex = 54;
            this.txtEmail.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            // 
            // bunifuCustomLabel18
            // 
            this.bunifuCustomLabel18.AutoSize = true;
            this.bunifuCustomLabel18.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bunifuCustomLabel18.ForeColor = System.Drawing.Color.DarkGray;
            this.bunifuCustomLabel18.Location = new System.Drawing.Point(213, 7);
            this.bunifuCustomLabel18.Name = "bunifuCustomLabel18";
            this.bunifuCustomLabel18.Size = new System.Drawing.Size(87, 17);
            this.bunifuCustomLabel18.TabIndex = 53;
            this.bunifuCustomLabel18.Text = "Last Name *";
            // 
            // txtLName
            // 
            this.txtLName.BorderColorFocused = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(177)))), ((int)(((byte)(136)))));
            this.txtLName.BorderColorIdle = System.Drawing.Color.DarkGray;
            this.txtLName.BorderColorMouseHover = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(177)))), ((int)(((byte)(136)))));
            this.txtLName.BorderThickness = 2;
            this.txtLName.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtLName.Font = new System.Drawing.Font("Century Gothic", 9.75F);
            this.txtLName.ForeColor = System.Drawing.Color.Silver;
            this.txtLName.isPassword = false;
            this.txtLName.Location = new System.Drawing.Point(216, 25);
            this.txtLName.Margin = new System.Windows.Forms.Padding(4);
            this.txtLName.Name = "txtLName";
            this.txtLName.Size = new System.Drawing.Size(183, 44);
            this.txtLName.TabIndex = 52;
            this.txtLName.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            // 
            // bunifuCustomLabel19
            // 
            this.bunifuCustomLabel19.AutoSize = true;
            this.bunifuCustomLabel19.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bunifuCustomLabel19.ForeColor = System.Drawing.Color.DarkGray;
            this.bunifuCustomLabel19.Location = new System.Drawing.Point(11, 7);
            this.bunifuCustomLabel19.Name = "bunifuCustomLabel19";
            this.bunifuCustomLabel19.Size = new System.Drawing.Size(85, 17);
            this.bunifuCustomLabel19.TabIndex = 51;
            this.bunifuCustomLabel19.Text = "First Name *";
            // 
            // txtFName
            // 
            this.txtFName.BorderColorFocused = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(177)))), ((int)(((byte)(136)))));
            this.txtFName.BorderColorIdle = System.Drawing.Color.DarkGray;
            this.txtFName.BorderColorMouseHover = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(177)))), ((int)(((byte)(136)))));
            this.txtFName.BorderThickness = 2;
            this.txtFName.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtFName.Font = new System.Drawing.Font("Century Gothic", 9.75F);
            this.txtFName.ForeColor = System.Drawing.Color.Silver;
            this.txtFName.isPassword = false;
            this.txtFName.Location = new System.Drawing.Point(14, 25);
            this.txtFName.Margin = new System.Windows.Forms.Padding(4);
            this.txtFName.Name = "txtFName";
            this.txtFName.Size = new System.Drawing.Size(183, 44);
            this.txtFName.TabIndex = 50;
            this.txtFName.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            // 
            // btnUpdate
            // 
            this.btnUpdate.ActiveBorderThickness = 1;
            this.btnUpdate.ActiveCornerRadius = 1;
            this.btnUpdate.ActiveFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(186)))), ((int)(((byte)(146)))));
            this.btnUpdate.ActiveForecolor = System.Drawing.Color.White;
            this.btnUpdate.ActiveLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(186)))), ((int)(((byte)(146)))));
            this.btnUpdate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(49)))), ((int)(((byte)(60)))));
            this.btnUpdate.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnUpdate.BackgroundImage")));
            this.btnUpdate.ButtonText = "UPDATE";
            this.btnUpdate.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUpdate.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdate.ForeColor = System.Drawing.Color.SeaGreen;
            this.btnUpdate.IdleBorderThickness = 1;
            this.btnUpdate.IdleCornerRadius = 1;
            this.btnUpdate.IdleFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(177)))), ((int)(((byte)(136)))));
            this.btnUpdate.IdleForecolor = System.Drawing.Color.White;
            this.btnUpdate.IdleLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(177)))), ((int)(((byte)(136)))));
            this.btnUpdate.Location = new System.Drawing.Point(476, 401);
            this.btnUpdate.Margin = new System.Windows.Forms.Padding(5);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(372, 59);
            this.btnUpdate.TabIndex = 55;
            this.btnUpdate.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click_1);
            // 
            // UCContactUpdateDelete
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(49)))), ((int)(((byte)(60)))));
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.panelForm);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.bunifuCustomLabel21);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.dgv);
            this.Controls.Add(this.bunifuSeparator3);
            this.Name = "UCContactUpdateDelete";
            this.Size = new System.Drawing.Size(1255, 508);
            this.Load += new System.EventHandler(this.UCContactUpdateDelete_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btnRefresh)).EndInit();
            this.panelForm.ResumeLayout(false);
            this.panelForm.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private ns1.BunifuImageButton btnRefresh;
        private ns1.BunifuThinButton2 btnDelete;
        private ns1.BunifuCustomLabel bunifuCustomLabel21;
        private ns1.BunifuMetroTextbox txtSearch;
        private ns1.BunifuCustomDataGrid dgv;
        private ns1.BunifuSeparator bunifuSeparator3;
        private System.Windows.Forms.Panel panelForm;
        private ns1.BunifuCustomLabel bunifuCustomLabel11;
        private ns1.BunifuCustomLabel bunifuCustomLabel12;
        private ns1.BunifuDatepicker dtpBirthday;
        private ns1.BunifuCustomLabel bunifuCustomLabel13;
        private ns1.BunifuMetroTextbox txtCountry;
        private ns1.BunifuCustomLabel bunifuCustomLabel14;
        private ns1.BunifuMetroTextbox txtCity;
        private ns1.BunifuCustomLabel bunifuCustomLabel15;
        private ns1.BunifuMetroTextbox txtAddress;
        private ns1.BunifuCustomLabel bunifuCustomLabel16;
        private ns1.BunifuMetroTextbox txtPhone;
        private ns1.BunifuCustomLabel bunifuCustomLabel17;
        private ns1.BunifuMetroTextbox txtEmail;
        private ns1.BunifuCustomLabel bunifuCustomLabel18;
        private ns1.BunifuMetroTextbox txtLName;
        private ns1.BunifuCustomLabel bunifuCustomLabel19;
        private ns1.BunifuMetroTextbox txtFName;
        private ns1.BunifuThinButton2 btnUpdate;
    }
}
