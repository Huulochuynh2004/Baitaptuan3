using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Baitaptuan3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            // Set up ListView columns
            listView1.View = View.Details;
            listView1.FullRowSelect = true;
            listView1.Columns.Add("Last Name", 100);
            listView1.Columns.Add("First Name", 100);
            listView1.Columns.Add("Phone", 100);

            // Optional: Add some sample data
            listView1.Items.Add(new ListViewItem(new[] { "Ly", "Thi Bong", "23456" }));
            listView1.Items.Add(new ListViewItem(new[] { "Nguyen", "Van Chinh", "4555" }));
            listView1.Items.Add(new ListViewItem(new[] { "Tran", "Chanh Truc", "123456" }));

            // Event handlers
            listView1.Click += ListView1_Click;
            btnAdd.Click += BtnAdd_Click;
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            // Add new item from textboxes
            var lastName = txtLastName.Text.Trim();
            var firstName = txtFirstName.Text.Trim();
            var phone = txtPhone.Text.Trim();

            if (lastName == "" || firstName == "" || phone == "")
            {
                MessageBox.Show("Please fill all fields.");
                return;
            }

            var item = new ListViewItem(new[] { lastName, firstName, phone });
            listView1.Items.Add(item);

            // Clear textboxes
            txtLastName.Clear();
            txtFirstName.Clear();
            txtPhone.Clear();
        }

        private void ListView1_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count > 0)
            {
                var item = listView1.SelectedItems[0];
                txtLastName.Text = item.SubItems[0].Text;
                txtFirstName.Text = item.SubItems[1].Text;
                txtPhone.Text = item.SubItems[2].Text;
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
