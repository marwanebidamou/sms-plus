namespace SMS_.Forms
{
    partial class frmMenu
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
            this.components = new System.ComponentModel.Container();
            BunifuAnimatorNS.Animation animation4 = new BunifuAnimatorNS.Animation();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMenu));
            BunifuAnimatorNS.Animation animation5 = new BunifuAnimatorNS.Animation();
            BunifuAnimatorNS.Animation animation6 = new BunifuAnimatorNS.Animation();
            this.bunifuElipse1 = new ns1.BunifuElipse(this.components);
            this.bunifuDragControl1 = new ns1.BunifuDragControl(this.components);
            this.header = new System.Windows.Forms.Panel();
            this.bunifuImageButton2 = new ns1.BunifuImageButton();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.bunifuCustomLabel1 = new ns1.BunifuCustomLabel();
            this.panelMenu = new System.Windows.Forms.Panel();
            this.btnSmsMng = new ns1.BunifuFlatButton();
            this.btnEmailMng = new ns1.BunifuFlatButton();
            this.bunifuFlatButton1 = new ns1.BunifuFlatButton();
            this.btnMenu = new ns1.BunifuImageButton();
            this.logo = new System.Windows.Forms.PictureBox();
            this.btnContactMng = new ns1.BunifuFlatButton();
            this.btnSetting = new ns1.BunifuFlatButton();
            this.btnSendMail = new ns1.BunifuFlatButton();
            this.btnCompanyMng = new ns1.BunifuFlatButton();
            this.btnSendSms = new ns1.BunifuFlatButton();
            this.btnSegmentMng = new ns1.BunifuFlatButton();
            this.PanelAnimator = new BunifuAnimatorNS.BunifuTransition(this.components);
            this.MainPanel = new System.Windows.Forms.Panel();
            this.LogoAnimator = new BunifuAnimatorNS.BunifuTransition(this.components);
            this.PanelAnimator2 = new BunifuAnimatorNS.BunifuTransition(this.components);
            this.header.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bunifuImageButton2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.panelMenu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnMenu)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.logo)).BeginInit();
            this.SuspendLayout();
            // 
            // bunifuElipse1
            // 
            this.bunifuElipse1.ElipseRadius = 10;
            this.bunifuElipse1.TargetControl = this;
            // 
            // bunifuDragControl1
            // 
            this.bunifuDragControl1.Fixed = true;
            this.bunifuDragControl1.Horizontal = true;
            this.bunifuDragControl1.TargetControl = this.header;
            this.bunifuDragControl1.Vertical = true;
            // 
            // header
            // 
            this.header.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(1)))), ((int)(((byte)(102)))), ((int)(((byte)(207)))));
            this.header.Controls.Add(this.bunifuImageButton2);
            this.header.Controls.Add(this.pictureBox2);
            this.header.Controls.Add(this.bunifuCustomLabel1);
            this.PanelAnimator.SetDecoration(this.header, BunifuAnimatorNS.DecorationType.None);
            this.LogoAnimator.SetDecoration(this.header, BunifuAnimatorNS.DecorationType.None);
            this.PanelAnimator2.SetDecoration(this.header, BunifuAnimatorNS.DecorationType.None);
            this.header.Dock = System.Windows.Forms.DockStyle.Top;
            this.header.Location = new System.Drawing.Point(0, 0);
            this.header.Name = "header";
            this.header.Size = new System.Drawing.Size(1305, 39);
            this.header.TabIndex = 11;
            this.header.Paint += new System.Windows.Forms.PaintEventHandler(this.header_Paint);
            // 
            // bunifuImageButton2
            // 
            this.bunifuImageButton2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(1)))), ((int)(((byte)(102)))), ((int)(((byte)(207)))));
            this.PanelAnimator.SetDecoration(this.bunifuImageButton2, BunifuAnimatorNS.DecorationType.None);
            this.LogoAnimator.SetDecoration(this.bunifuImageButton2, BunifuAnimatorNS.DecorationType.None);
            this.PanelAnimator2.SetDecoration(this.bunifuImageButton2, BunifuAnimatorNS.DecorationType.None);
            this.bunifuImageButton2.Image = global::SMS_.Properties.Resources.Delete_48px;
            this.bunifuImageButton2.ImageActive = null;
            this.bunifuImageButton2.Location = new System.Drawing.Point(1267, 6);
            this.bunifuImageButton2.Name = "bunifuImageButton2";
            this.bunifuImageButton2.Size = new System.Drawing.Size(30, 30);
            this.bunifuImageButton2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.bunifuImageButton2.TabIndex = 2;
            this.bunifuImageButton2.TabStop = false;
            this.bunifuImageButton2.Zoom = 10;
            this.bunifuImageButton2.Click += new System.EventHandler(this.bunifuImageButton2_Click);
            // 
            // pictureBox2
            // 
            this.PanelAnimator2.SetDecoration(this.pictureBox2, BunifuAnimatorNS.DecorationType.None);
            this.LogoAnimator.SetDecoration(this.pictureBox2, BunifuAnimatorNS.DecorationType.None);
            this.PanelAnimator.SetDecoration(this.pictureBox2, BunifuAnimatorNS.DecorationType.None);
            this.pictureBox2.Image = global::SMS_.Properties.Resources.Sent_48px_2;
            this.pictureBox2.Location = new System.Drawing.Point(16, 8);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(25, 25);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox2.TabIndex = 2;
            this.pictureBox2.TabStop = false;
            // 
            // bunifuCustomLabel1
            // 
            this.bunifuCustomLabel1.AutoSize = true;
            this.PanelAnimator2.SetDecoration(this.bunifuCustomLabel1, BunifuAnimatorNS.DecorationType.None);
            this.LogoAnimator.SetDecoration(this.bunifuCustomLabel1, BunifuAnimatorNS.DecorationType.None);
            this.PanelAnimator.SetDecoration(this.bunifuCustomLabel1, BunifuAnimatorNS.DecorationType.None);
            this.bunifuCustomLabel1.Font = new System.Drawing.Font("Century Gothic", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bunifuCustomLabel1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(178)))), ((int)(((byte)(216)))), ((int)(((byte)(255)))));
            this.bunifuCustomLabel1.Location = new System.Drawing.Point(45, 9);
            this.bunifuCustomLabel1.Name = "bunifuCustomLabel1";
            this.bunifuCustomLabel1.Size = new System.Drawing.Size(329, 22);
            this.bunifuCustomLabel1.TabIndex = 1;
            this.bunifuCustomLabel1.Text = "SMS+  -  Mass SMS and Email Sender";
            // 
            // panelMenu
            // 
            this.panelMenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(32)))), ((int)(((byte)(39)))));
            this.panelMenu.Controls.Add(this.btnSmsMng);
            this.panelMenu.Controls.Add(this.btnEmailMng);
            this.panelMenu.Controls.Add(this.bunifuFlatButton1);
            this.panelMenu.Controls.Add(this.btnMenu);
            this.panelMenu.Controls.Add(this.logo);
            this.panelMenu.Controls.Add(this.btnContactMng);
            this.panelMenu.Controls.Add(this.btnSetting);
            this.panelMenu.Controls.Add(this.btnSendMail);
            this.panelMenu.Controls.Add(this.btnCompanyMng);
            this.panelMenu.Controls.Add(this.btnSendSms);
            this.panelMenu.Controls.Add(this.btnSegmentMng);
            this.PanelAnimator.SetDecoration(this.panelMenu, BunifuAnimatorNS.DecorationType.None);
            this.LogoAnimator.SetDecoration(this.panelMenu, BunifuAnimatorNS.DecorationType.None);
            this.PanelAnimator2.SetDecoration(this.panelMenu, BunifuAnimatorNS.DecorationType.None);
            this.panelMenu.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelMenu.Location = new System.Drawing.Point(0, 39);
            this.panelMenu.Name = "panelMenu";
            this.panelMenu.Size = new System.Drawing.Size(278, 567);
            this.panelMenu.TabIndex = 12;
            // 
            // btnSmsMng
            // 
            this.btnSmsMng.Activecolor = System.Drawing.Color.FromArgb(((int)(((byte)(1)))), ((int)(((byte)(102)))), ((int)(((byte)(207)))));
            this.btnSmsMng.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.btnSmsMng.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(32)))), ((int)(((byte)(39)))));
            this.btnSmsMng.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnSmsMng.BorderRadius = 0;
            this.btnSmsMng.ButtonText = "              SMS Management";
            this.btnSmsMng.Cursor = System.Windows.Forms.Cursors.Hand;
            this.PanelAnimator2.SetDecoration(this.btnSmsMng, BunifuAnimatorNS.DecorationType.None);
            this.LogoAnimator.SetDecoration(this.btnSmsMng, BunifuAnimatorNS.DecorationType.None);
            this.PanelAnimator.SetDecoration(this.btnSmsMng, BunifuAnimatorNS.DecorationType.None);
            this.btnSmsMng.DisabledColor = System.Drawing.Color.Gray;
            this.btnSmsMng.Iconcolor = System.Drawing.Color.Transparent;
            this.btnSmsMng.Iconimage = global::SMS_.Properties.Resources.SMS_48px;
            this.btnSmsMng.Iconimage_right = null;
            this.btnSmsMng.Iconimage_right_Selected = null;
            this.btnSmsMng.Iconimage_Selected = null;
            this.btnSmsMng.IconMarginLeft = 0;
            this.btnSmsMng.IconMarginRight = 0;
            this.btnSmsMng.IconRightVisible = true;
            this.btnSmsMng.IconRightZoom = 0D;
            this.btnSmsMng.IconVisible = true;
            this.btnSmsMng.IconZoom = 60D;
            this.btnSmsMng.IsTab = true;
            this.btnSmsMng.Location = new System.Drawing.Point(0, 334);
            this.btnSmsMng.Name = "btnSmsMng";
            this.btnSmsMng.Normalcolor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(32)))), ((int)(((byte)(39)))));
            this.btnSmsMng.OnHovercolor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(32)))), ((int)(((byte)(39)))));
            this.btnSmsMng.OnHoverTextColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(186)))), ((int)(((byte)(146)))));
            this.btnSmsMng.selected = false;
            this.btnSmsMng.Size = new System.Drawing.Size(278, 48);
            this.btnSmsMng.TabIndex = 5;
            this.btnSmsMng.Tag = "Cn";
            this.btnSmsMng.Text = "              SMS Management";
            this.btnSmsMng.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSmsMng.Textcolor = System.Drawing.Color.Silver;
            this.btnSmsMng.TextFont = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSmsMng.Click += new System.EventHandler(this.btnSmsMng_Click);
            // 
            // btnEmailMng
            // 
            this.btnEmailMng.Activecolor = System.Drawing.Color.FromArgb(((int)(((byte)(1)))), ((int)(((byte)(102)))), ((int)(((byte)(207)))));
            this.btnEmailMng.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.btnEmailMng.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(32)))), ((int)(((byte)(39)))));
            this.btnEmailMng.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnEmailMng.BorderRadius = 0;
            this.btnEmailMng.ButtonText = "              Email Management";
            this.btnEmailMng.Cursor = System.Windows.Forms.Cursors.Hand;
            this.PanelAnimator2.SetDecoration(this.btnEmailMng, BunifuAnimatorNS.DecorationType.None);
            this.LogoAnimator.SetDecoration(this.btnEmailMng, BunifuAnimatorNS.DecorationType.None);
            this.PanelAnimator.SetDecoration(this.btnEmailMng, BunifuAnimatorNS.DecorationType.None);
            this.btnEmailMng.DisabledColor = System.Drawing.Color.Gray;
            this.btnEmailMng.Iconcolor = System.Drawing.Color.Transparent;
            this.btnEmailMng.Iconimage = global::SMS_.Properties.Resources.Email_48px;
            this.btnEmailMng.Iconimage_right = null;
            this.btnEmailMng.Iconimage_right_Selected = null;
            this.btnEmailMng.Iconimage_Selected = null;
            this.btnEmailMng.IconMarginLeft = 0;
            this.btnEmailMng.IconMarginRight = 0;
            this.btnEmailMng.IconRightVisible = true;
            this.btnEmailMng.IconRightZoom = 0D;
            this.btnEmailMng.IconVisible = true;
            this.btnEmailMng.IconZoom = 60D;
            this.btnEmailMng.IsTab = true;
            this.btnEmailMng.Location = new System.Drawing.Point(0, 388);
            this.btnEmailMng.Name = "btnEmailMng";
            this.btnEmailMng.Normalcolor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(32)))), ((int)(((byte)(39)))));
            this.btnEmailMng.OnHovercolor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(32)))), ((int)(((byte)(39)))));
            this.btnEmailMng.OnHoverTextColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(186)))), ((int)(((byte)(146)))));
            this.btnEmailMng.selected = false;
            this.btnEmailMng.Size = new System.Drawing.Size(278, 48);
            this.btnEmailMng.TabIndex = 6;
            this.btnEmailMng.Tag = "Cn";
            this.btnEmailMng.Text = "              Email Management";
            this.btnEmailMng.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnEmailMng.Textcolor = System.Drawing.Color.Silver;
            this.btnEmailMng.TextFont = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEmailMng.Click += new System.EventHandler(this.btnEmailMng_Click);
            // 
            // bunifuFlatButton1
            // 
            this.bunifuFlatButton1.Activecolor = System.Drawing.Color.FromArgb(((int)(((byte)(1)))), ((int)(((byte)(102)))), ((int)(((byte)(207)))));
            this.bunifuFlatButton1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.bunifuFlatButton1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(32)))), ((int)(((byte)(39)))));
            this.bunifuFlatButton1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.bunifuFlatButton1.BorderRadius = 0;
            this.bunifuFlatButton1.ButtonText = "              About";
            this.bunifuFlatButton1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.PanelAnimator2.SetDecoration(this.bunifuFlatButton1, BunifuAnimatorNS.DecorationType.None);
            this.LogoAnimator.SetDecoration(this.bunifuFlatButton1, BunifuAnimatorNS.DecorationType.None);
            this.PanelAnimator.SetDecoration(this.bunifuFlatButton1, BunifuAnimatorNS.DecorationType.None);
            this.bunifuFlatButton1.DisabledColor = System.Drawing.Color.Gray;
            this.bunifuFlatButton1.Iconcolor = System.Drawing.Color.Transparent;
            this.bunifuFlatButton1.Iconimage = global::SMS_.Properties.Resources.High_Importance_48px;
            this.bunifuFlatButton1.Iconimage_right = null;
            this.bunifuFlatButton1.Iconimage_right_Selected = null;
            this.bunifuFlatButton1.Iconimage_Selected = null;
            this.bunifuFlatButton1.IconMarginLeft = 0;
            this.bunifuFlatButton1.IconMarginRight = 0;
            this.bunifuFlatButton1.IconRightVisible = true;
            this.bunifuFlatButton1.IconRightZoom = 0D;
            this.bunifuFlatButton1.IconVisible = true;
            this.bunifuFlatButton1.IconZoom = 60D;
            this.bunifuFlatButton1.IsTab = true;
            this.bunifuFlatButton1.Location = new System.Drawing.Point(0, 496);
            this.bunifuFlatButton1.Name = "bunifuFlatButton1";
            this.bunifuFlatButton1.Normalcolor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(32)))), ((int)(((byte)(39)))));
            this.bunifuFlatButton1.OnHovercolor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(32)))), ((int)(((byte)(39)))));
            this.bunifuFlatButton1.OnHoverTextColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(186)))), ((int)(((byte)(146)))));
            this.bunifuFlatButton1.selected = false;
            this.bunifuFlatButton1.Size = new System.Drawing.Size(278, 48);
            this.bunifuFlatButton1.TabIndex = 11;
            this.bunifuFlatButton1.Tag = "Cn";
            this.bunifuFlatButton1.Text = "              About";
            this.bunifuFlatButton1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.bunifuFlatButton1.Textcolor = System.Drawing.Color.Silver;
            this.bunifuFlatButton1.TextFont = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bunifuFlatButton1.Click += new System.EventHandler(this.bunifuFlatButton1_Click);
            // 
            // btnMenu
            // 
            this.btnMenu.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnMenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(32)))), ((int)(((byte)(39)))));
            this.PanelAnimator.SetDecoration(this.btnMenu, BunifuAnimatorNS.DecorationType.None);
            this.LogoAnimator.SetDecoration(this.btnMenu, BunifuAnimatorNS.DecorationType.None);
            this.PanelAnimator2.SetDecoration(this.btnMenu, BunifuAnimatorNS.DecorationType.None);
            this.btnMenu.Image = global::SMS_.Properties.Resources.Menu_48px;
            this.btnMenu.ImageActive = null;
            this.btnMenu.Location = new System.Drawing.Point(235, 28);
            this.btnMenu.Name = "btnMenu";
            this.btnMenu.Size = new System.Drawing.Size(30, 30);
            this.btnMenu.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.btnMenu.TabIndex = 1;
            this.btnMenu.TabStop = false;
            this.btnMenu.Zoom = 10;
            this.btnMenu.Click += new System.EventHandler(this.btnMenu_Click);
            // 
            // logo
            // 
            this.PanelAnimator2.SetDecoration(this.logo, BunifuAnimatorNS.DecorationType.None);
            this.LogoAnimator.SetDecoration(this.logo, BunifuAnimatorNS.DecorationType.None);
            this.PanelAnimator.SetDecoration(this.logo, BunifuAnimatorNS.DecorationType.None);
            this.logo.Image = global::SMS_.Properties.Resources.SMS_;
            this.logo.Location = new System.Drawing.Point(12, 6);
            this.logo.Name = "logo";
            this.logo.Size = new System.Drawing.Size(208, 69);
            this.logo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.logo.TabIndex = 0;
            this.logo.TabStop = false;
            // 
            // btnContactMng
            // 
            this.btnContactMng.Activecolor = System.Drawing.Color.FromArgb(((int)(((byte)(1)))), ((int)(((byte)(102)))), ((int)(((byte)(207)))));
            this.btnContactMng.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.btnContactMng.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(32)))), ((int)(((byte)(39)))));
            this.btnContactMng.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnContactMng.BorderRadius = 0;
            this.btnContactMng.ButtonText = "              Contact Management";
            this.btnContactMng.Cursor = System.Windows.Forms.Cursors.Hand;
            this.PanelAnimator2.SetDecoration(this.btnContactMng, BunifuAnimatorNS.DecorationType.None);
            this.LogoAnimator.SetDecoration(this.btnContactMng, BunifuAnimatorNS.DecorationType.None);
            this.PanelAnimator.SetDecoration(this.btnContactMng, BunifuAnimatorNS.DecorationType.None);
            this.btnContactMng.DisabledColor = System.Drawing.Color.Gray;
            this.btnContactMng.Iconcolor = System.Drawing.Color.Transparent;
            this.btnContactMng.Iconimage = global::SMS_.Properties.Resources.User_48px_1;
            this.btnContactMng.Iconimage_right = null;
            this.btnContactMng.Iconimage_right_Selected = null;
            this.btnContactMng.Iconimage_Selected = null;
            this.btnContactMng.IconMarginLeft = 0;
            this.btnContactMng.IconMarginRight = 0;
            this.btnContactMng.IconRightVisible = true;
            this.btnContactMng.IconRightZoom = 0D;
            this.btnContactMng.IconVisible = true;
            this.btnContactMng.IconZoom = 60D;
            this.btnContactMng.IsTab = true;
            this.btnContactMng.Location = new System.Drawing.Point(0, 79);
            this.btnContactMng.Name = "btnContactMng";
            this.btnContactMng.Normalcolor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(32)))), ((int)(((byte)(39)))));
            this.btnContactMng.OnHovercolor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(32)))), ((int)(((byte)(39)))));
            this.btnContactMng.OnHoverTextColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(186)))), ((int)(((byte)(146)))));
            this.btnContactMng.selected = true;
            this.btnContactMng.Size = new System.Drawing.Size(278, 48);
            this.btnContactMng.TabIndex = 0;
            this.btnContactMng.Text = "              Contact Management";
            this.btnContactMng.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnContactMng.Textcolor = System.Drawing.Color.Silver;
            this.btnContactMng.TextFont = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnContactMng.Click += new System.EventHandler(this.btnContactMng_Click);
            // 
            // btnSetting
            // 
            this.btnSetting.Activecolor = System.Drawing.Color.FromArgb(((int)(((byte)(1)))), ((int)(((byte)(102)))), ((int)(((byte)(207)))));
            this.btnSetting.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.btnSetting.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(32)))), ((int)(((byte)(39)))));
            this.btnSetting.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnSetting.BorderRadius = 0;
            this.btnSetting.ButtonText = "              Setting";
            this.btnSetting.Cursor = System.Windows.Forms.Cursors.Hand;
            this.PanelAnimator2.SetDecoration(this.btnSetting, BunifuAnimatorNS.DecorationType.None);
            this.LogoAnimator.SetDecoration(this.btnSetting, BunifuAnimatorNS.DecorationType.None);
            this.PanelAnimator.SetDecoration(this.btnSetting, BunifuAnimatorNS.DecorationType.None);
            this.btnSetting.DisabledColor = System.Drawing.Color.Gray;
            this.btnSetting.Iconcolor = System.Drawing.Color.Transparent;
            this.btnSetting.Iconimage = global::SMS_.Properties.Resources.Settings_48px;
            this.btnSetting.Iconimage_right = null;
            this.btnSetting.Iconimage_right_Selected = null;
            this.btnSetting.Iconimage_Selected = null;
            this.btnSetting.IconMarginLeft = 0;
            this.btnSetting.IconMarginRight = 0;
            this.btnSetting.IconRightVisible = true;
            this.btnSetting.IconRightZoom = 0D;
            this.btnSetting.IconVisible = true;
            this.btnSetting.IconZoom = 60D;
            this.btnSetting.IsTab = true;
            this.btnSetting.Location = new System.Drawing.Point(0, 442);
            this.btnSetting.Name = "btnSetting";
            this.btnSetting.Normalcolor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(32)))), ((int)(((byte)(39)))));
            this.btnSetting.OnHovercolor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(32)))), ((int)(((byte)(39)))));
            this.btnSetting.OnHoverTextColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(186)))), ((int)(((byte)(146)))));
            this.btnSetting.selected = false;
            this.btnSetting.Size = new System.Drawing.Size(278, 48);
            this.btnSetting.TabIndex = 9;
            this.btnSetting.Tag = "Cn";
            this.btnSetting.Text = "              Setting";
            this.btnSetting.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSetting.Textcolor = System.Drawing.Color.Silver;
            this.btnSetting.TextFont = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSetting.Click += new System.EventHandler(this.btnSetting_Click);
            // 
            // btnSendMail
            // 
            this.btnSendMail.Activecolor = System.Drawing.Color.FromArgb(((int)(((byte)(1)))), ((int)(((byte)(102)))), ((int)(((byte)(207)))));
            this.btnSendMail.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.btnSendMail.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(32)))), ((int)(((byte)(39)))));
            this.btnSendMail.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnSendMail.BorderRadius = 0;
            this.btnSendMail.ButtonText = "              Send Email";
            this.btnSendMail.Cursor = System.Windows.Forms.Cursors.Hand;
            this.PanelAnimator2.SetDecoration(this.btnSendMail, BunifuAnimatorNS.DecorationType.None);
            this.LogoAnimator.SetDecoration(this.btnSendMail, BunifuAnimatorNS.DecorationType.None);
            this.PanelAnimator.SetDecoration(this.btnSendMail, BunifuAnimatorNS.DecorationType.None);
            this.btnSendMail.DisabledColor = System.Drawing.Color.Gray;
            this.btnSendMail.Iconcolor = System.Drawing.Color.Transparent;
            this.btnSendMail.Iconimage = global::SMS_.Properties.Resources.New_Message_48px;
            this.btnSendMail.Iconimage_right = null;
            this.btnSendMail.Iconimage_right_Selected = null;
            this.btnSendMail.Iconimage_Selected = null;
            this.btnSendMail.IconMarginLeft = 0;
            this.btnSendMail.IconMarginRight = 0;
            this.btnSendMail.IconRightVisible = true;
            this.btnSendMail.IconRightZoom = 0D;
            this.btnSendMail.IconVisible = true;
            this.btnSendMail.IconZoom = 60D;
            this.btnSendMail.IsTab = true;
            this.btnSendMail.Location = new System.Drawing.Point(0, 280);
            this.btnSendMail.Name = "btnSendMail";
            this.btnSendMail.Normalcolor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(32)))), ((int)(((byte)(39)))));
            this.btnSendMail.OnHovercolor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(32)))), ((int)(((byte)(39)))));
            this.btnSendMail.OnHoverTextColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(186)))), ((int)(((byte)(146)))));
            this.btnSendMail.selected = false;
            this.btnSendMail.Size = new System.Drawing.Size(278, 48);
            this.btnSendMail.TabIndex = 8;
            this.btnSendMail.Tag = "Cn";
            this.btnSendMail.Text = "              Send Email";
            this.btnSendMail.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSendMail.Textcolor = System.Drawing.Color.Silver;
            this.btnSendMail.TextFont = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSendMail.Click += new System.EventHandler(this.btnSendMail_Click);
            // 
            // btnCompanyMng
            // 
            this.btnCompanyMng.Activecolor = System.Drawing.Color.FromArgb(((int)(((byte)(1)))), ((int)(((byte)(102)))), ((int)(((byte)(207)))));
            this.btnCompanyMng.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.btnCompanyMng.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(32)))), ((int)(((byte)(39)))));
            this.btnCompanyMng.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnCompanyMng.BorderRadius = 0;
            this.btnCompanyMng.ButtonText = "              Company Management";
            this.btnCompanyMng.Cursor = System.Windows.Forms.Cursors.Hand;
            this.PanelAnimator2.SetDecoration(this.btnCompanyMng, BunifuAnimatorNS.DecorationType.None);
            this.LogoAnimator.SetDecoration(this.btnCompanyMng, BunifuAnimatorNS.DecorationType.None);
            this.PanelAnimator.SetDecoration(this.btnCompanyMng, BunifuAnimatorNS.DecorationType.None);
            this.btnCompanyMng.DisabledColor = System.Drawing.Color.Gray;
            this.btnCompanyMng.Iconcolor = System.Drawing.Color.Transparent;
            this.btnCompanyMng.Iconimage = global::SMS_.Properties.Resources.Link_Company_Parent_48px_1;
            this.btnCompanyMng.Iconimage_right = null;
            this.btnCompanyMng.Iconimage_right_Selected = null;
            this.btnCompanyMng.Iconimage_Selected = null;
            this.btnCompanyMng.IconMarginLeft = 0;
            this.btnCompanyMng.IconMarginRight = 0;
            this.btnCompanyMng.IconRightVisible = true;
            this.btnCompanyMng.IconRightZoom = 0D;
            this.btnCompanyMng.IconVisible = true;
            this.btnCompanyMng.IconZoom = 60D;
            this.btnCompanyMng.IsTab = true;
            this.btnCompanyMng.Location = new System.Drawing.Point(0, 177);
            this.btnCompanyMng.Name = "btnCompanyMng";
            this.btnCompanyMng.Normalcolor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(32)))), ((int)(((byte)(39)))));
            this.btnCompanyMng.OnHovercolor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(32)))), ((int)(((byte)(39)))));
            this.btnCompanyMng.OnHoverTextColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(186)))), ((int)(((byte)(146)))));
            this.btnCompanyMng.selected = false;
            this.btnCompanyMng.Size = new System.Drawing.Size(278, 48);
            this.btnCompanyMng.TabIndex = 4;
            this.btnCompanyMng.Tag = "Cn";
            this.btnCompanyMng.Text = "              Company Management";
            this.btnCompanyMng.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCompanyMng.Textcolor = System.Drawing.Color.Silver;
            this.btnCompanyMng.TextFont = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCompanyMng.Click += new System.EventHandler(this.btnCompanyMng_Click);
            // 
            // btnSendSms
            // 
            this.btnSendSms.Activecolor = System.Drawing.Color.FromArgb(((int)(((byte)(1)))), ((int)(((byte)(102)))), ((int)(((byte)(207)))));
            this.btnSendSms.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.btnSendSms.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(32)))), ((int)(((byte)(39)))));
            this.btnSendSms.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnSendSms.BorderRadius = 0;
            this.btnSendSms.ButtonText = "              Send SMS";
            this.btnSendSms.Cursor = System.Windows.Forms.Cursors.Hand;
            this.PanelAnimator2.SetDecoration(this.btnSendSms, BunifuAnimatorNS.DecorationType.None);
            this.LogoAnimator.SetDecoration(this.btnSendSms, BunifuAnimatorNS.DecorationType.None);
            this.PanelAnimator.SetDecoration(this.btnSendSms, BunifuAnimatorNS.DecorationType.None);
            this.btnSendSms.DisabledColor = System.Drawing.Color.Gray;
            this.btnSendSms.Iconcolor = System.Drawing.Color.Transparent;
            this.btnSendSms.Iconimage = global::SMS_.Properties.Resources.Topic_Moved_48px;
            this.btnSendSms.Iconimage_right = null;
            this.btnSendSms.Iconimage_right_Selected = null;
            this.btnSendSms.Iconimage_Selected = null;
            this.btnSendSms.IconMarginLeft = 0;
            this.btnSendSms.IconMarginRight = 0;
            this.btnSendSms.IconRightVisible = true;
            this.btnSendSms.IconRightZoom = 0D;
            this.btnSendSms.IconVisible = true;
            this.btnSendSms.IconZoom = 60D;
            this.btnSendSms.IsTab = true;
            this.btnSendSms.Location = new System.Drawing.Point(0, 231);
            this.btnSendSms.Name = "btnSendSms";
            this.btnSendSms.Normalcolor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(32)))), ((int)(((byte)(39)))));
            this.btnSendSms.OnHovercolor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(32)))), ((int)(((byte)(39)))));
            this.btnSendSms.OnHoverTextColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(186)))), ((int)(((byte)(146)))));
            this.btnSendSms.selected = false;
            this.btnSendSms.Size = new System.Drawing.Size(278, 48);
            this.btnSendSms.TabIndex = 7;
            this.btnSendSms.Tag = "Cn";
            this.btnSendSms.Text = "              Send SMS";
            this.btnSendSms.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSendSms.Textcolor = System.Drawing.Color.Silver;
            this.btnSendSms.TextFont = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSendSms.Click += new System.EventHandler(this.btnSendSms_Click);
            // 
            // btnSegmentMng
            // 
            this.btnSegmentMng.Activecolor = System.Drawing.Color.FromArgb(((int)(((byte)(1)))), ((int)(((byte)(102)))), ((int)(((byte)(207)))));
            this.btnSegmentMng.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.btnSegmentMng.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(32)))), ((int)(((byte)(39)))));
            this.btnSegmentMng.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnSegmentMng.BorderRadius = 0;
            this.btnSegmentMng.ButtonText = "              Segment Management";
            this.btnSegmentMng.Cursor = System.Windows.Forms.Cursors.Hand;
            this.PanelAnimator2.SetDecoration(this.btnSegmentMng, BunifuAnimatorNS.DecorationType.None);
            this.LogoAnimator.SetDecoration(this.btnSegmentMng, BunifuAnimatorNS.DecorationType.None);
            this.PanelAnimator.SetDecoration(this.btnSegmentMng, BunifuAnimatorNS.DecorationType.None);
            this.btnSegmentMng.DisabledColor = System.Drawing.Color.Gray;
            this.btnSegmentMng.Iconcolor = System.Drawing.Color.Transparent;
            this.btnSegmentMng.Iconimage = global::SMS_.Properties.Resources.User_Groups_48px;
            this.btnSegmentMng.Iconimage_right = null;
            this.btnSegmentMng.Iconimage_right_Selected = null;
            this.btnSegmentMng.Iconimage_Selected = null;
            this.btnSegmentMng.IconMarginLeft = 0;
            this.btnSegmentMng.IconMarginRight = 0;
            this.btnSegmentMng.IconRightVisible = true;
            this.btnSegmentMng.IconRightZoom = 0D;
            this.btnSegmentMng.IconVisible = true;
            this.btnSegmentMng.IconZoom = 60D;
            this.btnSegmentMng.IsTab = true;
            this.btnSegmentMng.Location = new System.Drawing.Point(0, 128);
            this.btnSegmentMng.Name = "btnSegmentMng";
            this.btnSegmentMng.Normalcolor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(32)))), ((int)(((byte)(39)))));
            this.btnSegmentMng.OnHovercolor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(32)))), ((int)(((byte)(39)))));
            this.btnSegmentMng.OnHoverTextColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(186)))), ((int)(((byte)(146)))));
            this.btnSegmentMng.selected = false;
            this.btnSegmentMng.Size = new System.Drawing.Size(278, 48);
            this.btnSegmentMng.TabIndex = 3;
            this.btnSegmentMng.Tag = "Cn";
            this.btnSegmentMng.Text = "              Segment Management";
            this.btnSegmentMng.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSegmentMng.Textcolor = System.Drawing.Color.Silver;
            this.btnSegmentMng.TextFont = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSegmentMng.Click += new System.EventHandler(this.btnSegmentMng_Click);
            // 
            // PanelAnimator
            // 
            this.PanelAnimator.AnimationType = BunifuAnimatorNS.AnimationType.Mosaic;
            this.PanelAnimator.Cursor = null;
            animation4.AnimateOnlyDifferences = true;
            animation4.BlindCoeff = ((System.Drawing.PointF)(resources.GetObject("animation4.BlindCoeff")));
            animation4.LeafCoeff = 0F;
            animation4.MaxTime = 1F;
            animation4.MinTime = 0F;
            animation4.MosaicCoeff = ((System.Drawing.PointF)(resources.GetObject("animation4.MosaicCoeff")));
            animation4.MosaicShift = ((System.Drawing.PointF)(resources.GetObject("animation4.MosaicShift")));
            animation4.MosaicSize = 20;
            animation4.Padding = new System.Windows.Forms.Padding(30);
            animation4.RotateCoeff = 0F;
            animation4.RotateLimit = 0F;
            animation4.ScaleCoeff = ((System.Drawing.PointF)(resources.GetObject("animation4.ScaleCoeff")));
            animation4.SlideCoeff = ((System.Drawing.PointF)(resources.GetObject("animation4.SlideCoeff")));
            animation4.TimeCoeff = 0F;
            animation4.TransparencyCoeff = 0F;
            this.PanelAnimator.DefaultAnimation = animation4;
            // 
            // MainPanel
            // 
            this.PanelAnimator.SetDecoration(this.MainPanel, BunifuAnimatorNS.DecorationType.None);
            this.LogoAnimator.SetDecoration(this.MainPanel, BunifuAnimatorNS.DecorationType.None);
            this.PanelAnimator2.SetDecoration(this.MainPanel, BunifuAnimatorNS.DecorationType.None);
            this.MainPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.MainPanel.Location = new System.Drawing.Point(278, 39);
            this.MainPanel.Name = "MainPanel";
            this.MainPanel.Size = new System.Drawing.Size(1027, 567);
            this.MainPanel.TabIndex = 13;
            this.MainPanel.Paint += new System.Windows.Forms.PaintEventHandler(this.MainPanel_Paint);
            // 
            // LogoAnimator
            // 
            this.LogoAnimator.AnimationType = BunifuAnimatorNS.AnimationType.ScaleAndRotate;
            this.LogoAnimator.Cursor = null;
            animation5.AnimateOnlyDifferences = true;
            animation5.BlindCoeff = ((System.Drawing.PointF)(resources.GetObject("animation5.BlindCoeff")));
            animation5.LeafCoeff = 0F;
            animation5.MaxTime = 1F;
            animation5.MinTime = 0F;
            animation5.MosaicCoeff = ((System.Drawing.PointF)(resources.GetObject("animation5.MosaicCoeff")));
            animation5.MosaicShift = ((System.Drawing.PointF)(resources.GetObject("animation5.MosaicShift")));
            animation5.MosaicSize = 0;
            animation5.Padding = new System.Windows.Forms.Padding(30);
            animation5.RotateCoeff = 0.5F;
            animation5.RotateLimit = 0.2F;
            animation5.ScaleCoeff = ((System.Drawing.PointF)(resources.GetObject("animation5.ScaleCoeff")));
            animation5.SlideCoeff = ((System.Drawing.PointF)(resources.GetObject("animation5.SlideCoeff")));
            animation5.TimeCoeff = 0F;
            animation5.TransparencyCoeff = 0F;
            this.LogoAnimator.DefaultAnimation = animation5;
            // 
            // PanelAnimator2
            // 
            this.PanelAnimator2.AnimationType = BunifuAnimatorNS.AnimationType.HorizSlide;
            this.PanelAnimator2.Cursor = null;
            animation6.AnimateOnlyDifferences = true;
            animation6.BlindCoeff = ((System.Drawing.PointF)(resources.GetObject("animation6.BlindCoeff")));
            animation6.LeafCoeff = 0F;
            animation6.MaxTime = 1F;
            animation6.MinTime = 0F;
            animation6.MosaicCoeff = ((System.Drawing.PointF)(resources.GetObject("animation6.MosaicCoeff")));
            animation6.MosaicShift = ((System.Drawing.PointF)(resources.GetObject("animation6.MosaicShift")));
            animation6.MosaicSize = 0;
            animation6.Padding = new System.Windows.Forms.Padding(0);
            animation6.RotateCoeff = 0F;
            animation6.RotateLimit = 0F;
            animation6.ScaleCoeff = ((System.Drawing.PointF)(resources.GetObject("animation6.ScaleCoeff")));
            animation6.SlideCoeff = ((System.Drawing.PointF)(resources.GetObject("animation6.SlideCoeff")));
            animation6.TimeCoeff = 0F;
            animation6.TransparencyCoeff = 0F;
            this.PanelAnimator2.DefaultAnimation = animation6;
            // 
            // frmMenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(49)))), ((int)(((byte)(61)))));
            this.ClientSize = new System.Drawing.Size(1305, 606);
            this.Controls.Add(this.MainPanel);
            this.Controls.Add(this.panelMenu);
            this.Controls.Add(this.header);
            this.LogoAnimator.SetDecoration(this, BunifuAnimatorNS.DecorationType.None);
            this.PanelAnimator.SetDecoration(this, BunifuAnimatorNS.DecorationType.None);
            this.PanelAnimator2.SetDecoration(this, BunifuAnimatorNS.DecorationType.None);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmMenu";
            this.Opacity = 0.97D;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SMS+";
            this.header.ResumeLayout(false);
            this.header.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bunifuImageButton2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.panelMenu.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.btnMenu)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.logo)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private ns1.BunifuElipse bunifuElipse1;
        private ns1.BunifuFlatButton btnContactMng;
        private ns1.BunifuFlatButton btnSegmentMng;
        private ns1.BunifuFlatButton btnSetting;
        private ns1.BunifuFlatButton btnSendMail;
        private ns1.BunifuFlatButton btnSendSms;
        private ns1.BunifuFlatButton btnEmailMng;
        private ns1.BunifuFlatButton btnSmsMng;
        private ns1.BunifuFlatButton btnCompanyMng;
        private ns1.BunifuDragControl bunifuDragControl1;
        private System.Windows.Forms.Panel header;
        private ns1.BunifuCustomLabel bunifuCustomLabel1;
        private System.Windows.Forms.PictureBox pictureBox2;
        private ns1.BunifuImageButton bunifuImageButton2;
        public System.Windows.Forms.Panel MainPanel;
        private ns1.BunifuFlatButton bunifuFlatButton1;
        public System.Windows.Forms.Panel panelMenu;
        public ns1.BunifuImageButton btnMenu;
        public System.Windows.Forms.PictureBox logo;
        public BunifuAnimatorNS.BunifuTransition LogoAnimator;
        public BunifuAnimatorNS.BunifuTransition PanelAnimator;
        public BunifuAnimatorNS.BunifuTransition PanelAnimator2;
    }
}