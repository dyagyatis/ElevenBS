using System;
using BlueStacks.Common;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x02000057 RID: 87
	public class PubgGameSettingViewModel : OtherAppGameSetting
	{
		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x06000472 RID: 1138 RVA: 0x00004ECA File Offset: 0x000030CA
		// (set) Token: 0x06000473 RID: 1139 RVA: 0x00004ED2 File Offset: 0x000030D2
		public InGameResolution InGameResolution
		{
			get
			{
				return this.mInGameResolution;
			}
			set
			{
				base.SetProperty<InGameResolution>(ref this.mInGameResolution, value, null);
			}
		}

		// Token: 0x170001A1 RID: 417
		// (get) Token: 0x06000474 RID: 1140 RVA: 0x00004EE3 File Offset: 0x000030E3
		// (set) Token: 0x06000475 RID: 1141 RVA: 0x00004EEB File Offset: 0x000030EB
		public GraphicsQuality GraphicsQuality
		{
			get
			{
				return this.mGraphicsQuality;
			}
			set
			{
				base.SetProperty<GraphicsQuality>(ref this.mGraphicsQuality, value, null);
			}
		}

		// Token: 0x06000476 RID: 1142 RVA: 0x00004E74 File Offset: 0x00003074
		public PubgGameSettingViewModel(MainWindow parentWindow, string appName, string packageName)
			: base(parentWindow, appName, packageName)
		{
		}

		// Token: 0x06000477 RID: 1143 RVA: 0x0001C3D8 File Offset: 0x0001A5D8
		public override void Init()
		{
			base.Init();
			if (string.IsNullOrEmpty(RegistryManager.Instance.Guest[base.ParentWindow.mVmName].GamingResolutionPubg) || string.Equals(RegistryManager.Instance.Guest[base.ParentWindow.mVmName].GamingResolutionPubg, "1", StringComparison.InvariantCultureIgnoreCase))
			{
				this.InGameResolution = InGameResolution.HD_720p;
			}
			else if (string.Equals(RegistryManager.Instance.Guest[base.ParentWindow.mVmName].GamingResolutionPubg, "1.5", StringComparison.InvariantCultureIgnoreCase))
			{
				this.InGameResolution = InGameResolution.FHD_1080p;
			}
			else if (string.Equals(RegistryManager.Instance.Guest[base.ParentWindow.mVmName].GamingResolutionPubg, "2", StringComparison.InvariantCultureIgnoreCase))
			{
				this.InGameResolution = InGameResolution.QHD_1440p;
			}
			if (string.IsNullOrEmpty(RegistryManager.Instance.Guest[base.ParentWindow.mVmName].DisplayQualityPubg) || string.Equals(RegistryManager.Instance.Guest[base.ParentWindow.mVmName].DisplayQualityPubg, "-1", StringComparison.InvariantCultureIgnoreCase))
			{
				this.GraphicsQuality = GraphicsQuality.Auto;
				return;
			}
			if (string.Equals(RegistryManager.Instance.Guest[base.ParentWindow.mVmName].DisplayQualityPubg, "0", StringComparison.InvariantCultureIgnoreCase))
			{
				this.GraphicsQuality = GraphicsQuality.Smooth;
				return;
			}
			if (string.Equals(RegistryManager.Instance.Guest[base.ParentWindow.mVmName].DisplayQualityPubg, "1", StringComparison.InvariantCultureIgnoreCase))
			{
				this.GraphicsQuality = GraphicsQuality.Balanced;
				return;
			}
			if (string.Equals(RegistryManager.Instance.Guest[base.ParentWindow.mVmName].DisplayQualityPubg, "2", StringComparison.InvariantCultureIgnoreCase))
			{
				this.GraphicsQuality = GraphicsQuality.HD;
			}
		}

		// Token: 0x06000478 RID: 1144 RVA: 0x00004EFC File Offset: 0x000030FC
		public override void LockOriginal()
		{
			base.LockOriginal();
			this.mOldInGameResolution = this.InGameResolution;
			this.mOldGraphicsQuality = this.GraphicsQuality;
		}

		// Token: 0x06000479 RID: 1145 RVA: 0x00004F1C File Offset: 0x0000311C
		public override bool HasChanged()
		{
			return base.HasChanged() || this.InGameResolution != this.mOldInGameResolution || this.GraphicsQuality != this.mOldGraphicsQuality;
		}

		// Token: 0x0600047A RID: 1146 RVA: 0x0001C5A4 File Offset: 0x0001A7A4
		public override bool Save(bool restartReq)
		{
			restartReq = base.Save(restartReq);
			if (this.InGameResolution != this.mOldInGameResolution)
			{
				restartReq = true;
				switch (this.InGameResolution)
				{
				case InGameResolution.HD_720p:
					RegistryManager.Instance.Guest[base.ParentWindow.mVmName].GamingResolutionPubg = "1";
					GameSettingViewModel.SendGameSettingsStat("pubg_res_720");
					break;
				case InGameResolution.FHD_1080p:
					RegistryManager.Instance.Guest[base.ParentWindow.mVmName].GamingResolutionPubg = "1.5";
					GameSettingViewModel.SendGameSettingsStat("pubg_res_1080");
					break;
				case InGameResolution.QHD_1440p:
					RegistryManager.Instance.Guest[base.ParentWindow.mVmName].GamingResolutionPubg = "2";
					GameSettingViewModel.SendGameSettingsStat("pubg_res_1440");
					break;
				}
			}
			if (this.GraphicsQuality != this.mOldGraphicsQuality)
			{
				restartReq = true;
				switch (this.GraphicsQuality)
				{
				case GraphicsQuality.Auto:
					RegistryManager.Instance.Guest[base.ParentWindow.mVmName].DisplayQualityPubg = "-1";
					GameSettingViewModel.SendGameSettingsStat("pubg_gfx_auto");
					break;
				case GraphicsQuality.Smooth:
					RegistryManager.Instance.Guest[base.ParentWindow.mVmName].DisplayQualityPubg = "0";
					GameSettingViewModel.SendGameSettingsStat("pubg_gfx_smooth");
					break;
				case GraphicsQuality.Balanced:
					RegistryManager.Instance.Guest[base.ParentWindow.mVmName].DisplayQualityPubg = "1";
					GameSettingViewModel.SendGameSettingsStat("pubg_gfx_balanced");
					break;
				case GraphicsQuality.HD:
					RegistryManager.Instance.Guest[base.ParentWindow.mVmName].DisplayQualityPubg = "2";
					GameSettingViewModel.SendGameSettingsStat("pubg_gfx_hd");
					break;
				}
			}
			return restartReq;
		}

		// Token: 0x04000273 RID: 627
		private InGameResolution mOldInGameResolution;

		// Token: 0x04000274 RID: 628
		private GraphicsQuality mOldGraphicsQuality;

		// Token: 0x04000275 RID: 629
		private InGameResolution mInGameResolution;

		// Token: 0x04000276 RID: 630
		private GraphicsQuality mGraphicsQuality;
	}
}
