using System;
using System.Windows.Forms;
using KurumsalTeknikServis.Business;

namespace KurumsalTeknikServis.UI
{
    public partial class AnaForm : Form
    {
        private readonly ServisManager _servisManager = new ServisManager();

        public AnaForm()
        {
            InitializeComponent();
        }

        private void AnaForm_Load(object sender, EventArgs e)
        {
            CihazlariYukle();
        }

        private void CihazlariYukle()
        {
            try
            {
                dgvCihazlar.DataSource = _servisManager.CihazListesiGetir();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veriler yüklenirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnArizaKaydet_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvCihazlar.CurrentRow == null) return;

                int seciliCihazId = Convert.ToInt32(dgvCihazlar.CurrentRow.Cells["CihazID"].Value);
                string aciklama = txtArizaAciklama.Text;

                _servisManager.YeniArizaKaydiOlustur(seciliCihazId, aciklama);
                MessageBox.Show("Arıza kaydı oluşturuldu ve cihaz servise alındı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                
                txtArizaAciklama.Clear();
                CihazlariYukle();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnZimmetle_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvCihazlar.CurrentRow == null) return;

                int seciliCihazId = Convert.ToInt32(dgvCihazlar.CurrentRow.Cells["CihazID"].Value);
                int seciliPersonelId = Convert.ToInt32(cmbPersoneller.SelectedValue);

                _servisManager.PersonelZimmetle(seciliCihazId, seciliPersonelId);
                MessageBox.Show("Cihaz zimmetleme işlemi tamamlandı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                
                CihazlariYukle();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
