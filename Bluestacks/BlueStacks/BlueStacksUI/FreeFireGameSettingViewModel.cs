using System;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x02000055 RID: 85
	public class FreeFireGameSettingViewModel : OtherAppGameSetting
	{
		// Token: 0x1700019D RID: 413
		// (get) Token: 0x06000462 RID: 1122 RVA: 0x00004DC8 File Offset: 0x00002FC8
		// (set) Token: 0x06000463 RID: 1123 RVA: 0x00004DD0 File Offset: 0x00002FD0
		public bool OptimizeInGameSetting
		{
			get
			{
				return this.mOptimizeInGameSetting;
			}
			set
			{
				base.SetProperty<bool>(ref this.mOptimizeInGameSetting, value, null);
			}
		}

		// Token: 0x06000464 RID: 1124 RVA: 0x00004DE1 File Offset: 0x00002FE1
		public FreeFireGameSettingViewModel(MainWindow parentWindow, string appName, string packageName)
			: base(parentWindow, appName, packageName)
		{
			this.mParentWindow = parentWindow;
		}

		// Token: 0x06000465 RID: 1125 RVA: 0x00004DF3 File Offset: 0x00002FF3
		public override void Init()
		{
			base.Init();
			this.OptimizeInGameSetting = this.mParentWindow.EngineInstanceRegistry.IsFreeFireInGameSettingsCustomized;
		}

		// Token: 0x06000466 RID: 1126 RVA: 0x00004E11 File Offset: 0x00003011
		public override void LockOriginal()
		{
			base.LockOriginal();
			this.mOldOptimizeInGameSetting = this.OptimizeInGameSetting;
		}

		// Token: 0x06000467 RID: 1127 RVA: 0x00004E25 File Offset: 0x00003025
		public override bool HasChanged()
		{
			return base.HasChanged() || this.OptimizeInGameSetting != this.mOldOptimizeInGameSetting;
		}

		// Token: 0x06000468 RID: 1128 RVA: 0x0001BF64 File Offset: 0x0001A164
		public override bool Save(bool restartReq)
		{
			restartReq = base.Save(restartReq);
			if (this.OptimizeInGameSetting != this.mOldOptimizeInGameSetting)
			{
				this.mParentWindow.EngineInstanceRegistry.IsFreeFireInGameSettingsCustomized = this.OptimizeInGameSetting;
				GameSettingViewModel.SendGameSettingsEnabledToGuest(this.mParentWindow, this.OptimizeInGameSetting);
				GameSettingViewModel.SendGameSettingsStat(this.OptimizeInGameSetting ? "freefire_optimizegame_enabled" : "freefire_optimizegame_disabled");
			}
			return restartReq;
		}

		// Token: 0x0400026C RID: 620
		private readonly MainWindow mParentWindow;

		// Token: 0x0400026D RID: 621
		private bool mOldOptimizeInGameSetting;

		// Token: 0x0400026E RID: 622
		private bool mOptimizeInGameSetting;
	}
}
