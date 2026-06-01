using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using BlueStacks.Common;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x0200006A RID: 106
	public partial class IMapTextBox : XTextBox
	{
		// Token: 0x06000514 RID: 1300 RVA: 0x00005623 File Offset: 0x00003823
		public IMapTextBox()
		{
			this.InitializeComponent();
			InputMethod.SetIsInputMethodEnabled(this, false);
			base.ClearValue(IMapTextBox.IMActionItemsProperty);
			base.Loaded += this.IMapTextBox_Loaded;
		}

		// Token: 0x170001B9 RID: 441
		// (get) Token: 0x06000515 RID: 1301 RVA: 0x00005660 File Offset: 0x00003860
		// (set) Token: 0x06000516 RID: 1302 RVA: 0x00005672 File Offset: 0x00003872
		public bool IsKeyBoardInFocus
		{
			get
			{
				return (bool)base.GetValue(IMapTextBox.IsKeyBoardInFocusProperty);
			}
			set
			{
				base.SetValue(IMapTextBox.IsKeyBoardInFocusProperty, value);
			}
		}

		// Token: 0x06000517 RID: 1303 RVA: 0x0001F124 File Offset: 0x0001D324
		private static void OnKeyBoardInFocusChanged(DependencyObject sender, DependencyPropertyChangedEventArgs args)
		{
			IMapTextBox mapTextBox = sender as IMapTextBox;
			bool flag;
			if (mapTextBox != null && bool.TryParse(args.NewValue.ToString(), out flag))
			{
				KMManager.CurrentIMapTextBox = (flag ? mapTextBox : null);
			}
		}

		// Token: 0x170001BA RID: 442
		// (get) Token: 0x06000518 RID: 1304 RVA: 0x00005685 File Offset: 0x00003885
		// (set) Token: 0x06000519 RID: 1305 RVA: 0x00005697 File Offset: 0x00003897
		public Type PropertyType
		{
			get
			{
				return (Type)base.GetValue(IMapTextBox.PropertyTypeProperty);
			}
			set
			{
				base.SetValue(IMapTextBox.PropertyTypeProperty, value);
			}
		}

		// Token: 0x170001BB RID: 443
		// (get) Token: 0x0600051A RID: 1306 RVA: 0x000056A5 File Offset: 0x000038A5
		// (set) Token: 0x0600051B RID: 1307 RVA: 0x000056B7 File Offset: 0x000038B7
		public KeyActionType ActionType
		{
			get
			{
				return (KeyActionType)base.GetValue(IMapTextBox.ActionTypeProperty);
			}
			set
			{
				base.SetValue(IMapTextBox.ActionTypeProperty, value);
			}
		}

		// Token: 0x170001BC RID: 444
		// (get) Token: 0x0600051C RID: 1308 RVA: 0x000056CA File Offset: 0x000038CA
		// (set) Token: 0x0600051D RID: 1309 RVA: 0x000056DC File Offset: 0x000038DC
		public ObservableCollection<IMActionItem> IMActionItems
		{
			get
			{
				return (ObservableCollection<IMActionItem>)base.GetValue(IMapTextBox.IMActionItemsProperty);
			}
			set
			{
				if (value == null)
				{
					base.ClearValue(IMapTextBox.IMActionItemsProperty);
					return;
				}
				base.SetValue(IMapTextBox.IMActionItemsProperty, value);
			}
		}

		// Token: 0x0600051E RID: 1310 RVA: 0x0001F15C File Offset: 0x0001D35C
		private void IMapTextBox_Loaded(object sender, RoutedEventArgs e)
		{
			if (base.TextBlock != null)
			{
				base.TextBlock.TextTrimming = TextTrimming.None;
				base.TextBlock.TextWrapping = TextWrapping.Wrap;
			}
			if (!string.IsNullOrEmpty(base.Tag.ToString()))
			{
				string[] array = base.Tag.ToString().Split(new char[] { '+' });
				if (array.Length != 0)
				{
					if (this.IMActionItems[0].ActionItem.Contains("_alt1", StringComparison.InvariantCultureIgnoreCase) || this.IMActionItems[0].ActionItem.Contains("Gamepad", StringComparison.InvariantCultureIgnoreCase))
					{
						base.Text = string.Join(" + ", (from x in array.ToList<string>()
							select LocaleStrings.GetLocalizedString(Constants.ImapLocaleStringsConstant + IMAPKeys.GetStringForUI(KMManager.CheckForGamepadSuffix(x.Trim())), "")).ToArray<string>());
						return;
					}
					base.Text = string.Join(" + ", (from x in array.ToList<string>()
						select LocaleStrings.GetLocalizedString(KMManager.GetStringsToShowInUI(x.Trim()), "")).ToArray<string>());
				}
			}
		}

		// Token: 0x0600051F RID: 1311 RVA: 0x0001F27C File Offset: 0x0001D47C
		protected override void OnGotFocus(RoutedEventArgs e)
		{
			base.OnGotFocus(e);
			KMManager.CurrentIMapTextBox = this;
			KMManager.pressedGamepadKeyList.Clear();
			KMManager.CallGamepadHandler(BlueStacksUIUtils.LastActivatedWindow, "true");
			base.TextChanged -= this.IMapTextBox_TextChanged;
			base.TextChanged += this.IMapTextBox_TextChanged;
			base.PreviewMouseWheel -= this.IMapTextBox_PreviewMouseWheel;
			base.PreviewMouseWheel += this.IMapTextBox_PreviewMouseWheel;
			this.SetCaretIndex();
		}

		// Token: 0x06000520 RID: 1312 RVA: 0x0001F300 File Offset: 0x0001D500
		private void IMapTextBox_PreviewMouseWheel(object sender, MouseWheelEventArgs args)
		{
			if (args != null && args.Delta != 0 && this.IMActionItems != null && this.IMActionItems.Any<IMActionItem>())
			{
				foreach (IMActionItem imactionItem in this.IMActionItems)
				{
					if (imactionItem.ActionItem.StartsWith("Key", StringComparison.InvariantCulture))
					{
						base.Tag = ((args.Delta < 0) ? "MouseWheelDown" : "MouseWheelUp");
						this.SetValueHandling(imactionItem);
						BlueStacksUIBinding.Bind(this, Constants.ImapLocaleStringsConstant + IMAPKeys.GetStringForUI(base.Tag.ToString()));
					}
					if (this.PropertyType.Equals(typeof(bool)))
					{
						bool flag = !Convert.ToBoolean(imactionItem.IMAction[imactionItem.ActionItem], CultureInfo.InvariantCulture);
						base.Tag = flag;
						IMapTextBox.Setvalue(imactionItem, flag.ToString(CultureInfo.InvariantCulture));
						string imapLocaleStringsConstant = Constants.ImapLocaleStringsConstant;
						object tag = base.Tag;
						BlueStacksUIBinding.Bind(this, imapLocaleStringsConstant + ((tag != null) ? tag.ToString() : null));
						args.Handled = true;
					}
				}
				args.Handled = true;
			}
			this.SetCaretIndex();
		}

		// Token: 0x06000521 RID: 1313 RVA: 0x0001F458 File Offset: 0x0001D658
		private void IMapTextBox_TextChanged(object sender, TextChangedEventArgs e)
		{
			if (this.IMActionItems != null && this.IMActionItems.Any<IMActionItem>())
			{
				foreach (IMActionItem imactionItem in this.IMActionItems)
				{
					this.SetValueHandling(imactionItem);
				}
				KMManager.CheckAndCreateNewScheme();
			}
			this.SetCaretIndex();
		}

		// Token: 0x06000522 RID: 1314 RVA: 0x0001F4C8 File Offset: 0x0001D6C8
		protected override void OnLostFocus(RoutedEventArgs e)
		{
			base.TextChanged -= this.IMapTextBox_TextChanged;
			base.PreviewMouseWheel -= this.IMapTextBox_PreviewMouseWheel;
			KMManager.CurrentIMapTextBox = null;
			base.InputTextValidity = TextValidityOptions.Success;
			ToolTip toolTip = base.ToolTip as ToolTip;
			if (toolTip != null)
			{
				toolTip.IsOpen = false;
			}
			KMManager.CurrentIMapTextBox = null;
			base.OnLostFocus(e);
		}

		// Token: 0x06000523 RID: 1315 RVA: 0x0001F52C File Offset: 0x0001D72C
		protected override void OnPreviewKeyDown(KeyEventArgs args)
		{
			if (args != null && args.Key != Key.Escape)
			{
				if (this.IMActionItems != null && this.IMActionItems.Any<IMActionItem>())
				{
					foreach (IMActionItem imactionItem in this.IMActionItems)
					{
						if (imactionItem.ActionItem.StartsWith("Key", StringComparison.InvariantCulture))
						{
							if (imactionItem.IMAction.Type == KeyActionType.Tap || imactionItem.IMAction.Type == KeyActionType.TapRepeat || imactionItem.IMAction.Type == KeyActionType.Script)
							{
								if (args.Key == Key.Back || args.SystemKey == Key.Back)
								{
									base.Tag = string.Empty;
									string imapLocaleStringsConstant = Constants.ImapLocaleStringsConstant;
									object tag = base.Tag;
									BlueStacksUIBinding.Bind(this, imapLocaleStringsConstant + ((tag != null) ? tag.ToString() : null));
								}
								else if (IMAPKeys.mDictKeys.ContainsKey(args.SystemKey) || IMAPKeys.mDictKeys.ContainsKey(args.Key))
								{
									if (args.SystemKey == Key.LeftAlt || args.SystemKey == Key.RightAlt || args.SystemKey == Key.F10)
									{
										this.mKeyList.AddIfNotContain(args.SystemKey);
									}
									else if (args.KeyboardDevice.Modifiers != ModifierKeys.None)
									{
										if (args.KeyboardDevice.Modifiers == ModifierKeys.Alt)
										{
											this.mKeyList.AddIfNotContain(args.SystemKey);
										}
										else if (args.KeyboardDevice.Modifiers == (ModifierKeys.Alt | ModifierKeys.Shift))
										{
											this.mKeyList.AddIfNotContain(args.SystemKey);
										}
										else
										{
											this.mKeyList.AddIfNotContain(args.Key);
										}
									}
									else
									{
										this.mKeyList.AddIfNotContain(args.Key);
									}
								}
							}
							else
							{
								if (args.Key == Key.System && IMAPKeys.mDictKeys.ContainsKey(args.SystemKey))
								{
									base.Tag = IMAPKeys.GetStringForFile(args.SystemKey);
									BlueStacksUIBinding.Bind(this, Constants.ImapLocaleStringsConstant + IMAPKeys.GetStringForUI(args.SystemKey));
								}
								else if (IMAPKeys.mDictKeys.ContainsKey(args.Key))
								{
									base.Tag = IMAPKeys.GetStringForFile(args.Key);
									BlueStacksUIBinding.Bind(this, Constants.ImapLocaleStringsConstant + IMAPKeys.GetStringForUI(args.Key));
								}
								else if (args.Key == Key.Back)
								{
									base.Tag = string.Empty;
									BlueStacksUIBinding.Bind(this, Constants.ImapLocaleStringsConstant + string.Empty);
								}
								args.Handled = true;
							}
						}
						if (string.Equals(imactionItem.ActionItem, "GamepadStick", StringComparison.InvariantCulture))
						{
							if (args.Key == Key.Back || args.Key == Key.Delete)
							{
								base.Tag = string.Empty;
								BlueStacksUIBinding.Bind(this, Constants.ImapLocaleStringsConstant + string.Empty);
							}
							args.Handled = true;
						}
						if (this.PropertyType.Equals(typeof(bool)))
						{
							bool flag = !Convert.ToBoolean(imactionItem.IMAction[imactionItem.ActionItem], CultureInfo.InvariantCulture);
							base.Tag = flag;
							IMapTextBox.Setvalue(imactionItem, flag.ToString(CultureInfo.InvariantCulture));
							string imapLocaleStringsConstant2 = Constants.ImapLocaleStringsConstant;
							object tag2 = base.Tag;
							BlueStacksUIBinding.Bind(this, imapLocaleStringsConstant2 + ((tag2 != null) ? tag2.ToString() : null));
							if (imactionItem.IMAction.Type == KeyActionType.EdgeScroll && imactionItem.ActionItem.Equals("EdgeScrollEnabled", StringComparison.InvariantCultureIgnoreCase))
							{
								KMManager.AssignEdgeScrollMode(flag.ToString(CultureInfo.InvariantCulture), this);
							}
							args.Handled = true;
						}
					}
				}
				base.Focus();
				args.Handled = true;
			}
			if (this.PropertyType.Equals(typeof(bool)))
			{
				KMManager.CheckAndCreateNewScheme();
			}
			this.SetCaretIndex();
			base.OnPreviewKeyDown(args);
		}

		// Token: 0x06000524 RID: 1316 RVA: 0x0001F90C File Offset: 0x0001DB0C
		protected override void OnPreviewMouseDown(MouseButtonEventArgs args)
		{
			if (args != null)
			{
				if (this.IMActionItems != null && this.IMActionItems.Any<IMActionItem>())
				{
					foreach (IMActionItem imactionItem in this.IMActionItems)
					{
						if (imactionItem.ActionItem.StartsWith("Key", StringComparison.InvariantCulture))
						{
							if (args.MiddleButton == MouseButtonState.Pressed)
							{
								args.Handled = true;
								base.Tag = "MouseMButton";
								BlueStacksUIBinding.Bind(this, Constants.ImapLocaleStringsConstant + "MouseMButton");
							}
							else if (args.RightButton == MouseButtonState.Pressed)
							{
								args.Handled = true;
								base.Tag = "MouseRButton";
								BlueStacksUIBinding.Bind(this, Constants.ImapLocaleStringsConstant + "MouseRButton");
							}
							else if (args.XButton1 == MouseButtonState.Pressed)
							{
								args.Handled = true;
								base.Tag = "MouseXButton1";
								BlueStacksUIBinding.Bind(this, Constants.ImapLocaleStringsConstant + "MouseXButton1");
							}
							else if (args.XButton2 == MouseButtonState.Pressed)
							{
								args.Handled = true;
								base.Tag = "MouseXButton2";
								BlueStacksUIBinding.Bind(this, Constants.ImapLocaleStringsConstant + "MouseXButton2");
							}
						}
						if (this.PropertyType.Equals(typeof(bool)))
						{
							bool flag = !Convert.ToBoolean(imactionItem.IMAction[imactionItem.ActionItem], CultureInfo.InvariantCulture);
							base.Tag = flag;
							IMapTextBox.Setvalue(imactionItem, flag.ToString(CultureInfo.InvariantCulture));
							string imapLocaleStringsConstant = Constants.ImapLocaleStringsConstant;
							object tag = base.Tag;
							BlueStacksUIBinding.Bind(this, imapLocaleStringsConstant + ((tag != null) ? tag.ToString() : null));
							if (imactionItem.IMAction.Type == KeyActionType.EdgeScroll && imactionItem.ActionItem.Equals("EdgeScrollEnabled", StringComparison.InvariantCultureIgnoreCase))
							{
								KMManager.AssignEdgeScrollMode(flag.ToString(CultureInfo.InvariantCulture), this);
							}
						}
					}
				}
				if (args.LeftButton == MouseButtonState.Pressed && base.IsKeyboardFocusWithin)
				{
					args.Handled = true;
				}
				base.Focus();
				args.Handled = true;
			}
			if (this.PropertyType.Equals(typeof(bool)))
			{
				KMManager.CheckAndCreateNewScheme();
			}
			this.SetCaretIndex();
			base.OnPreviewMouseDown(args);
		}

		// Token: 0x06000525 RID: 1317 RVA: 0x0001FB60 File Offset: 0x0001DD60
		protected override void OnKeyUp(KeyEventArgs args)
		{
			if (args != null)
			{
				if (this.IMActionItems != null && this.IMActionItems.Any<IMActionItem>())
				{
					foreach (IMActionItem imactionItem in this.IMActionItems)
					{
						if (imactionItem.IMAction.Type == KeyActionType.Tap || imactionItem.IMAction.Type == KeyActionType.TapRepeat || imactionItem.IMAction.Type == KeyActionType.Script)
						{
							if (this.mKeyList.Count >= 2)
							{
								string text = IMAPKeys.GetStringForUI(this.mKeyList.ElementAt(this.mKeyList.Count - 2)) + " + " + IMAPKeys.GetStringForUI(this.mKeyList.ElementAt(this.mKeyList.Count - 1));
								string text2 = IMAPKeys.GetStringForFile(this.mKeyList.ElementAt(this.mKeyList.Count - 2)) + " + " + IMAPKeys.GetStringForFile(this.mKeyList.ElementAt(this.mKeyList.Count - 1));
								base.Tag = text2;
								base.Text = text;
								this.SetValueHandling(imactionItem);
							}
							else if (this.mKeyList.Count == 1)
							{
								string text = IMAPKeys.GetStringForUI(this.mKeyList.ElementAt(0));
								string text2 = IMAPKeys.GetStringForFile(this.mKeyList.ElementAt(0));
								base.Tag = text2;
								base.Text = text;
								this.SetValueHandling(imactionItem);
							}
							this.mKeyList.Clear();
						}
					}
				}
				args.Handled = true;
			}
			if (this.PropertyType.Equals(typeof(bool)))
			{
				KMManager.CheckAndCreateNewScheme();
			}
			this.SetCaretIndex();
			base.OnKeyUp(args);
		}

		// Token: 0x06000526 RID: 1318 RVA: 0x0001FD3C File Offset: 0x0001DF3C
		private void SetValueHandling(IMActionItem item)
		{
			string text = item.IMAction[item.ActionItem].ToString();
			if (base.IsLoaded)
			{
				KMManager.CallGamepadHandler(BlueStacksUIUtils.LastActivatedWindow, "true");
			}
			if (this.PropertyType.Equals(typeof(double)))
			{
				double num;
				if (double.TryParse(base.Text, out num))
				{
					text = base.Text;
				}
				else if (!string.IsNullOrEmpty(base.Text))
				{
					base.Text = text;
				}
			}
			else if (this.PropertyType.Equals(typeof(int)))
			{
				int num2;
				if (int.TryParse(base.Text, out num2))
				{
					text = base.Text;
				}
				else if (!string.IsNullOrEmpty(base.Text))
				{
					base.Text = text;
				}
			}
			else if (this.PropertyType.Equals(typeof(bool)))
			{
				text = base.Tag.ToString();
			}
			else
			{
				text = base.Tag.ToString();
			}
			IMapTextBox.Setvalue(item, text);
		}

		// Token: 0x06000527 RID: 1319 RVA: 0x0001FE3C File Offset: 0x0001E03C
		internal static void Setvalue(IMActionItem item, string value)
		{
			if (!string.Equals(item.IMAction[item.ActionItem].ToString(), value, StringComparison.InvariantCulture))
			{
				item.IMAction[item.ActionItem] = value;
			}
			Logger.Debug("GUIDANCE: " + item.IMAction.Type.ToString());
		}

		// Token: 0x06000528 RID: 1320 RVA: 0x000056F9 File Offset: 0x000038F9
		private void SetCaretIndex()
		{
			if (!string.IsNullOrEmpty(base.Text))
			{
				base.CaretIndex = base.Text.Length;
			}
		}

		// Token: 0x040002AD RID: 685
		private List<Key> mKeyList = new List<Key>();

		// Token: 0x040002AE RID: 686
		public static readonly DependencyProperty IsKeyBoardInFocusProperty = DependencyProperty.Register("IsKeyBoardInFocus", typeof(bool), typeof(IMapTextBox), new PropertyMetadata(false, new PropertyChangedCallback(IMapTextBox.OnKeyBoardInFocusChanged)));

		// Token: 0x040002AF RID: 687
		public static readonly DependencyProperty PropertyTypeProperty = DependencyProperty.Register("PropertyType", typeof(Type), typeof(IMapTextBox), new PropertyMetadata());

		// Token: 0x040002B0 RID: 688
		public static readonly DependencyProperty ActionTypeProperty = DependencyProperty.Register("ActionType", typeof(KeyActionType), typeof(IMapTextBox), new PropertyMetadata());

		// Token: 0x040002B1 RID: 689
		public static readonly DependencyProperty IMActionItemsProperty = DependencyProperty.Register("IMActionItems", typeof(ObservableCollection<IMActionItem>), typeof(IMapTextBox), new PropertyMetadata());
	}
}
