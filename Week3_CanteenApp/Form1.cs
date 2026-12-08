using System;
using System.Drawing;
using System.Windows.Forms;

namespace Week3_CanteenApp;

public partial class Form1 : Form
{
    private TextBox txtItemName;
    private TextBox txtPrice;
    private TextBox txtQuantity;
    private ListBox lstQueue;
    private Button btnAdd;
    private Button btnRemove;
    private Button btnClear;
    private Label lblStatus;
    private Label lblName;
    private Label lblPrice;
    private Label lblQty;

    public Form1()
    {
        InitializeComponent();
        SetupControls();
    }

    private void SetupControls()
    {
        this.Text = "Canteen Order System";
        this.Size = new Size(420, 420);

        // Labels
        lblName = new Label { Text = "Item Name:", Location = new Point(20, 20), AutoSize = true };
        lblPrice = new Label { Text = "Price (₱):", Location = new Point(20, 60), AutoSize = true };
        lblQty = new Label { Text = "Quantity:", Location = new Point(20, 100), AutoSize = true };

        // TextBoxes
        txtItemName = new TextBox { Location = new Point(120, 18), Width = 220 };
        txtPrice = new TextBox { Location = new Point(120, 58), Width = 220 };
        txtQuantity = new TextBox { Location = new Point(120, 98), Width = 220 };

        // Buttons
        btnAdd = new Button { Text = "Add to Order", Location = new Point(20, 140), Width = 150, BackColor = Color.LightGreen };
        btnRemove = new Button { Text = "Remove Selected", Location = new Point(190, 140), Width = 150, BackColor = Color.LightSalmon };
        btnClear = new Button { Text = "Clear All", Location = new Point(20, 180), Width = 320, BackColor = Color.LightCoral };

        // ListBox
        lstQueue = new ListBox { Location = new Point(20, 230), Width = 320, Height = 120 };

        // Status Label
        lblStatus = new Label { Text = "✓ Ready", Location = new Point(20, 360), AutoSize = true, ForeColor = Color.Green };

        // Add controls to form
        this.Controls.Add(lblName);
        this.Controls.Add(lblPrice);
        this.Controls.Add(lblQty);
        this.Controls.Add(txtItemName);
        this.Controls.Add(txtPrice);
        this.Controls.Add(txtQuantity);
        this.Controls.Add(btnAdd);
        this.Controls.Add(btnRemove);
        this.Controls.Add(btnClear);
        this.Controls.Add(lstQueue);
        this.Controls.Add(lblStatus);

        // Wire up events
        btnAdd.Click += btnAdd_Click;
        btnRemove.Click += btnRemove_Click;
        btnClear.Click += btnClear_Click;
        lstQueue.SelectedIndexChanged += LstQueue_SelectedIndexChanged;
        LstQueue_SelectedIndexChanged(null, EventArgs.Empty);
    }

    private void btnAdd_Click(object sender, EventArgs e)
    {
        // Validate Item Name
        if (string.IsNullOrWhiteSpace(txtItemName.Text))
        {
            MessageBox.Show("Please enter the Item Name.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtItemName.Focus();
            return;
        }

        // Validate Price
        if (!decimal.TryParse(txtPrice.Text, out decimal price) || price <= 0)
        {
            MessageBox.Show("Price must be a positive number (e.g., 25.50).", "Invalid Price", MessageBoxButtons.OK, MessageBoxIcon.Error);
            txtPrice.Focus();
            return;
        }

        // Validate Quantity
        if (!int.TryParse(txtQuantity.Text, out int qty) || qty <= 0)
        {
            MessageBox.Show("Quantity must be a whole number greater than zero.", "Invalid Quantity", MessageBoxButtons.OK, MessageBoxIcon.Error);
            txtQuantity.Focus();
            return;
        }

        // Add to list
        string displayText = $"{txtItemName.Text.Trim()} — ₱{price:F2} × {qty}";
        lstQueue.Items.Add(displayText);
        lblStatus.Text = $"✓ Added: {txtItemName.Text.Trim()}";
        lblStatus.ForeColor = System.Drawing.Color.Green;
        ClearInputs();
    }

    private void btnRemove_Click(object sender, EventArgs e)
    {
        if (lstQueue.SelectedIndex == -1)
        {
            MessageBox.Show("Please select an item to remove first.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        lstQueue.Items.RemoveAt(lstQueue.SelectedIndex);
        lblStatus.Text = "✓ Item removed";
        lblStatus.ForeColor = System.Drawing.Color.OrangeRed;
    }

    private void btnClear_Click(object sender, EventArgs e)
    {
        if (MessageBox.Show("Clear all items from the order list?", "Confirm Clear",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
        {
            lstQueue.Items.Clear();
            lblStatus.Text = "✓ Order cleared";
            lblStatus.ForeColor = System.Drawing.Color.OrangeRed;
            ClearInputs();
        }
    }

    private void LstQueue_SelectedIndexChanged(object? sender, EventArgs e)
    {
        btnRemove.Enabled = lstQueue.SelectedIndex != -1;
    }

    private void ClearInputs()
    {
        txtItemName.Clear();
        txtPrice.Clear();
        txtQuantity.Clear();
        txtItemName.Focus();
    }
}
