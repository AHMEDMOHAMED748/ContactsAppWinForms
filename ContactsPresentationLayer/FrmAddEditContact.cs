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
    public partial class FrmAddEditContact : Form
    {
        public enum enMode {AddNew =0,Update=1 };
        private enMode _Mode;

        int _ContactID;
        clsContact _Contact;
        
        public FrmAddEditContact(int ContactID)
        {
            InitializeComponent();

            _ContactID = ContactID;

            if (ContactID == -1)
            {
                _Mode = enMode.AddNew;
            }
            else
            {
                _Mode = enMode.Update;
            }
        }

        private void _FillCountriesInComboBox()
        {
            DataTable dtCountries = clsCountry.GetAllCountries(); 

            foreach (DataRow Row in dtCountries.Rows)
            {
                cbCountry.Items.Add(Row["CountryName"]);
            }
        }

        private void _LoadData()
        {
            _FillCountriesInComboBox();
            cbCountry.SelectedIndex = 0;

            if(_Mode == enMode.AddNew) 
            {
                lblMode.Text = "Add New Mode";
                _Contact = new clsContact();
                return;
            }

            _Contact = clsContact.Find(_ContactID);

            if (_Contact == null)
            {
                MessageBox.Show("The Form Will Be Closed Because No Contact With ID","No Contact",MessageBoxButtons.OK);
                this.Close();
                return;
            }

            lblMode.Text = "Edit Contact ID = "+_ContactID;

            lblContactID.Text = _ContactID.ToString();
            txtBoxFirstName.Text = _Contact.FirstName;
            txtboxLastName.Text = _Contact.LastName;
            txtboxEmail.Text = _Contact.Email;
            txtboxPhone.Text = _Contact.Phone;
            txtboxAddress.Text = _Contact.Address;
            dateTimePicker1.Value = _Contact.DateOfBirth;

            if(_Contact.ImagePath != "")
            {
                pictureBox1.Load(_Contact.ImagePath);
            }

            llRemoveImage.Visible = (_Contact.ImagePath != "");
            
            cbCountry.SelectedIndex = cbCountry.FindString(clsCountry.Find(_Contact.CountryID).CountryName);
        }

        private void FrmAddEditContact_Load(object sender, EventArgs e)
        {
            _LoadData();
        }

        private void btnsave_Click(object sender, EventArgs e)
        {
            int CountryID = clsCountry.Find(cbCountry.Text).ID;

            _Contact.FirstName = txtBoxFirstName.Text;
            _Contact.LastName = txtboxLastName.Text;
            _Contact.Email = txtboxEmail.Text;
            _Contact.DateOfBirth = dateTimePicker1.Value;
            _Contact.Address = txtboxAddress.Text;
            _Contact.Phone = txtboxPhone.Text;
            _Contact.CountryID = CountryID;

            if(pictureBox1.ImageLocation!=null)
            {
                _Contact.ImagePath = pictureBox1.ImageLocation;
            }
            else
            {
                _Contact.ImagePath= "";
            }

            if(_Contact.Save())
            {
                MessageBox.Show("Data Saved Successfully");
            }
            else
            {
                MessageBox.Show("Error : Data Is Not Saved Successfully");
            }

            _Mode = enMode.Update;
            lblMode.Text = "Edit Contact ID : "+_Contact.ID;
            lblContactID.Text = _Contact.ID.ToString();
        }
        struct CountryItem
        {
            public string Text;
            public int Value;
            public CountryItem(string Text, int Value)
            {
                this.Text = Text;
                this.Value = Value;
            }
        }

        private void llOpenFileDialog_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            openFileDialog1.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp";
            openFileDialog1.FilterIndex = 1;
            openFileDialog1.RestoreDirectory = true;

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                // process the selected file
                string SelectedFilePath = openFileDialog1.FileName;


                pictureBox1.Load(SelectedFilePath);
            }

        }
        private void llRemoveImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            pictureBox1.ImageLocation = null;
            llRemoveImage.Visible = false;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
