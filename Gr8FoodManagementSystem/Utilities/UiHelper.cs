using System.Data;

namespace Gr8FoodManagementSystem.Utilities;

public static class UiHelper
{
    public static DataGridView CreateReadOnlyGrid(int left, int top, int width, int height)
    {
        return new DataGridView
        {
            Left = left,
            Top = top,
            Width = width,
            Height = height,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            MultiSelect = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            AutoGenerateColumns = true
        };
    }

    public static void BindComboBox(ComboBox comboBox, DataTable source, string valueMember, string displayMember, string? allText = null)
    {
        var bindingTable = source.Copy();

        if (!string.IsNullOrWhiteSpace(allText))
        {
            var row = bindingTable.NewRow();
            row[valueMember] = 0;
            row[displayMember] = allText;
            bindingTable.Rows.InsertAt(row, 0);
        }

        comboBox.DataSource = bindingTable;
        comboBox.ValueMember = valueMember;
        comboBox.DisplayMember = displayMember;
        comboBox.DropDownStyle = ComboBoxStyle.DropDownList;
    }

    public static bool Confirm(string message)
    {
        return MessageBox.Show(
            message,
            "Gr8Food Management System",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question) == DialogResult.Yes;
    }

    public static void ShowInfo(string message)
    {
        MessageBox.Show(message, "Gr8Food Management System", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    public static void ShowError(string message)
    {
        MessageBox.Show(message, "Gr8Food Management System", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
