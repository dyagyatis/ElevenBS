using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Markup;
using System.Windows.Media;
using BlueStacks.Common;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x02000144 RID: 324
	public partial class KeymapCanvasWindow : CustomWindow
	{
		// Token: 0x1700027E RID: 638
		// (get) Token: 0x06000D2D RID: 3373 RVA: 0x0000A4A6 File Offset: 0x000086A6
		public MainWindow ParentWindow { get; }

		// Token: 0x1700027F RID: 639
		// (get) Token: 0x06000D2E RID: 3374 RVA: 0x0000A4AE File Offset: 0x000086AE
		// (set) Token: 0x06000D2F RID: 3375 RVA: 0x0004AF88 File Offset: 0x00049188
		public static bool sIsDirty
		{
			get
			{
				return KeymapCanvasWindow.IsDirty;
			}
			set
			{
				KeymapCanvasWindow.IsDirty = value;
				if (KMManager.CanvasWindow != null && KMManager.CanvasWindow.SidebarWindow != null)
				{
					KMManager.CanvasWindow.SidebarWindow.mUndoBtn.IsEnabled = KeymapCanvasWindow.IsDirty;
					KMManager.CanvasWindow.SidebarWindow.mSaveBtn.IsEnabled = KeymapCanvasWindow.IsDirty;
				}
			}
		}

		// Token: 0x17000280 RID: 640
		// (get) Token: 0x06000D30 RID: 3376 RVA: 0x0000A4B5 File Offset: 0x000086B5
		// (set) Token: 0x06000D31 RID: 3377 RVA: 0x0000A4BD File Offset: 0x000086BD
		internal bool IsInOverlayMode
		{
			get
			{
				return this.mIsInOverlayMode;
			}
			set
			{
				this.mIsInOverlayMode = value;
				base.IsShowGLWindow = value;
			}
		}

		// Token: 0x06000D32 RID: 3378 RVA: 0x0004AFE0 File Offset: 0x000491E0
		internal KeymapCanvasWindow(MainWindow window)
		{
			this.ParentWindow = window;
			this.InitializeComponent();
			this.mParentWindowHeight = this.ParentWindow.ActualHeight * MainWindow.sScalingFactor;
			this.mParentWindowWidth = this.ParentWindow.ActualWidth * MainWindow.sScalingFactor;
			this.mParentWindowTop = this.ParentWindow.Top * MainWindow.sScalingFactor;
			this.mParentWindowLeft = this.ParentWindow.Left * MainWindow.sScalingFactor;
		}

		// Token: 0x06000D33 RID: 3379 RVA: 0x0000A4CD File Offset: 0x000086CD
		internal void ClearWindow()
		{
			this.dictCanvasElement.Clear();
			KMManager.listCanvasElement.Clear();
			CanvasElement.dictPoints.Clear();
			this.mCanvas.Children.Clear();
		}

		// Token: 0x06000D34 RID: 3380 RVA: 0x0004B0E8 File Offset: 0x000492E8
		private void Canvas_MouseEnter(object sender, MouseEventArgs e)
		{
			if (KMManager.IsDragging)
			{
				this.isNewElementAdded = true;
				KeymapCanvasWindow.sIsDirty = true;
				List<IMAction> list = KMManager.ClearElement();
				this.AddNewCanvasElement(list, false);
				this.StartMoving(this.mCanvasElement, e.GetPosition(this));
			}
		}

		// Token: 0x06000D35 RID: 3381 RVA: 0x0004B12C File Offset: 0x0004932C
		public void AddNewCanvasElement(List<IMAction> lstAction, bool isTap = false)
		{
			if (lstAction != null)
			{
				this.mCanvasElement = new CanvasElement(this, this.ParentWindow);
				double num = (base.ActualWidth - this.mCanvasElement.ActualWidth) * 100.0 / (base.ActualWidth * 3.0) + (double)(this.mTapXMargin * this.mCurrentTapElementDisplayCol);
				double num2 = (base.ActualHeight - this.mCanvasElement.ActualHeight) * 100.0 / (base.ActualHeight * 3.0) + (double)(this.mTapYMargin * this.mCurrentTapElementDisplayRow);
				foreach (IMAction imaction in lstAction)
				{
					if (isTap)
					{
						imaction.PositionX = Math.Round(num, 2);
						imaction.PositionY = Math.Round(num2, 2);
					}
					this.mCanvasElement.AddAction(imaction);
					this.dictCanvasElement.Add(imaction, this.mCanvasElement);
					if (isTap && lstAction.First<IMAction>().Type != KeyActionType.EdgeScroll)
					{
						this.mCanvasElement.ShowTextBox(this.mCanvasElement.dictTextElemets.First<KeyValuePair<Positions, BlueStacks.Common.Tuple<string, TextBox, TextBlock, List<IMAction>>>>().Value.Item3);
					}
					if (!imaction.IsChildAction && imaction.Type != KeyActionType.MOBADpad)
					{
						this.ParentWindow.SelectedConfig.SelectedControlScheme.GameControls.Add(imaction);
					}
				}
				this.mCurrentTapElementDisplayCol++;
				if (this.mCurrentTapElementDisplayCol == this.mMaxElementPerRow)
				{
					this.mCurrentTapElementDisplayCol = 0;
					this.mCurrentTapElementDisplayRow++;
				}
				this.mCanvasElement.MouseLeftButtonDown += this.MoveIcon_PreviewMouseDown;
				this.mCanvasElement.mResizeIcon.PreviewMouseDown += this.ResizeIcon_PreviewMouseDown;
				this.mCanvas.Children.Add(this.mCanvasElement);
			}
		}

		// Token: 0x06000D36 RID: 3382 RVA: 0x0004B328 File Offset: 0x00049528
		private void ResizeIcon_PreviewMouseDown(object sender, MouseButtonEventArgs e)
		{
			KMManager.CheckAndCreateNewScheme();
			this.mCanvasElement = WpfUtils.FindVisualParent<CanvasElement>(sender as DependencyObject);
			this.mCanvasElement.mResizeIcon.Focus();
			this.startPoint = e.GetPosition(this);
			this.mCanvas.PreviewMouseMove += this.CanvasResizeExistingElement_MouseMove;
			KeymapCanvasWindow.sIsDirty = true;
			e.Handled = true;
			Mouse.Capture(this.mCanvas);
		}

		// Token: 0x06000D37 RID: 3383 RVA: 0x0004B39C File Offset: 0x0004959C
		private void CanvasResizeExistingElement_MouseMove(object sender, MouseEventArgs e)
		{
			base.Cursor = Cursors.SizeNWSE;
			Point position = e.GetPosition(this);
			double num = position.X - this.startPoint.X;
			double num2 = position.Y - this.startPoint.Y;
			double num3 = num2;
			if (Math.Abs(num) > Math.Abs(num2))
			{
				num3 = num;
			}
			num3 = Math.Round(num3, 2);
			double num4 = this.mCanvasElement.ActualWidth + num3;
			if (num4 < 40.0)
			{
				num4 = 40.0;
				num3 = num4 - this.mCanvasElement.ActualWidth;
			}
			if (num4 < 70.0)
			{
				double num5 = this.mCanvasElement.ActualHeight - 20.0;
				this.mCanvasElement.mSkillImage.Margin = new Thickness(-50.0, num5, 10.0, 0.0);
			}
			if (this.mCanvasElement.mSkillImage.Visibility == Visibility.Visible)
			{
				this.mCanvasElement.mActionIcon.Visibility = Visibility.Visible;
			}
			double num6 = Canvas.GetTop(this.mCanvasElement);
			double num7 = Canvas.GetLeft(this.mCanvasElement);
			if (double.IsNaN(num6))
			{
				num6 = 0.0;
			}
			if (double.IsNaN(num7))
			{
				num7 = 0.0;
			}
			num6 -= num3 / 2.0;
			num7 -= num3 / 2.0;
			this.mCanvasElement.Width = num4;
			this.mCanvasElement.Height = num4;
			Canvas.SetLeft(this.mCanvasElement, num7);
			Canvas.SetTop(this.mCanvasElement, num6);
			this.mCanvasElement.UpdatePosition(num6, num7);
			this.startPoint = position;
		}

		// Token: 0x06000D38 RID: 3384 RVA: 0x0004B55C File Offset: 0x0004975C
		internal void ReloadCanvasWindow()
		{
			this.mCurrentTapElementDisplayRow = 0;
			this.mCurrentTapElementDisplayCol = 0;
			if (this.ParentWindow.mTopBar.mAppTabButtons.SelectedTab != null)
			{
				KMManager.LoadIMActions(this.ParentWindow, this.ParentWindow.mTopBar.mAppTabButtons.SelectedTab.PackageName);
			}
			this.mCanvas.Children.Clear();
			this.Init();
		}

		// Token: 0x06000D39 RID: 3385 RVA: 0x0004B5CC File Offset: 0x000497CC
		private void MoveIcon_PreviewMouseDown(object sender, MouseButtonEventArgs e)
		{
			CanvasElement canvasElement = sender as CanvasElement;
			if ((canvasElement.MOBASkillSettingsPopup != null && canvasElement.MOBASkillSettingsPopup.IsOpen) || canvasElement.MOBAOtherSettingsMoreInfoPopup.IsOpen || canvasElement.MOBASkillSettingsMoreInfoPopup.IsOpen)
			{
				e.Handled = true;
				return;
			}
			canvasElement.TopOnClick = Canvas.GetTop(canvasElement);
			canvasElement.LeftOnClick = Canvas.GetLeft(canvasElement);
			Point position = e.GetPosition(this);
			if (!canvasElement.mResizeIcon.IsMouseOver && !canvasElement.mCloseIcon.IsMouseOver)
			{
				if (Keyboard.IsKeyDown(Key.LeftCtrl) || Keyboard.IsKeyDown(Key.RightCtrl))
				{
					if (canvasElement.ListActionItem.First<IMAction>().Type == KeyActionType.Swipe)
					{
						bool flag = true;
						using (List<IMAction>.Enumerator enumerator = canvasElement.ListActionItem.GetEnumerator())
						{
							while (enumerator.MoveNext())
							{
								IMAction imaction = enumerator.Current;
								this.CreateGameControlCopy(imaction, e.GetPosition(this), flag);
								flag = false;
							}
							goto IL_011F;
						}
					}
					if (!canvasElement.ListActionItem.First<IMAction>().IsChildAction)
					{
						this.CreateGameControlCopy(canvasElement.ListActionItem.First<IMAction>(), e.GetPosition(this), true);
					}
				}
				else
				{
					this.StartMoving(canvasElement, position);
				}
				IL_011F:
				e.Handled = true;
			}
		}

		// Token: 0x06000D3A RID: 3386 RVA: 0x0004B710 File Offset: 0x00049910
		private void CreateGameControlCopy(IMAction originalAction, Point point, bool isNewScheme = true)
		{
			IMAction imaction = originalAction.DeepCopy<IMAction>();
			imaction.PositionX = originalAction.PositionX + 1.0;
			List<CanvasElement> list = this.AddCanvasElementsForAction(imaction, false);
			if (isNewScheme)
			{
				KMManager.CheckAndCreateNewScheme();
			}
			this.ParentWindow.SelectedConfig.SelectedControlScheme.GameControls.Add(imaction);
			this.StartMoving(list.First<CanvasElement>(), point);
		}

		// Token: 0x06000D3B RID: 3387 RVA: 0x0000A4FE File Offset: 0x000086FE
		private void CanvasMoveExistingElement_MouseMove(object sender, MouseEventArgs e)
		{
			KMManager.CheckAndCreateNewScheme();
			base.Focus();
			this.MoveElement(e.GetPosition(this));
		}

		// Token: 0x06000D3C RID: 3388 RVA: 0x0004B774 File Offset: 0x00049974
		internal void StartMoving(CanvasElement element, Point p)
		{
			if (this.mCanvasElement == null || this.mCanvasElement == element)
			{
				if (!element.mSkillImage.IsMouseOver)
				{
					KeymapCanvasWindow.sIsDirty = true;
				}
				this.mCanvasElement = element;
				this.startPoint = p;
				this.mCanvas.PreviewMouseMove -= this.CanvasMoveExistingElement_MouseMove;
				this.mCanvas.PreviewMouseMove += this.CanvasMoveExistingElement_MouseMove;
			}
		}

		// Token: 0x06000D3D RID: 3389 RVA: 0x0004B7E4 File Offset: 0x000499E4
		internal void MoveElement(Point p1)
		{
			if (this.mCanvasElement.IsLoaded)
			{
				base.Cursor = Cursors.Hand;
				double num = Canvas.GetTop(this.mCanvasElement);
				double num2 = Canvas.GetLeft(this.mCanvasElement);
				if (double.IsNaN(num))
				{
					num = 0.0;
				}
				if (double.IsNaN(num2))
				{
					num2 = 0.0;
				}
				double num3 = num2 + this.mCanvasElement.ActualWidth / 2.0;
				double num4 = num + this.mCanvasElement.ActualHeight / 2.0;
				num3 += p1.X - this.startPoint.X;
				num4 += p1.Y - this.startPoint.Y;
				num3 = ((num3 < 0.0) ? 0.0 : num3);
				num4 = ((num4 < 0.0) ? 0.0 : num4);
				num3 = ((num3 > this.mCanvas.ActualWidth) ? this.mCanvas.ActualWidth : num3);
				num4 = ((num4 > this.mCanvas.ActualHeight) ? this.mCanvas.ActualHeight : num4);
				num2 = num3 - this.mCanvasElement.ActualWidth / 2.0;
				num = num4 - this.mCanvasElement.ActualHeight / 2.0;
				Canvas.SetLeft(this.mCanvasElement, num2);
				Canvas.SetTop(this.mCanvasElement, num);
				this.mCanvasElement.UpdatePosition(num, num2);
				this.startPoint = p1;
			}
		}

		// Token: 0x06000D3E RID: 3390 RVA: 0x0004B96C File Offset: 0x00049B6C
		internal void Init()
		{
			IMConfig selectedConfig = this.ParentWindow.SelectedConfig;
			if (((selectedConfig != null) ? selectedConfig.SelectedControlScheme : null) == null)
			{
				return;
			}
			IMConfig selectedConfig2 = this.ParentWindow.SelectedConfig;
			int value = ((selectedConfig2 != null) ? new int?(selectedConfig2.SelectedControlScheme.GetHashCode()) : null).Value;
			if (this.mOldControlSchemeHashCode == value)
			{
				return;
			}
			this.mOldControlSchemeHashCode = value;
			this.ClearWindow();
			IMConfig selectedConfig3 = this.ParentWindow.SelectedConfig;
			bool flag;
			if (selectedConfig3 == null)
			{
				flag = false;
			}
			else
			{
				IMControlScheme selectedControlScheme = selectedConfig3.SelectedControlScheme;
				int? num = ((selectedControlScheme != null) ? new int?(selectedControlScheme.GameControls.Count) : null);
				int num2 = 0;
				flag = (num.GetValueOrDefault() > num2) & (num != null);
			}
			if (flag)
			{
				foreach (IMAction imaction in this.ParentWindow.SelectedConfig.SelectedControlScheme.GameControls)
				{
					if (!this.IsInOverlayMode || imaction.IsVisibleInOverlay)
					{
						this.AddCanvasElementsForAction(imaction, true);
					}
					else if (!imaction.IsVisibleInOverlay)
					{
						List<CanvasElement> canvasElement = CanvasElement.GetCanvasElement(imaction, this, this.ParentWindow);
						foreach (CanvasElement canvasElement2 in canvasElement)
						{
							canvasElement2.Visibility = Visibility.Hidden;
						}
						KMManager.listCanvasElement.Add(canvasElement);
					}
				}
			}
		}

		// Token: 0x06000D3F RID: 3391 RVA: 0x0004BB00 File Offset: 0x00049D00
		internal void InitLayout()
		{
			MainWindow parentWindow = this.ParentWindow;
			Grid mFrontendGrid = parentWindow.mFrontendGrid;
			Point point = mFrontendGrid.TranslatePoint(default(Point), parentWindow);
			if (this.IsInOverlayMode)
			{
				base.Background = Brushes.Transparent;
				this.mCanvas.Background = Brushes.Transparent;
				this.mCanvas2.Background = Brushes.Transparent;
				this.mCanvas.Margin = default(Thickness);
				if (FeatureManager.Instance.IsCustomUIForDMM)
				{
					base.Opacity = RegistryManager.Instance.TranslucentControlsTransparency;
				}
				else
				{
					string text = Path.Combine(RegistryManager.Instance.ClientInstallDir, "ImapImages");
					string text2 = this.ParentWindow.mTopBar.mAppTabButtons.SelectedTab.PackageName + ".png";
					string text3 = Path.Combine(text, text2);
					if (File.Exists(text3))
					{
						this.mCanvasImage.ImageName = text3;
						this.mCanvas.Opacity = 0.0;
					}
					else
					{
						this.mCanvas.Opacity = 1.0;
					}
				}
				this.Handle = new WindowInteropHelper(this).EnsureHandle();
				int num = 1207959552;
				InteropWindow.SetWindowLong(this.Handle, -16, num);
				return;
			}
			IntereopRect fullscreenMonitorSize = WindowWndProcHandler.GetFullscreenMonitorSize(this.ParentWindow.Handle, true);
			double num2 = (double)fullscreenMonitorSize.Width - (double)this.mSidebarWidth * MainWindow.sScalingFactor;
			if (!this.ParentWindow.EngineInstanceRegistry.IsSidebarVisible)
			{
				num2 -= this.ParentWindow.mSidebar.Width * MainWindow.sScalingFactor;
			}
			double num3 = this.ParentWindow.GetHeightFromWidth(num2, true, false);
			if (num3 > (double)fullscreenMonitorSize.Height)
			{
				num3 = (double)fullscreenMonitorSize.Height;
				num2 = this.ParentWindow.GetWidthFromHeight(num3, true, false);
			}
			double num4;
			if (this.ParentWindow.Top * MainWindow.sScalingFactor + num3 > (double)(fullscreenMonitorSize.Y + fullscreenMonitorSize.Height))
			{
				num4 = (double)fullscreenMonitorSize.Y + ((double)fullscreenMonitorSize.Height - num3) / 2.0;
			}
			else
			{
				num4 = this.ParentWindow.Top * MainWindow.sScalingFactor;
			}
			double num5;
			if (this.ParentWindow.Left * MainWindow.sScalingFactor + num2 + (double)this.mSidebarWidth * MainWindow.sScalingFactor > (double)(fullscreenMonitorSize.X + fullscreenMonitorSize.Width))
			{
				num5 = (double)fullscreenMonitorSize.X + ((double)fullscreenMonitorSize.Width - num2 - (double)this.mSidebarWidth * MainWindow.sScalingFactor) / 2.0;
			}
			else
			{
				num5 = this.ParentWindow.Left * MainWindow.sScalingFactor;
			}
			this.ParentWindow.ChangeHeightWidthTopLeft(num2, num3, num4, num5);
			base.Width = this.ParentWindow.ActualWidth;
			base.Height = this.ParentWindow.ActualHeight;
			base.Top = this.ParentWindow.Top;
			base.Left = this.ParentWindow.Left;
			Point point2 = new Point(parentWindow.ActualWidth - (mFrontendGrid.ActualWidth + point.X), parentWindow.ActualHeight - (mFrontendGrid.ActualHeight + point.Y));
			this.mCanvas.Margin = new Thickness(point.X, point.Y, point2.X, point2.Y);
			this.mCanvas.Width = mFrontendGrid.ActualWidth;
			this.mCanvas.Height = mFrontendGrid.ActualHeight;
		}

		// Token: 0x06000D40 RID: 3392 RVA: 0x0004BE7C File Offset: 0x0004A07C
		private List<CanvasElement> AddCanvasElementsForAction(IMAction item, bool isLoadingFromFile = false)
		{
			List<CanvasElement> canvasElement = CanvasElement.GetCanvasElement(item, this, this.ParentWindow);
			foreach (CanvasElement canvasElement2 in canvasElement)
			{
				canvasElement2.mIsLoadingfromFile = isLoadingFromFile;
				foreach (IMAction imaction in canvasElement2.ListActionItem)
				{
					this.dictCanvasElement[imaction] = canvasElement2;
				}
				if (canvasElement2.Parent == null)
				{
					this.mCanvas.Children.Add(canvasElement2);
					canvasElement2.MouseLeftButtonDown -= this.MoveIcon_PreviewMouseDown;
					canvasElement2.mResizeIcon.PreviewMouseDown -= this.ResizeIcon_PreviewMouseDown;
					canvasElement2.MouseLeftButtonDown += this.MoveIcon_PreviewMouseDown;
					canvasElement2.mResizeIcon.PreviewMouseDown += this.ResizeIcon_PreviewMouseDown;
				}
				if (this.SidebarWindow == null)
				{
					canvasElement2.Visibility = Visibility.Hidden;
				}
			}
			KMManager.listCanvasElement.Add(canvasElement);
			return canvasElement;
		}

		// Token: 0x06000D41 RID: 3393 RVA: 0x0004BFB0 File Offset: 0x0004A1B0
		private void Canvas_MouseUp(object sender, MouseButtonEventArgs e)
		{
			base.Cursor = Cursors.Arrow;
			if (this.mCanvasElement != null)
			{
				UIElement uielement = this.mCanvasElement;
				int num = this.zIndex;
				this.zIndex = num + 1;
				Panel.SetZIndex(uielement, num);
				this.mCanvasElement.ShowOtherIcons(true);
				if (this.mCanvasElement.IsMouseDirectlyOver)
				{
					e.Handled = true;
				}
				if (this.isNewElementAdded && this.mCanvasElement.dictTextElemets.Count > 0)
				{
					this.isNewElementAdded = false;
					this.mCanvasElement.ShowTextBox(this.mCanvasElement.dictTextElemets.First<KeyValuePair<Positions, BlueStacks.Common.Tuple<string, TextBox, TextBlock, List<IMAction>>>>().Value.Item3);
				}
			}
			this.startPoint = new Point(-1.0, -1.0);
			this.mCanvas.PreviewMouseMove -= this.CanvasMoveExistingElement_MouseMove;
			this.mCanvas.PreviewMouseMove -= this.CanvasResizeExistingElement_MouseMove;
			Mouse.Capture(null);
			this.mCanvasElement = null;
		}

		// Token: 0x06000D42 RID: 3394 RVA: 0x0000A519 File Offset: 0x00008719
		private void KeymapCanvasWindow_Closing(object sender, CancelEventArgs e)
		{
			this.mIsClosing = true;
			this.ParentWindow.Focus();
		}

		// Token: 0x06000D43 RID: 3395 RVA: 0x0000A52E File Offset: 0x0000872E
		private void CustomWindow_Closed(object sender, EventArgs e)
		{
			if (KMManager.dictOverlayWindow.ContainsKey(this.ParentWindow) && KMManager.dictOverlayWindow[this.ParentWindow] == this)
			{
				KMManager.dictOverlayWindow.Remove(this.ParentWindow);
			}
		}

		// Token: 0x06000D44 RID: 3396 RVA: 0x0004C0B4 File Offset: 0x0004A2B4
		private void Window_Loaded(object sender, RoutedEventArgs e)
		{
			InteropWindow.RemoveWindowFromAltTabUI(new WindowInteropHelper(this).Handle);
			if (!this.IsInOverlayMode)
			{
				this.ShowSideBarWindow();
			}
			else
			{
				this.Handle = new WindowInteropHelper(this).Handle;
				int num = 1207959552;
				InteropWindow.SetWindowLong(this.Handle, -16, num);
				this.ParentWindow.mFrontendHandler.UpdateOverlaySizeStatus();
				this.ParentWindow.LocationChanged += this.ParentWindow_LocationChanged;
				this.ParentWindow.Activated += this.ParentWindow_Activated;
				this.ParentWindow.Deactivated += this.ParentWindow_Deactivated;
				this.UpdateSize();
			}
			this.Init();
		}

		// Token: 0x06000D45 RID: 3397 RVA: 0x0000A566 File Offset: 0x00008766
		private void ParentWindow_Deactivated(object sender, EventArgs e)
		{
			if (!this.mIsClosing && (KMManager.sGuidanceWindow == null || !KMManager.sGuidanceWindow.IsActive || KMManager.sGuidanceWindow.ParentWindow != this.ParentWindow))
			{
				base.Hide();
			}
		}

		// Token: 0x06000D46 RID: 3398 RVA: 0x0000A59B File Offset: 0x0000879B
		private void ParentWindow_Activated(object sender, EventArgs e)
		{
			if (!this.mIsClosing)
			{
				base.Show();
			}
		}

		// Token: 0x06000D47 RID: 3399 RVA: 0x0000A5AB File Offset: 0x000087AB
		private void ParentWindow_LocationChanged(object sender, EventArgs e)
		{
			this.UpdateSize();
		}

		// Token: 0x06000D48 RID: 3400 RVA: 0x0004C16C File Offset: 0x0004A36C
		internal void UpdateSize()
		{
			if (this.ParentWindow.StaticComponents.mLastMappableWindowHandle != IntPtr.Zero && !this.mIsClosing)
			{
				if (this.mIsShowWindow)
				{
					this.mIsShowWindow = false;
					Logger.Debug("KMP KeymapCanvasWindow UpdateSize");
					this.ParentWindow.mFrontendHandler.DeactivateFrontend();
					base.Show();
					return;
				}
				RECT rect = default(RECT);
				InteropWindow.GetWindowRect(this.ParentWindow.StaticComponents.mLastMappableWindowHandle, ref rect);
				int left = rect.Left;
				int top = rect.Top;
				int num = rect.Right - rect.Left;
				int num2 = rect.Bottom - rect.Top;
				InteropWindow.SetWindowPos(this.Handle, (IntPtr)0, left, top, num, num2, 16448U);
				this.ParentWindow.mFrontendHandler.FocusFrontend();
				this.SetOnboardingControlPosition(0.0, 0.0);
			}
		}

		// Token: 0x06000D49 RID: 3401 RVA: 0x0004C268 File Offset: 0x0004A468
		private Point GetCorrectCoordinateLocationForAndroid(Point p)
		{
			double num = p.X * 100.0 / this.ParentWindow.Width;
			double num2 = p.Y * 100.0 / this.ParentWindow.Height;
			return new Point(num, num2);
		}

		// Token: 0x06000D4A RID: 3402 RVA: 0x0004C2B8 File Offset: 0x0004A4B8
		private void ShowSideBarWindow()
		{
			if (this.SidebarWindow == null)
			{
				this.SidebarWindow = new AdvancedGameControlWindow(this.ParentWindow);
				this.SidebarWindow.Init(this);
				this.ParentWindow.StaticComponents.mSelectedTabButton.mGuidanceWindowOpen = false;
				this.SidebarWindow.Owner = this;
				this.SidebarWindow.Show();
				this.SidebarWindow.Activate();
			}
		}

		// Token: 0x06000D4B RID: 3403 RVA: 0x0004C324 File Offset: 0x0004A524
		private void Canvas_MouseDown(object sender, MouseButtonEventArgs e)
		{
			if (CanvasElement.sFocusedTextBox != null)
			{
				WpfUtils.FindVisualParent<CanvasElement>(CanvasElement.sFocusedTextBox as DependencyObject).TxtBox_LostFocus(CanvasElement.sFocusedTextBox, new RoutedEventArgs());
				return;
			}
			if (double.IsNaN(this.CanvasWindowLeft) && double.IsNaN(this.CanvasWindowTop))
			{
				this.CanvasWindowLeft = base.Left;
				this.CanvasWindowTop = base.Top;
				this.mMousePointForNewTap = Mouse.GetPosition(this.mCanvas);
			}
			KeymapCanvasWindow.sIsDirty = true;
			try
			{
				base.DragMove();
			}
			catch (Exception)
			{
			}
			if (Math.Abs(this.CanvasWindowLeft - base.Left) < 2.0 && Math.Abs(this.CanvasWindowTop - base.Top) < 2.0)
			{
				if (KMManager.sIsInScriptEditingMode && this.mIsExtraSettingsPopupOpened)
				{
					return;
				}
				IMAction imaction = new Tap
				{
					Type = KeyActionType.Tap
				};
				if (this.ParentWindow.SelectedConfig.ControlSchemes.Count == 0 && CanvasElement.sFocusedTextBox != null)
				{
					WpfUtils.FindVisualParent<CanvasElement>(CanvasElement.sFocusedTextBox as DependencyObject).TxtBox_LostFocus(CanvasElement.sFocusedTextBox, new RoutedEventArgs());
				}
				else
				{
					if (this.ParentWindow.SelectedConfig.ControlSchemes.Count == 0)
					{
						KMManager.AddNewControlSchemeAndSelect(this.ParentWindow, null, false);
					}
					else if (this.ParentWindow.SelectedConfig.SelectedControlScheme.BuiltIn)
					{
						KMManager.CheckAndCreateNewScheme();
					}
					this.ParentWindow.SelectedConfig.SelectedControlScheme.GameControls.Add(imaction);
					List<CanvasElement> list = this.AddCanvasElementsForAction(imaction, false);
					list.First<CanvasElement>().SetMousePoint(this.mMousePointForNewTap);
					list.First<CanvasElement>().IsRemoveIfEmpty = true;
					list.First<CanvasElement>().ShowTextBox(list.First<CanvasElement>().dictTextElemets.First<KeyValuePair<Positions, BlueStacks.Common.Tuple<string, TextBox, TextBlock, List<IMAction>>>>().Value.Item3);
				}
			}
			this.CanvasWindowLeft = double.NaN;
			this.CanvasWindowTop = double.NaN;
		}

		// Token: 0x06000D4C RID: 3404 RVA: 0x0004C524 File Offset: 0x0004A724
		private void CustomWindow_MouseDown(object sender, MouseButtonEventArgs e)
		{
			this.mMousePointForNewTap = Mouse.GetPosition(this.mCanvas);
			this.CanvasWindowLeft = base.Left;
			this.CanvasWindowTop = base.Top;
			try
			{
				base.DragMove();
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x06000D4D RID: 3405 RVA: 0x0000A5B3 File Offset: 0x000087B3
		private void CustomWindow_LocationChanged(object sender, EventArgs e)
		{
			if (!this.IsInOverlayMode)
			{
				this.ParentWindow.Top = base.Top;
				this.ParentWindow.Left = base.Left;
			}
		}

		// Token: 0x06000D4E RID: 3406 RVA: 0x0004C578 File Offset: 0x0004A778
		private void CustomWindow_SizeChanged(object sender, SizeChangedEventArgs e)
		{
			foreach (object obj in this.mCanvas.Children)
			{
				if (this.IsInOverlayMode)
				{
					(obj as CanvasElement).SetElementLayout(true, (obj as CanvasElement).mXPosition, (obj as CanvasElement).mYPosition);
					if ((obj as CanvasElement).ListActionItem.First<IMAction>().Type == KeyActionType.Callback)
					{
						this.SetOnboardingControlPosition((obj as CanvasElement).mXPosition, (obj as CanvasElement).mYPosition);
					}
				}
				else
				{
					(obj as CanvasElement).SetElementLayout(false, 0.0, 0.0);
				}
			}
		}

		// Token: 0x06000D4F RID: 3407 RVA: 0x0004C650 File Offset: 0x0004A850
		private void MCanvas_PreviewMouseMove(object sender, MouseEventArgs e)
		{
			ToolTip toolTip = new ToolTip();
			if (KMManager.sIsInScriptEditingMode)
			{
				Point correctCoordinateLocationForAndroid = this.GetCorrectCoordinateLocationForAndroid(Mouse.GetPosition(this.mCanvas));
				if (toolTip.IsOpen)
				{
					toolTip.IsOpen = false;
				}
				toolTip.Content = string.Format(" X: {0} Y: {1}", correctCoordinateLocationForAndroid.X, correctCoordinateLocationForAndroid.Y);
				toolTip.StaysOpen = true;
				toolTip.Placement = PlacementMode.Mouse;
				toolTip.IsOpen = true;
			}
		}

		// Token: 0x06000D50 RID: 3408 RVA: 0x0004C6C8 File Offset: 0x0004A8C8
		internal void ShowOnboardingOverlayControl(double left, double top, bool isVisible = true)
		{
			if (isVisible && File.Exists(Path.Combine(CustomPictureBox.AssetsDir, "onboarding_step_" + KMManager.mOnboardingCounter.ToString(CultureInfo.InvariantCulture) + ".png")))
			{
				PostBootCloudInfo mPostBootCloudInfo = PostBootCloudInfoManager.Instance.mPostBootCloudInfo;
				bool? flag;
				if (mPostBootCloudInfo == null)
				{
					flag = null;
				}
				else
				{
					AppPackageListObject gameAwareOnBoardingAppPackages = mPostBootCloudInfo.GameAwareOnboardingInfo.GameAwareOnBoardingAppPackages;
					flag = ((gameAwareOnBoardingAppPackages != null) ? new bool?(gameAwareOnBoardingAppPackages.IsPackageAvailable(KMManager.sPackageName)) : null);
				}
				bool? flag2 = flag;
				if (flag2.GetValueOrDefault())
				{
					this.mCanvas2.Opacity = 1.0;
					this.mOnboardingControl.mOnboardingImg.ImageName = "onboarding_step_" + KMManager.mOnboardingCounter.ToString(CultureInfo.InvariantCulture);
					this.mOnboardingControl.Visibility = Visibility.Visible;
					this.mOnboardingControl.mOnboardingImg.Visibility = Visibility.Visible;
					this.mGrid.Visibility = Visibility.Visible;
					this.SetOnboardingControlPosition(left, top);
					return;
				}
			}
			this.mOnboardingControl.Visibility = Visibility.Collapsed;
			this.mGrid.Visibility = Visibility.Collapsed;
		}

		// Token: 0x06000D51 RID: 3409 RVA: 0x0004C7DC File Offset: 0x0004A9DC
		internal void SetOnboardingControlPosition(double left, double top)
		{
			if (left == 0.0 || top == 0.0)
			{
				left = 62.8;
				top = 15.6;
			}
			double num = left / 100.0 * this.mCanvas.ActualWidth;
			double num2 = top / 100.0 * this.mCanvas.ActualHeight;
			num = ((num < 0.0) ? 0.0 : num);
			num2 = ((num2 < 0.0) ? 0.0 : num2);
			num = ((num > this.ParentWindow.ActualWidth) ? this.ParentWindow.ActualWidth : num);
			num2 = ((num2 > this.ParentWindow.ActualHeight) ? this.ParentWindow.ActualHeight : num2);
			double num3 = 310.0;
			double num4 = 85.0;
			this.mOnboardingControl.mOnboardingImg.Height = num4 / 100.0 * this.mCanvas.ActualHeight * 0.2;
			this.mOnboardingControl.mOnboardingImg.Width = num3 / 100.0 * this.mCanvas.ActualWidth * 0.1;
			left = num - this.mOnboardingControl.mOnboardingImg.Width / 2.0;
			top = num2 - this.mOnboardingControl.mOnboardingImg.Height / 2.0;
			Canvas.SetLeft(this.mOnboardingControl, left);
			Canvas.SetTop(this.mOnboardingControl, top);
		}

		// Token: 0x04000834 RID: 2100
		private int mCurrentTapElementDisplayRow;

		// Token: 0x04000835 RID: 2101
		private int mCurrentTapElementDisplayCol;

		// Token: 0x04000836 RID: 2102
		private int mTapYMargin = 5;

		// Token: 0x04000837 RID: 2103
		private int mTapXMargin = 5;

		// Token: 0x04000838 RID: 2104
		private int mMaxElementPerRow = 10;

		// Token: 0x04000839 RID: 2105
		internal bool mIsShowWindow = true;

		// Token: 0x0400083A RID: 2106
		private bool isNewElementAdded;

		// Token: 0x0400083B RID: 2107
		private int mSidebarWidth = 260;

		// Token: 0x0400083D RID: 2109
		internal AdvancedGameControlWindow SidebarWindow;

		// Token: 0x0400083E RID: 2110
		private Point startPoint = new Point(-1.0, -1.0);

		// Token: 0x0400083F RID: 2111
		private int zIndex;

		// Token: 0x04000840 RID: 2112
		internal CanvasElement mCanvasElement;

		// Token: 0x04000841 RID: 2113
		internal double mParentWindowHeight;

		// Token: 0x04000842 RID: 2114
		internal double mParentWindowWidth;

		// Token: 0x04000843 RID: 2115
		internal double mParentWindowTop;

		// Token: 0x04000844 RID: 2116
		internal double mParentWindowLeft;

		// Token: 0x04000845 RID: 2117
		internal Dictionary<IMAction, CanvasElement> dictCanvasElement = new Dictionary<IMAction, CanvasElement>();

		// Token: 0x04000846 RID: 2118
		internal static bool IsDirty;

		// Token: 0x04000847 RID: 2119
		internal static bool sWasMaximized;

		// Token: 0x04000848 RID: 2120
		internal bool mIsExtraSettingsPopupOpened;

		// Token: 0x04000849 RID: 2121
		private int mOldControlSchemeHashCode;

		// Token: 0x0400084A RID: 2122
		private bool mIsInOverlayMode;

		// Token: 0x0400084B RID: 2123
		internal bool mIsClosing;

		// Token: 0x0400084C RID: 2124
		internal double SidebarWindowLeft = -1.0;

		// Token: 0x0400084D RID: 2125
		internal double SidebarWindowTop = -1.0;

		// Token: 0x0400084E RID: 2126
		internal double CanvasWindowLeft = -1.0;

		// Token: 0x0400084F RID: 2127
		internal double CanvasWindowTop = -1.0;

		// Token: 0x04000850 RID: 2128
		private Point mMousePointForNewTap;

		// Token: 0x04000851 RID: 2129
		private IntPtr Handle;
	}
}
