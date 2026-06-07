namespace ModelFristProject
{
    partial class Form1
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
            this.pnlContainer = new System.Windows.Forms.Panel();
            this.pnlLogin = new System.Windows.Forms.Panel();
            this.lblLoginTitle = new System.Windows.Forms.Label();
            this.lblLoginEmail = new System.Windows.Forms.Label();
            this.txtLoginEmail = new System.Windows.Forms.TextBox();
            this.lblLoginSifre = new System.Windows.Forms.Label();
            this.txtLoginSifre = new System.Windows.Forms.TextBox();
            this.btnLogin = new System.Windows.Forms.Button();
            this.btnGoToRegister = new System.Windows.Forms.Button();
            this.pnlRegister = new System.Windows.Forms.Panel();
            this.lblRegTitle = new System.Windows.Forms.Label();
            this.lblRegAdSoyad = new System.Windows.Forms.Label();
            this.txtRegAdSoyad = new System.Windows.Forms.TextBox();
            this.lblRegEmail = new System.Windows.Forms.Label();
            this.txtRegEmail = new System.Windows.Forms.TextBox();
            this.lblRegSifre = new System.Windows.Forms.Label();
            this.txtRegSifre = new System.Windows.Forms.TextBox();
            this.lblRegSube = new System.Windows.Forms.Label();
            this.cmbRegSube = new System.Windows.Forms.ComboBox();
            this.lblRegRol = new System.Windows.Forms.Label();
            this.cmbRegRol = new System.Windows.Forms.ComboBox();
            this.btnRegister = new System.Windows.Forms.Button();
            this.btnGoToLogin = new System.Windows.Forms.Button();
            this.pnlContainer.SuspendLayout();
            this.pnlLogin.SuspendLayout();
            this.pnlRegister.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlContainer
            // 
            this.pnlContainer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(30)))));
            this.pnlContainer.Controls.Add(this.pnlLogin);
            this.pnlContainer.Controls.Add(this.pnlRegister);
            this.pnlContainer.Location = new System.Drawing.Point(250, 60);
            this.pnlContainer.Name = "pnlContainer";
            this.pnlContainer.Size = new System.Drawing.Size(400, 480);
            this.pnlContainer.TabIndex = 0;
            // 
            // pnlLogin
            // 
            this.pnlLogin.Controls.Add(this.lblLoginTitle);
            this.pnlLogin.Controls.Add(this.lblLoginEmail);
            this.pnlLogin.Controls.Add(this.txtLoginEmail);
            this.pnlLogin.Controls.Add(this.lblLoginSifre);
            this.pnlLogin.Controls.Add(this.txtLoginSifre);
            this.pnlLogin.Controls.Add(this.btnLogin);
            this.pnlLogin.Controls.Add(this.btnGoToRegister);
            this.pnlLogin.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlLogin.Location = new System.Drawing.Point(0, 0);
            this.pnlLogin.Name = "pnlLogin";
            this.pnlLogin.Size = new System.Drawing.Size(400, 480);
            this.pnlLogin.TabIndex = 0;
            // 
            // lblLoginTitle
            // 
            this.lblLoginTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblLoginTitle.ForeColor = System.Drawing.Color.White;
            this.lblLoginTitle.Location = new System.Drawing.Point(20, 30);
            this.lblLoginTitle.Name = "lblLoginTitle";
            this.lblLoginTitle.Size = new System.Drawing.Size(360, 40);
            this.lblLoginTitle.TabIndex = 0;
            this.lblLoginTitle.Text = "OTO GALERİ SİSTEMİ";
            this.lblLoginTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblLoginEmail
            // 
            this.lblLoginEmail.AutoSize = true;
            this.lblLoginEmail.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblLoginEmail.ForeColor = System.Drawing.Color.White;
            this.lblLoginEmail.Location = new System.Drawing.Point(40, 110);
            this.lblLoginEmail.Name = "lblLoginEmail";
            this.lblLoginEmail.Size = new System.Drawing.Size(107, 19);
            this.lblLoginEmail.TabIndex = 1;
            this.lblLoginEmail.Text = "E-Posta Adresi";
            // 
            // txtLoginEmail
            // 
            this.txtLoginEmail.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(50)))));
            this.txtLoginEmail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtLoginEmail.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtLoginEmail.ForeColor = System.Drawing.Color.White;
            this.txtLoginEmail.Location = new System.Drawing.Point(40, 135);
            this.txtLoginEmail.Name = "txtLoginEmail";
            this.txtLoginEmail.Size = new System.Drawing.Size(320, 27);
            this.txtLoginEmail.TabIndex = 2;
            // 
            // lblLoginSifre
            // 
            this.lblLoginSifre.AutoSize = true;
            this.lblLoginSifre.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblLoginSifre.ForeColor = System.Drawing.Color.White;
            this.lblLoginSifre.Location = new System.Drawing.Point(40, 190);
            this.lblLoginSifre.Name = "lblLoginSifre";
            this.lblLoginSifre.Size = new System.Drawing.Size(40, 19);
            this.lblLoginSifre.TabIndex = 3;
            this.lblLoginSifre.Text = "Şifre";
            // 
            // txtLoginSifre
            // 
            this.txtLoginSifre.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(50)))));
            this.txtLoginSifre.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtLoginSifre.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtLoginSifre.ForeColor = System.Drawing.Color.White;
            this.txtLoginSifre.Location = new System.Drawing.Point(40, 215);
            this.txtLoginSifre.Name = "txtLoginSifre";
            this.txtLoginSifre.Size = new System.Drawing.Size(320, 27);
            this.txtLoginSifre.TabIndex = 4;
            this.txtLoginSifre.UseSystemPasswordChar = true;
            // 
            // btnLogin
            // 
            this.btnLogin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(204)))));
            this.btnLogin.FlatAppearance.BorderSize = 0;
            this.btnLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogin.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnLogin.ForeColor = System.Drawing.Color.White;
            this.btnLogin.Location = new System.Drawing.Point(40, 280);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new System.Drawing.Size(320, 40);
            this.btnLogin.TabIndex = 5;
            this.btnLogin.Text = "Giriş Yap";
            this.btnLogin.UseVisualStyleBackColor = false;
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
            // 
            // btnGoToRegister
            // 
            this.btnGoToRegister.BackColor = System.Drawing.Color.Transparent;
            this.btnGoToRegister.FlatAppearance.BorderSize = 0;
            this.btnGoToRegister.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGoToRegister.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnGoToRegister.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnGoToRegister.Location = new System.Drawing.Point(40, 340);
            this.btnGoToRegister.Name = "btnGoToRegister";
            this.btnGoToRegister.Size = new System.Drawing.Size(320, 30);
            this.btnGoToRegister.TabIndex = 6;
            this.btnGoToRegister.Text = "Hesabınız Yok mu? Yeni Kayıt Oluşturun";
            this.btnGoToRegister.UseVisualStyleBackColor = false;
            this.btnGoToRegister.Click += new System.EventHandler(this.btnGoToRegister_Click);
            // 
            // pnlRegister
            // 
            this.pnlRegister.Controls.Add(this.lblRegTitle);
            this.pnlRegister.Controls.Add(this.lblRegAdSoyad);
            this.pnlRegister.Controls.Add(this.txtRegAdSoyad);
            this.pnlRegister.Controls.Add(this.lblRegEmail);
            this.pnlRegister.Controls.Add(this.txtRegEmail);
            this.pnlRegister.Controls.Add(this.lblRegSifre);
            this.pnlRegister.Controls.Add(this.txtRegSifre);
            this.pnlRegister.Controls.Add(this.lblRegSube);
            this.pnlRegister.Controls.Add(this.cmbRegSube);
            this.pnlRegister.Controls.Add(this.lblRegRol);
            this.pnlRegister.Controls.Add(this.cmbRegRol);
            this.pnlRegister.Controls.Add(this.btnRegister);
            this.pnlRegister.Controls.Add(this.btnGoToLogin);
            this.pnlRegister.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRegister.Location = new System.Drawing.Point(0, 0);
            this.pnlRegister.Name = "pnlRegister";
            this.pnlRegister.Size = new System.Drawing.Size(400, 480);
            this.pnlRegister.TabIndex = 1;
            // 
            // lblRegTitle
            // 
            this.lblRegTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblRegTitle.ForeColor = System.Drawing.Color.White;
            this.lblRegTitle.Location = new System.Drawing.Point(20, 15);
            this.lblRegTitle.Name = "lblRegTitle";
            this.lblRegTitle.Size = new System.Drawing.Size(360, 30);
            this.lblRegTitle.TabIndex = 0;
            this.lblRegTitle.Text = "YENİ HESAP OLUŞTUR";
            this.lblRegTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblRegAdSoyad
            // 
            this.lblRegAdSoyad.AutoSize = true;
            this.lblRegAdSoyad.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblRegAdSoyad.ForeColor = System.Drawing.Color.White;
            this.lblRegAdSoyad.Location = new System.Drawing.Point(40, 55);
            this.lblRegAdSoyad.Name = "lblRegAdSoyad";
            this.lblRegAdSoyad.Size = new System.Drawing.Size(61, 15);
            this.lblRegAdSoyad.TabIndex = 1;
            this.lblRegAdSoyad.Text = "Ad Soyad";
            // 
            // txtRegAdSoyad
            // 
            this.txtRegAdSoyad.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(50)))));
            this.txtRegAdSoyad.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtRegAdSoyad.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtRegAdSoyad.ForeColor = System.Drawing.Color.White;
            this.txtRegAdSoyad.Location = new System.Drawing.Point(40, 75);
            this.txtRegAdSoyad.Name = "txtRegAdSoyad";
            this.txtRegAdSoyad.Size = new System.Drawing.Size(320, 24);
            this.txtRegAdSoyad.TabIndex = 2;
            // 
            // lblRegEmail
            // 
            this.lblRegEmail.AutoSize = true;
            this.lblRegEmail.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblRegEmail.ForeColor = System.Drawing.Color.White;
            this.lblRegEmail.Location = new System.Drawing.Point(40, 110);
            this.lblRegEmail.Name = "lblRegEmail";
            this.lblRegEmail.Size = new System.Drawing.Size(86, 15);
            this.lblRegEmail.TabIndex = 3;
            this.lblRegEmail.Text = "E-Posta Adresi";
            // 
            // txtRegEmail
            // 
            this.txtRegEmail.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(50)))));
            this.txtRegEmail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtRegEmail.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtRegEmail.ForeColor = System.Drawing.Color.White;
            this.txtRegEmail.Location = new System.Drawing.Point(40, 130);
            this.txtRegEmail.Name = "txtRegEmail";
            this.txtRegEmail.Size = new System.Drawing.Size(320, 24);
            this.txtRegEmail.TabIndex = 4;
            // 
            // lblRegSifre
            // 
            this.lblRegSifre.AutoSize = true;
            this.lblRegSifre.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblRegSifre.ForeColor = System.Drawing.Color.White;
            this.lblRegSifre.Location = new System.Drawing.Point(40, 165);
            this.lblRegSifre.Name = "lblRegSifre";
            this.lblRegSifre.Size = new System.Drawing.Size(33, 15);
            this.lblRegSifre.TabIndex = 5;
            this.lblRegSifre.Text = "Şifre";
            // 
            // txtRegSifre
            // 
            this.txtRegSifre.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(50)))));
            this.txtRegSifre.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtRegSifre.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtRegSifre.ForeColor = System.Drawing.Color.White;
            this.txtRegSifre.Location = new System.Drawing.Point(40, 185);
            this.txtRegSifre.Name = "txtRegSifre";
            this.txtRegSifre.Size = new System.Drawing.Size(320, 24);
            this.txtRegSifre.TabIndex = 6;
            this.txtRegSifre.UseSystemPasswordChar = true;
            // 
            // lblRegSube
            // 
            this.lblRegSube.AutoSize = true;
            this.lblRegSube.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblRegSube.ForeColor = System.Drawing.Color.White;
            this.lblRegSube.Location = new System.Drawing.Point(40, 220);
            this.lblRegSube.Name = "lblRegSube";
            this.lblRegSube.Size = new System.Drawing.Size(65, 15);
            this.lblRegSube.TabIndex = 7;
            this.lblRegSube.Text = "Bağlı Şube";
            // 
            // cmbRegSube
            // 
            this.cmbRegSube.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(50)))));
            this.cmbRegSube.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRegSube.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbRegSube.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbRegSube.ForeColor = System.Drawing.Color.White;
            this.cmbRegSube.FormattingEnabled = true;
            this.cmbRegSube.Location = new System.Drawing.Point(40, 240);
            this.cmbRegSube.Name = "cmbRegSube";
            this.cmbRegSube.Size = new System.Drawing.Size(320, 25);
            this.cmbRegSube.TabIndex = 8;
            // 
            // lblRegRol
            // 
            this.lblRegRol.AutoSize = true;
            this.lblRegRol.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblRegRol.ForeColor = System.Drawing.Color.White;
            this.lblRegRol.Location = new System.Drawing.Point(40, 275);
            this.lblRegRol.Name = "lblRegRol";
            this.lblRegRol.Size = new System.Drawing.Size(91, 15);
            this.lblRegRol.TabIndex = 9;
            this.lblRegRol.Text = "Kullanıcı Rolü";
            // 
            // cmbRegRol
            // 
            this.cmbRegRol.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(50)))));
            this.cmbRegRol.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRegRol.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbRegRol.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbRegRol.ForeColor = System.Drawing.Color.White;
            this.cmbRegRol.FormattingEnabled = true;
            this.cmbRegRol.Items.AddRange(new object[] {
            "Yönetici",
            "Personel",
            "Müşteri"});
            this.cmbRegRol.Location = new System.Drawing.Point(40, 295);
            this.cmbRegRol.Name = "cmbRegRol";
            this.cmbRegRol.Size = new System.Drawing.Size(320, 25);
            this.cmbRegRol.TabIndex = 10;
            // 
            // btnRegister
            // 
            this.btnRegister.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(204)))));
            this.btnRegister.FlatAppearance.BorderSize = 0;
            this.btnRegister.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRegister.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnRegister.ForeColor = System.Drawing.Color.White;
            this.btnRegister.Location = new System.Drawing.Point(40, 350);
            this.btnRegister.Name = "btnRegister";
            this.btnRegister.Size = new System.Drawing.Size(320, 40);
            this.btnRegister.TabIndex = 11;
            this.btnRegister.Text = "Kayıt Ol";
            this.btnRegister.UseVisualStyleBackColor = false;
            this.btnRegister.Click += new System.EventHandler(this.btnRegister_Click);
            // 
            // btnGoToLogin
            // 
            this.btnGoToLogin.BackColor = System.Drawing.Color.Transparent;
            this.btnGoToLogin.FlatAppearance.BorderSize = 0;
            this.btnGoToLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGoToLogin.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnGoToLogin.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnGoToLogin.Location = new System.Drawing.Point(40, 405);
            this.btnGoToLogin.Name = "btnGoToLogin";
            this.btnGoToLogin.Size = new System.Drawing.Size(320, 25);
            this.btnGoToLogin.TabIndex = 12;
            this.btnGoToLogin.Text = "Zaten Hesabınız Var mı? Giriş Yapın";
            this.btnGoToLogin.UseVisualStyleBackColor = false;
            this.btnGoToLogin.Click += new System.EventHandler(this.btnGoToLogin_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 600);
            this.Controls.Add(this.pnlContainer);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Oto Galeri Şube ve Araç Otomasyonu - Giriş";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.pnlContainer.ResumeLayout(false);
            this.pnlLogin.ResumeLayout(false);
            this.pnlLogin.PerformLayout();
            this.pnlRegister.ResumeLayout(false);
            this.pnlRegister.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlContainer;
        private System.Windows.Forms.Panel pnlLogin;
        private System.Windows.Forms.Label lblLoginTitle;
        private System.Windows.Forms.Label lblLoginEmail;
        private System.Windows.Forms.TextBox txtLoginEmail;
        private System.Windows.Forms.Label lblLoginSifre;
        private System.Windows.Forms.TextBox txtLoginSifre;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.Button btnGoToRegister;
        
        private System.Windows.Forms.Panel pnlRegister;
        private System.Windows.Forms.Label lblRegTitle;
        private System.Windows.Forms.Label lblRegAdSoyad;
        private System.Windows.Forms.TextBox txtRegAdSoyad;
        private System.Windows.Forms.Label lblRegEmail;
        private System.Windows.Forms.TextBox txtRegEmail;
        private System.Windows.Forms.Label lblRegSifre;
        private System.Windows.Forms.TextBox txtRegSifre;
        private System.Windows.Forms.Label lblRegSube;
        private System.Windows.Forms.ComboBox cmbRegSube;
        private System.Windows.Forms.Label lblRegRol;
        private System.Windows.Forms.ComboBox cmbRegRol;
        private System.Windows.Forms.Button btnRegister;
        private System.Windows.Forms.Button btnGoToLogin;
    }
}
