namespace ListView
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            listView1.View = View.Details;
            listView1.FullRowSelect = true;
            listView1.GridLines = true;

            btnThem.Click += btnThem_Click;
            btnSua.Click += btnSua_Click;
            btnXoa.Click += btnXoa_Click;
            listView1.SelectedIndexChanged += listView1_SelectedIndexChanged;
        }



        private void btnThem_Click(object sender, EventArgs e)
        {
            ListViewItem item = new ListViewItem(txtHo.Text);

            item.SubItems.Add(txtTen.Text);
            item.SubItems.Add(txtPhone.Text);

            listView1.Items.Add(item);

            txtHo.Clear();
            txtTen.Clear();
            txtPhone.Clear();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count > 0)
            {
                ListViewItem item = listView1.SelectedItems[0];

                item.Text = txtHo.Text;
                item.SubItems[1].Text = txtTen.Text;
                item.SubItems[2].Text = txtPhone.Text;
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count > 0)
            {
                listView1.Items.Remove(listView1.SelectedItems[0]);

                txtHo.Clear();
                txtTen.Clear();
                txtPhone.Clear();
            }
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count > 0)
            {
                ListViewItem item = listView1.SelectedItems[0];

                txtHo.Text = item.Text;
                txtTen.Text = item.SubItems[1].Text;
                txtPhone.Text = item.SubItems[2].Text;
            }
        }
    }
}
