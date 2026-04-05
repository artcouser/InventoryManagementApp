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
    public partial class ModifyProductForm : Form
    {
        private Product currentProduct;
        public event Action OnProductUpdate;

        public ModifyProductForm(Product selectedProduct)
        {
            InitializeComponent();
            currentProduct = selectedProduct;

            tbID.Text = currentProduct.ProductID.ToString();
            tbName.Text = currentProduct.Name;
            tbInventory.Text = currentProduct.InStock.ToString();
            tbPrice.Text = currentProduct.Price.ToString();
            tbMax.Text = currentProduct.Max.ToString();
            tbMin.Text = currentProduct.Min.ToString();

            dgvAssociatedParts.DataSource = new BindingList<Part>(currentProduct.AssociatedParts);
            dgvAllParts.DataSource = Inventory.AllParts;

            dgvAllParts.Columns["PartID"].HeaderText = "Part ID";
            dgvAllParts.Columns["Name"].HeaderText = "Name";
            dgvAllParts.Columns["Price"].HeaderText = "Price";
            dgvAllParts.Columns["InStock"].HeaderText = "In Stock";
            dgvAllParts.Columns["Min"].HeaderText = "Min";
            dgvAllParts.Columns["Max"].HeaderText = "Max";

            dgvAssociatedParts.Columns["PartID"].HeaderText = "Part ID";
            dgvAssociatedParts.Columns["Name"].HeaderText = "Name";
            dgvAssociatedParts.Columns["Price"].HeaderText = "Price";
            dgvAssociatedParts.Columns["InStock"].HeaderText = "In Stock";
            dgvAssociatedParts.Columns["Min"].HeaderText = "Min";
            dgvAssociatedParts.Columns["Max"].HeaderText = "Max";

            dgvAllParts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAssociatedParts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            ValidateForm();
        }

        private void ModifyProductForm_Load(object sender, EventArgs e)
        {

        }

        private void ValidateForm()
        {
            bool allFieldsFilled =
                !string.IsNullOrWhiteSpace(tbName.Text) &&
                !string.IsNullOrWhiteSpace(tbInventory.Text) &&
                !string.IsNullOrWhiteSpace(tbPrice.Text) &&
                !string.IsNullOrWhiteSpace(tbMax.Text) &&
                !string.IsNullOrWhiteSpace(tbMin.Text);

            if (!allFieldsFilled)
            {
                btnSave.Enabled = false;
                return;
            }

            if (int.TryParse(tbInventory.Text, out int inventory) &&
                decimal.TryParse(tbPrice.Text, out _) &&
                int.TryParse(tbMax.Text, out int max) &&
                int.TryParse(tbMin.Text, out int min))
            {
                btnSave.Enabled = min <= max && inventory >= min && inventory <= max;
            }
            else
            {
                btnSave.Enabled = false;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                int id = int.Parse(tbID.Text);
                int inventory = int.Parse(tbInventory.Text);
                decimal price = decimal.Parse(tbPrice.Text);
                int max = int.Parse(tbMax.Text);
                int min = int.Parse(tbMin.Text);

                if (min > max || inventory < min || inventory > max)
                {
                    MessageBox.Show("Invalid Min, Max, or Inventory values.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                currentProduct.ProductID = id;
                currentProduct.Name = tbName.Text;
                currentProduct.Price = price;
                currentProduct.InStock = inventory;
                currentProduct.Min = min;
                currentProduct.Max = max;

                currentProduct.AssociatedParts = dgvAssociatedParts.DataSource as BindingList<Part>;

                OnProductUpdate?.Invoke();
                this.Close(); 
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (dgvAllParts.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a part to add.", "Add Part", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Part selectedPart = (Part)dgvAllParts.CurrentRow.DataBoundItem;
            var associatedParts = dgvAssociatedParts.DataSource as BindingList<Part>;

            if (associatedParts != null && !associatedParts.Contains(selectedPart))
            {
                associatedParts.Add(selectedPart);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvAssociatedParts.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a part to remove.", "Remove Part", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Part selectedPart = (Part)dgvAssociatedParts.CurrentRow.DataBoundItem;
            var associatedParts = dgvAssociatedParts.DataSource as BindingList<Part>;

            if (associatedParts != null)
            {
                DialogResult result = MessageBox.Show($"Are you sure you want to remove {selectedPart.Name}?", "Remove Part", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    associatedParts.Remove(selectedPart);
                }
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void tbID_TextChanged(object sender, EventArgs e)
        {
            ValidateForm();
        }

        private void tbName_TextChanged(object sender, EventArgs e)
        {
            ValidateForm();
        }

        private void tbInventory_TextChanged(object sender, EventArgs e)
        {
            ValidateForm();
        }

        private void tbPrice_TextChanged(object sender, EventArgs e)
        {
            ValidateForm();
        }

        private void tbMax_TextChanged(object sender, EventArgs e)
        {
            ValidateForm();
        }

        private void tbMin_TextChanged(object sender, EventArgs e)
        {
            ValidateForm();
        }
    }
}
