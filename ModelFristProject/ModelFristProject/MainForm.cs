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
    public partial class MainForm : Form
    {
        ModelFirstContainer db = new ModelFirstContainer();
        private Kullanıcı aktifKullanici;

        public MainForm(Kullanıcı kullanici)
        {
            InitializeComponent();
            aktifKullanici = kullanici;
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            lblWelcome.Text = "Hoşgeldin,\n" + aktifKullanici.AdSoyad + " (" + aktifKullanici.Rol + ")";

            if (System.IO.File.Exists("car_gallery_bg.png"))
            {
                Image bgImage = Image.FromFile("car_gallery_bg.png");
                
                pnlSubelerContent.BackgroundImage = bgImage;
                pnlSubelerContent.BackgroundImageLayout = ImageLayout.Stretch;
                
                pnlArabalarContent.BackgroundImage = bgImage;
                pnlArabalarContent.BackgroundImageLayout = ImageLayout.Stretch;
                
                pnlKullanicilarContent.BackgroundImage = bgImage;
                pnlKullanicilarContent.BackgroundImageLayout = ImageLayout.Stretch;
            }

            pnlSubelerContent.Visible = true;
            pnlArabalarContent.Visible = false;
            pnlKullanicilarContent.Visible = false;

            cmbKulRol.SelectedIndex = 0;

            RefreshAll();
        }

        private void RefreshAll()
        {
            RefreshSubeler();
            RefreshArabalar();
            RefreshKullanicilar();
        }

        private void RefreshSubeler()
        {
            // listeleme
            dgvSubeler.DataSource = db.SubeSet.ToList();
            
            var subeler = db.SubeSet.ToList();
            
            cmbArabaSube.DataSource = subeler.ToList();
            cmbArabaSube.DisplayMember = "Ad";
            cmbArabaSube.ValueMember = "Id";

            cmbKulSube.DataSource = subeler.ToList();
            cmbKulSube.DisplayMember = "Ad";
            cmbKulSube.ValueMember = "Id";
        }

        private void RefreshArabalar()
        {
            // listeleme
            dgvArabalar.DataSource = db.ArabaSet.Select(x => new {
                x.Id,
                x.Marka,
                x.Model,
                x.Plaka,
                x.Yil,
                SubeAdi = x.Sube.Ad,
                x.SubeId
            }).ToList();
        }

        private void RefreshKullanicilar()
        {
            // listeleme
            dgvKullanicilar.DataSource = db.KullanıcıSet.Select(x => new {
                x.Id,
                x.AdSoyad,
                x.Email,
                x.Sifre,
                x.Rol,
                SubeAdi = x.Sube.Ad,
                x.SubeId
            }).ToList();
        }

        private void btnMenuSubeler_Click(object sender, EventArgs e)
        {
            pnlSubelerContent.Visible = true;
            pnlArabalarContent.Visible = false;
            pnlKullanicilarContent.Visible = false;
            RefreshSubeler();
        }

        private void btnMenuArabalar_Click(object sender, EventArgs e)
        {
            pnlSubelerContent.Visible = false;
            pnlArabalarContent.Visible = true;
            pnlKullanicilarContent.Visible = false;
            RefreshArabalar();
        }

        private void btnMenuKullanicilar_Click(object sender, EventArgs e)
        {
            pnlSubelerContent.Visible = false;
            pnlArabalarContent.Visible = false;
            pnlKullanicilarContent.Visible = true;
            RefreshKullanicilar();
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            Form1 girisFormu = new Form1();
            girisFormu.Show();
            this.Hide();
        }

        private void MainForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void dgvSubeler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvSubeler.SelectedRows.Count > 0)
            {
                txtSubeAd.Text = dgvSubeler.SelectedRows[0].Cells["Ad"].Value.ToString();
                txtSubeAdres.Text = dgvSubeler.SelectedRows[0].Cells["Adres"].Value.ToString();
                txtSubeTelefon.Text = dgvSubeler.SelectedRows[0].Cells["Telefon"].Value.ToString();
            }
        }

        private void btnSubeEkle_Click(object sender, EventArgs e)
        {
            Sube yeniSube = new Sube();
            yeniSube.Ad = txtSubeAd.Text;
            yeniSube.Adres = txtSubeAdres.Text;
            yeniSube.Telefon = Convert.ToInt32(txtSubeTelefon.Text);

            // ekleme
            db.SubeSet.Add(yeniSube);
            db.SaveChanges();

            MessageBox.Show("Şube başarıyla eklendi!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            RefreshSubeler();
            
            txtSubeAd.Text = "";
            txtSubeAdres.Text = "";
            txtSubeTelefon.Text = "";
        }

        private void btnSubeGuncelle_Click(object sender, EventArgs e)
        {
            if (dgvSubeler.SelectedRows.Count > 0)
            {
                int seciliId = Convert.ToInt32(dgvSubeler.SelectedRows[0].Cells["Id"].Value);
                Sube guncellenecek = db.SubeSet.FirstOrDefault(x => x.Id == seciliId);
                
                if (guncellenecek != null)
                {
                    guncellenecek.Ad = txtSubeAd.Text;
                    guncellenecek.Adres = txtSubeAdres.Text;
                    guncellenecek.Telefon = Convert.ToInt32(txtSubeTelefon.Text);

                    // güncelleme
                    db.SaveChanges();
                    MessageBox.Show("Şube başarıyla güncellendi!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    RefreshSubeler();
                }
            }
        }

        private void btnSubeSil_Click(object sender, EventArgs e)
        {
            if (dgvSubeler.SelectedRows.Count > 0)
            {
                int seciliId = Convert.ToInt32(dgvSubeler.SelectedRows[0].Cells["Id"].Value);
                Sube silinecek = db.SubeSet.FirstOrDefault(x => x.Id == seciliId);

                if (silinecek != null)
                {
                    // silme
                    db.SubeSet.Remove(silinecek);
                    db.SaveChanges();
                    MessageBox.Show("Şube başarıyla silindi!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    RefreshSubeler();
                    
                    txtSubeAd.Text = "";
                    txtSubeAdres.Text = "";
                    txtSubeTelefon.Text = "";
                }
            }
        }

        private void txtSubeAra_TextChanged(object sender, EventArgs e)
        {
            // listeleme
            dgvSubeler.DataSource = db.SubeSet.Where(x => x.Ad.Contains(txtSubeAra.Text)).ToList();
        }

        private void dgvArabalar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvArabalar.SelectedRows.Count > 0)
            {
                txtArabaMarka.Text = dgvArabalar.SelectedRows[0].Cells["Marka"].Value.ToString();
                txtArabaModel.Text = dgvArabalar.SelectedRows[0].Cells["Model"].Value.ToString();
                txtArabaPlaka.Text = dgvArabalar.SelectedRows[0].Cells["Plaka"].Value.ToString();
                txtArabaYil.Text = dgvArabalar.SelectedRows[0].Cells["Yil"].Value.ToString();
                cmbArabaSube.SelectedValue = Convert.ToInt32(dgvArabalar.SelectedRows[0].Cells["SubeId"].Value);
            }
        }

        private void btnArabaEkle_Click(object sender, EventArgs e)
        {
            Araba yeniAraba = new Araba();
            yeniAraba.Marka = txtArabaMarka.Text;
            yeniAraba.Model = txtArabaModel.Text;
            yeniAraba.Plaka = txtArabaPlaka.Text;
            yeniAraba.Yil = Convert.ToInt32(txtArabaYil.Text);
            yeniAraba.SubeId = Convert.ToInt32(cmbArabaSube.SelectedValue);

            // ekleme
            db.ArabaSet.Add(yeniAraba);
            db.SaveChanges();

            MessageBox.Show("Araç başarıyla eklendi!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            RefreshArabalar();

            txtArabaMarka.Text = "";
            txtArabaModel.Text = "";
            txtArabaPlaka.Text = "";
            txtArabaYil.Text = "";
        }

        private void btnArabaGuncelle_Click(object sender, EventArgs e)
        {
            if (dgvArabalar.SelectedRows.Count > 0)
            {
                int seciliId = Convert.ToInt32(dgvArabalar.SelectedRows[0].Cells["Id"].Value);
                Araba guncellenecek = db.ArabaSet.FirstOrDefault(x => x.Id == seciliId);

                if (guncellenecek != null)
                {
                    guncellenecek.Marka = txtArabaMarka.Text;
                    guncellenecek.Model = txtArabaModel.Text;
                    guncellenecek.Plaka = txtArabaPlaka.Text;
                    guncellenecek.Yil = Convert.ToInt32(txtArabaYil.Text);
                    guncellenecek.SubeId = Convert.ToInt32(cmbArabaSube.SelectedValue);

                    // güncelleme
                    db.SaveChanges();
                    MessageBox.Show("Araç başarıyla güncellendi!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    RefreshArabalar();
                }
            }
        }

        private void btnArabaSil_Click(object sender, EventArgs e)
        {
            if (dgvArabalar.SelectedRows.Count > 0)
            {
                int seciliId = Convert.ToInt32(dgvArabalar.SelectedRows[0].Cells["Id"].Value);
                Araba silinecek = db.ArabaSet.FirstOrDefault(x => x.Id == seciliId);

                if (silinecek != null)
                {
                    // silme
                    db.ArabaSet.Remove(silinecek);
                    db.SaveChanges();
                    MessageBox.Show("Araç başarıyla silindi!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    RefreshArabalar();

                    txtArabaMarka.Text = "";
                    txtArabaModel.Text = "";
                    txtArabaPlaka.Text = "";
                    txtArabaYil.Text = "";
                }
            }
        }

        private void txtArabaAra_TextChanged(object sender, EventArgs e)
        {
            // listeleme
            dgvArabalar.DataSource = db.ArabaSet.Where(x => x.Marka.Contains(txtArabaAra.Text) || 
                                                           x.Model.Contains(txtArabaAra.Text) || 
                                                           x.Plaka.Contains(txtArabaAra.Text))
            .Select(x => new {
                x.Id,
                x.Marka,
                x.Model,
                x.Plaka,
                x.Yil,
                SubeAdi = x.Sube.Ad,
                x.SubeId
            }).ToList();
        }

        private void dgvKullanicilar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvKullanicilar.SelectedRows.Count > 0)
            {
                txtKulAdSoyad.Text = dgvKullanicilar.SelectedRows[0].Cells["AdSoyad"].Value.ToString();
                txtKulEmail.Text = dgvKullanicilar.SelectedRows[0].Cells["Email"].Value.ToString();
                txtKulSifre.Text = dgvKullanicilar.SelectedRows[0].Cells["Sifre"].Value.ToString();
                cmbKulRol.SelectedItem = dgvKullanicilar.SelectedRows[0].Cells["Rol"].Value.ToString();
                cmbKulSube.SelectedValue = Convert.ToInt32(dgvKullanicilar.SelectedRows[0].Cells["SubeId"].Value);
            }
        }

        private void btnKulEkle_Click(object sender, EventArgs e)
        {
            Kullanıcı yeniKul = new Kullanıcı();
            yeniKul.AdSoyad = txtKulAdSoyad.Text;
            yeniKul.Email = txtKulEmail.Text;
            yeniKul.Sifre = txtKulSifre.Text;
            yeniKul.Rol = cmbKulRol.SelectedItem.ToString();
            yeniKul.SubeId = Convert.ToInt32(cmbKulSube.SelectedValue);

            // ekleme
            db.KullanıcıSet.Add(yeniKul);
            db.SaveChanges();

            MessageBox.Show("Kullanıcı başarıyla eklendi!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            RefreshKullanicilar();

            txtKulAdSoyad.Text = "";
            txtKulEmail.Text = "";
            txtKulSifre.Text = "";
        }

        private void btnKulGuncelle_Click(object sender, EventArgs e)
        {
            if (dgvKullanicilar.SelectedRows.Count > 0)
            {
                int seciliId = Convert.ToInt32(dgvKullanicilar.SelectedRows[0].Cells["Id"].Value);
                Kullanıcı guncellenecek = db.KullanıcıSet.FirstOrDefault(x => x.Id == seciliId);

                if (guncellenecek != null)
                {
                    guncellenecek.AdSoyad = txtKulAdSoyad.Text;
                    guncellenecek.Email = txtKulEmail.Text;
                    guncellenecek.Sifre = txtKulSifre.Text;
                    guncellenecek.Rol = cmbKulRol.SelectedItem.ToString();
                    guncellenecek.SubeId = Convert.ToInt32(cmbKulSube.SelectedValue);

                    // güncelleme
                    db.SaveChanges();
                    MessageBox.Show("Kullanıcı başarıyla güncellendi!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    RefreshKullanicilar();
                }
            }
        }

        private void btnKulSil_Click(object sender, EventArgs e)
        {
            if (dgvKullanicilar.SelectedRows.Count > 0)
            {
                int seciliId = Convert.ToInt32(dgvKullanicilar.SelectedRows[0].Cells["Id"].Value);
                Kullanıcı silinecek = db.KullanıcıSet.FirstOrDefault(x => x.Id == seciliId);

                if (silinecek != null)
                {
                    // silme
                    db.KullanıcıSet.Remove(silinecek);
                    db.SaveChanges();
                    MessageBox.Show("Kullanıcı başarıyla silindi!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    RefreshKullanicilar();

                    txtKulAdSoyad.Text = "";
                    txtKulEmail.Text = "";
                    txtKulSifre.Text = "";
                }
            }
        }

        private void txtKulAra_TextChanged(object sender, EventArgs e)
        {
            // listeleme
            dgvKullanicilar.DataSource = db.KullanıcıSet.Where(x => x.AdSoyad.Contains(txtKulAra.Text) || 
                                                                  x.Email.Contains(txtKulAra.Text))
            .Select(x => new {
                x.Id,
                x.AdSoyad,
                x.Email,
                x.Sifre,
                x.Rol,
                SubeAdi = x.Sube.Ad,
                x.SubeId
            }).ToList();
        }

        private void btnSubeListele_Click(object sender, EventArgs e)
        {
            txtSubeAra.Text = "";
            RefreshSubeler();
        }

        private void btnArabaListele_Click(object sender, EventArgs e)
        {
            txtArabaAra.Text = "";
            RefreshArabalar();
        }

        private void btnKulListele_Click(object sender, EventArgs e)
        {
            txtKulAra.Text = "";
            RefreshKullanicilar();
        }
    }
}
