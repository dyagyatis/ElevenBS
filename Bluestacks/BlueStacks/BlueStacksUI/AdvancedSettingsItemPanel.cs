using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Timers;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Effects;
using BlueStacks.Common;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x02000155 RID: 341
	public partial class AdvancedSettingsItemPanel : UserControl
	{
		// Token: 0x17000283 RID: 643
		// (get) Token: 0x06000DE4 RID: 3556 RVA: 0x0000A87E File Offset: 0x00008A7E
		// (set) Token: 0x06000DE5 RID: 3557 RVA: 0x0000A886 File Offset: 0x00008A86
		public EventHandler Tap
		{
			get
			{
				return this.mTap;
			}
			set
			{
				this.mTap = value;
			}
		}

		// Token: 0x17000284 RID: 644
		// (get) Token: 0x06000DE6 RID: 3558 RVA: 0x0000A88F File Offset: 0x00008A8F
		// (set) Token: 0x06000DE7 RID: 3559 RVA: 0x0000A897 File Offset: 0x00008A97
		public EventHandler MouseDragStart
		{
			get
			{
				return this.mMouseDragStart;
			}
			set
			{
				this.mMouseDragStart = value;
			}
		}

		// Token: 0x17000285 RID: 645
		// (get) Token: 0x06000DE8 RID: 3560 RVA: 0x0000A8A0 File Offset: 0x00008AA0
		// (set) Token: 0x06000DE9 RID: 3561 RVA: 0x00054300 File Offset: 0x00052500
		public KeyActionType ActionType
		{
			get
			{
				return this.mActionType;
			}
			set
			{
				this.mActionType = value;
				this.mImage.ImageName = this.mActionType.ToString() + "_sidebar";
				BlueStacksUIBinding.Bind(this.mActionHeader, Constants.ImapLocaleStringsConstant + this.mActionType.ToString() + "_Header_Edit_UI", "");
			}
		}

		// Token: 0x06000DEA RID: 3562 RVA: 0x0000A8A8 File Offset: 0x00008AA8
		public AdvancedSettingsItemPanel()
		{
			this.InitializeComponent();
		}

		// Token: 0x06000DEB RID: 3563 RVA: 0x0005436C File Offset: 0x0005256C
		private void Image_MouseEnter(object sender, MouseEventArgs e)
		{
			base.Cursor = Cursors.Hand;
			this.mDragImage.Visibility = Visibility.Visible;
			BlueStacksUIBinding.BindColor(this.mBorder, Control.BorderBrushProperty, "AdvancedGameControlHeaderBackgroundColor");
			this.mBorder.Effect = new DropShadowEffect
			{
				Direction = 270.0,
				ShadowDepth = 3.0,
				BlurRadius = 12.0,
				Opacity = 0.75,
				Color = ((SolidColorBrush)this.mBorder.Background).Color
			};
		}

		// Token: 0x06000DEC RID: 3564 RVA: 0x0005440C File Offset: 0x0005260C
		private void Image_MouseLeave(object sender, MouseEventArgs e)
		{
			if (KMManager.sDragCanvasElement == null)
			{
				base.Cursor = Cursors.Arrow;
			}
			this.mDragImage.Visibility = Visibility.Hidden;
			BlueStacksUIBinding.BindColor(this.mBorder, Control.BorderBrushProperty, "AdvancedSettingsItemPanelBorder");
			this.mBorder.Effect = null;
		}

		// Token: 0x06000DED RID: 3565 RVA: 0x0000A8B6 File Offset: 0x00008AB6
		private void Image_PreviewMouseDown(object sender, MouseButtonEventArgs e)
		{
			this.mousePressedPosition = new Point?(e.GetPosition(this));
		}

		// Token: 0x06000DEE RID: 3566 RVA: 0x00054458 File Offset: 0x00052658
		private void Image_PreviewMouseUp(object sender, MouseButtonEventArgs e)
		{
			this.mouseReleasedPosition = new Point?(e.GetPosition(this));
			if (this.mousePressedPosition.Equals(this.mouseReleasedPosition))
			{
				EventHandler tap = this.Tap;
				if (tap != null)
				{
					tap(this, null);
				}
			}
			else
			{
				KMManager.ClearElement();
			}
			this.ReatchedMouseMove();
		}

		// Token: 0x06000DEF RID: 3567 RVA: 0x0000A8CA File Offset: 0x00008ACA
		private void OnTimedElapsed(object sender, ElapsedEventArgs e)
		{
			if (!this.mousePressedPosition.Equals(this.mouseReleasedPosition))
			{
				base.Dispatcher.Invoke(new Action(delegate
				{
					EventHandler mouseDragStart = this.MouseDragStart;
					if (mouseDragStart == null)
					{
						return;
					}
					mouseDragStart(this, null);
				}), new object[0]);
			}
		}

		// Token: 0x06000DF0 RID: 3568 RVA: 0x000544B8 File Offset: 0x000526B8
		private void Image_MouseMove(object sender, MouseEventArgs e)
		{
			if (this.mousePressedPosition != null && !this.mousePressedPosition.Equals(this.mouseReleasedPosition))
			{
				base.MouseMove -= this.Image_MouseMove;
				EventHandler mouseDragStart = this.MouseDragStart;
				if (mouseDragStart == null)
				{
					return;
				}
				mouseDragStart(this, null);
			}
		}

		// Token: 0x06000DF1 RID: 3569 RVA: 0x0000A908 File Offset: 0x00008B08
		public void ReatchedMouseMove()
		{
			this.mousePressedPosition = null;
			base.MouseMove -= this.Image_MouseMove;
			base.MouseMove += this.Image_MouseMove;
		}

		// Token: 0x040008E1 RID: 2273
		private EventHandler mTap;

		// Token: 0x040008E2 RID: 2274
		private EventHandler mMouseDragStart;

		// Token: 0x040008E3 RID: 2275
		private KeyActionType mActionType;

		// Token: 0x040008E4 RID: 2276
		private Point? mousePressedPosition;

		// Token: 0x040008E5 RID: 2277
		private Point? mouseReleasedPosition;
	}
}
