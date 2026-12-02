namespace FamDefteri
{
    partial class FrmAnaSayfa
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
            AntdUI.MenuItem menuItem1 = new AntdUI.MenuItem();
            AntdUI.MenuItem menuItem2 = new AntdUI.MenuItem();
            AntdUI.MenuItem menuItem3 = new AntdUI.MenuItem();
            AntdUI.MenuItem menuItem4 = new AntdUI.MenuItem();
            AntdUI.MenuItem menuItem5 = new AntdUI.MenuItem();
            AntdUI.MenuItem menuItem6 = new AntdUI.MenuItem();
            AntdUI.MenuItem menuItem7 = new AntdUI.MenuItem();
            AntdUI.MenuItem menuItem8 = new AntdUI.MenuItem();
            AntdUI.MenuItem menuItem9 = new AntdUI.MenuItem();
            AntdUI.MenuItem menuItem10 = new AntdUI.MenuItem();
            AntdUI.MenuItem menuItem11 = new AntdUI.MenuItem();
            AntdUI.MenuItem menuItem12 = new AntdUI.MenuItem();
            AntdUI.MenuItem menuItem13 = new AntdUI.MenuItem();
            AntdUI.MenuItem menuItem14 = new AntdUI.MenuItem();
            this.pnlMenu = new AntdUI.Panel();
            this.pnlUst = new AntdUI.Panel();
            this.pnlicerik = new AntdUI.Panel();
            this.btnLogo = new AntdUI.Button();
            this.lblFirmaAdi = new AntdUI.Label();
            this.lblProgramAdi = new AntdUI.Label();
            this.menuAna = new AntdUI.Menu();
            this.pnlMenu.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlMenu
            // 
            this.pnlMenu.Back = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(37)))), ((int)(((byte)(68)))));
            this.pnlMenu.Controls.Add(this.menuAna);
            this.pnlMenu.Controls.Add(this.lblProgramAdi);
            this.pnlMenu.Controls.Add(this.lblFirmaAdi);
            this.pnlMenu.Controls.Add(this.btnLogo);
            this.pnlMenu.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlMenu.Location = new System.Drawing.Point(0, 0);
            this.pnlMenu.Name = "pnlMenu";
            this.pnlMenu.Radius = 0;
            this.pnlMenu.Size = new System.Drawing.Size(230, 629);
            this.pnlMenu.TabIndex = 0;
            // 
            // pnlUst
            // 
            this.pnlUst.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlUst.Back = System.Drawing.Color.White;
            this.pnlUst.Location = new System.Drawing.Point(230, 0);
            this.pnlUst.Name = "pnlUst";
            this.pnlUst.Radius = 0;
            this.pnlUst.Size = new System.Drawing.Size(1210, 64);
            this.pnlUst.TabIndex = 1;
            // 
            // pnlicerik
            // 
            this.pnlicerik.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.pnlicerik.AutoScroll = true;
            this.pnlicerik.Back = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(242)))), ((int)(((byte)(245)))));
            this.pnlicerik.Location = new System.Drawing.Point(230, 64);
            this.pnlicerik.Name = "pnlicerik";
            this.pnlicerik.Size = new System.Drawing.Size(1210, 836);
            this.pnlicerik.TabIndex = 2;
            // 
            // btnLogo
            // 
            this.btnLogo.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnLogo.IconSvg = "BarChartOutlined";
            this.btnLogo.Location = new System.Drawing.Point(15, 15);
            this.btnLogo.Name = "btnLogo";
            this.btnLogo.Radius = 8;
            this.btnLogo.Size = new System.Drawing.Size(42, 42);
            this.btnLogo.TabIndex = 0;
            this.btnLogo.TabStop = false;
            this.btnLogo.Type = AntdUI.TTypeMini.Primary;
            // 
            // lblFirmaAdi
            // 
            this.lblFirmaAdi.BackColor = System.Drawing.Color.Transparent;
            this.lblFirmaAdi.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblFirmaAdi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.lblFirmaAdi.Location = new System.Drawing.Point(65, 10);
            this.lblFirmaAdi.Name = "lblFirmaAdi";
            this.lblFirmaAdi.Size = new System.Drawing.Size(150, 48);
            this.lblFirmaAdi.TabIndex = 1;
            this.lblFirmaAdi.Text = "Kara Kalem";
            // 
            // lblProgramAdi
            // 
            this.lblProgramAdi.BackColor = System.Drawing.Color.Transparent;
            this.lblProgramAdi.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.lblProgramAdi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(197)))), ((int)(((byte)(222)))));
            this.lblProgramAdi.Location = new System.Drawing.Point(15, 65);
            this.lblProgramAdi.Name = "lblProgramAdi";
            this.lblProgramAdi.Size = new System.Drawing.Size(205, 25);
            this.lblProgramAdi.TabIndex = 2;
            this.lblProgramAdi.Text = "Fam Defteri";
            // 
            // menuAna
            // 
            this.menuAna.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.menuAna.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(37)))), ((int)(((byte)(68)))));
            this.menuAna.ColorScheme = AntdUI.TAMode.Dark;
            this.menuAna.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.menuAna.Gap = 3;
            menuItem1.IconSvg = "DashboardOutlined";
            menuItem1.ID = "anaSayfa";
            menuItem1.Text = "Ana Sayfa";
            menuItem2.IconSvg = "TeamOutlined";
            menuItem2.ID = "cari";
            menuItem2.Text = "Cari Hesaplar";
            menuItem3.IconSvg = "AppstoreOutlined";
            menuItem3.ID = "stok";
            menuItem3.Text = "Stok ve Ürünler";
            menuItem4.IconSvg = "ShoppingCartOutlined";
            menuItem4.ID = "satis";
            menuItem4.Text = "Satış İşlemleri";
            menuItem5.IconSvg = "ShoppingOutlined";
            menuItem5.ID = "alis";
            menuItem5.Text = "Alış İşlemleri";
            menuItem6.IconSvg = "FileTextOutlined";
            menuItem6.ID = "fatura";
            menuItem6.Text = "Fatura İşlemleri";
            menuItem7.IconSvg = "WalletOutlined";
            menuItem7.ID = "kasa";
            menuItem7.Text = "Kasa İşlemleri";
            menuItem8.IconSvg = "BankOutlined";
            menuItem8.ID = "banka";
            menuItem8.Text = "Banka İşlemleri";
            menuItem9.IconSvg = "FileProtectOutlined";
            menuItem9.ID = "cekSenet";
            menuItem9.Text = "Çek ve Senet";
            menuItem10.IconSvg = "SwapOutlined";
            menuItem10.ID = "gelirGider";
            menuItem10.Text = "Gelir ve Gider";
            menuItem11.IconSvg = "IdcardOutlined";
            menuItem11.ID = "personel";
            menuItem11.Text = "Personel işlemleri";
            menuItem12.IconSvg = "BarChartOutlined";
            menuItem12.ID = "rapor";
            menuItem12.Text = "Rapor İşlemleri";
            menuItem13.IconSvg = "SafetyOutlined";
            menuItem13.ID = "kullanici";
            menuItem13.Text = "Kullanıcı Yönetimi";
            menuItem14.IconSvg = "SettingOutlined";
            menuItem14.ID = "ayar";
            menuItem14.Text = "Ayarlar";
            this.menuAna.Items.Add(menuItem1);
            this.menuAna.Items.Add(menuItem2);
            this.menuAna.Items.Add(menuItem3);
            this.menuAna.Items.Add(menuItem4);
            this.menuAna.Items.Add(menuItem5);
            this.menuAna.Items.Add(menuItem6);
            this.menuAna.Items.Add(menuItem7);
            this.menuAna.Items.Add(menuItem8);
            this.menuAna.Items.Add(menuItem9);
            this.menuAna.Items.Add(menuItem10);
            this.menuAna.Items.Add(menuItem11);
            this.menuAna.Items.Add(menuItem12);
            this.menuAna.Items.Add(menuItem13);
            this.menuAna.Items.Add(menuItem14);
            this.menuAna.Location = new System.Drawing.Point(10, 105);
            this.menuAna.Name = "menuAna";
            this.menuAna.Size = new System.Drawing.Size(210, 650);
            this.menuAna.TabIndex = 3;
            this.menuAna.Text = "menu1";
            this.menuAna.Unique = true;
            // 
            // FrmAnaSayfa
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlLight;
            this.ClientSize = new System.Drawing.Size(1184, 629);
            this.Controls.Add(this.pnlicerik);
            this.Controls.Add(this.pnlUst);
            this.Controls.Add(this.pnlMenu);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.MinimumSize = new System.Drawing.Size(1200, 668);
            this.Name = "FrmAnaSayfa";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FamDefteri Ön Muhasebe";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.FrmAnaSayfa_Load);
            this.pnlMenu.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private AntdUI.Panel pnlMenu;
        private AntdUI.Panel pnlUst;
        private AntdUI.Panel pnlicerik;
        private AntdUI.Button btnLogo;
        private AntdUI.Label lblFirmaAdi;
        private AntdUI.Label lblProgramAdi;
        private AntdUI.Menu menuAna;
    }
}