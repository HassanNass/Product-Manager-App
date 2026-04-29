using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Product_Manager
{
    public partial class HomeForm : Form
    {
        public HomeForm()
        {
            InitializeComponent();
            update();
        }

        private void update()
        {
            lblCount.Text = "Count: " + lstItem.Items.Count.ToString();
            txtItem.Clear();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtItem.Text))
            {
                MessageBox.Show("You Must Enter an Item Name!", "Error");
                return;
            }
            lstItem.Items.Add(txtItem.Text);
            update();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            int index = lstItem.SelectedIndex;
            if (string.IsNullOrWhiteSpace(txtItem.Text))
            {
                MessageBox.Show("Item name cannot be empty!", "Info");
                return;
            }
            if (index < 0)
            {
                MessageBox.Show("You must chose the item you want to edit!", "Info");
                return;
            }
            lstItem.Items[index] = txtItem.Text;
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            DialogResult dialog = new DialogResult();
            dialog = MessageBox.Show("Are you sure you want to Delete this item?", "Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (dialog == DialogResult.Yes)
            {
                int index = lstItem.SelectedIndex;
                if (index < 0)
                {
                    MessageBox.Show("Select an Item to Delete!", "Error");
                    return;
                }
                lstItem.Items.RemoveAt(index);
                update();
            }
        }

        private void btnSort_Click(object sender, EventArgs e)
        {
            lstItem.Sorted = true;
        }

        private void btnAddAtIndex_Click(object sender, EventArgs e)
        {
            int index = lstItem.SelectedIndex;
            if (string.IsNullOrWhiteSpace (txtItem.Text))
            {
                MessageBox.Show("Item name cannot be empty!", "Error");
                return;
            }
            if (index < 0)
            {
                MessageBox.Show("Select the location you want to add the item at", "Error");
                return;
            }
            lstItem.Items.Insert(index, txtItem.Text);
            update();
        }

        private void btnAddToCart_Click(object sender, EventArgs e)
        {
            string item = lstItem.SelectedItem.ToString();
            if(lstItem.SelectedItem == null)
            {
                MessageBox.Show("Select an item from the list to add to cart", "Error");
                return;
            }
            lstCart.Items.Add(item);
        }

        private void btnRemoveFromCart_Click(object sender, EventArgs e)
        {
            DialogResult dialog = new DialogResult();
            dialog = MessageBox.Show("Are you sure you want to Remove an Item?", "Remove", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dialog == DialogResult.Yes)
            {
                int index = lstCart.SelectedIndex;
                if (index < 0)
                {
                    MessageBox.Show("Select an Item to remove");
                    return;
                }
                lstCart.Items.RemoveAt(index);
            }
        }

        private void btnClearCart_Click(object sender, EventArgs e)
        {
            DialogResult dialog = new DialogResult();
            dialog = MessageBox.Show("Are you sure you want to Clear the cart?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if ( dialog == DialogResult.Yes)
            {
                lstCart.Items.Clear();
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Text Files (*.txt)|*.txt";
            sfd.Title = "Save ListBox";
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                using (StreamWriter sw = new StreamWriter(sfd.FileName))
                {
                    foreach (string line in lstItem.Items)
                    {
                        sw.WriteLine(line);
                    }
                }
                MessageBox.Show("Saved Successfully");
            }
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Text Files (*.txt)|*.txt";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                lstItem.Items.Clear();
                string[] lines = File.ReadAllLines(ofd.FileName);
                lstItem.Items.AddRange(lines);
                MessageBox.Show("Content Loaded Successfully");
            }
            update();
        }

        private void btnMode_Click(object sender, EventArgs e)
        {
            if (btnMode.Text == "Dark")
            {
                btnMode.Text = "Light";
                this.BackColor = ColorTranslator.FromHtml("#1A1D23");
                btnAdd.BackColor = ColorTranslator.FromHtml("#5DADE2");
                btnAddToCart.BackColor = ColorTranslator.FromHtml("#5DADE2");
                btnEdit.BackColor = ColorTranslator.FromHtml("#5DADE2");
                btnRemoveFromCart.BackColor = ColorTranslator.FromHtml("#5DADE2");
                btnDelete.BackColor = ColorTranslator.FromHtml("#E5533D");
                btnClearCart.BackColor = ColorTranslator.FromHtml("#E5533D");
                btnSort.BackColor = ColorTranslator.FromHtml("#5DADE2");
                btnAddAtIndex.BackColor = ColorTranslator.FromHtml("#5DADE2");
                btnSave.BackColor = ColorTranslator.FromHtml("#52C41A");
                btnLoad.BackColor = ColorTranslator.FromHtml("#52C41A");
                lstItem.BackColor = ColorTranslator.FromHtml("#1A1D23");
                lstCart.BackColor = ColorTranslator.FromHtml("#1A1D23");
                txtItem.BackColor = ColorTranslator.FromHtml("#1A1D23");
                panel1.BackColor = ColorTranslator.FromHtml("#5DADE2");

                lblItem.ForeColor = Color.White;
                lblListItems.ForeColor = Color.White;
                lblCart.ForeColor = Color.White;
                lblCount.ForeColor = Color.White;
                lstItem.ForeColor = Color.White;
                lstCart.ForeColor = Color.White;
                txtItem.ForeColor = Color.White;
                lblSelectItem.ForeColor = Color.White;
                lblSelectCart.ForeColor = Color.White;
                txtSelectItem.ForeColor = Color.White;
                txtSelectCart.ForeColor = Color.White;
                txtSelectCart.BackColor = ColorTranslator.FromHtml("#1A1D23");
                txtSelectItem.BackColor = ColorTranslator.FromHtml("#1A1D23");
            }
            else
            {
                btnMode.Text = "Dark";
                this.BackColor = Color.White;
                btnAdd.BackColor = Color.LightSeaGreen;
                btnAddToCart.BackColor = Color.LightSeaGreen;
                btnEdit.BackColor = Color.MediumTurquoise;
                btnRemoveFromCart.BackColor = Color.MediumTurquoise;
                btnDelete.BackColor = Color.Crimson;
                btnClearCart.BackColor = Color.Crimson;
                btnSort.BackColor = Color.LightSlateGray;
                btnAddAtIndex.BackColor = Color.LightSlateGray;
                btnSave.BackColor = Color.LightSlateGray;
                btnLoad.BackColor = Color.LightSlateGray;
                lstCart.BackColor = Color.White;
                lstItem.BackColor= Color.White;
                txtItem.BackColor= Color.White;
                panel1.BackColor = Color.MediumTurquoise;

                lblItem.ForeColor = Color.Black;
                lblListItems.ForeColor = Color.Black;
                lblCart.ForeColor = Color.Black;
                lblCount.ForeColor = Color.Black;
                lstItem.ForeColor = Color.Black;
                lstCart.ForeColor = Color.Black;
                txtItem.ForeColor = Color.Black;
                lblSelectItem.ForeColor = Color.Black;
                lblSelectCart.ForeColor = Color.Black;
                txtSelectItem.ForeColor = Color.Black;
                txtSelectCart.ForeColor = Color.Black;
                txtSelectCart.BackColor = Color.White;
                txtSelectItem.BackColor = Color.White;
            }
        }
        private void lblExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void lstItem_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstItem.SelectedItem != null)
            {
                txtSelectItem.Text = lstItem.SelectedItem.ToString();
            }
        }

        private void lstCart_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstCart.SelectedItem != null)
            {
                txtSelectCart.Text = lstCart.SelectedItem.ToString();
            }
        }
    }
}
