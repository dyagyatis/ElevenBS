using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x02000173 RID: 371
	public class GroupByGrid : DataGridView
	{
		// Token: 0x06000EE7 RID: 3815 RVA: 0x0000B0CA File Offset: 0x000092CA
		protected override void OnCellFormatting(DataGridViewCellFormattingEventArgs args)
		{
			base.OnCellFormatting(args);
			if (args != null)
			{
				if (args.RowIndex == 0)
				{
					return;
				}
				if (this.IsRepeatedCellValue(args.RowIndex, args.ColumnIndex))
				{
					args.Value = string.Empty;
					args.FormattingApplied = true;
				}
			}
		}

		// Token: 0x06000EE8 RID: 3816 RVA: 0x0005F228 File Offset: 0x0005D428
		private bool IsRepeatedCellValue(int rowIndex, int colIndex)
		{
			DataGridViewCell dataGridViewCell = base.Rows[rowIndex].Cells[colIndex];
			DataGridViewCell dataGridViewCell2 = base.Rows[rowIndex - 1].Cells[colIndex];
			return this.ColumnsToBeGrouped.Contains(colIndex) && (dataGridViewCell.Value == dataGridViewCell2.Value || (dataGridViewCell.Value != null && dataGridViewCell2.Value != null && dataGridViewCell.Value.ToString() == dataGridViewCell2.Value.ToString()));
		}

		// Token: 0x06000EE9 RID: 3817 RVA: 0x0005F2B8 File Offset: 0x0005D4B8
		protected override void OnCellPainting(DataGridViewCellPaintingEventArgs args)
		{
			base.OnCellPainting(args);
			if (args != null)
			{
				args.AdvancedBorderStyle.Bottom = DataGridViewAdvancedCellBorderStyle.None;
				if (args.RowIndex < 1 || args.ColumnIndex < 0)
				{
					return;
				}
				if (this.IsRepeatedCellValue(args.RowIndex, args.ColumnIndex))
				{
					args.AdvancedBorderStyle.Top = DataGridViewAdvancedCellBorderStyle.None;
					return;
				}
				args.AdvancedBorderStyle.Top = base.AdvancedCellBorderStyle.Top;
			}
		}

		// Token: 0x040009E2 RID: 2530
		internal List<int> ColumnsToBeGrouped = new List<int>();
	}
}
