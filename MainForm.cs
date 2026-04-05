using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace InventoryManagementApp
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();

            dgvParts.DataSource = Inventory.AllParts;
            dgvProducts.DataSource = Inventory.Products;

            dgvParts.Columns["PartID"].HeaderText = "Part ID";
            dgvParts.Columns["Name"].HeaderText = "Name";
            dgvParts.Columns["Price"].HeaderText = "Price";
            dgvParts.Columns["InStock"].HeaderText = "In Stock";
            dgvParts.Columns["Min"].HeaderText = "Min";
            dgvParts.Columns["Max"].HeaderText = "Max";

            dgvProducts.Columns["ProductID"].HeaderText = "Product ID";
            dgvProducts.Columns["Name"].HeaderText = "Name";
            dgvProducts.Columns["Price"].HeaderText = "Price";
            dgvProducts.Columns["InStock"].HeaderText = "In Stock";
            dgvProducts.Columns["Min"].HeaderText = "Min";
            dgvProducts.Columns["Max"].HeaderText = "Max";

            dgvParts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void btnAddParts_Click(object sender, EventArgs e)
        {
            AddPartForm addPartForm = new AddPartForm();
            addPartForm.ShowDialog();
        }

        private void btnModifyPart_Click(object sender, EventArgs e)
        {
            if (dgvParts.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a part to modify.", "Modify Part", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Part selectedPart = (Part)dgvParts.CurrentRow.DataBoundItem;
            ModifyPartForm modifyPartForm = new ModifyPartForm(selectedPart);
            modifyPartForm.OnPartModified += RefreshPartsGrid;
            modifyPartForm.ShowDialog();
        }

        private void btnAddProducts_Click(object sender, EventArgs e)
        {
            AddProductForm addProductForm = new AddProductForm();
            addProductForm.ShowDialog();
        }

        private void btnModifyProducts_Click(object sender, EventArgs e)
        {
            if (dgvProducts.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a product to modify.", "Modify Product", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Product selectedProduct = (Product)dgvProducts.CurrentRow.DataBoundItem;

            ModifyProductForm modifyProductForm = new ModifyProductForm(selectedProduct);

            modifyProductForm.OnProductUpdate += RefreshProductsGrid;
            modifyProductForm.ShowDialog();
        }

        private void btnDeletePart_Click(object sender, EventArgs e)
        {
            if (dgvParts.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a part to delete.", "Delete Part", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show("Are you sure you want to delete this part?", "Delete Part", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Part selectedPart = (Part)dgvParts.CurrentRow.DataBoundItem;
                if (!IsPartAssociated(selectedPart))
                {
                    Inventory.DeletePart(selectedPart);
                }
                else
                {
                    MessageBox.Show("Part cannot be deleted because it is associated with a Product.", "Can't Delete", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void btnDeleteProducts_Click(object sender, EventArgs e)
        {
            if (dgvProducts.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a product to delete.", "Delete Product", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show("Are you sure you want to delete this product?", "Delete Product", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Product selectedProduct = (Product)dgvProducts.CurrentRow.DataBoundItem;
                Inventory.RemoveProduct(selectedProduct.ProductID);
            }
        }

        private void btnSearchParts_Click(object sender, EventArgs e)
        {
            string searchText = tbSearchParts.Text.ToLower();

            if (string.IsNullOrWhiteSpace(searchText))
            {
                dgvParts.DataSource = Inventory.AllParts;
                return;
            }

            var searchResults = Inventory.AllParts.Where(p => p.Name.ToLower().Contains(searchText) || p.PartID.ToString().Contains(searchText)).ToList();

            dgvParts.DataSource = new BindingList<Part>(searchResults);
        }

        private void btnSearchProducts_Click(object sender, EventArgs e)
        {
            string searchText = tbSearchProducts.Text.ToLower();

            if (string.IsNullOrWhiteSpace(searchText))
            {
                dgvProducts.DataSource = Inventory.Products;
                return;
            }

            var searchResults = Inventory.Products.Where(p => p.Name.ToLower().Contains(searchText) || p.ProductID.ToString().Contains(searchText)).ToList();

            dgvProducts.DataSource = new BindingList<Product>(searchResults);
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void RefreshPartsGrid()
        {
            dgvParts.DataSource = null;
            dgvParts.DataSource = Inventory.AllParts;
        }

        private void RefreshProductsGrid()
        {
            dgvProducts.DataSource = null;
            dgvProducts.DataSource = Inventory.Products;
        }

        public static bool IsPartAssociated(Part part)
        {
            foreach (var product in Inventory.Products)
            {
                if (product.AssociatedParts.Contains(part))
                {
                    return true;
                }
            }
            return false;
        }

        private void MainForm_Load(object sender, EventArgs e)
        {

        }
    }
}
