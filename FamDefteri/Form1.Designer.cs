namespace FamDefteri
{
    partial class FrmLogin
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
            this.pnlSol = new AntdUI.In.Panel();
            this.pnlSag = new AntdUI.In.Panel();
            this.lblGuvenlik = new AntdUI.Label();
            this.btnGiris = new AntdUI.Button();
            this.btnUnut = new AntdUI.Button();
            this.chkBenihatirla = new AntdUI.Checkbox();
            this.txtsifre = new AntdUI.Input();
            this.lblSifre = new AntdUI.Label();
            this.txtUser = new AntdUI.Input();
            this.lblUser = new AntdUI.Label();
            this.lblaciklama = new AntdUI.Label();
            this.lblHosgeldiniz = new AntdUI.Label();
            this.pageHeader1 = new AntdUI.PageHeader();
            this.pnlSag.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlSol
            // 
            this.pnlSol.BackColor = System.Drawing.Color.MidnightBlue;
            this.pnlSol.BackgroundImage = global::FamDefteri.Properties.Resources.GirisEkran;
            this.pnlSol.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pnlSol.Location = new System.Drawing.Point(0, 45);
            this.pnlSol.Name = "pnlSol";
            this.pnlSol.Size = new System.Drawing.Size(450, 515);
            this.pnlSol.TabIndex = 0;
            this.pnlSol.Text = "panel1";
            // 
            // pnlSag
            // 
            this.pnlSag.Controls.Add(this.lblGuvenlik);
            this.pnlSag.Controls.Add(this.btnGiris);
            this.pnlSag.Controls.Add(this.btnUnut);
            this.pnlSag.Controls.Add(this.chkBenihatirla);
            this.pnlSag.Controls.Add(this.txtsifre);
            this.pnlSag.Controls.Add(this.lblSifre);
            this.pnlSag.Controls.Add(this.txtUser);
            this.pnlSag.Controls.Add(this.lblUser);
            this.pnlSag.Controls.Add(this.lblaciklama);
            this.pnlSag.Controls.Add(this.lblHosgeldiniz);
            this.pnlSag.Location = new System.Drawing.Point(450, 45);
            this.pnlSag.Name = "pnlSag";
            this.pnlSag.Size = new System.Drawing.Size(534, 515);
            this.pnlSag.TabIndex = 1;
            this.pnlSag.Text = "panel2";
            // 
            // lblGuvenlik
            // 
            this.lblGuvenlik.BackColor = System.Drawing.Color.Transparent;
            this.lblGuvenlik.ForeColor = System.Drawing.Color.Black;
            this.lblGuvenlik.Location = new System.Drawing.Point(100, 445);
            this.lblGuvenlik.Name = "lblGuvenlik";
            this.lblGuvenlik.PrefixSvg = "SafetyCertificateOutlined";
            this.lblGuvenlik.Size = new System.Drawing.Size(350, 35);
            this.lblGuvenlik.TabIndex = 5;
            this.lblGuvenlik.Text = "Güvenli oturum açma";
            this.lblGuvenlik.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnGiris
            // 
            this.btnGiris.BackActive = System.Drawing.Color.Black;
            this.btnGiris.BackHover = System.Drawing.Color.Black;
            this.btnGiris.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGiris.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnGiris.IconSvg = "ArrowRightOutlined";
            this.btnGiris.Location = new System.Drawing.Point(100, 383);
            this.btnGiris.Name = "btnGiris";
            this.btnGiris.Radius = 8;
            this.btnGiris.Size = new System.Drawing.Size(350, 48);
            this.btnGiris.TabIndex = 4;
            this.btnGiris.Text = "Giriş Yap";
            this.btnGiris.Type = AntdUI.TTypeMini.Primary;
            this.btnGiris.Click += new System.EventHandler(this.btnGiris_Click);
            // 
            // btnUnut
            // 
            this.btnUnut.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUnut.ForeColor = System.Drawing.Color.Black;
            this.btnUnut.Ghost = true;
            this.btnUnut.Location = new System.Drawing.Point(280, 337);
            this.btnUnut.Name = "btnUnut";
            this.btnUnut.Radius = 0;
            this.btnUnut.Size = new System.Drawing.Size(170, 30);
            this.btnUnut.TabIndex = 3;
            this.btnUnut.Text = "Şifremi unuttum";
            // 
            // chkBenihatirla
            // 
            this.chkBenihatirla.BackColor = System.Drawing.Color.Transparent;
            this.chkBenihatirla.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkBenihatirla.ForeColor = System.Drawing.Color.Black;
            this.chkBenihatirla.Location = new System.Drawing.Point(100, 337);
            this.chkBenihatirla.Name = "chkBenihatirla";
            this.chkBenihatirla.Size = new System.Drawing.Size(165, 30);
            this.chkBenihatirla.TabIndex = 2;
            this.chkBenihatirla.Text = "Beni hatırla";
            // 
            // txtsifre
            // 
            this.txtsifre.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.txtsifre.BorderColor = System.Drawing.Color.Black;
            this.txtsifre.ForeColor = System.Drawing.Color.Black;
            this.txtsifre.Location = new System.Drawing.Point(100, 278);
            this.txtsifre.Name = "txtsifre";
            this.txtsifre.PlaceholderText = "Şifrenizi Giriniz";
            this.txtsifre.PrefixSvg = "LockOutlined";
            this.txtsifre.Radius = 8;
            this.txtsifre.Size = new System.Drawing.Size(350, 48);
            this.txtsifre.SuffixSvg = "EyeInvisibleOutlined";
            this.txtsifre.TabIndex = 1;
            this.txtsifre.UseSystemPasswordChar = true;
            // 
            // lblSifre
            // 
            this.lblSifre.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblSifre.Location = new System.Drawing.Point(100, 244);
            this.lblSifre.Name = "lblSifre";
            this.lblSifre.Size = new System.Drawing.Size(350, 30);
            this.lblSifre.TabIndex = 3;
            this.lblSifre.Text = "Şifre";
            // 
            // txtUser
            // 
            this.txtUser.AllowClear = true;
            this.txtUser.BackColor = System.Drawing.Color.White;
            this.txtUser.BorderColor = System.Drawing.Color.Black;
            this.txtUser.ForeColor = System.Drawing.Color.Black;
            this.txtUser.Location = new System.Drawing.Point(100, 192);
            this.txtUser.Name = "txtUser";
            this.txtUser.PlaceholderText = "Kullanıcı adınızı giriniz";
            this.txtUser.PrefixSvg = "UserOutlined";
            this.txtUser.Radius = 8;
            this.txtUser.Size = new System.Drawing.Size(350, 48);
            this.txtUser.TabIndex = 0;
            // 
            // lblUser
            // 
            this.lblUser.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblUser.Location = new System.Drawing.Point(100, 158);
            this.lblUser.Name = "lblUser";
            this.lblUser.Size = new System.Drawing.Size(350, 30);
            this.lblUser.TabIndex = 2;
            this.lblUser.Text = "Kullanıcı Adı";
            // 
            // lblaciklama
            // 
            this.lblaciklama.Location = new System.Drawing.Point(100, 112);
            this.lblaciklama.Name = "lblaciklama";
            this.lblaciklama.Size = new System.Drawing.Size(380, 30);
            this.lblaciklama.TabIndex = 1;
            this.lblaciklama.Text = "\tDevam etmek için hesabınıza giriş yapın.";
            // 
            // lblHosgeldiniz
            // 
            this.lblHosgeldiniz.BackColor = System.Drawing.Color.Transparent;
            this.lblHosgeldiniz.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblHosgeldiniz.Location = new System.Drawing.Point(100, 60);
            this.lblHosgeldiniz.Name = "lblHosgeldiniz";
            this.lblHosgeldiniz.Size = new System.Drawing.Size(350, 50);
            this.lblHosgeldiniz.TabIndex = 0;
            this.lblHosgeldiniz.Text = "Hoş Geldiniz";
            // 
            // pageHeader1
            // 
            this.pageHeader1.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.pageHeader1.Dock = System.Windows.Forms.DockStyle.Top;
            this.pageHeader1.Location = new System.Drawing.Point(0, 0);
            this.pageHeader1.Name = "pageHeader1";
            this.pageHeader1.Size = new System.Drawing.Size(984, 45);
            this.pageHeader1.TabIndex = 2;
            this.pageHeader1.Text = "Finora | Ön Muhasebe";
            // 
            // FrmLogin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(984, 561);
            this.Controls.Add(this.pageHeader1);
            this.Controls.Add(this.pnlSag);
            this.Controls.Add(this.pnlSol);
            this.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MaximizeBox = false;
            this.Name = "FrmLogin";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Finora Ön Muhasebe";
            this.Load += new System.EventHandler(this.FrmLogin_Load);
            this.pnlSag.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private AntdUI.In.Panel pnlSol;
        private AntdUI.In.Panel pnlSag;
        private AntdUI.Label lblHosgeldiniz;
        private AntdUI.PageHeader pageHeader1;
        private AntdUI.Label lblaciklama;
        private AntdUI.Input txtUser;
        private AntdUI.Label lblUser;
        private AntdUI.Label lblSifre;
        private AntdUI.Input txtsifre;
        private AntdUI.Checkbox chkBenihatirla;
        private AntdUI.Button btnGiris;
        private AntdUI.Button btnUnut;
        private AntdUI.Label lblGuvenlik;
    }
}

