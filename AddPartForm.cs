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
    public partial class AddPartForm : Form
    {
        public AddPartForm()
        {
            InitializeComponent();
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            lblCompanyOrMachine.Text = "Machine Id";
        }

        private void rbOutsourced_CheckedChanged(object sender, EventArgs e)
        {
            lblCompanyOrMachine.Text = "Comapny Name";
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ValidateForm()
        {
            bool allFieldsFilled =
                !string.IsNullOrWhiteSpace(tbName.Text) &&
                !string.IsNullOrWhiteSpace(tbInventory.Text) &&
                !string.IsNullOrWhiteSpace(tbPrice.Text) &&
                !string.IsNullOrWhiteSpace(tbMax.Text) &&
                !string.IsNullOrWhiteSpace(tbMin.Text) &&
                !string.IsNullOrWhiteSpace(tbCompanyOrMachine.Text);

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
                if (min > max)
                {
                    btnSave.Enabled = false;
                    return;
                }

                if (inventory >= min && inventory <= max)
                {
                    btnSave.Enabled = true;
                }
                else
                {
                    btnSave.Enabled = false;
                }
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
                int inventory = int.Parse(tbInventory.Text);
                decimal price = decimal.Parse(tbPrice.Text);
                int max = int.Parse(tbMax.Text);
                int min = int.Parse(tbMin.Text);

                if (rbInHouse.Checked)
                {
                    Inhouse newPart = new Inhouse
                    {
                        PartID = Inventory.AllParts.Count + 1,
                        Name = tbName.Text,
                        Price = price,
                        InStock = inventory,
                        Min = min,
                        Max = max,
                        MachineID = int.Parse(tbCompanyOrMachine.Text)
                    };
                    Inventory.AddPart(newPart);
                }
                else
                {
                    Outsourced newPart = new Outsourced
                    {
                        PartID = Inventory.AllParts.Count + 1,
                        Name = tbName.Text,
                        Price = price,
                        InStock = inventory,
                        Min = min,
                        Max = max,
                        CompanyName = tbCompanyOrMachine.Text
                    };
                    Inventory.AddPart(newPart);
                }
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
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

        private void tbCompanyOrMachine_TextChanged(object sender, EventArgs e)
        {
            ValidateForm();
        }

        private void AddPartForm_Load(object sender, EventArgs e)
        {

        }
    }
}
