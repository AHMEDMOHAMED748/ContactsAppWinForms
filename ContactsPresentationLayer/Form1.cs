using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ContactsBusinessLayer;

namespace ContactsPresentationLayer
{
    public partial class FrmListContacts : Form
    {
        public FrmListContacts()
        {
            InitializeComponent();
        }

        private void _RefreshContactsList()
        {
            dgvAllContacts.DataSource = clsContact.GetAllContacts();
        }

        private void FrmListContacts_Load(object sender, EventArgs e)
        {
            _RefreshContactsList();
        }

       
        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmAddEditContact frm = new FrmAddEditContact((int)dgvAllContacts.CurrentRow.Cells[0].Value);
            frm.ShowDialog();

            _RefreshContactsList();
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to delete contact [" + 
                dgvAllContacts.CurrentRow.Cells[0].Value + "]", "Confirm Delete",
                MessageBoxButtons.OKCancel) == DialogResult.OK)
            {

                //Perform Delele and refresh
                if (clsContact.DeleteContact((int)dgvAllContacts.CurrentRow.Cells[0].Value))
                {
                    MessageBox.Show("Contact Deleted Successfully.");
                    _RefreshContactsList();
                }

                else
                {
                    MessageBox.Show("Contact is not deleted.");
                }
            }
        }

        private void btnAddNew_Click(object sender, EventArgs e)
        {
            FrmAddEditContact frm = new FrmAddEditContact(-1);
            frm.ShowDialog();
            _RefreshContactsList();
        }
    }
}
