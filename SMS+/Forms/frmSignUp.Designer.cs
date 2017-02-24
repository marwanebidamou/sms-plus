namespace SMS_.Forms
{
    partial class frmSignUp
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmSignUp));
            this.bunifuElipse1 = new ns1.BunifuElipse(this.components);
            this.SlideA = new System.Windows.Forms.Panel();
            this.bunifuCustomLabel5 = new ns1.BunifuCustomLabel();
            this.txtRPassword = new ns1.BunifuMetroTextbox();
            this.btnSignUp = new ns1.BunifuThinButton2();
            this.bunifuCustomLabel6 = new ns1.BunifuCustomLabel();
            this.txtPassword = new ns1.BunifuMetroTextbox();
            this.bunifuCustomLabel4 = new ns1.BunifuCustomLabel();
            this.txtUsername = new ns1.BunifuMetroTextbox();
            this.bunifuCustomLabel3 = new ns1.BunifuCustomLabel();
            this.txtLName = new ns1.BunifuMetroTextbox();
            this.bunifuCustomLabel2 = new ns1.BunifuCustomLabel();
            this.txtFName = new ns1.BunifuMetroTextbox();
            this.bunifuCustomLabel1 = new ns1.BunifuCustomLabel();
            this.SlideB = new System.Windows.Forms.Panel();
            this.btnSignIn = new ns1.BunifuThinButton2();
            this.bunifuCustomLabel8 = new ns1.BunifuCustomLabel();
            this.txtPassword2 = new ns1.BunifuMetroTextbox();
            this.bunifuCustomLabel9 = new ns1.BunifuCustomLabel();
            this.txtUsername2 = new ns1.BunifuMetroTextbox();
            this.bunifuCustomLabel12 = new ns1.BunifuCustomLabel();
            this.animator = new BunifuAnimatorNS.BunifuTransition(this.components);
            this.bunifuSeparator1 = new ns1.BunifuSeparator();
            this.bunifuSeparator2 = new ns1.BunifuSeparator();
            this.bunifuCustomLabel7 = new ns1.BunifuCustomLabel();
            this.btnClose = new ns1.BunifuImageButton();
            this.btnToSignIn = new ns1.BunifuThinButton2();
            this.btnToSignUp = new ns1.BunifuThinButton2();
            this.bunifuDragControl1 = new ns1.BunifuDragControl(this.components);
            this.SlideA.SuspendLayout();
            this.SlideB.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnClose)).BeginInit();
            this.SuspendLayout();
            // 
            // bunifuElipse1
            // 
            this.bunifuElipse1.ElipseRadius = 10;
            this.bunifuElipse1.TargetControl = this;
            // 
            // SlideA
            // 
            this.SlideA.Controls.Add(this.bunifuCustomLabel5);
            this.SlideA.Controls.Add(this.txtRPassword);
            this.SlideA.Controls.Add(this.btnSignUp);
            this.SlideA.Controls.Add(this.bunifuCustomLabel6);
            this.SlideA.Controls.Add(this.txtPassword);
            this.SlideA.Controls.Add(this.bunifuCustomLabel4);
            this.SlideA.Controls.Add(this.txtUsername);
            this.SlideA.Controls.Add(this.bunifuCustomLabel3);
            this.SlideA.Controls.Add(this.txtLName);
            this.SlideA.Controls.Add(this.bunifuCustomLabel2);
            this.SlideA.Controls.Add(this.txtFName);
            this.SlideA.Controls.Add(this.bunifuCustomLabel1);
            this.animator.SetDecoration(this.SlideA, BunifuAnimatorNS.DecorationType.None);
            this.SlideA.ForeColor = System.Drawing.Color.DarkGray;
            this.SlideA.Location = new System.Drawing.Point(55, 102);
            this.SlideA.Name = "SlideA";
            this.SlideA.Size = new System.Drawing.Size(453, 462);
            this.SlideA.TabIndex = 4;
            this.SlideA.Paint += new System.Windows.Forms.PaintEventHandler(this.SlideA_Paint);
            // 
            // bunifuCustomLabel5
            // 
            this.bunifuCustomLabel5.AutoSize = true;
            this.animator.SetDecoration(this.bunifuCustomLabel5, BunifuAnimatorNS.DecorationType.None);
            this.bunifuCustomLabel5.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bunifuCustomLabel5.ForeColor = System.Drawing.Color.DarkGray;
            this.bunifuCustomLabel5.Location = new System.Drawing.Point(33, 303);
            this.bunifuCustomLabel5.Name = "bunifuCustomLabel5";
            this.bunifuCustomLabel5.Size = new System.Drawing.Size(125, 17);
            this.bunifuCustomLabel5.TabIndex = 10;
            this.bunifuCustomLabel5.Text = "Confirm Password";
            // 
            // txtRPassword
            // 
            this.txtRPassword.BorderColorFocused = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(177)))), ((int)(((byte)(136)))));
            this.txtRPassword.BorderColorIdle = System.Drawing.Color.DarkGray;
            this.txtRPassword.BorderColorMouseHover = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(177)))), ((int)(((byte)(136)))));
            this.txtRPassword.BorderThickness = 2;
            this.txtRPassword.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.animator.SetDecoration(this.txtRPassword, BunifuAnimatorNS.DecorationType.None);
            this.txtRPassword.Font = new System.Drawing.Font("Century Gothic", 9.75F);
            this.txtRPassword.ForeColor = System.Drawing.Color.Silver;
            this.txtRPassword.isPassword = true;
            this.txtRPassword.Location = new System.Drawing.Point(36, 324);
            this.txtRPassword.Margin = new System.Windows.Forms.Padding(4);
            this.txtRPassword.Name = "txtRPassword";
            this.txtRPassword.Size = new System.Drawing.Size(387, 44);
            this.txtRPassword.TabIndex = 9;
            this.txtRPassword.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            // 
            // btnSignUp
            // 
            this.btnSignUp.ActiveBorderThickness = 1;
            this.btnSignUp.ActiveCornerRadius = 1;
            this.btnSignUp.ActiveFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(186)))), ((int)(((byte)(146)))));
            this.btnSignUp.ActiveForecolor = System.Drawing.Color.White;
            this.btnSignUp.ActiveLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(186)))), ((int)(((byte)(146)))));
            this.btnSignUp.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(49)))), ((int)(((byte)(61)))));
            this.btnSignUp.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnSignUp.BackgroundImage")));
            this.btnSignUp.ButtonText = "Sign Up";
            this.btnSignUp.Cursor = System.Windows.Forms.Cursors.Hand;
            this.animator.SetDecoration(this.btnSignUp, BunifuAnimatorNS.DecorationType.None);
            this.btnSignUp.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSignUp.ForeColor = System.Drawing.Color.SeaGreen;
            this.btnSignUp.IdleBorderThickness = 1;
            this.btnSignUp.IdleCornerRadius = 1;
            this.btnSignUp.IdleFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(177)))), ((int)(((byte)(136)))));
            this.btnSignUp.IdleForecolor = System.Drawing.Color.White;
            this.btnSignUp.IdleLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(177)))), ((int)(((byte)(136)))));
            this.btnSignUp.Location = new System.Drawing.Point(45, 398);
            this.btnSignUp.Margin = new System.Windows.Forms.Padding(5);
            this.btnSignUp.Name = "btnSignUp";
            this.btnSignUp.Size = new System.Drawing.Size(365, 59);
            this.btnSignUp.TabIndex = 3;
            this.btnSignUp.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnSignUp.Click += new System.EventHandler(this.btnSignUp_Click);
            // 
            // bunifuCustomLabel6
            // 
            this.bunifuCustomLabel6.AutoSize = true;
            this.animator.SetDecoration(this.bunifuCustomLabel6, BunifuAnimatorNS.DecorationType.None);
            this.bunifuCustomLabel6.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bunifuCustomLabel6.ForeColor = System.Drawing.Color.DarkGray;
            this.bunifuCustomLabel6.Location = new System.Drawing.Point(33, 225);
            this.bunifuCustomLabel6.Name = "bunifuCustomLabel6";
            this.bunifuCustomLabel6.Size = new System.Drawing.Size(69, 17);
            this.bunifuCustomLabel6.TabIndex = 8;
            this.bunifuCustomLabel6.Text = "Password";
            // 
            // txtPassword
            // 
            this.txtPassword.BorderColorFocused = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(177)))), ((int)(((byte)(136)))));
            this.txtPassword.BorderColorIdle = System.Drawing.Color.DarkGray;
            this.txtPassword.BorderColorMouseHover = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(177)))), ((int)(((byte)(136)))));
            this.txtPassword.BorderThickness = 2;
            this.txtPassword.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.animator.SetDecoration(this.txtPassword, BunifuAnimatorNS.DecorationType.None);
            this.txtPassword.Font = new System.Drawing.Font("Century Gothic", 9.75F);
            this.txtPassword.ForeColor = System.Drawing.Color.Silver;
            this.txtPassword.isPassword = true;
            this.txtPassword.Location = new System.Drawing.Point(36, 246);
            this.txtPassword.Margin = new System.Windows.Forms.Padding(4);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(387, 44);
            this.txtPassword.TabIndex = 7;
            this.txtPassword.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            // 
            // bunifuCustomLabel4
            // 
            this.bunifuCustomLabel4.AutoSize = true;
            this.animator.SetDecoration(this.bunifuCustomLabel4, BunifuAnimatorNS.DecorationType.None);
            this.bunifuCustomLabel4.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bunifuCustomLabel4.ForeColor = System.Drawing.Color.DarkGray;
            this.bunifuCustomLabel4.Location = new System.Drawing.Point(33, 148);
            this.bunifuCustomLabel4.Name = "bunifuCustomLabel4";
            this.bunifuCustomLabel4.Size = new System.Drawing.Size(71, 17);
            this.bunifuCustomLabel4.TabIndex = 6;
            this.bunifuCustomLabel4.Text = "Username";
            // 
            // txtUsername
            // 
            this.txtUsername.BorderColorFocused = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(177)))), ((int)(((byte)(136)))));
            this.txtUsername.BorderColorIdle = System.Drawing.Color.DarkGray;
            this.txtUsername.BorderColorMouseHover = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(177)))), ((int)(((byte)(136)))));
            this.txtUsername.BorderThickness = 2;
            this.txtUsername.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.animator.SetDecoration(this.txtUsername, BunifuAnimatorNS.DecorationType.None);
            this.txtUsername.Font = new System.Drawing.Font("Century Gothic", 9.75F);
            this.txtUsername.ForeColor = System.Drawing.Color.Silver;
            this.txtUsername.isPassword = false;
            this.txtUsername.Location = new System.Drawing.Point(36, 169);
            this.txtUsername.Margin = new System.Windows.Forms.Padding(4);
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.Size = new System.Drawing.Size(387, 44);
            this.txtUsername.TabIndex = 5;
            this.txtUsername.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            // 
            // bunifuCustomLabel3
            // 
            this.bunifuCustomLabel3.AutoSize = true;
            this.animator.SetDecoration(this.bunifuCustomLabel3, BunifuAnimatorNS.DecorationType.None);
            this.bunifuCustomLabel3.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bunifuCustomLabel3.ForeColor = System.Drawing.Color.DarkGray;
            this.bunifuCustomLabel3.Location = new System.Drawing.Point(237, 71);
            this.bunifuCustomLabel3.Name = "bunifuCustomLabel3";
            this.bunifuCustomLabel3.Size = new System.Drawing.Size(77, 17);
            this.bunifuCustomLabel3.TabIndex = 4;
            this.bunifuCustomLabel3.Text = "Last Name";
            // 
            // txtLName
            // 
            this.txtLName.BorderColorFocused = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(177)))), ((int)(((byte)(136)))));
            this.txtLName.BorderColorIdle = System.Drawing.Color.DarkGray;
            this.txtLName.BorderColorMouseHover = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(177)))), ((int)(((byte)(136)))));
            this.txtLName.BorderThickness = 2;
            this.txtLName.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.animator.SetDecoration(this.txtLName, BunifuAnimatorNS.DecorationType.None);
            this.txtLName.Font = new System.Drawing.Font("Century Gothic", 9.75F);
            this.txtLName.ForeColor = System.Drawing.Color.Silver;
            this.txtLName.isPassword = false;
            this.txtLName.Location = new System.Drawing.Point(240, 92);
            this.txtLName.Margin = new System.Windows.Forms.Padding(4);
            this.txtLName.Name = "txtLName";
            this.txtLName.Size = new System.Drawing.Size(183, 44);
            this.txtLName.TabIndex = 3;
            this.txtLName.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            // 
            // bunifuCustomLabel2
            // 
            this.bunifuCustomLabel2.AutoSize = true;
            this.animator.SetDecoration(this.bunifuCustomLabel2, BunifuAnimatorNS.DecorationType.None);
            this.bunifuCustomLabel2.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bunifuCustomLabel2.ForeColor = System.Drawing.Color.DarkGray;
            this.bunifuCustomLabel2.Location = new System.Drawing.Point(33, 71);
            this.bunifuCustomLabel2.Name = "bunifuCustomLabel2";
            this.bunifuCustomLabel2.Size = new System.Drawing.Size(75, 17);
            this.bunifuCustomLabel2.TabIndex = 2;
            this.bunifuCustomLabel2.Text = "First Name";
            // 
            // txtFName
            // 
            this.txtFName.BorderColorFocused = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(177)))), ((int)(((byte)(136)))));
            this.txtFName.BorderColorIdle = System.Drawing.Color.DarkGray;
            this.txtFName.BorderColorMouseHover = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(177)))), ((int)(((byte)(136)))));
            this.txtFName.BorderThickness = 2;
            this.txtFName.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.animator.SetDecoration(this.txtFName, BunifuAnimatorNS.DecorationType.None);
            this.txtFName.Font = new System.Drawing.Font("Century Gothic", 9.75F);
            this.txtFName.ForeColor = System.Drawing.Color.Silver;
            this.txtFName.isPassword = false;
            this.txtFName.Location = new System.Drawing.Point(36, 92);
            this.txtFName.Margin = new System.Windows.Forms.Padding(4);
            this.txtFName.Name = "txtFName";
            this.txtFName.Size = new System.Drawing.Size(183, 44);
            this.txtFName.TabIndex = 1;
            this.txtFName.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            // 
            // bunifuCustomLabel1
            // 
            this.bunifuCustomLabel1.AutoSize = true;
            this.animator.SetDecoration(this.bunifuCustomLabel1, BunifuAnimatorNS.DecorationType.None);
            this.bunifuCustomLabel1.Font = new System.Drawing.Font("Century Gothic", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bunifuCustomLabel1.ForeColor = System.Drawing.Color.Gainsboro;
            this.bunifuCustomLabel1.Location = new System.Drawing.Point(116, 19);
            this.bunifuCustomLabel1.Name = "bunifuCustomLabel1";
            this.bunifuCustomLabel1.Size = new System.Drawing.Size(220, 33);
            this.bunifuCustomLabel1.TabIndex = 0;
            this.bunifuCustomLabel1.Text = "Sign Up For Free";
            // 
            // SlideB
            // 
            this.SlideB.Controls.Add(this.btnSignIn);
            this.SlideB.Controls.Add(this.bunifuCustomLabel8);
            this.SlideB.Controls.Add(this.txtPassword2);
            this.SlideB.Controls.Add(this.bunifuCustomLabel9);
            this.SlideB.Controls.Add(this.txtUsername2);
            this.SlideB.Controls.Add(this.bunifuCustomLabel12);
            this.animator.SetDecoration(this.SlideB, BunifuAnimatorNS.DecorationType.None);
            this.SlideB.ForeColor = System.Drawing.Color.DarkGray;
            this.SlideB.Location = new System.Drawing.Point(596, 102);
            this.SlideB.Name = "SlideB";
            this.SlideB.Size = new System.Drawing.Size(453, 462);
            this.SlideB.TabIndex = 11;
            // 
            // btnSignIn
            // 
            this.btnSignIn.ActiveBorderThickness = 1;
            this.btnSignIn.ActiveCornerRadius = 1;
            this.btnSignIn.ActiveFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(186)))), ((int)(((byte)(146)))));
            this.btnSignIn.ActiveForecolor = System.Drawing.Color.White;
            this.btnSignIn.ActiveLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(186)))), ((int)(((byte)(146)))));
            this.btnSignIn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(49)))), ((int)(((byte)(61)))));
            this.btnSignIn.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnSignIn.BackgroundImage")));
            this.btnSignIn.ButtonText = "Sign In";
            this.btnSignIn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.animator.SetDecoration(this.btnSignIn, BunifuAnimatorNS.DecorationType.None);
            this.btnSignIn.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSignIn.ForeColor = System.Drawing.Color.SeaGreen;
            this.btnSignIn.IdleBorderThickness = 1;
            this.btnSignIn.IdleCornerRadius = 1;
            this.btnSignIn.IdleFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(177)))), ((int)(((byte)(136)))));
            this.btnSignIn.IdleForecolor = System.Drawing.Color.White;
            this.btnSignIn.IdleLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(177)))), ((int)(((byte)(136)))));
            this.btnSignIn.Location = new System.Drawing.Point(45, 398);
            this.btnSignIn.Margin = new System.Windows.Forms.Padding(5);
            this.btnSignIn.Name = "btnSignIn";
            this.btnSignIn.Size = new System.Drawing.Size(365, 59);
            this.btnSignIn.TabIndex = 3;
            this.btnSignIn.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnSignIn.Click += new System.EventHandler(this.btnSignIn_Click);
            // 
            // bunifuCustomLabel8
            // 
            this.bunifuCustomLabel8.AutoSize = true;
            this.animator.SetDecoration(this.bunifuCustomLabel8, BunifuAnimatorNS.DecorationType.None);
            this.bunifuCustomLabel8.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bunifuCustomLabel8.ForeColor = System.Drawing.Color.DarkGray;
            this.bunifuCustomLabel8.Location = new System.Drawing.Point(33, 249);
            this.bunifuCustomLabel8.Name = "bunifuCustomLabel8";
            this.bunifuCustomLabel8.Size = new System.Drawing.Size(69, 17);
            this.bunifuCustomLabel8.TabIndex = 8;
            this.bunifuCustomLabel8.Text = "Password";
            // 
            // txtPassword2
            // 
            this.txtPassword2.BorderColorFocused = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(177)))), ((int)(((byte)(136)))));
            this.txtPassword2.BorderColorIdle = System.Drawing.Color.DarkGray;
            this.txtPassword2.BorderColorMouseHover = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(177)))), ((int)(((byte)(136)))));
            this.txtPassword2.BorderThickness = 2;
            this.txtPassword2.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.animator.SetDecoration(this.txtPassword2, BunifuAnimatorNS.DecorationType.None);
            this.txtPassword2.Font = new System.Drawing.Font("Century Gothic", 9.75F);
            this.txtPassword2.ForeColor = System.Drawing.Color.Silver;
            this.txtPassword2.isPassword = true;
            this.txtPassword2.Location = new System.Drawing.Point(36, 270);
            this.txtPassword2.Margin = new System.Windows.Forms.Padding(4);
            this.txtPassword2.Name = "txtPassword2";
            this.txtPassword2.Size = new System.Drawing.Size(387, 44);
            this.txtPassword2.TabIndex = 7;
            this.txtPassword2.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            // 
            // bunifuCustomLabel9
            // 
            this.bunifuCustomLabel9.AutoSize = true;
            this.animator.SetDecoration(this.bunifuCustomLabel9, BunifuAnimatorNS.DecorationType.None);
            this.bunifuCustomLabel9.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bunifuCustomLabel9.ForeColor = System.Drawing.Color.DarkGray;
            this.bunifuCustomLabel9.Location = new System.Drawing.Point(33, 121);
            this.bunifuCustomLabel9.Name = "bunifuCustomLabel9";
            this.bunifuCustomLabel9.Size = new System.Drawing.Size(71, 17);
            this.bunifuCustomLabel9.TabIndex = 6;
            this.bunifuCustomLabel9.Text = "Username";
            // 
            // txtUsername2
            // 
            this.txtUsername2.BorderColorFocused = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(177)))), ((int)(((byte)(136)))));
            this.txtUsername2.BorderColorIdle = System.Drawing.Color.DarkGray;
            this.txtUsername2.BorderColorMouseHover = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(177)))), ((int)(((byte)(136)))));
            this.txtUsername2.BorderThickness = 2;
            this.txtUsername2.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.animator.SetDecoration(this.txtUsername2, BunifuAnimatorNS.DecorationType.None);
            this.txtUsername2.Font = new System.Drawing.Font("Century Gothic", 9.75F);
            this.txtUsername2.ForeColor = System.Drawing.Color.Silver;
            this.txtUsername2.isPassword = false;
            this.txtUsername2.Location = new System.Drawing.Point(36, 142);
            this.txtUsername2.Margin = new System.Windows.Forms.Padding(4);
            this.txtUsername2.Name = "txtUsername2";
            this.txtUsername2.Size = new System.Drawing.Size(387, 44);
            this.txtUsername2.TabIndex = 5;
            this.txtUsername2.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            // 
            // bunifuCustomLabel12
            // 
            this.bunifuCustomLabel12.AutoSize = true;
            this.animator.SetDecoration(this.bunifuCustomLabel12, BunifuAnimatorNS.DecorationType.None);
            this.bunifuCustomLabel12.Font = new System.Drawing.Font("Century Gothic", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bunifuCustomLabel12.ForeColor = System.Drawing.Color.Gainsboro;
            this.bunifuCustomLabel12.Location = new System.Drawing.Point(194, 49);
            this.bunifuCustomLabel12.Name = "bunifuCustomLabel12";
            this.bunifuCustomLabel12.Size = new System.Drawing.Size(97, 33);
            this.bunifuCustomLabel12.TabIndex = 0;
            this.bunifuCustomLabel12.Text = "Sign In";
            // 
            // animator
            // 
            this.animator.AnimationType = BunifuAnimatorNS.AnimationType.VertSlide;
            this.animator.Cursor = null;
            animation4.AnimateOnlyDifferences = true;
            animation4.BlindCoeff = ((System.Drawing.PointF)(resources.GetObject("animation4.BlindCoeff")));
            animation4.LeafCoeff = 0F;
            animation4.MaxTime = 1F;
            animation4.MinTime = 0F;
            animation4.MosaicCoeff = ((System.Drawing.PointF)(resources.GetObject("animation4.MosaicCoeff")));
            animation4.MosaicShift = ((System.Drawing.PointF)(resources.GetObject("animation4.MosaicShift")));
            animation4.MosaicSize = 0;
            animation4.Padding = new System.Windows.Forms.Padding(0);
            animation4.RotateCoeff = 0F;
            animation4.RotateLimit = 0F;
            animation4.ScaleCoeff = ((System.Drawing.PointF)(resources.GetObject("animation4.ScaleCoeff")));
            animation4.SlideCoeff = ((System.Drawing.PointF)(resources.GetObject("animation4.SlideCoeff")));
            animation4.TimeCoeff = 0F;
            animation4.TransparencyCoeff = 0F;
            this.animator.DefaultAnimation = animation4;
            // 
            // bunifuSeparator1
            // 
            this.bunifuSeparator1.BackColor = System.Drawing.Color.Transparent;
            this.animator.SetDecoration(this.bunifuSeparator1, BunifuAnimatorNS.DecorationType.None);
            this.bunifuSeparator1.LineColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(186)))), ((int)(((byte)(146)))));
            this.bunifuSeparator1.LineThickness = 5;
            this.bunifuSeparator1.Location = new System.Drawing.Point(114, 82);
            this.bunifuSeparator1.Name = "bunifuSeparator1";
            this.bunifuSeparator1.Size = new System.Drawing.Size(165, 5);
            this.bunifuSeparator1.TabIndex = 12;
            this.bunifuSeparator1.Transparency = 255;
            this.bunifuSeparator1.Vertical = false;
            // 
            // bunifuSeparator2
            // 
            this.bunifuSeparator2.BackColor = System.Drawing.Color.Transparent;
            this.animator.SetDecoration(this.bunifuSeparator2, BunifuAnimatorNS.DecorationType.None);
            this.bunifuSeparator2.LineColor = System.Drawing.Color.FromArgb(((int)(((byte)(105)))), ((int)(((byte)(105)))), ((int)(((byte)(105)))));
            this.bunifuSeparator2.LineThickness = 1;
            this.bunifuSeparator2.Location = new System.Drawing.Point(-1, 595);
            this.bunifuSeparator2.Name = "bunifuSeparator2";
            this.bunifuSeparator2.Size = new System.Drawing.Size(569, 35);
            this.bunifuSeparator2.TabIndex = 16;
            this.bunifuSeparator2.Transparency = 255;
            this.bunifuSeparator2.Vertical = false;
            // 
            // bunifuCustomLabel7
            // 
            this.bunifuCustomLabel7.AutoSize = true;
            this.animator.SetDecoration(this.bunifuCustomLabel7, BunifuAnimatorNS.DecorationType.None);
            this.bunifuCustomLabel7.Font = new System.Drawing.Font("Century Gothic", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bunifuCustomLabel7.ForeColor = System.Drawing.SystemColors.ActiveBorder;
            this.bunifuCustomLabel7.Location = new System.Drawing.Point(351, 615);
            this.bunifuCustomLabel7.Name = "bunifuCustomLabel7";
            this.bunifuCustomLabel7.Size = new System.Drawing.Size(212, 20);
            this.bunifuCustomLabel7.TabIndex = 17;
            this.bunifuCustomLabel7.Text = "© 2017 Marwane BIDAMOU";
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(49)))), ((int)(((byte)(70)))));
            this.animator.SetDecoration(this.btnClose, BunifuAnimatorNS.DecorationType.None);
            this.btnClose.Image = global::SMS_.Properties.Resources.Delete_24px_2;
            this.btnClose.ImageActive = null;
            this.btnClose.Location = new System.Drawing.Point(520, 12);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(36, 28);
            this.btnClose.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.btnClose.TabIndex = 18;
            this.btnClose.TabStop = false;
            this.btnClose.Zoom = 10;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnToSignIn
            // 
            this.btnToSignIn.ActiveBorderThickness = 1;
            this.btnToSignIn.ActiveCornerRadius = 1;
            this.btnToSignIn.ActiveFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(81)))), ((int)(((byte)(89)))));
            this.btnToSignIn.ActiveForecolor = System.Drawing.Color.White;
            this.btnToSignIn.ActiveLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(81)))), ((int)(((byte)(89)))));
            this.btnToSignIn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(49)))), ((int)(((byte)(61)))));
            this.btnToSignIn.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnToSignIn.BackgroundImage")));
            this.btnToSignIn.ButtonText = "Sign In";
            this.btnToSignIn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.animator.SetDecoration(this.btnToSignIn, BunifuAnimatorNS.DecorationType.None);
            this.btnToSignIn.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnToSignIn.ForeColor = System.Drawing.Color.White;
            this.btnToSignIn.IdleBorderThickness = 1;
            this.btnToSignIn.IdleCornerRadius = 1;
            this.btnToSignIn.IdleFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(49)))), ((int)(((byte)(60)))));
            this.btnToSignIn.IdleForecolor = System.Drawing.Color.White;
            this.btnToSignIn.IdleLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(49)))), ((int)(((byte)(60)))));
            this.btnToSignIn.Location = new System.Drawing.Point(284, 28);
            this.btnToSignIn.Margin = new System.Windows.Forms.Padding(5);
            this.btnToSignIn.Name = "btnToSignIn";
            this.btnToSignIn.Size = new System.Drawing.Size(166, 59);
            this.btnToSignIn.TabIndex = 2;
            this.btnToSignIn.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnToSignIn.Click += new System.EventHandler(this.toSignIn_Click);
            // 
            // btnToSignUp
            // 
            this.btnToSignUp.ActiveBorderThickness = 1;
            this.btnToSignUp.ActiveCornerRadius = 1;
            this.btnToSignUp.ActiveFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(81)))), ((int)(((byte)(89)))));
            this.btnToSignUp.ActiveForecolor = System.Drawing.Color.White;
            this.btnToSignUp.ActiveLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(81)))), ((int)(((byte)(89)))));
            this.btnToSignUp.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(49)))), ((int)(((byte)(61)))));
            this.btnToSignUp.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnToSignUp.BackgroundImage")));
            this.btnToSignUp.ButtonText = "Sign Up";
            this.btnToSignUp.Cursor = System.Windows.Forms.Cursors.Hand;
            this.animator.SetDecoration(this.btnToSignUp, BunifuAnimatorNS.DecorationType.None);
            this.btnToSignUp.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnToSignUp.ForeColor = System.Drawing.Color.SeaGreen;
            this.btnToSignUp.IdleBorderThickness = 1;
            this.btnToSignUp.IdleCornerRadius = 1;
            this.btnToSignUp.IdleFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(49)))), ((int)(((byte)(60)))));
            this.btnToSignUp.IdleForecolor = System.Drawing.Color.White;
            this.btnToSignUp.IdleLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(49)))), ((int)(((byte)(60)))));
            this.btnToSignUp.Location = new System.Drawing.Point(113, 28);
            this.btnToSignUp.Margin = new System.Windows.Forms.Padding(5);
            this.btnToSignUp.Name = "btnToSignUp";
            this.btnToSignUp.Size = new System.Drawing.Size(166, 59);
            this.btnToSignUp.TabIndex = 1;
            this.btnToSignUp.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnToSignUp.Click += new System.EventHandler(this.btnToSignUp_Click);
            // 
            // bunifuDragControl1
            // 
            this.bunifuDragControl1.Fixed = true;
            this.bunifuDragControl1.Horizontal = true;
            this.bunifuDragControl1.TargetControl = this;
            this.bunifuDragControl1.Vertical = true;
            // 
            // frmSignUp
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(49)))), ((int)(((byte)(61)))));
            this.ClientSize = new System.Drawing.Size(563, 640);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.bunifuCustomLabel7);
            this.Controls.Add(this.bunifuSeparator2);
            this.Controls.Add(this.bunifuSeparator1);
            this.Controls.Add(this.SlideB);
            this.Controls.Add(this.SlideA);
            this.Controls.Add(this.btnToSignIn);
            this.Controls.Add(this.btnToSignUp);
            this.animator.SetDecoration(this, BunifuAnimatorNS.DecorationType.None);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmSignUp";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frmSignUp";
            this.Load += new System.EventHandler(this.frmSignUp_Load);
            this.SlideA.ResumeLayout(false);
            this.SlideA.PerformLayout();
            this.SlideB.ResumeLayout(false);
            this.SlideB.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnClose)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private ns1.BunifuElipse bunifuElipse1;
        private System.Windows.Forms.Panel SlideA;
        private ns1.BunifuMetroTextbox txtFName;
        private ns1.BunifuCustomLabel bunifuCustomLabel1;
        private ns1.BunifuThinButton2 btnSignUp;
        private ns1.BunifuThinButton2 btnToSignIn;
        private ns1.BunifuThinButton2 btnToSignUp;
        private ns1.BunifuCustomLabel bunifuCustomLabel5;
        private ns1.BunifuMetroTextbox txtRPassword;
        private ns1.BunifuCustomLabel bunifuCustomLabel6;
        private ns1.BunifuMetroTextbox txtPassword;
        private ns1.BunifuCustomLabel bunifuCustomLabel4;
        private ns1.BunifuMetroTextbox txtUsername;
        private ns1.BunifuCustomLabel bunifuCustomLabel3;
        private ns1.BunifuMetroTextbox txtLName;
        private ns1.BunifuCustomLabel bunifuCustomLabel2;
        private System.Windows.Forms.Panel SlideB;
        private ns1.BunifuThinButton2 btnSignIn;
        private ns1.BunifuCustomLabel bunifuCustomLabel8;
        private ns1.BunifuMetroTextbox txtPassword2;
        private ns1.BunifuCustomLabel bunifuCustomLabel9;
        private ns1.BunifuMetroTextbox txtUsername2;
        private ns1.BunifuCustomLabel bunifuCustomLabel12;
        private BunifuAnimatorNS.BunifuTransition animator;
        private ns1.BunifuSeparator bunifuSeparator1;
        private ns1.BunifuDragControl bunifuDragControl1;
        private ns1.BunifuSeparator bunifuSeparator2;
        private ns1.BunifuCustomLabel bunifuCustomLabel7;
        private ns1.BunifuImageButton btnClose;
    }
}