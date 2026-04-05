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
    public partial class ModifyPartForm : Form
    {
        private Part currentPart;
        public event Action OnPartModified;

        public ModifyPartForm(Part selectedPart)
        {
            InitializeComponent();
            currentPart = selectedPart;

            tbID.Text = selectedPart.PartID.ToString();
            tbName.Text = selectedPart.Name;
            tbInventory.Text = selectedPart.InStock.ToString();
            tbPrice.Text = selectedPart.Price.ToString();
            tbMax.Text = selectedPart.Max.ToString();
            tbMin.Text = selectedPart.Min.ToString();

            if (selectedPart is Inhouse inhousePart)
            {
                rbInHouse.Checked = true;
                tbCompanyOrMachine.Text = inhousePart.MachineID.ToString();
            }
            else if (selectedPart is Outsourced outsourcedPart)
            {
                rbOutsourced.Checked = true;
                tbCompanyOrMachine.Text = outsourcedPart.CompanyName;
            }

            ValidateForm();
        }

        private void ModifyPartForm_Load(object sender, EventArgs e)
        {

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
                    MessageBox.Show("Invalid values for Min, Max, or Inventory.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Part updatedPart;

                if (rbInHouse.Checked)
                {
                    if (currentPart is Outsourced)
                    {
                        updatedPart = new Inhouse
                        {
                            PartID = currentPart.PartID,
                            Name = tbName.Text,
                            Price = price,
                            InStock = inventory,
                            Min = min,
                            Max = max,
                            MachineID = int.Parse(tbCompanyOrMachine.Text)
                        };
                    }
                    else
                    {
                        var inhousePart = (Inhouse)currentPart;
                        inhousePart.Name = tbName.Text;
                        inhousePart.Price = price;
                        inhousePart.InStock = inventory;
                        inhousePart.Min = min;
                        inhousePart.Max = max;
                        inhousePart.MachineID = int.Parse(tbCompanyOrMachine.Text);
                        updatedPart = inhousePart;
                    }
                }
                else
                {
                    if (currentPart is Inhouse)
                    {
                        updatedPart = new Outsourced
                        {
                            PartID = currentPart.PartID,
                            Name = tbName.Text,
                            Price = price,
                            InStock = inventory,
                            Min = min,
                            Max = max,
                            CompanyName = tbCompanyOrMachine.Text
                        };
                    }
                    else
                    {
                        var outsourcedPart = (Outsourced)currentPart;
                        outsourcedPart.Name = tbName.Text;
                        outsourcedPart.Price = price;
                        outsourcedPart.InStock = inventory;
                        outsourcedPart.Min = min;
                        outsourcedPart.Max = max;
                        outsourcedPart.CompanyName = tbCompanyOrMachine.Text;
                        updatedPart = outsourcedPart;
                    }
                }

                Inventory.UpdatePart(updatedPart);

                OnPartModified?.Invoke();

                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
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

        private void rbInHouse_CheckedChanged(object sender, EventArgs e)
        {
            lblCompanyOrMachine.Text = "Machine ID";
        }

        private void rbOutsourced_CheckedChanged(object sender, EventArgs e)
        {
            lblCompanyOrMachine.Text = "Company Name";
        }
    }
}
