using SutiForms.Models;

// Forms projekt neve: SutiForms (.NET 8, Scaffold ebben is kell, Default project = SutiForms!)
// Tervező: DataGridView ráhúzva, Anchor = Top, Bottom, Left, Right
// Esemény: Form1 kijelölve -> Properties -> villám ikon -> FormClosing -> dupla klikk

namespace SutiForms
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            // DataGridView (2p)
            ReceptContext context = new ReceptContext();
            dataGridView1.DataSource = context.Nyersanyagok.ToList();
        }

        // Kilépés csak megerősítés után (2p)
        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (MessageBox.Show("Biztosan kilépsz?", "Kilépés", MessageBoxButtons.YesNo) != DialogResult.Yes)
            {
                e.Cancel = true;
            }
        }
    }
}
