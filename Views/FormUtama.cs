namespace FLOSSLOOP.Views
{
    public partial class FormUtama : Form
    {
        public FormUtama()
        {
            InitializeComponent();

            // Saat aplikasi jalan, langsung buka LoginForm ke dalam panel.
            // Kita mengirimkan 'this' (FormUtama) agar LoginForm mengenali siapa induknya.
            BukaFormDiPanel(new LoginForm(this));
        }

        // Fungsi untuk mengganti isi panel utama tanpa membuka jendela/tab baru
        public void BukaFormDiPanel(Form formAnak)
        {
            if (this.PanelUtama.Controls.Count > 0)
            {
                this.PanelUtama.Controls[0].Dispose(); // Bersihkan form sebelumnya
                this.PanelUtama.Controls.Clear();
            }

            formAnak.TopLevel = false;
            formAnak.WindowState = FormWindowState.Normal;
            formAnak.FormBorderStyle = FormBorderStyle.None;
            formAnak.Dock = DockStyle.Fill;

            this.PanelUtama.Controls.Add(formAnak);
            this.PanelUtama.Tag = formAnak;
            this.AcceptButton = formAnak.AcceptButton;
            formAnak.Show();
        }
    }
}
