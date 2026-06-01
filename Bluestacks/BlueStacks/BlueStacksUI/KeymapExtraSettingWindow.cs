using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using BlueStacks.Common;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x02000145 RID: 325
	public partial class KeymapExtraSettingWindow : CustomPopUp
	{
		// Token: 0x17000281 RID: 641
		// (get) Token: 0x06000D56 RID: 3414 RVA: 0x0000A5DF File Offset: 0x000087DF
		public List<IMAction> ListAction { get; } = new List<IMAction>();

		// Token: 0x06000D57 RID: 3415 RVA: 0x0004CB18 File Offset: 0x0004AD18
		public KeymapExtraSettingWindow(MainWindow window)
		{
			this.InitializeComponent();
			base.IsFocusOnMouseClick = true;
			this.ParentWindow = window;
			this.mStackPanel = this.mScrollBar.Content as StackPanel;
			this.AddGuidanceCategories();
			this.AddDualTextBlockControl();
			this.SetPopupDraggableProperty();
		}

		// Token: 0x06000D58 RID: 3416 RVA: 0x0000A5E7 File Offset: 0x000087E7
		private void AddDualTextBlockControl()
		{
			this.AddDualTextBlockControlToMOBAPanel();
			this.AddDualTextBlockControlToLookAroundPanel();
			this.AddDualTextBlockControlToShootGBPanel();
			this.AddDualTextBlockControlToMOBASkillCancelGBPanel();
			this.AddDualTextBlockControlToGroupBox();
		}

		// Token: 0x06000D59 RID: 3417 RVA: 0x0004CB94 File Offset: 0x0004AD94
		private void AddDualTextBlockControlToGroupBox()
		{
			this.mEnableConditionTB = new DualTextBlockControl(this.ParentWindow)
			{
				Margin = new Thickness(0.0, 5.0, 0.0, 0.0),
				VerticalAlignment = VerticalAlignment.Top,
				HorizontalAlignment = HorizontalAlignment.Stretch,
				Height = 32.0
			};
			this.mEnableConditionGB.Content = this.mEnableConditionTB;
			this.mNoteTB = new DualTextBlockControl(this.ParentWindow)
			{
				Margin = new Thickness(0.0, 5.0, 0.0, 0.0),
				VerticalAlignment = VerticalAlignment.Top,
				HorizontalAlignment = HorizontalAlignment.Stretch,
				Height = 32.0
			};
			this.mNoteGB.Content = this.mNoteTB;
			this.mStartConditionTB = new DualTextBlockControl(this.ParentWindow)
			{
				Margin = new Thickness(0.0, 5.0, 0.0, 0.0),
				VerticalAlignment = VerticalAlignment.Top,
				HorizontalAlignment = HorizontalAlignment.Stretch,
				Height = 32.0
			};
			this.mStartConditionGB.Content = this.mStartConditionTB;
		}

		// Token: 0x06000D5A RID: 3418 RVA: 0x0004CCEC File Offset: 0x0004AEEC
		internal void AddDualTextBlockControlToMOBASkillCancelGBPanel()
		{
			this.mMOBASkillCancelDTB = new DualTextBlockControl(this.ParentWindow)
			{
				Margin = new Thickness(0.0, 5.0, 0.0, 0.0)
			};
			this.mMOBASkillCancelGBPanel.Children.Add(this.mMOBASkillCancelDTB);
			if (KMManager.sIsDeveloperModeOn)
			{
				this.mMOBASkillCancelXExprDTB = new DualTextBlockControl(this.ParentWindow)
				{
					Margin = new Thickness(0.0, 5.0, 0.0, 0.0)
				};
				this.mMOBASkillCancelYExprDTB = new DualTextBlockControl(this.ParentWindow)
				{
					Margin = new Thickness(0.0, 5.0, 0.0, 0.0)
				};
				this.mMOBASkillCancelXOffsetDTB = new DualTextBlockControl(this.ParentWindow)
				{
					Margin = new Thickness(0.0, 5.0, 0.0, 0.0)
				};
				this.mMOBASkillCancelYOffsetDTB = new DualTextBlockControl(this.ParentWindow)
				{
					Margin = new Thickness(0.0, 5.0, 0.0, 0.0)
				};
				this.mMOBASkillCancelShowOnOverlayDTB = new DualTextBlockControl(this.ParentWindow)
				{
					Margin = new Thickness(0.0, 5.0, 0.0, 0.0)
				};
				this.mMOBASkillCancelGBPanel.Children.Add(this.mMOBASkillCancelXExprDTB);
				this.mMOBASkillCancelGBPanel.Children.Add(this.mMOBASkillCancelYExprDTB);
				this.mMOBASkillCancelGBPanel.Children.Add(this.mMOBASkillCancelXOffsetDTB);
				this.mMOBASkillCancelGBPanel.Children.Add(this.mMOBASkillCancelYOffsetDTB);
				this.mMOBASkillCancelGBPanel.Children.Add(this.mMOBASkillCancelShowOnOverlayDTB);
			}
		}

		// Token: 0x06000D5B RID: 3419 RVA: 0x0004CF10 File Offset: 0x0004B110
		private void AddDualTextBlockControlToShootGBPanel()
		{
			this.mShootXDTB = new DualTextBlockControl(this.ParentWindow)
			{
				Margin = new Thickness(0.0, 5.0, 0.0, 0.0)
			};
			this.mShootYDTB = new DualTextBlockControl(this.ParentWindow)
			{
				Margin = new Thickness(0.0, 5.0, 0.0, 0.0)
			};
			this.mShootDTB = new DualTextBlockControl(this.ParentWindow)
			{
				Margin = new Thickness(0.0, 5.0, 0.0, 0.0)
			};
			this.mShootGBPanel.Children.Add(this.mShootXDTB);
			this.mShootGBPanel.Children.Add(this.mShootYDTB);
			this.mShootGBPanel.Children.Add(this.mShootDTB);
			if (KMManager.sIsDeveloperModeOn)
			{
				this.mShootXExprDTB = new DualTextBlockControl(this.ParentWindow)
				{
					Margin = new Thickness(0.0, 5.0, 0.0, 0.0)
				};
				this.mShootYExprDTB = new DualTextBlockControl(this.ParentWindow)
				{
					Margin = new Thickness(0.0, 5.0, 0.0, 0.0)
				};
				this.mShootXOffsetDTB = new DualTextBlockControl(this.ParentWindow)
				{
					Margin = new Thickness(0.0, 5.0, 0.0, 0.0)
				};
				this.mShootYOffsetDTB = new DualTextBlockControl(this.ParentWindow)
				{
					Margin = new Thickness(0.0, 5.0, 0.0, 0.0)
				};
				this.mShootShowOnOverlayDTB = new DualTextBlockControl(this.ParentWindow)
				{
					Margin = new Thickness(0.0, 5.0, 0.0, 0.0)
				};
				this.mShootGBPanel.Children.Add(this.mShootXExprDTB);
				this.mShootGBPanel.Children.Add(this.mShootYExprDTB);
				this.mShootGBPanel.Children.Add(this.mShootXOffsetDTB);
				this.mShootGBPanel.Children.Add(this.mShootYOffsetDTB);
				this.mShootGBPanel.Children.Add(this.mShootShowOnOverlayDTB);
			}
		}

		// Token: 0x06000D5C RID: 3420 RVA: 0x0004D1E0 File Offset: 0x0004B3E0
		private void AddDualTextBlockControlToLookAroundPanel()
		{
			this.mLookAroundXDTB = new DualTextBlockControl(this.ParentWindow)
			{
				Margin = new Thickness(0.0, 5.0, 0.0, 0.0)
			};
			this.mLookAroundYDTB = new DualTextBlockControl(this.ParentWindow)
			{
				Margin = new Thickness(0.0, 5.0, 0.0, 0.0)
			};
			this.mLookAroundDTB = new DualTextBlockControl(this.ParentWindow)
			{
				Margin = new Thickness(0.0, 5.0, 0.0, 0.0)
			};
			this.mLookAroundPanel.Children.Add(this.mLookAroundXDTB);
			this.mLookAroundPanel.Children.Add(this.mLookAroundYDTB);
			this.mLookAroundPanel.Children.Add(this.mLookAroundDTB);
			if (KMManager.sIsDeveloperModeOn)
			{
				this.mLookAroundXExprDTB = new DualTextBlockControl(this.ParentWindow)
				{
					Margin = new Thickness(0.0, 5.0, 0.0, 0.0)
				};
				this.mLookAroundYExprDTB = new DualTextBlockControl(this.ParentWindow)
				{
					Margin = new Thickness(0.0, 5.0, 0.0, 0.0)
				};
				this.mLookAroundXOffsetDTB = new DualTextBlockControl(this.ParentWindow)
				{
					Margin = new Thickness(0.0, 5.0, 0.0, 0.0)
				};
				this.mLookAroundYOffsetDTB = new DualTextBlockControl(this.ParentWindow)
				{
					Margin = new Thickness(0.0, 5.0, 0.0, 0.0)
				};
				this.mLookAroundShowOnOverlayDTB = new DualTextBlockControl(this.ParentWindow)
				{
					Margin = new Thickness(0.0, 5.0, 0.0, 0.0)
				};
				this.mLookAroundPanel.Children.Add(this.mLookAroundXExprDTB);
				this.mLookAroundPanel.Children.Add(this.mLookAroundYExprDTB);
				this.mLookAroundPanel.Children.Add(this.mLookAroundXOffsetDTB);
				this.mLookAroundPanel.Children.Add(this.mLookAroundYOffsetDTB);
				this.mLookAroundPanel.Children.Add(this.mLookAroundShowOnOverlayDTB);
			}
		}

		// Token: 0x06000D5D RID: 3421 RVA: 0x0004D4B0 File Offset: 0x0004B6B0
		private void AddDualTextBlockControlToMOBAPanel()
		{
			this.mMOBADpadOriginXDTB = new DualTextBlockControl(this.ParentWindow)
			{
				Margin = new Thickness(0.0, 5.0, 0.0, 0.0)
			};
			this.mMOBADpadOriginYDTB = new DualTextBlockControl(this.ParentWindow)
			{
				Margin = new Thickness(0.0, 5.0, 0.0, 0.0)
			};
			this.mMOBADpadCharSpeedDTB = new DualTextBlockControl(this.ParentWindow)
			{
				Margin = new Thickness(0.0, 5.0, 0.0, 0.0)
			};
			this.mMOBADpadKeyDTB = new DualTextBlockControl(this.ParentWindow)
			{
				Margin = new Thickness(0.0, 5.0, 0.0, 0.0)
			};
			this.mMOBAPanel.Children.Add(this.mMOBADpadOriginXDTB);
			this.mMOBAPanel.Children.Add(this.mMOBADpadOriginYDTB);
			this.mMOBAPanel.Children.Add(this.mMOBADpadCharSpeedDTB);
			this.mMOBAPanel.Children.Add(this.mMOBADpadKeyDTB);
			if (KMManager.sIsDeveloperModeOn)
			{
				this.mMOBADpadXExprDTB = new DualTextBlockControl(this.ParentWindow)
				{
					Margin = new Thickness(0.0, 5.0, 0.0, 0.0)
				};
				this.mMOBADpadYExprDTB = new DualTextBlockControl(this.ParentWindow)
				{
					Margin = new Thickness(0.0, 5.0, 0.0, 0.0)
				};
				this.mMOBADpadXOverlayOffsetDTB = new DualTextBlockControl(this.ParentWindow)
				{
					Margin = new Thickness(0.0, 5.0, 0.0, 0.0)
				};
				this.mMOBADpadYOverlayOffsetDTB = new DualTextBlockControl(this.ParentWindow)
				{
					Margin = new Thickness(0.0, 5.0, 0.0, 0.0)
				};
				this.mMOBADpadHeroOriginXExprDTB = new DualTextBlockControl(this.ParentWindow)
				{
					Margin = new Thickness(0.0, 5.0, 0.0, 0.0)
				};
				this.mMOBADpadHeroOriginYExprDTB = new DualTextBlockControl(this.ParentWindow)
				{
					Margin = new Thickness(0.0, 5.0, 0.0, 0.0)
				};
				this.mMOBAPanel.Children.Add(this.mMOBADpadXExprDTB);
				this.mMOBAPanel.Children.Add(this.mMOBADpadYExprDTB);
				this.mMOBAPanel.Children.Add(this.mMOBADpadXOverlayOffsetDTB);
				this.mMOBAPanel.Children.Add(this.mMOBADpadYOverlayOffsetDTB);
				this.mMOBAPanel.Children.Add(this.mMOBADpadHeroOriginXExprDTB);
				this.mMOBAPanel.Children.Add(this.mMOBADpadHeroOriginYExprDTB);
			}
		}

		// Token: 0x06000D5E RID: 3422 RVA: 0x0004D830 File Offset: 0x0004BA30
		private void AddControls(DualTextBlockControl control, StackPanel panel)
		{
			control = new DualTextBlockControl(this.ParentWindow)
			{
				Margin = new Thickness(0.0, 5.0, 0.0, 0.0)
			};
			panel.Children.Add(control);
		}

		// Token: 0x06000D5F RID: 3423 RVA: 0x0004D888 File Offset: 0x0004BA88
		private void AddGuidanceCategories()
		{
			this.mListSuggestions.Clear();
			foreach (IMAction imaction in this.ParentWindow.SelectedConfig.SelectedControlScheme.GameControls)
			{
				string text;
				if (string.Equals(imaction.GuidanceCategory, "MISC", StringComparison.InvariantCulture))
				{
					text = LocaleStrings.GetLocalizedString("STRING_" + imaction.GuidanceCategory, "");
				}
				else
				{
					text = this.ParentWindow.SelectedConfig.GetUIString(imaction.GuidanceCategory);
				}
				if (!this.mListSuggestions.Contains(text))
				{
					this.mListSuggestions.Add(text);
				}
			}
		}

		// Token: 0x06000D60 RID: 3424 RVA: 0x0000A607 File Offset: 0x00008807
		private void AddListOfSuggestions()
		{
			this.mGuidanceCategoryComboBox.AddSuggestions(this.mListSuggestions);
		}

		// Token: 0x06000D61 RID: 3425 RVA: 0x0000A61A File Offset: 0x0000881A
		private void CloseButton_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
		{
			base.IsOpen = false;
		}

		// Token: 0x06000D62 RID: 3426 RVA: 0x0004D950 File Offset: 0x0004BB50
		private void DeleteButton_Click(object sender, RoutedEventArgs e)
		{
			KMManager.CheckAndCreateNewScheme();
			KeymapCanvasWindow.sIsDirty = true;
			foreach (IMAction imaction in this.ListAction)
			{
				this.ParentWindow.SelectedConfig.SelectedControlScheme.GameControls.Remove(imaction);
			}
			(this.mCanvasElement.Parent as Canvas).Children.Remove(this.mCanvasElement);
			base.IsOpen = false;
			foreach (KeyValuePair<IMAction, CanvasElement> keyValuePair in KMManager.CanvasWindow.dictCanvasElement)
			{
				if (keyValuePair.Key.ParentAction == this.ListAction.First<IMAction>())
				{
					keyValuePair.Value.RemoveAction("");
					this.ParentWindow.SelectedConfig.SelectedControlScheme.GameControls.Remove(keyValuePair.Value.ListActionItem.First<IMAction>());
				}
			}
		}

		// Token: 0x06000D63 RID: 3427 RVA: 0x0004DA80 File Offset: 0x0004BC80
		private void SetPopupDraggableProperty()
		{
			try
			{
				Thumb thumb = new Thumb
				{
					Width = 0.0,
					Height = 0.0
				};
				this.mHeaderGrid.Children.Add(thumb);
				this.mHeaderGrid.MouseLeftButtonDown += (sender, e) =>
				{
					if (e.ChangedButton == MouseButton.Left)
					{
						thumb.RaiseEvent(e);
					}
				};
				thumb.DragDelta += (o, e) =>
				{
					base.HorizontalOffset += e.HorizontalChange;
					base.VerticalOffset += e.VerticalChange;
				};
			}
			catch (Exception ex)
			{
				Logger.Error("Exception in draggable popup: " + ex.ToString());
			}
		}

		// Token: 0x06000D64 RID: 3428 RVA: 0x0004DB5C File Offset: 0x0004BD5C
		internal void Init(bool isGamepadTabSelected = false)
		{
			bool sIsDirty = KeymapCanvasWindow.sIsDirty;
			this.mDictGroupBox.Clear();
			this.mDummyGrid.Children.Clear();
			this.mStackPanel.Children.Clear();
			this.mDictDualTextBox.Clear();
			BlueStacksUIBinding.Bind(this.mHeader, Constants.ImapLocaleStringsConstant + this.ListAction.First<IMAction>().Type.ToString() + "_Settings", "");
			if (KMManager.sIsDeveloperModeOn)
			{
				this.mEnableConditionTB.Visibility = Visibility.Visible;
				this.mEnableConditionGB.Visibility = Visibility.Visible;
				this.mEnableConditionTB.ActionItemProperty = "EnableCondition";
				this.mStartConditionTB.Visibility = Visibility.Visible;
				this.mStartConditionGB.Visibility = Visibility.Visible;
				this.mStartConditionTB.ActionItemProperty = "StartCondition";
				this.mNoteTB.Visibility = Visibility.Visible;
				this.mNoteGB.Visibility = Visibility.Visible;
				this.mNoteTB.ActionItemProperty = "Note";
			}
			this.AddListOfSuggestions();
			this.mStackPanel.Children.Add(this.mGuidanceCategory);
			this.mStackPanel.Children.Add(this.mTabsGrid);
			if (isGamepadTabSelected)
			{
				this.mKeyboardTabBorder.BorderThickness = new Thickness(1.0, 1.0, 0.0, 1.0);
				this.mKeyboardTabBorder.Background = Brushes.Transparent;
				BlueStacksUIBinding.BindColor(this.mKeyboardTabBorder, Border.BorderBrushProperty, "GuidanceKeyBorderBackgroundColor");
				BlueStacksUIBinding.BindColor(this.mGamepadTabBorder, Border.BackgroundProperty, "GuidanceKeyBorderBackgroundColor");
				this.mGamepadTabBorder.BorderThickness = new Thickness(0.0);
			}
			else
			{
				this.mGamepadTabBorder.BorderThickness = new Thickness(0.0, 1.0, 1.0, 1.0);
				this.mGamepadTabBorder.Background = Brushes.Transparent;
				BlueStacksUIBinding.BindColor(this.mKeyboardTabBorder, Border.BackgroundProperty, "GuidanceKeyBorderBackgroundColor");
				this.mKeyboardTabBorder.BorderThickness = new Thickness(0.0);
			}
			foreach (IMAction imaction in this.ListAction)
			{
				if (string.Equals(imaction.GuidanceCategory, "MISC", StringComparison.InvariantCulture))
				{
					this.mGuidanceCategoryComboBox.mAutoComboBox.Text = LocaleStrings.GetLocalizedString("STRING_" + imaction.GuidanceCategory, "");
				}
				else
				{
					this.mGuidanceCategoryComboBox.mAutoComboBox.Text = this.ParentWindow.SelectedConfig.GetUIString(imaction.GuidanceCategory);
				}
				if (KMManager.sIsDeveloperModeOn)
				{
					this.mEnableConditionGB.Visibility = Visibility.Visible;
					this.mEnableConditionTB.Visibility = Visibility.Visible;
					this.mEnableConditionTB.AddActionItem(imaction);
					this.mNoteGB.Visibility = Visibility.Visible;
					this.mNoteTB.Visibility = Visibility.Visible;
					this.mNoteTB.AddActionItem(imaction);
					this.mStartConditionGB.Visibility = Visibility.Visible;
					this.mStartConditionTB.Visibility = Visibility.Visible;
					this.mStartConditionTB.AddActionItem(imaction);
				}
				else
				{
					this.mEnableConditionGB.Visibility = Visibility.Collapsed;
					this.mStartConditionGB.Visibility = Visibility.Collapsed;
					this.mNoteGB.Visibility = Visibility.Collapsed;
				}
				foreach (KeyValuePair<string, PropertyInfo> keyValuePair in IMAction.DictPopUpUIElements[imaction.Type])
				{
					if (string.Equals(keyValuePair.Key, "IsMOBADpadEnabled", StringComparison.InvariantCultureIgnoreCase))
					{
						this.mStackPanel.Children.Add(this.mMOBAGB);
						this.mMOBACB.IsChecked = new bool?(Convert.ToBoolean(imaction[keyValuePair.Key], CultureInfo.InvariantCulture));
						bool value = this.mMOBACB.IsChecked.Value;
						this.mMOBADpadCharSpeedDTB.IsEnabled = value;
						this.mMOBADpadCharSpeedDTB.mKeyPropertyNameTextBox.IsEnabled = false;
						this.mMOBADpadCharSpeedDTB.ActionItemProperty = "CharSpeed";
						this.mMOBADpadCharSpeedDTB.AddActionItem((imaction as Dpad).mMOBADpad);
						this.mMOBADpadOriginXDTB.IsEnabled = value;
						this.mMOBADpadOriginXDTB.mKeyPropertyNameTextBox.IsEnabled = false;
						this.mMOBADpadOriginXDTB.ActionItemProperty = "OriginX";
						this.mMOBADpadOriginXDTB.AddActionItem((imaction as Dpad).mMOBADpad);
						this.mMOBADpadOriginYDTB.IsEnabled = value;
						this.mMOBADpadOriginYDTB.mKeyPropertyNameTextBox.IsEnabled = false;
						this.mMOBADpadOriginYDTB.ActionItemProperty = "OriginY";
						this.mMOBADpadOriginYDTB.AddActionItem((imaction as Dpad).mMOBADpad);
						this.mMOBADpadKeyDTB.IsEnabled = value;
						this.mMOBADpadKeyDTB.mKeyPropertyNameTextBox.IsEnabled = false;
						this.mMOBADpadKeyDTB.mKeyTextBox.IsEnabled = false;
						this.mMOBADpadKeyDTB.ActionItemProperty = "KeyMove";
						this.mMOBADpadKeyDTB.AddActionItem((imaction as Dpad).mMOBADpad);
						if (KMManager.sIsDeveloperModeOn)
						{
							this.mMOBADpadXExprDTB.IsEnabled = value;
							this.mMOBADpadXExprDTB.ActionItemProperty = "XExpr";
							this.mMOBADpadXExprDTB.AddActionItem((imaction as Dpad).mMOBADpad);
							this.mMOBADpadYExprDTB.IsEnabled = value;
							this.mMOBADpadYExprDTB.ActionItemProperty = "YExpr";
							this.mMOBADpadYExprDTB.AddActionItem((imaction as Dpad).mMOBADpad);
							this.mMOBADpadXOverlayOffsetDTB.IsEnabled = value;
							this.mMOBADpadXOverlayOffsetDTB.ActionItemProperty = "XOverlayOffset";
							this.mMOBADpadXOverlayOffsetDTB.AddActionItem((imaction as Dpad).mMOBADpad);
							this.mMOBADpadYOverlayOffsetDTB.IsEnabled = value;
							this.mMOBADpadYOverlayOffsetDTB.ActionItemProperty = "YOverlayOffset";
							this.mMOBADpadYOverlayOffsetDTB.AddActionItem((imaction as Dpad).mMOBADpad);
							this.mMOBADpadHeroOriginXExprDTB.IsEnabled = value;
							this.mMOBADpadHeroOriginXExprDTB.ActionItemProperty = "OriginXExpr";
							this.mMOBADpadHeroOriginXExprDTB.AddActionItem((imaction as Dpad).mMOBADpad);
							this.mMOBADpadHeroOriginYExprDTB.IsEnabled = value;
							this.mMOBADpadHeroOriginYExprDTB.ActionItemProperty = "OriginYExpr";
							this.mMOBADpadHeroOriginYExprDTB.AddActionItem((imaction as Dpad).mMOBADpad);
						}
					}
					else if (string.Equals(keyValuePair.Key, "IsCancelSkillEnabled", StringComparison.InvariantCultureIgnoreCase))
					{
						this.mStackPanel.Children.Add(this.mMOBASkillCancelGB);
						this.mMOBASkillCancelCB.IsChecked = new bool?(Convert.ToBoolean(imaction[keyValuePair.Key], CultureInfo.InvariantCulture));
						bool value2 = this.mMOBASkillCancelCB.IsChecked.Value;
						this.mMOBASkillCancelDTB.IsEnabled = value2;
						if (isGamepadTabSelected)
						{
							this.mMOBASkillCancelDTB.ActionItemProperty = "KeyCancel_alt1";
						}
						else
						{
							this.mMOBASkillCancelDTB.ActionItemProperty = "KeyCancel";
						}
						this.mMOBASkillCancelDTB.AddActionItem(imaction);
						if (KMManager.sIsDeveloperModeOn)
						{
							this.mMOBASkillCancelXExprDTB.IsEnabled = value2;
							this.mMOBASkillCancelXExprDTB.ActionItemProperty = "CancelXExpr";
							this.mMOBASkillCancelXExprDTB.AddActionItem(imaction);
							this.mMOBASkillCancelYExprDTB.IsEnabled = value2;
							this.mMOBASkillCancelYExprDTB.ActionItemProperty = "CancelYExpr";
							this.mMOBASkillCancelYExprDTB.AddActionItem(imaction);
							this.mMOBASkillCancelXOffsetDTB.IsEnabled = value2;
							this.mMOBASkillCancelXOffsetDTB.ActionItemProperty = "CancelXOverlayOffset";
							this.mMOBASkillCancelXOffsetDTB.AddActionItem(imaction);
							this.mMOBASkillCancelYOffsetDTB.IsEnabled = value2;
							this.mMOBASkillCancelYOffsetDTB.ActionItemProperty = "CancelYOverlayOffset";
							this.mMOBASkillCancelYOffsetDTB.AddActionItem(imaction);
							this.mMOBASkillCancelShowOnOverlayDTB.IsEnabled = value2;
							this.mMOBASkillCancelShowOnOverlayDTB.ActionItemProperty = "CancelShowOnOverlayExpr";
							this.mMOBASkillCancelShowOnOverlayDTB.AddActionItem(imaction);
						}
					}
					else if (string.Equals(keyValuePair.Key, "IsLookAroundEnabled", StringComparison.InvariantCultureIgnoreCase))
					{
						this.mStackPanel.Children.Add(this.mLookAroundGB);
						this.mLookAroundCB.IsChecked = new bool?(Convert.ToBoolean(imaction[keyValuePair.Key], CultureInfo.InvariantCulture));
						bool value3 = this.mLookAroundCB.IsChecked.Value;
						KeymapExtraSettingWindow.SetChildControlsValues(imaction, this.mLookAroundDTB, value3, "KeyLookAround");
						KeymapExtraSettingWindow.SetChildControlsValues(imaction, this.mLookAroundXDTB, value3, "LookAroundX");
						KeymapExtraSettingWindow.SetChildControlsValues(imaction, this.mLookAroundYDTB, value3, "LookAroundY");
						if (KMManager.sIsDeveloperModeOn)
						{
							KeymapExtraSettingWindow.SetChildControlsValues(imaction, this.mLookAroundXExprDTB, value3, "LookAroundXExpr");
							KeymapExtraSettingWindow.SetChildControlsValues(imaction, this.mLookAroundYExprDTB, value3, "LookAroundYExpr");
							KeymapExtraSettingWindow.SetChildControlsValues(imaction, this.mLookAroundXOffsetDTB, value3, "LookAroundXOverlayOffset");
							KeymapExtraSettingWindow.SetChildControlsValues(imaction, this.mLookAroundYOffsetDTB, value3, "LookAroundYOverlayOffset");
							KeymapExtraSettingWindow.SetChildControlsValues(imaction, this.mLookAroundShowOnOverlayDTB, value3, "LookAroundShowOnOverlayExpr");
						}
					}
					else if (string.Equals(keyValuePair.Key, "IsShootOnClickEnabled", StringComparison.InvariantCultureIgnoreCase))
					{
						this.mStackPanel.Children.Add(this.mShootGB);
						this.mShootCB.IsChecked = new bool?(Convert.ToBoolean(imaction[keyValuePair.Key], CultureInfo.InvariantCulture));
						bool value4 = this.mShootCB.IsChecked.Value;
						KeymapExtraSettingWindow.SetChildControlsValues(imaction, this.mShootDTB, value4, "KeyAction");
						KeymapExtraSettingWindow.SetChildControlsValues(imaction, this.mShootXDTB, value4, "LButtonX");
						KeymapExtraSettingWindow.SetChildControlsValues(imaction, this.mShootYDTB, value4, "LButtonY");
						if (KMManager.sIsDeveloperModeOn)
						{
							KeymapExtraSettingWindow.SetChildControlsValues(imaction, this.mShootXExprDTB, value4, "LButtonXExpr");
							KeymapExtraSettingWindow.SetChildControlsValues(imaction, this.mShootYExprDTB, value4, "LButtonYExpr");
							KeymapExtraSettingWindow.SetChildControlsValues(imaction, this.mShootXOffsetDTB, value4, "LButtonXOverlayOffset");
							KeymapExtraSettingWindow.SetChildControlsValues(imaction, this.mShootYOffsetDTB, value4, "LButtonYOverlayOffset");
							KeymapExtraSettingWindow.SetChildControlsValues(imaction, this.mShootShowOnOverlayDTB, value4, "LButtonShowOnOverlayExpr");
						}
					}
					else if (string.Equals(keyValuePair.Key, "ShowOnOverlay", StringComparison.InvariantCultureIgnoreCase))
					{
						this.mOverlayCB.IsChecked = new bool?(Convert.ToBoolean(imaction[keyValuePair.Key], CultureInfo.InvariantCulture));
						this.mOverlayCB.Tag = keyValuePair.Key;
						if (!this.mStackPanel.Children.Contains(this.mOverlayGB))
						{
							this.mStackPanel.Children.Add(this.mOverlayGB);
						}
					}
					else if (imaction.Type == KeyActionType.FreeLook && (string.Equals(keyValuePair.Key, "Sensitivity", StringComparison.InvariantCultureIgnoreCase) || string.Equals(keyValuePair.Key, "Speed", StringComparison.InvariantCultureIgnoreCase) || string.Equals(keyValuePair.Key, "MouseAcceleration", StringComparison.InvariantCultureIgnoreCase)))
					{
						if (((FreeLook)imaction).DeviceType == 0)
						{
							if (string.Equals(keyValuePair.Key, "Speed", StringComparison.InvariantCultureIgnoreCase))
							{
								this.AddFields(keyValuePair, imaction);
							}
						}
						else if (string.Equals(keyValuePair.Key, "Sensitivity", StringComparison.InvariantCultureIgnoreCase) || string.Equals(keyValuePair.Key, "MouseAcceleration", StringComparison.InvariantCultureIgnoreCase))
						{
							this.AddFields(keyValuePair, imaction);
						}
					}
					else if (isGamepadTabSelected)
					{
						if (keyValuePair.Key.ToString(CultureInfo.InvariantCulture).EndsWith("_alt1", StringComparison.InvariantCulture) || !keyValuePair.Key.ToString(CultureInfo.InvariantCulture).StartsWith("Key", StringComparison.InvariantCulture))
						{
							this.AddFields(keyValuePair, imaction);
						}
					}
					else if (!keyValuePair.Key.ToString(CultureInfo.InvariantCulture).EndsWith("_alt1", StringComparison.InvariantCulture))
					{
						this.AddFields(keyValuePair, imaction);
					}
				}
				if (KMManager.sIsDeveloperModeOn)
				{
					foreach (KeyValuePair<string, PropertyInfo> keyValuePair2 in IMAction.sDictDevModeUIElements[imaction.Type])
					{
						if (isGamepadTabSelected)
						{
							if (keyValuePair2.Key.ToString(CultureInfo.InvariantCulture).EndsWith("_alt1", StringComparison.InvariantCulture) || !keyValuePair2.Key.ToString(CultureInfo.InvariantCulture).StartsWith("Key", StringComparison.InvariantCulture))
							{
								this.AddFields(keyValuePair2, imaction);
							}
						}
						else if (!keyValuePair2.Key.ToString(CultureInfo.InvariantCulture).EndsWith("_alt1", StringComparison.InvariantCulture))
						{
							this.AddFields(keyValuePair2, imaction);
						}
					}
				}
			}
			if (KMManager.sIsDeveloperModeOn)
			{
				this.mStackPanel.Children.Add(this.mEnableConditionGB);
				this.mStackPanel.Children.Add(this.mNoteGB);
				this.mStackPanel.Children.Add(this.mStartConditionGB);
			}
			this.UpdateFieldsForMOBADpad();
			KeymapCanvasWindow.sIsDirty = sIsDirty;
		}

		// Token: 0x06000D65 RID: 3429 RVA: 0x0000A623 File Offset: 0x00008823
		private static void SetChildControlsValues(IMAction action, DualTextBlockControl control, bool isEnabled, string actionItemProperty)
		{
			control.mKeyPropertyNameTextBox.IsEnabled = isEnabled;
			control.ActionItemProperty = actionItemProperty;
			control.AddActionItem(action);
		}

		// Token: 0x06000D66 RID: 3430 RVA: 0x0004E894 File Offset: 0x0004CA94
		private void AddFields(KeyValuePair<string, PropertyInfo> item, IMAction action)
		{
			bool flag = false;
			object[] array = item.Value.GetCustomAttributes(typeof(CategoryAttribute), true);
			CategoryAttribute categoryAttribute = array[0] as CategoryAttribute;
			string category = categoryAttribute.Category;
			string text = categoryAttribute.Category + "~" + item.Key;
			array = item.Value.GetCustomAttributes(typeof(DescriptionAttribute), true);
			if (array.Length != 0 && (array[0] as DescriptionAttribute).Description.Contains("NotCommon"))
			{
				text = text + "~" + action.Direction.ToString();
				flag = true;
			}
			GroupBox groupBox = this.GetGroupBox(category);
			if (this.mDictDualTextBox.ContainsKey(text))
			{
				this.mDictDualTextBox[text].AddActionItem(action);
				return;
			}
			DualTextBlockControl dualTextBlockControl = new DualTextBlockControl(this.ParentWindow)
			{
				IsAddDirectionAttribute = flag,
				ActionItemProperty = item.Key
			};
			dualTextBlockControl.AddActionItem(action);
			if (string.Equals(item.Key, "GuidanceCategory", StringComparison.InvariantCultureIgnoreCase))
			{
				dualTextBlockControl.mKeyPropertyNameTextBox.IsEnabled = false;
				this.mStackPanel.Children.Remove(groupBox);
				this.mStackPanel.Children.Insert(0, groupBox);
			}
			(groupBox.Content as StackPanel).Children.Add(dualTextBlockControl);
			this.mDictDualTextBox[text] = dualTextBlockControl;
		}

		// Token: 0x06000D67 RID: 3431 RVA: 0x0004E9F8 File Offset: 0x0004CBF8
		private GroupBox GetGroupBox(string category)
		{
			GroupBox groupBox;
			if (this.mDictGroupBox.ContainsKey(category))
			{
				groupBox = this.mDictGroupBox[category];
			}
			else
			{
				groupBox = new GroupBox();
				this.mDictGroupBox.Add(category, groupBox);
				groupBox.Header = LocaleStrings.GetLocalizedString(Constants.ImapLocaleStringsConstant + category, "");
				this.mStackPanel.Children.Add(groupBox);
				groupBox.Content = new StackPanel();
			}
			return groupBox;
		}

		// Token: 0x06000D68 RID: 3432 RVA: 0x00009FD7 File Offset: 0x000081D7
		private void CustomPictureBox_MouseEnter(object sender, MouseEventArgs e)
		{
			base.Cursor = Cursors.Hand;
		}

		// Token: 0x06000D69 RID: 3433 RVA: 0x0000A640 File Offset: 0x00008840
		private void CustomPictureBox_MouseLeave(object sender, MouseEventArgs e)
		{
			if (KMManager.CanvasWindow.mCanvasElement == null)
			{
				base.Cursor = Cursors.Arrow;
			}
		}

		// Token: 0x06000D6A RID: 3434 RVA: 0x0004EA70 File Offset: 0x0004CC70
		private void MOBAHeroCB_CheckedChanged(object sender, RoutedEventArgs e)
		{
			if (this.ListAction.Count > 0)
			{
				KMManager.CheckAndCreateNewScheme();
				this.mMOBADpadCharSpeedDTB.IsEnabled = (this.mMOBADpadOriginXDTB.IsEnabled = (this.mMOBADpadOriginYDTB.IsEnabled = (this.mMOBADpadKeyDTB.IsEnabled = this.mMOBACB.IsChecked.Value)));
				if (KMManager.sIsDeveloperModeOn)
				{
					this.mMOBADpadXExprDTB.IsEnabled = (this.mMOBADpadYExprDTB.IsEnabled = (this.mMOBADpadXOverlayOffsetDTB.IsEnabled = (this.mMOBADpadYOverlayOffsetDTB.IsEnabled = (this.mMOBADpadHeroOriginXExprDTB.IsEnabled = (this.mMOBADpadHeroOriginYExprDTB.IsEnabled = this.mMOBACB.IsChecked.Value)))));
				}
				this.mMOBADpadKeyDTB.mKeyTextBox.IsEnabled = false;
				Dpad dpad = this.ListAction.First<IMAction>() as Dpad;
				if (this.mMOBACB.IsChecked.Value)
				{
					dpad.mMOBADpad.mDpad = dpad;
					dpad.mMOBADpad.ParentAction = dpad;
				}
				else if (dpad.IsMOBADpadEnabled)
				{
					MOBADpad.sListMOBADpad.Remove(dpad.mMOBADpad);
					if (KMManager.CanvasWindow.dictCanvasElement.ContainsKey(dpad.mMOBADpad))
					{
						KMManager.CanvasWindow.dictCanvasElement[dpad.mMOBADpad].RemoveAction("");
						KMManager.CanvasWindow.dictCanvasElement.Remove(dpad.mMOBADpad);
					}
					this.ParentWindow.SelectedConfig.SelectedControlScheme.GameControls.Remove(dpad.mMOBADpad);
					dpad.mMOBADpad.OriginX = (dpad.mMOBADpad.OriginY = -1.0);
				}
				this.UpdateFieldsForMOBADpad();
				KeymapCanvasWindow.sIsDirty = true;
			}
			if (this.mMOBAPB != null)
			{
				this.mMOBAPB.IsEnabled = this.mMOBACB.IsChecked.Value;
			}
		}

		// Token: 0x06000D6B RID: 3435 RVA: 0x0004EC84 File Offset: 0x0004CE84
		private void MOBAHeroPictureBox_MouseDown(object sender, MouseButtonEventArgs e)
		{
			KMManager.CheckAndCreateNewScheme();
			base.IsOpen = false;
			Dpad dpad = this.ListAction.First<IMAction>() as Dpad;
			if (KMManager.CanvasWindow.dictCanvasElement.ContainsKey(dpad.mMOBADpad))
			{
				CanvasElement canvasElement = KMManager.CanvasWindow.dictCanvasElement[dpad.mMOBADpad];
				KMManager.CanvasWindow.StartMoving(canvasElement, new Point(Canvas.GetLeft(canvasElement), Canvas.GetTop(canvasElement)));
				return;
			}
			dpad.mMOBADpad.X = dpad.X;
			dpad.mMOBADpad.Y = dpad.Y;
			KMManager.CheckAndCreateNewScheme();
			this.ParentWindow.SelectedConfig.SelectedControlScheme.GameControls.Add(dpad.mMOBADpad);
			this.AddUIInCanvas(dpad.mMOBADpad);
		}

		// Token: 0x06000D6C RID: 3436 RVA: 0x0004ED4C File Offset: 0x0004CF4C
		private void UpdateFieldsForMOBADpad()
		{
			if (this.ListAction.First<IMAction>().Type == KeyActionType.Dpad && this.mMOBACB.IsChecked != null)
			{
				foreach (KeyValuePair<string, DualTextBlockControl> keyValuePair in this.mDictDualTextBox)
				{
					if (keyValuePair.Key.Contains("~Key"))
					{
						keyValuePair.Value.mKeyTextBox.IsEnabled = !this.mMOBACB.IsChecked.Value;
						keyValuePair.Value.mKeyPropertyNameTextBox.IsEnabled = !this.mMOBACB.IsChecked.Value;
						if (!keyValuePair.Value.mKeyTextBox.IsEnabled)
						{
							keyValuePair.Value.mKeyPropertyNameTextBox.Text = string.Empty;
							keyValuePair.Value.mKeyTextBox.Tag = string.Empty;
							keyValuePair.Value.mKeyTextBox.Text = string.Empty;
						}
					}
				}
			}
		}

		// Token: 0x06000D6D RID: 3437 RVA: 0x0004EE88 File Offset: 0x0004D088
		private void MOBASkillCancelCB_CheckedChanged(object sender, RoutedEventArgs e)
		{
			if (this.ListAction.Count > 0)
			{
				KMManager.CheckAndCreateNewScheme();
				this.mMOBASkillCancelDTB.IsEnabled = this.mMOBASkillCancelCB.IsChecked.Value;
				if (KMManager.sIsDeveloperModeOn)
				{
					this.mMOBASkillCancelXExprDTB.IsEnabled = (this.mMOBASkillCancelYExprDTB.IsEnabled = (this.mMOBASkillCancelYExprDTB.IsEnabled = (this.mMOBASkillCancelYOffsetDTB.IsEnabled = (this.mMOBASkillCancelShowOnOverlayDTB.IsEnabled = this.mMOBASkillCancelCB.IsChecked.Value))));
				}
				MOBASkill mobaskill = this.ListAction.First<IMAction>() as MOBASkill;
				if (this.mMOBASkillCancelCB.IsChecked.Value)
				{
					mobaskill.mMOBASkillCancel = new MOBASkillCancel(mobaskill);
				}
				else if (mobaskill.IsCancelSkillEnabled)
				{
					if (KMManager.CanvasWindow.dictCanvasElement.ContainsKey(mobaskill.mMOBASkillCancel))
					{
						KMManager.CanvasWindow.dictCanvasElement[mobaskill.mMOBASkillCancel].RemoveAction("KeyCancel");
						KMManager.CanvasWindow.dictCanvasElement.Remove(mobaskill.mMOBASkillCancel);
						this.mMOBASkillCancelDTB.mKeyPropertyNameTextBox.Text = string.Empty;
					}
					mobaskill.CancelX = (mobaskill.CancelY = -1.0);
				}
				KeymapCanvasWindow.sIsDirty = true;
			}
			if (this.mMOBASkillCancelPB != null)
			{
				this.mMOBASkillCancelPB.IsEnabled = this.mMOBASkillCancelCB.IsChecked.Value;
			}
		}

		// Token: 0x06000D6E RID: 3438 RVA: 0x0004F010 File Offset: 0x0004D210
		private void MOBASkillCancelPictureBox_MouseDown(object sender, MouseButtonEventArgs e)
		{
			KMManager.CheckAndCreateNewScheme();
			base.IsOpen = false;
			MOBASkill mobaskill = this.ListAction.First<IMAction>() as MOBASkill;
			if (KMManager.CanvasWindow.dictCanvasElement.ContainsKey(mobaskill.mMOBASkillCancel))
			{
				CanvasElement canvasElement = KMManager.CanvasWindow.dictCanvasElement[mobaskill.mMOBASkillCancel];
				KMManager.CanvasWindow.StartMoving(canvasElement, new Point(Canvas.GetLeft(canvasElement), Canvas.GetTop(canvasElement)));
				return;
			}
			this.AddUIInCanvas(mobaskill.mMOBASkillCancel);
		}

		// Token: 0x06000D6F RID: 3439 RVA: 0x0004F090 File Offset: 0x0004D290
		private void LookAroundCB_CheckedChanged(object sender, RoutedEventArgs e)
		{
			if (this.ListAction.Count > 0)
			{
				KMManager.CheckAndCreateNewScheme();
				this.mLookAroundXDTB.IsEnabled = (this.mLookAroundYDTB.IsEnabled = (this.mLookAroundDTB.IsEnabled = this.mLookAroundCB.IsChecked.Value));
				if (KMManager.sIsDeveloperModeOn)
				{
					this.mLookAroundXExprDTB.IsEnabled = (this.mLookAroundYExprDTB.IsEnabled = (this.mLookAroundXOffsetDTB.IsEnabled = (this.mLookAroundYOffsetDTB.IsEnabled = (this.mLookAroundShowOnOverlayDTB.IsEnabled = this.mLookAroundCB.IsChecked.Value))));
				}
				Pan pan = this.ListAction.First<IMAction>() as Pan;
				if (this.mLookAroundCB.IsChecked.Value)
				{
					pan.mLookAround = new LookAround(pan);
				}
				else if (pan.IsLookAroundEnabled)
				{
					if (KMManager.CanvasWindow.dictCanvasElement.ContainsKey(pan.mLookAround))
					{
						KMManager.CanvasWindow.dictCanvasElement[pan.mLookAround].RemoveAction("KeyLookAround");
						KMManager.CanvasWindow.dictCanvasElement.Remove(pan.mLookAround);
						this.mLookAroundDTB.mKeyPropertyNameTextBox.Text = string.Empty;
					}
					pan.LookAroundX = (pan.LookAroundY = -1.0);
				}
				KeymapCanvasWindow.sIsDirty = true;
			}
			if (this.mLookAroundPB != null)
			{
				this.mLookAroundPB.IsEnabled = this.mLookAroundCB.IsChecked.Value;
			}
		}

		// Token: 0x06000D70 RID: 3440 RVA: 0x0004F234 File Offset: 0x0004D434
		private void LookAroundPictureBox_MouseDown(object sender, MouseButtonEventArgs e)
		{
			KMManager.CheckAndCreateNewScheme();
			base.IsOpen = false;
			Pan pan = this.ListAction.First<IMAction>() as Pan;
			if (KMManager.CanvasWindow.dictCanvasElement.ContainsKey(pan.mLookAround))
			{
				CanvasElement canvasElement = KMManager.CanvasWindow.dictCanvasElement[pan.mLookAround];
				KMManager.CanvasWindow.StartMoving(canvasElement, new Point(Canvas.GetLeft(canvasElement), Canvas.GetTop(canvasElement)));
				return;
			}
			this.AddUIInCanvas(pan.mLookAround);
		}

		// Token: 0x06000D71 RID: 3441 RVA: 0x0004F2B4 File Offset: 0x0004D4B4
		private void ShootCB_CheckedChanged(object sender, RoutedEventArgs e)
		{
			if (this.ListAction.Count > 0)
			{
				KMManager.CheckAndCreateNewScheme();
				this.mShootXDTB.IsEnabled = (this.mShootYDTB.IsEnabled = (this.mShootDTB.IsEnabled = this.mLookAroundCB.IsChecked.Value));
				if (KMManager.sIsDeveloperModeOn)
				{
					this.mShootXExprDTB.IsEnabled = (this.mShootYExprDTB.IsEnabled = (this.mShootXOffsetDTB.IsEnabled = (this.mShootYOffsetDTB.IsEnabled = (this.mShootShowOnOverlayDTB.IsEnabled = this.mShootCB.IsChecked.Value))));
				}
				Pan pan = this.ListAction.First<IMAction>() as Pan;
				if (this.mShootCB.IsChecked.Value)
				{
					pan.mPanShoot = new PanShoot(pan);
				}
				else if (pan.IsShootOnClickEnabled)
				{
					if (KMManager.CanvasWindow.dictCanvasElement.ContainsKey(pan.mPanShoot))
					{
						KMManager.CanvasWindow.dictCanvasElement[pan.mPanShoot].RemoveAction("KeyAction");
						KMManager.CanvasWindow.dictCanvasElement.Remove(pan.mPanShoot);
						this.mShootDTB.mKeyPropertyNameTextBox.Text = string.Empty;
					}
					pan.LButtonX = (pan.LButtonY = -1.0);
				}
				KeymapCanvasWindow.sIsDirty = true;
			}
			if (this.mShootPB != null)
			{
				this.mShootPB.IsEnabled = this.mShootCB.IsChecked.Value;
			}
		}

		// Token: 0x06000D72 RID: 3442 RVA: 0x0004F458 File Offset: 0x0004D658
		private void ShootPictureBox_MouseDown(object sender, MouseButtonEventArgs e)
		{
			KMManager.CheckAndCreateNewScheme();
			base.IsOpen = false;
			Pan pan = this.ListAction.First<IMAction>() as Pan;
			if (KMManager.CanvasWindow.dictCanvasElement.ContainsKey(pan.mPanShoot))
			{
				CanvasElement canvasElement = KMManager.CanvasWindow.dictCanvasElement[pan.mPanShoot];
				KMManager.CanvasWindow.StartMoving(canvasElement, new Point(Canvas.GetLeft(canvasElement), Canvas.GetTop(canvasElement)));
				return;
			}
			this.AddUIInCanvas(pan.mPanShoot);
		}

		// Token: 0x06000D73 RID: 3443 RVA: 0x0004F4D8 File Offset: 0x0004D6D8
		private void mOverlayCB_Checked(object sender, RoutedEventArgs e)
		{
			if (this.ListAction.Count > 0)
			{
				KMManager.CheckAndCreateNewScheme();
				foreach (IMAction imaction in this.ListAction)
				{
					imaction.IsVisibleInOverlay = true;
				}
				KeymapCanvasWindow.sIsDirty = true;
			}
		}

		// Token: 0x06000D74 RID: 3444 RVA: 0x0004F544 File Offset: 0x0004D744
		private void mOverlayCB_Unchecked(object sender, RoutedEventArgs e)
		{
			KMManager.CheckAndCreateNewScheme();
			if (this.ListAction.Count > 0)
			{
				foreach (IMAction imaction in this.ListAction)
				{
					imaction.IsVisibleInOverlay = false;
				}
			}
			KeymapCanvasWindow.sIsDirty = true;
		}

		// Token: 0x06000D75 RID: 3445 RVA: 0x0000A659 File Offset: 0x00008859
		private void AddUIInCanvas(IMAction hero)
		{
			base.Cursor = Cursors.Hand;
			KMManager.GetCanvasElement(this.ParentWindow, hero, this.mCanvas, true);
		}

		// Token: 0x06000D76 RID: 3446 RVA: 0x00009F6C File Offset: 0x0000816C
		private void mCanvas_PreviewMouseMove(object sender, MouseEventArgs e)
		{
			KMManager.RepositionCanvasElement();
		}

		// Token: 0x06000D77 RID: 3447 RVA: 0x00009F73 File Offset: 0x00008173
		private void mCanvas_MouseUp(object sender, MouseButtonEventArgs e)
		{
			base.Cursor = Cursors.Arrow;
			KMManager.ClearElement();
		}

		// Token: 0x06000D78 RID: 3448 RVA: 0x0004F5B0 File Offset: 0x0004D7B0
		private void mGamepadTabBorder_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			try
			{
				KMManager.CheckAndCreateNewScheme();
				foreach (IMAction imaction in this.ListAction)
				{
					if (!string.Equals(imaction.GuidanceCategory, this.mGuidanceCategoryComboBox.mAutoComboBox.Text, StringComparison.InvariantCulture))
					{
						imaction.GuidanceCategory = this.mGuidanceCategoryComboBox.mAutoComboBox.Text;
						KeymapCanvasWindow.sIsDirty = true;
						this.ParentWindow.SelectedConfig.AddString(imaction.GuidanceCategory);
					}
				}
				this.mGamepadTabBorder.BorderThickness = new Thickness(0.0, 1.0, 1.0, 1.0);
				this.mGamepadTabBorder.Background = Brushes.Transparent;
				BlueStacksUIBinding.BindColor(this.mGamepadTabBorder, Border.BorderBrushProperty, "GuidanceKeyBorderBackgroundColor");
				BlueStacksUIBinding.BindColor(this.mKeyboardTabBorder, Border.BackgroundProperty, "GuidanceKeyBorderBackgroundColor");
				this.mKeyboardTabBorder.BorderThickness = new Thickness(0.0);
				this.AddGuidanceCategories();
				this.Init(true);
			}
			catch (Exception ex)
			{
				Logger.Error("Exception in switching to Gamepad tab: " + ex.ToString());
			}
		}

		// Token: 0x06000D79 RID: 3449 RVA: 0x0004F724 File Offset: 0x0004D924
		private void mKeyboardTabBorder_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			try
			{
				KMManager.CheckAndCreateNewScheme();
				foreach (IMAction imaction in this.ListAction)
				{
					if (!string.Equals(imaction.GuidanceCategory, this.mGuidanceCategoryComboBox.mAutoComboBox.Text, StringComparison.InvariantCulture))
					{
						imaction.GuidanceCategory = this.mGuidanceCategoryComboBox.mAutoComboBox.Text;
						KeymapCanvasWindow.sIsDirty = true;
						this.ParentWindow.SelectedConfig.AddString(imaction.GuidanceCategory);
					}
				}
				this.AddGuidanceCategories();
				this.mKeyboardTabBorder.BorderThickness = new Thickness(1.0, 1.0, 0.0, 1.0);
				this.mKeyboardTabBorder.Background = Brushes.Transparent;
				BlueStacksUIBinding.BindColor(this.mGamepadTabBorder, Border.BackgroundProperty, "GuidanceKeyBorderBackgroundColor");
				this.mGamepadTabBorder.BorderThickness = new Thickness(0.0);
				this.Init(false);
			}
			catch (Exception ex)
			{
				Logger.Error("Exception in switching to Keyboard tab: " + ex.ToString());
			}
		}



		// Token: 0x04000858 RID: 2136
		private Dictionary<string, GroupBox> mDictGroupBox = new Dictionary<string, GroupBox>();

		// Token: 0x04000859 RID: 2137
		private Dictionary<string, DualTextBlockControl> mDictDualTextBox = new Dictionary<string, DualTextBlockControl>();

		// Token: 0x0400085B RID: 2139
		private List<string> mListSuggestions = new List<string>();

		// Token: 0x0400085C RID: 2140
		internal CanvasElement mCanvasElement;

		// Token: 0x0400085D RID: 2141
		private StackPanel mStackPanel;

		// Token: 0x0400085E RID: 2142
		private MainWindow ParentWindow;

		// Token: 0x0400085F RID: 2143
		private DualTextBlockControl mMOBADpadOriginXDTB;

		// Token: 0x04000860 RID: 2144
		private DualTextBlockControl mMOBADpadOriginYDTB;

		// Token: 0x04000861 RID: 2145
		private DualTextBlockControl mMOBADpadCharSpeedDTB;

		// Token: 0x04000862 RID: 2146
		private DualTextBlockControl mMOBADpadKeyDTB;

		// Token: 0x04000863 RID: 2147
		private DualTextBlockControl mMOBADpadXExprDTB;

		// Token: 0x04000864 RID: 2148
		private DualTextBlockControl mMOBADpadYExprDTB;

		// Token: 0x04000865 RID: 2149
		private DualTextBlockControl mMOBADpadXOverlayOffsetDTB;

		// Token: 0x04000866 RID: 2150
		private DualTextBlockControl mMOBADpadYOverlayOffsetDTB;

		// Token: 0x04000867 RID: 2151
		private DualTextBlockControl mMOBADpadHeroOriginXExprDTB;

		// Token: 0x04000868 RID: 2152
		private DualTextBlockControl mMOBADpadHeroOriginYExprDTB;

		// Token: 0x04000869 RID: 2153
		private DualTextBlockControl mLookAroundXDTB;

		// Token: 0x0400086A RID: 2154
		private DualTextBlockControl mLookAroundYDTB;

		// Token: 0x0400086B RID: 2155
		private DualTextBlockControl mLookAroundDTB;

		// Token: 0x0400086C RID: 2156
		private DualTextBlockControl mLookAroundXExprDTB;

		// Token: 0x0400086D RID: 2157
		private DualTextBlockControl mLookAroundYExprDTB;

		// Token: 0x0400086E RID: 2158
		private DualTextBlockControl mLookAroundXOffsetDTB;

		// Token: 0x0400086F RID: 2159
		private DualTextBlockControl mLookAroundYOffsetDTB;

		// Token: 0x04000870 RID: 2160
		private DualTextBlockControl mLookAroundShowOnOverlayDTB;

		// Token: 0x04000871 RID: 2161
		private DualTextBlockControl mShootXDTB;

		// Token: 0x04000872 RID: 2162
		private DualTextBlockControl mShootYDTB;

		// Token: 0x04000873 RID: 2163
		private DualTextBlockControl mShootDTB;

		// Token: 0x04000874 RID: 2164
		private DualTextBlockControl mShootXExprDTB;

		// Token: 0x04000875 RID: 2165
		private DualTextBlockControl mShootYExprDTB;

		// Token: 0x04000876 RID: 2166
		private DualTextBlockControl mShootXOffsetDTB;

		// Token: 0x04000877 RID: 2167
		private DualTextBlockControl mShootYOffsetDTB;

		// Token: 0x04000878 RID: 2168
		private DualTextBlockControl mShootShowOnOverlayDTB;

		// Token: 0x04000879 RID: 2169
		private DualTextBlockControl mMOBASkillCancelDTB;

		// Token: 0x0400087A RID: 2170
		private DualTextBlockControl mMOBASkillCancelXExprDTB;

		// Token: 0x0400087B RID: 2171
		private DualTextBlockControl mMOBASkillCancelYExprDTB;

		// Token: 0x0400087C RID: 2172
		private DualTextBlockControl mMOBASkillCancelXOffsetDTB;

		// Token: 0x0400087D RID: 2173
		private DualTextBlockControl mMOBASkillCancelYOffsetDTB;

		// Token: 0x0400087E RID: 2174
		private DualTextBlockControl mMOBASkillCancelShowOnOverlayDTB;

		// Token: 0x0400087F RID: 2175
		private DualTextBlockControl mEnableConditionTB;

		// Token: 0x04000880 RID: 2176
		private DualTextBlockControl mStartConditionTB;

		// Token: 0x04000881 RID: 2177
		private DualTextBlockControl mNoteTB;
	}
}
