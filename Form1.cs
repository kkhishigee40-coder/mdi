namespace mdi
{
    public partial class Form1 : Form
    {
        private int formindex = 0;

        public Form1()
        {
            InitializeComponent();
            formindex = 0;

            this.IsMdiContainer = true;
            this.Text = "Олон баримтын интерфэйс /Эцэг цонх/";

            SetupMenus();
        }

        // ================= Tsesiig code-oor holboh =================
        private static string Clean(string s)
        {
            return (s ?? "").Replace("&", "").Trim().ToLower();
        }

        private ToolStripMenuItem FindChild(ToolStripMenuItem parent, params string[] names)
        {
            foreach (ToolStripItem it in parent.DropDownItems)
            {
                if (it is ToolStripMenuItem mi)
                {
                    string t = Clean(mi.Text);
                    foreach (var n in names)
                        if (t == n.ToLower()) return mi;
                }
            }
            return null;
        }

        private ToolStripMenuItem Ensure(ToolStripMenuItem parent, Action act, string text, params string[] names)
        {
            var mi = FindChild(parent, names);
            if (mi == null)
            {
                mi = new ToolStripMenuItem(text);
                parent.DropDownItems.Add(mi);
            }
            mi.Click += (s, e) => act();
            return mi;
        }

        private void SetupMenus()
        {
            var menu = this.Controls.OfType<MenuStrip>().FirstOrDefault();
            if (menu == null)
            {
                MessageBox.Show("MenuStrip oldsongui!");
                return;
            }
            this.MainMenuStrip = menu;

            ToolStripMenuItem file = null, view = null;
            foreach (ToolStripItem it in menu.Items)
            {
                if (it is ToolStripMenuItem m)
                {
                    if (Clean(m.Text) == "file") file = m;
                    if (Clean(m.Text) == "view") view = m;
                }
            }

            if (file != null)
            {
                Ensure(file, DoNew, "New", "new");
                Ensure(file, () => Application.Exit(), "Exit", "exit");
            }

            if (view != null)
            {
                Ensure(view, () => LayoutMdi(MdiLayout.ArrangeIcons), "Arrange Icons", "arrange icons");
                Ensure(view, () => LayoutMdi(MdiLayout.Cascade), "Cascade", "cascade");
                Ensure(view, () => LayoutMdi(MdiLayout.TileHorizontal), "Tile-Horiz", "tile-horiz", "tile horizontal", "tile horiz");
                Ensure(view, () => LayoutMdi(MdiLayout.TileVertical), "Tile-Vert", "tile-vert", "tile vertical", "tile vert");

                // Neegdsen huu tsonhnuudiin jagsaalt View tses deer garna
                menu.MdiWindowListItem = view;
            }
        }

        // ================= File -> New =================
        private void DoNew()
        {
            formindex = this.MdiChildren.Length;
            Form ChildForm = new Form();
            ChildForm.Name = "Child" + (formindex + 1).ToString();
            ChildForm.Text = "Child" + (formindex + 1).ToString();
            ChildForm.MdiParent = this;
            TextBox txtBox = new TextBox();
            txtBox.Dock = DockStyle.Fill;
            txtBox.Multiline = true;
            ChildForm.Controls.Add(txtBox);
            ChildForm.Show();
        }

        // ===== Designer-t holbogdson baij magadgui hooson function-uud (ustgahgui) =====
        private void viewToolStripMenuItem_Click(object sender, EventArgs e) { }
        private void fileToolStripMenuItem_Click(object sender, EventArgs e) { }
        private void editToolStripMenuItem_Click(object sender, EventArgs e) { }
        private void newToolStripMenuItem_Click(object sender, EventArgs e) { }
        private void exitToolStripMenuItem_Click(object sender, EventArgs e) { }
        private void arrangeIconsToolStripMenuItem_Click(object sender, EventArgs e) { }
        private void cascadeToolStripMenuItem_Click(object sender, EventArgs e) { }
        private void tileHorizToolStripMenuItem_Click(object sender, EventArgs e) { }
        private void tileVertToolStripMenuItem_Click(object sender, EventArgs e) { }
    }
}