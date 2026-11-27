using DesktopBattery.Constants;

namespace DesktopBattery.UI;

public sealed class DarkGrid : DataGridView
{
    public DarkGrid()
    {
        ReadOnly = true;
        AllowUserToAddRows = false;
        AllowUserToDeleteRows = false;
        AllowUserToResizeRows = false;
        RowHeadersVisible = false;
        SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        BorderStyle = BorderStyle.None;
        CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        BackgroundColor = Theme.Surface;
        GridColor = Theme.Separator;
        EnableHeadersVisualStyles = false;
        ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        Font = new Font(Theme.FontFamily, 9.5f);

        DefaultCellStyle.BackColor = Theme.Surface;
        DefaultCellStyle.ForeColor = Theme.Foreground;
        DefaultCellStyle.SelectionBackColor = Theme.MenuHover;
        DefaultCellStyle.SelectionForeColor = Theme.Foreground;
        ColumnHeadersDefaultCellStyle.BackColor = Theme.Background;
        ColumnHeadersDefaultCellStyle.ForeColor = Theme.Muted;
        ColumnHeadersDefaultCellStyle.SelectionBackColor = Theme.Background;
        ColumnHeadersDefaultCellStyle.SelectionForeColor = Theme.Muted;
    }
}
