using System;
using System.Text;
using System.Windows.Forms;
using System.Drawing;
using APS.FORM.SHEET;

namespace Kornic.BlockControlFoundation
{
	/// <summary>
	/// 
	/// </summary>
	[Serializable]
	public class CrossThread
  {

		public delegate void ReloadTextBoxText(TextBox textbox, string sText);
		/// <summary>
		/// 
		/// </summary>
		public static void TextBoxCrossThread(TextBox textbox, string sText)
		{
			try
			{
				if (textbox.InvokeRequired)
				{
					ReloadTextBoxText reload = new ReloadTextBoxText(TextBoxCrossThread);
					textbox.Invoke(reload, new object[] { textbox, sText });
				}
				else
				{
					textbox.Text = sText;
				}
			}
			catch { }
		}   
		/// <summary>
		/// 
		/// </summary>
		public delegate void ReloadLabelStatus(Label label, string text, bool bVisible = true);
		/// <summary>
		/// 
		/// </summary>
		public static void LabelCrossThread(Label label, string text, bool bVisible = true)
		{
			try
			{
				if (label.InvokeRequired)
				{
					ReloadLabelStatus reload = new ReloadLabelStatus(AccessLabelCrossThread);

					label.BeginInvoke(reload, new object[] { label, text, bVisible });
				}
				else
				{
					AccessLabelCrossThread(label, text, bVisible);
				}
			}
			catch { }
		}
		/// <summary>
		/// 
		/// </summary>
		/// <param name="label"></param>
		/// <param name="text"></param>
		private static void AccessLabelCrossThread(Label label, string text, bool bVisible)
		{
			label.Text = text;
			label.Visible = bVisible;

		}
		/// <summary>
		/// 
		/// </summary>
		public delegate void ReloadLabelForeColorStatus(Label label, Color color);
		/// <summary>
		/// 
		/// </summary>
		public static void LabelForeColorCrossThread(Label label, Color color)
		{
			try
			{
				if (label.InvokeRequired)
				{
					ReloadLabelForeColorStatus reload = new ReloadLabelForeColorStatus(AccessLabelForeColorCrossThread);

					label.BeginInvoke(reload, new object[] { label, color });
				}
				else
				{
					AccessLabelForeColorCrossThread(label, color);
				}
			}
			catch { }
		}
		/// <summary>
		/// 
		/// </summary>
		/// <param name="label"></param>
		/// <param name="text"></param>
		private static void AccessLabelForeColorCrossThread(Label label, Color color)
		{
			label.ForeColor = color;
		}
		/// <summary>
		/// 
		/// </summary>
		/// <param name="picture"></param>
		/// <param name="color"></param>
		public delegate void ReloadPictureBoxBackColor(PictureBox picture, Color color);
		/// <summary>
		/// 
		/// </summary>
		public static void PictureBoxCrossThread(PictureBox picture, Color color)
		{
			try
			{
				if (picture.InvokeRequired)
				{
					ReloadPictureBoxBackColor reload = new ReloadPictureBoxBackColor(AccessPictureBoxCrossThread);
					picture.BeginInvoke(reload, new object[] { picture, color });
				}
				else
				{
					AccessPictureBoxCrossThread(picture, color);
				}
			}
			catch { }
		}
		/// <summary>
		/// 
		/// </summary>
		private static void AccessPictureBoxCrossThread(PictureBox picture, Color color)
		{
			picture.BackColor = color;
		}
		/// <summary>
		/// 
		/// </summary>
		/// <param name="picture"></param>
		/// <param name="image"></param>
		/// <param name="bBackground"></param>
		public delegate void ReloadPictureBoxImage(PictureBox picture, Image image, bool bBackground = true);
		/// <summary>
		/// 
		/// </summary>
		public static void PictureBoxCrossThread(PictureBox picture, Image image, bool bBackground = true)
		{
			try
			{
				if (picture.InvokeRequired)
				{
					ReloadPictureBoxImage reload = new ReloadPictureBoxImage(AccessPictureBoxCrossThread);
					picture.BeginInvoke(reload, new object[] { picture, image, bBackground });
				}
				else
				{
					AccessPictureBoxCrossThread(picture, image, bBackground);
				}
			}
			catch { }
		}
		/// <summary>
		/// 
		/// </summary>
		private static void AccessPictureBoxCrossThread(PictureBox picture, Image image, bool bBackground = true)
		{
			if (bBackground)
			{
				picture.BackgroundImage = image;
			}
			else
			{
				picture.Image = image;
			}
		}
		/// <summary>
		/// 
		/// </summary>
		private delegate void ReloadPictureBoxEanable(PictureBox picture, bool bEnable);
		/// <summary>
		/// 
		/// </summary>
		public static void PictureBoxEnableCrossThread(PictureBox picture, bool bEnable)
		{
			if (picture.InvokeRequired)
			{
				ReloadPictureBoxEanable reload = new ReloadPictureBoxEanable(PictureBoxEnableCrossThread);
				picture.Invoke(reload, new object[] { picture, bEnable });
			}
			else
			{
				picture.Enabled = bEnable;
			}
		}
		/// <summary>
		/// 
		/// </summary>
		/// <param name="form"></param>
		/// <param name="location"></param>
		public delegate void ReloadFormLocation(Form form, Point location);
		/// <summary>
		/// 
		/// </summary>
		public static void FormLocationCrossThread(Form form, Point location)
		{
			try
			{
				if (form.InvokeRequired)
				{
					ReloadFormLocation reload = new ReloadFormLocation(AccessFormLocationCrossThread);
					form.BeginInvoke(reload, new object[] { form, location });
				}
				else
				{
					AccessFormLocationCrossThread(form, location);
				}
			}
			catch { }
		}
		/// <summary>
		/// 
		/// </summary>
		private static void AccessFormLocationCrossThread(Form form, Point location)
		{
			try
			{
				form.Location = location;
			}
			catch { }
		}
		/// <summary>
		/// 
		/// </summary>
		/// <param name="form"></param>
		/// <param name="bShow"></param>
		/// <param name="bModal"></param>
		public delegate void ReloadFormShow(Form form, bool bShow, bool bModal = false);
		/// <summary>
		/// 
		/// </summary>
		public static void FormShowCrossThread(Form form, bool bShow, bool bModal = false)
		{
			try
			{
				if (form.InvokeRequired)
				{
					ReloadFormShow reload = new ReloadFormShow(AccessFormShowCrossThread);
					form.BeginInvoke(reload, new object[] { form, bShow, bModal });
				}
				else
				{
					AccessFormShowCrossThread(form, bShow, bModal);
				}
			}
			catch { }
		}
		/// <summary>
		/// 
		/// </summary>
		private static void AccessFormShowCrossThread(Form form, bool bShow, bool bModal = false)
		{
			try
			{
				if (bShow)
				{
					if (form.Visible)
					{
						form.Focus();
					}
					else
					{
						if (bModal)
						{
							form.ShowDialog();
						}
						else
						{
							form.Show();
						}
					}
				}
				else
				{
					form.Hide();
				}
			}
			catch { }
		}
		/// <summary>
		/// 
		/// </summary>
		private delegate void ReloadToolStripMenuItemChecked(ToolStripMenuItem Menustrip, bool bChecked);
		/// <summary>
		/// 
		/// </summary>
		public static void ToolStripMenuItemCheckedCrossThread(ToolStripMenuItem Menustrip, bool bChecked)
		{
			try
			{
				if (!Menustrip.GetCurrentParent().InvokeRequired)
				{
					ReloadToolStripMenuItemChecked reload = new ReloadToolStripMenuItemChecked(ToolStripMenuItemCheckedCrossThread);
					Menustrip.GetCurrentParent().Invoke(reload, new object[] { Menustrip, bChecked });
				}
				else
				{
					Menustrip.Checked = bChecked;
				}
			}
			catch { }
		}

		/// <summary>
		/// 
		/// </summary>
		public delegate void ReloadListBox(System.Windows.Forms.ListBox listBox, StringBuilder sb ,bool bScrollFix = false);
		/// <summary>
		/// 
		/// </summary>
		public static void ListBoxAddCrossThread(System.Windows.Forms.ListBox listBox, StringBuilder sb, bool bScrollFix=false)
		{
			if (sb is null)
				return;

			if (listBox.InvokeRequired)
			{
				ReloadListBox reload = new ReloadListBox(ListBoxAddCrossThread);
				listBox.Invoke(reload, new object[] { listBox, sb, bScrollFix });
			}
			else
			{
				if (listBox.Items.Count > 5000 || sb == null)
				{
					listBox.Items.Clear();
				}

				string[] sValue = sb.ToString().Replace('\r', ' ').Split('\n');
				listBox.Items.AddRange(sValue);

				if (!bScrollFix)
				{
					listBox.SelectedIndex = listBox.Items.Count - 1;
				}
			}

		}
		/// <summary>
		/// 
		/// </summary>
		public delegate void ReloadComboBoxAddRange(ComboBox combo, object[] AryObject);
		/// <summary>
		/// 
		/// </summary>
		public static void ComboBoxCrossThread(ComboBox combo, object[] AryObject)
		{
			try
			{
				if (combo.InvokeRequired)
				{
					ReloadComboBoxAddRange reload = new ReloadComboBoxAddRange(ComboBoxCrossThread);
					combo.Invoke(reload, new object[] { combo, AryObject });
				}
				else
				{
					combo.Items.AddRange(AryObject);
				}
			}
			catch { }
		}

		public delegate void ReloadComboBox(ComboBox combo, Int32 iIndex);
		/// <summary>
		/// 
		/// </summary>
		public static void ComboBoxCrossThread(ComboBox combo, Int32 iIndex)
		{
			try
			{
				if (combo.InvokeRequired)
				{
					ReloadComboBox reload = new ReloadComboBox(ComboBoxCrossThread);
					combo.Invoke(reload, new object[] { combo, iIndex });
				}
				else
				{
					combo.SelectedIndex = iIndex;
				}
			}
			catch { }
		}


		/// <summary>
		/// 
		/// </summary>
		private delegate void ReloadCheckBoxChecked(CheckBox checkbox, bool bEnable);
		/// <summary>
		/// 
		/// </summary>
		public static void CheckBoxCrossThread(CheckBox checkbox, bool bEnable)
		{
			if (checkbox.InvokeRequired)
			{
				ReloadCheckBoxChecked reload = new ReloadCheckBoxChecked(CheckBoxCrossThread);
				checkbox.Invoke(reload, new object[] { checkbox, bEnable });
			}
			else
			{
				checkbox.Checked = bEnable;
			}
		}

		public delegate void ReloadProgressStatus(ProgressBar progress, int value, bool bVisible = true);
		/// <summary>
		/// 
		/// </summary>
		public static void ProgressCrossThread(ProgressBar progress, int value, bool bVisible = true)
		{
			try
			{
				if (progress.InvokeRequired)
				{
					ReloadProgressStatus reload = new ReloadProgressStatus(ProgressCrossThread);

					progress.BeginInvoke(reload, new object[] { progress, value, bVisible });
				}
				else
				{
					progress.Value = value;
				}
			}
			catch { }
		}


		/// <summary>
		/// 
		/// </summary>
		private delegate void ReloadRadioButtonChecked(RadioButton radiobutton, bool bChecked);
		/// <summary>
		/// 
		/// </summary>
		public static void RadioButtonCrossThread(RadioButton radiobutton, bool bChecked)
		{
			if (radiobutton.InvokeRequired)
			{
				ReloadRadioButtonChecked reload = new ReloadRadioButtonChecked(RadioButtonCrossThread);
				radiobutton.Invoke(reload, new object[] { radiobutton, bChecked });
			}
			else
			{
				radiobutton.Checked = bChecked;
			}
		}

		//shkim numeric
		public delegate void ReloadNumericValue(NumericUpDown numeric, int value);
		/// <summary>
		/// 
		/// </summary>
		public static void NumericUpDownCrossThread(NumericUpDown numeric, int value)
		{
			try
			{
				if (numeric.InvokeRequired)
				{
					ReloadNumericValue reload = new ReloadNumericValue(NumericUpDownCrossThread);
					numeric.Invoke(reload, new object[] { numeric, value });
				}
				else
				{
					numeric.Value = value;
				}
			}
			catch { }
		}


		#region cross spread methods

		public delegate void ReloadSpreadText(APSSheet sheet, int row, int col, int rowCount, int colCount, string sData);
		/// <summary>
		/// 
		/// </summary>
		public static void SheetTextCrossThread(APSSheet sheet, int row, int col, int rowCount, int colCount, string sData)
		{
			try
			{
				if (sheet.InvokeRequired)
				{
					ReloadSpreadText reload = new ReloadSpreadText(SheetTextCrossThread);
					sheet.Invoke(reload, new object[] { sheet, row, col, rowCount, colCount, sData });
				}
				else
				{
					sheet.SetClipValue(row, col, rowCount, colCount, sData);
				}
			}
			catch { }
		}

		public delegate void ReloadApsSheetCellType(APS.FORM.SHEET.APSSheet sheet, int iRow, int iCol, APS.FORM.SHEET.eCellTypes cellType, object value, byte[] imageBuffer);
		/// <summary>
		/// 
		/// </summary
		public static void SpreadCellTypeCrossThread(APS.FORM.SHEET.APSSheet sheet, int iRow, int iCol, APS.FORM.SHEET.eCellTypes cellType, object value, byte[] imageBuffer)
		{
			try
			{
				if (sheet.InvokeRequired)
				{
					ReloadApsSheetCellType reload = new ReloadApsSheetCellType(SpreadCellTypeCrossThread);
					sheet.Invoke(reload, new object[] { sheet, iRow, iCol, cellType, imageBuffer });
				}
				else
				{
					sheet.SetCellType(iRow, iCol, cellType, imageBuffer);

				}
			}
			catch { }
		}
		
		public delegate void ReloadApsSheetRow(APS.FORM.SHEET.APSSheet sheet, int irowCount);
		/// <summary>
		/// 
		/// </summary>
		public static void SpreadRowCountCrossThread(APS.FORM.SHEET.APSSheet sheet, int irowCount)
		{
			try
			{
				if (sheet.InvokeRequired)
				{
					ReloadApsSheetRow reload = new ReloadApsSheetRow(SpreadRowCountCrossThread);
					sheet.Invoke(reload, new object[] { sheet, irowCount });
				}
				else
				{
					sheet.RowCount = irowCount;

				}
			}
			catch { }
		}




		#endregion
	}

	
}
