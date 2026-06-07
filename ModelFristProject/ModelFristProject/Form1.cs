using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ModelFristProject
{
    public partial class Form1 : Form
    {
        ModelFirstContainer db = new ModelFirstContainer();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            if (System.IO.File.Exists("car_gallery_bg.png"))
            {
                this.BackgroundImage = Image.FromFile("car_gallery_bg.png");
                this.BackgroundImageLayout = ImageLayout.Stretch;
            }

            pnlLogin.Visible = true;
            pnlRegister.Visible = false;

            if (db.SubeSet.Count() == 0)
            {
                Sube defaultSube = new Sube();
                defaultSube.Ad = "Merkez Şube";
                defaultSube.Adres = "İstanbul Kadıköy Merkez";
                defaultSube.Telefon = 123456789;
                
                db.SubeSet.Add(defaultSube);
                db.SaveChanges();
            }

            cmbRegRol.SelectedIndex = 0;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            Kullanıcı k = db.KullanıcıSet.FirstOrDefault(x => x.Email == txtLoginEmail.Text && x.Sifre == txtLoginSifre.Text);

            if (k != null)
            {
                MainForm main = new MainForm(k);
                main.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Girdiğiniz E-posta veya Şifre hatalı!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGoToRegister_Click(object sender, EventArgs e)
        {
            cmbRegSube.DataSource = db.SubeSet.ToList();
            cmbRegSube.DisplayMember = "Ad";
            cmbRegSube.ValueMember = "Id";

            pnlLogin.Visible = false;
            pnlRegister.Visible = true;
        }

        private void btnGoToLogin_Click(object sender, EventArgs e)
        {
            pnlRegister.Visible = false;
            pnlLogin.Visible = true;
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            Kullanıcı yeniKullanici = new Kullanıcı();
            yeniKullanici.AdSoyad = txtRegAdSoyad.Text;
            yeniKullanici.Email = txtRegEmail.Text;
            yeniKullanici.Sifre = txtRegSifre.Text;
            yeniKullanici.Rol = cmbRegRol.SelectedItem.ToString();
            
            Sube seciliSube = (Sube)cmbRegSube.SelectedItem;
            yeniKullanici.SubeId = seciliSube.Id;

            // ekleme
            db.KullanıcıSet.Add(yeniKullanici);
            db.SaveChanges();

            MessageBox.Show("Kayıt işleminiz başarıyla tamamlandı! Giriş ekranına yönlendiriliyorsunuz.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

            txtRegAdSoyad.Text = "";
            txtRegEmail.Text = "";
            txtRegSifre.Text = "";
            pnlRegister.Visible = false;
            pnlLogin.Visible = true;
        }
    }
}
