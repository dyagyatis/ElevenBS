using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using BlueStacks.Common;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x0200011A RID: 282
	public partial class DeviceProfileControl : UserControl
	{
		// Token: 0x06000B97 RID: 2967 RVA: 0x000408A4 File Offset: 0x0003EAA4
		public DeviceProfileControl(MainWindow window)
		{
			this.InitializeComponent();
			this.ParentWindow = window;
			this.Init();
		}

		// Token: 0x06000B98 RID: 2968 RVA: 0x000408F8 File Offset: 0x0003EAF8
		public void Init()
		{
			base.Visibility = Visibility.Hidden;
			base.IsVisibleChanged += this.DeviceProfileControl_IsVisibleChanged;
			this.mManufacturerTextBox.TextChanged += this.MManufacturerTextBox_TextChanged;
			this.mModelNumberTextBox.TextChanged += this.MManufacturerTextBox_TextChanged;
			this.mBrandTextBox.TextChanged += this.MManufacturerTextBox_TextChanged;
			if (PromotionObject.Instance.IsRootAccessEnabled || FeatureManager.Instance.IsCustomUIForNCSoft)
			{
				this.mRootAccessGrid.Visibility = Visibility.Visible;
				MainWindow parentWindow = this.ParentWindow;
				this.mCurrentRootAccessStatus = DeviceProfileControl.GetRootAccessStatusFromAndroid((parentWindow != null) ? parentWindow.mVmName : null);
				this.mEnableRootAccessCheckBox.IsChecked = new bool?(this.mCurrentRootAccessStatus);
			}
			this.mScrollBar.ScrollChanged += BluestacksUIColor.ScrollBarScrollChanged;
			this.mGettingProfilesFromCloud = false;
		}

		// Token: 0x06000B99 RID: 2969 RVA: 0x000409D8 File Offset: 0x0003EBD8
		private static bool GetRootAccessStatusFromAndroid(string vmname)
		{
			bool flag;
			try
			{
				Dictionary<string, string> dictionary = new Dictionary<string, string> { { "d", "bst.config.bindmount" } };
				JObject jobject = JObject.Parse(HTTPUtils.SendRequestToGuest("getprop", dictionary, vmname, 0, null, false, 1, 0, "bgp64"));
				if (string.Equals(jobject["result"].ToString(), "ok", StringComparison.InvariantCulture))
				{
					if (string.Equals(jobject["value"].ToString(), "1", StringComparison.InvariantCulture))
					{
						flag = true;
					}
					else
					{
						flag = false;
					}
				}
				else
				{
					flag = false;
				}
			}
			catch (Exception ex)
			{
				Logger.Error("Exception in Getting root status from android: " + ex.ToString());
				flag = false;
			}
			return flag;
		}

		// Token: 0x06000B9A RID: 2970 RVA: 0x00040A88 File Offset: 0x0003EC88
		private void ChangeLoadingGridVisibility(bool state)
		{
			base.Dispatcher.Invoke(new Action(delegate
			{
				if (state)
				{
					this.mProfileLoader.Visibility = Visibility.Visible;
					this.mNoInternetWarning.Visibility = Visibility.Collapsed;
					this.mChildGrid.Visibility = Visibility.Collapsed;
					this.mMobileOperatorGrid.Visibility = Visibility.Collapsed;
					this.mTryAgainBtnGrid.Visibility = Visibility.Collapsed;
					return;
				}
				this.mProfileLoader.Visibility = Visibility.Collapsed;
				this.mNoInternetWarning.Visibility = Visibility.Collapsed;
				this.mChildGrid.Visibility = Visibility.Visible;
				if (RegistryManager.Instance.IsCacodeValid)
				{
					this.mMobileOperatorGrid.Visibility = Visibility.Visible;
				}
				this.mTryAgainBtnGrid.Visibility = Visibility.Collapsed;
			}), new object[0]);
		}

		// Token: 0x06000B9B RID: 2971 RVA: 0x00040AC8 File Offset: 0x0003ECC8
		private void ChangeNoInternetGridVisibility(bool state)
		{
			base.Dispatcher.Invoke(new Action(delegate
			{
				if (state)
				{
					this.mProfileLoader.Visibility = Visibility.Collapsed;
					this.mNoInternetWarning.Visibility = Visibility.Visible;
					this.mChildGrid.Visibility = Visibility.Collapsed;
					this.mMobileOperatorGrid.Visibility = Visibility.Collapsed;
					this.mTryAgainBtnGrid.Visibility = Visibility.Visible;
					return;
				}
				this.mProfileLoader.Visibility = Visibility.Visible;
				this.mNoInternetWarning.Visibility = Visibility.Collapsed;
				this.mChildGrid.Visibility = Visibility.Collapsed;
				this.mMobileOperatorGrid.Visibility = Visibility.Collapsed;
				this.mTryAgainBtnGrid.Visibility = Visibility.Collapsed;
			}), new object[0]);
		}

		// Token: 0x06000B9C RID: 2972 RVA: 0x00040B08 File Offset: 0x0003ED08
		private void DeviceProfileControl_IsVisibleChanged(object _1, DependencyPropertyChangedEventArgs _2)
		{
			if (base.IsVisible)
			{
				if (!this.mGettingProfilesFromCloud)
				{
					this.mGettingProfilesFromCloud = true;
					this.ChangeLoadingGridVisibility(true);
					this.ChangeNoInternetGridVisibility(false);
					this.GetPreDefinedProfilesFromCloud();
					return;
				}
			}
			else
			{
				this.mSaveChangesBtn.IsEnabled = false;
				this.mEnableRootAccessCheckBox.IsChecked = new bool?(this.mCurrentRootAccessStatus);
			}
		}

		// Token: 0x06000B9D RID: 2973 RVA: 0x00040B64 File Offset: 0x0003ED64
		private void SetUIAccordingToCurrentDeviceProfile()
		{
			this.mPredefinedProfilesComboBox.SelectionChanged -= this.mPredefinedProfilesComboBox_SelectionChanged;
			this.mMobileOperatorsCombobox.SelectionChanged -= this.MobileOperatorsCombobox_SelectionChanged;
			if (this.mCurrentDeviceProfileObject == null)
			{
				this.mPredefinedProfilesComboBox.Visibility = Visibility.Visible;
				this.mCustomProfileGrid.Visibility = Visibility.Collapsed;
			}
			else
			{
				JToken jtoken = this.mCurrentDeviceProfileObject["pcode"];
				if (string.Equals((jtoken != null) ? jtoken.ToString() : null, "custom", StringComparison.InvariantCulture))
				{
					this.mPredefinedProfilesComboBox.Visibility = Visibility.Collapsed;
					this.mCustomProfileGrid.Visibility = Visibility.Visible;
					this.mModelNumberTextBox.Text = this.mCurrentDeviceProfileObject["model"].ToString();
					this.mBrandTextBox.Text = this.mCurrentDeviceProfileObject["brand"].ToString();
					this.mManufacturerTextBox.Text = this.mCurrentDeviceProfileObject["manufacturer"].ToString();
					this.mCustomProfile.IsChecked = new bool?(true);
					this.mPredefinedProfilesComboBox.SelectedItem = null;
				}
				else
				{
					this.mPredefinedProfilesComboBox.Visibility = Visibility.Visible;
					this.mCustomProfileGrid.Visibility = Visibility.Collapsed;
					Dictionary<string, ComboBoxItem> dictionary = this.mDeviceProfileComboBoxItems;
					JToken jtoken2 = this.mCurrentDeviceProfileObject["pcode"];
					if (dictionary.ContainsKey((jtoken2 != null) ? jtoken2.ToString() : null))
					{
						this.mPredefinedProfilesComboBox.SelectedItem = this.mDeviceProfileComboBoxItems[this.mCurrentDeviceProfileObject["pcode"].ToString()];
					}
					this.mChooseProfile.IsChecked = new bool?(true);
					this.mModelNumberTextBox.Text = string.Empty;
					this.mBrandTextBox.Text = string.Empty;
					this.mManufacturerTextBox.Text = string.Empty;
				}
				Dictionary<string, ComboBoxItem> dictionary2 = this.mMobileOperatorComboboxItems;
				JToken jtoken3 = this.mCurrentDeviceProfileObject["caSelector"];
				if (dictionary2.ContainsKey((jtoken3 != null) ? jtoken3.ToString() : null))
				{
					this.mMobileOperatorsCombobox.SelectedItem = this.mMobileOperatorComboboxItems[this.mCurrentDeviceProfileObject["caSelector"].ToString()];
				}
			}
			this.mMobileOperatorsCombobox.SelectionChanged += this.MobileOperatorsCombobox_SelectionChanged;
			this.mPredefinedProfilesComboBox.SelectionChanged += this.mPredefinedProfilesComboBox_SelectionChanged;
			this.ChangeLoadingGridVisibility(false);
		}

		// Token: 0x06000B9E RID: 2974 RVA: 0x00009612 File Offset: 0x00007812
		private void GetPreDefinedProfilesFromCloud()
		{
			new Thread((ThreadStart)delegate
			{
				try
				{
					this.GetCurrentDeviceProfileFromAndroid(this.ParentWindow.mVmName);
					if (this.mPreDefinedProfilesList.Count == 0 || this.mMobileOperatorsList.Count == 0)
					{
						string text = string.Format(CultureInfo.InvariantCulture, "{0}/{1}/{2}", new object[]
						{
							RegistryManager.Instance.Host,
							"bs4",
							"get_device_profile_list"
						});
						Dictionary<string, string> commonPOSTData = WebHelper.GetCommonPOSTData();
						commonPOSTData.Add("ca_code", Utils.GetValueInBootParams("caCode", this.ParentWindow.mVmName, "", "bgp64"));
						JObject jobject = JObject.Parse(BstHttpClient.Post(text, commonPOSTData, null, false, this.ParentWindow.mVmName, 0, 1, 0, false, "bgp64"));
						if (jobject != null && (bool)jobject["success"])
						{
							if (!JsonExtensions.IsNullOrEmptyBrackets(jobject["device_profile_list"].ToString()))
							{
								foreach (JObject jobject2 in jobject["device_profile_list"].ToArray<JToken>())
								{
									this.mPreDefinedProfilesList[jobject2["pcode"].ToString()] = jobject2["display_name"].ToString();
								}
							}
							if (jobject.ContainsKey("ca_selector_list") && !JsonExtensions.IsNullOrEmptyBrackets(jobject["ca_selector_list"].ToString()))
							{
								foreach (JObject jobject3 in jobject["ca_selector_list"].ToArray<JToken>())
								{
									this.mMobileOperatorsList[jobject3["ca_selector"].ToString()] = jobject3["display_name"].ToString();
								}
							}
							this.AddPreDefinedProfilesinComboBox();
						}
					}
					else
					{
						this.AddPreDefinedProfilesinComboBox();
					}
				}
				catch (Exception ex)
				{
					Logger.Error("Error while getting device profile from cloud : " + ex.ToString());
					this.ChangeNoInternetGridVisibility(true);
				}
			})
			{
				IsBackground = true
			}.Start();
		}

		// Token: 0x06000B9F RID: 2975 RVA: 0x00009631 File Offset: 0x00007831
		internal void GetCurrentDeviceProfileFromAndroid(string vmName)
		{
			if (string.Equals(VmCmdHandler.SendRequest("currentdeviceprofile", null, vmName, out this.mCurrentDeviceProfileObject), "ok", StringComparison.InvariantCulture))
			{
				this.mCurrentDeviceProfileObject.Remove("result");
			}
		}

		// Token: 0x06000BA0 RID: 2976 RVA: 0x00009663 File Offset: 0x00007863
		private void AddPreDefinedProfilesinComboBox()
		{
			base.Dispatcher.Invoke(new Action(delegate
			{
				foreach (string text in this.mPreDefinedProfilesList.Keys)
				{
					ComboBoxItem comboBoxItem = new ComboBoxItem
					{
						Content = this.mPreDefinedProfilesList[text]
					};
					this.mPredefinedProfilesComboBox.Items.Add(comboBoxItem);
					if (this.mDeviceProfileComboBoxItems.ContainsKey(text))
					{
						this.mDeviceProfileComboBoxItems[text] = comboBoxItem;
					}
					else
					{
						this.mDeviceProfileComboBoxItems.Add(text, comboBoxItem);
					}
				}
				foreach (string text2 in this.mMobileOperatorsList.Keys)
				{
					ComboBoxItem comboBoxItem2 = new ComboBoxItem
					{
						Content = this.mMobileOperatorsList[text2]
					};
					this.mMobileOperatorsCombobox.Items.Add(comboBoxItem2);
					this.mMobileOperatorComboboxItems[text2] = comboBoxItem2;
				}
				this.SetUIAccordingToCurrentDeviceProfile();
			}), new object[0]);
		}

		// Token: 0x06000BA1 RID: 2977 RVA: 0x00040DC0 File Offset: 0x0003EFC0
		private void Profile_Checked(object sender, RoutedEventArgs e)
		{
			if (this.mChooseProfile.IsChecked.Value)
			{
				this.mPredefinedProfilesComboBox.Visibility = Visibility.Visible;
				this.mCustomProfileGrid.Visibility = Visibility.Collapsed;
				JToken jtoken = this.mCurrentDeviceProfileObject["pcode"];
				this.mIsProfileChanged = string.Equals((jtoken != null) ? jtoken.ToString() : null, "custom", StringComparison.InvariantCulture);
				return;
			}
			if (this.mCustomProfile.IsChecked.Value)
			{
				this.mPredefinedProfilesComboBox.Visibility = Visibility.Collapsed;
				this.mCustomProfileGrid.Visibility = Visibility.Visible;
				JToken jtoken2 = this.mCurrentDeviceProfileObject["pcode"];
				this.mIsProfileChanged = !string.Equals((jtoken2 != null) ? jtoken2.ToString() : null, "custom", StringComparison.InvariantCulture);
			}
		}

		// Token: 0x06000BA2 RID: 2978 RVA: 0x00040E90 File Offset: 0x0003F090
		private void mPredefinedProfilesComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			string text;
			JObject changedDeviceProfileObject = this.GetChangedDeviceProfileObject(out text);
			UIElement uielement = this.mSaveChangesBtn;
			bool flag2;
			if (JToken.DeepEquals(this.mCurrentDeviceProfileObject, changedDeviceProfileObject))
			{
				bool? isChecked = this.mEnableRootAccessCheckBox.IsChecked;
				bool flag = this.mCurrentRootAccessStatus;
				flag2 = !((isChecked.GetValueOrDefault() == flag) & (isChecked != null));
			}
			else
			{
				flag2 = true;
			}
			uielement.IsEnabled = flag2;
		}

		// Token: 0x06000BA3 RID: 2979 RVA: 0x00040E90 File Offset: 0x0003F090
		private void MManufacturerTextBox_TextChanged(object sender, TextChangedEventArgs e)
		{
			string text;
			JObject changedDeviceProfileObject = this.GetChangedDeviceProfileObject(out text);
			UIElement uielement = this.mSaveChangesBtn;
			bool flag2;
			if (JToken.DeepEquals(this.mCurrentDeviceProfileObject, changedDeviceProfileObject))
			{
				bool? isChecked = this.mEnableRootAccessCheckBox.IsChecked;
				bool flag = this.mCurrentRootAccessStatus;
				flag2 = !((isChecked.GetValueOrDefault() == flag) & (isChecked != null));
			}
			else
			{
				flag2 = true;
			}
			uielement.IsEnabled = flag2;
		}

		// Token: 0x06000BA4 RID: 2980 RVA: 0x00040EEC File Offset: 0x0003F0EC
		private JObject GetChangedDeviceProfileObject(out string jsonString)
		{
			jsonString = "{";
			JObject jobject = new JObject();
			string text = this.mCurrentDeviceProfileObject["pcode"].ToString();
			string text2 = this.mCurrentDeviceProfileObject["caSelector"].ToString();
			if (this.mChooseProfile.IsChecked.Value)
			{
				if (this.mPredefinedProfilesComboBox.SelectedItem != null)
				{
					string selectedDeviceProfile = (this.mPredefinedProfilesComboBox.SelectedItem as ComboBoxItem).Content.ToString();
					text = this.mPreDefinedProfilesList.FirstOrDefault((KeyValuePair<string, string> x) => x.Value == selectedDeviceProfile).Key;
				}
				jsonString += string.Format(CultureInfo.InvariantCulture, "\"createcustomprofile\":\"{0}\",", new object[] { "false" });
				jsonString += string.Format(CultureInfo.InvariantCulture, "\"pcode\":\"{0}\",", new object[] { text });
				jobject["pcode"] = text;
			}
			else
			{
				jsonString += string.Format(CultureInfo.InvariantCulture, "\"createcustomprofile\":\"{0}\",", new object[] { "true" });
				jsonString += string.Format(CultureInfo.InvariantCulture, "\"model\":\"{0}\",", new object[] { this.mModelNumberTextBox.Text });
				jsonString += string.Format(CultureInfo.InvariantCulture, "\"brand\":\"{0}\",", new object[] { this.mBrandTextBox.Text });
				jsonString += string.Format(CultureInfo.InvariantCulture, "\"manufacturer\":\"{0}\",", new object[] { this.mManufacturerTextBox.Text });
				jobject["pcode"] = "custom";
				jobject["model"] = this.mModelNumberTextBox.Text;
				jobject["brand"] = this.mBrandTextBox.Text;
				jobject["manufacturer"] = this.mManufacturerTextBox.Text;
			}
			if (this.mMobileOperatorsCombobox.SelectedItem != null)
			{
				string selectedMobileOperator = (this.mMobileOperatorsCombobox.SelectedItem as ComboBoxItem).Content.ToString();
				if (!string.IsNullOrEmpty(selectedMobileOperator))
				{
					text2 = this.mMobileOperatorsList.FirstOrDefault((KeyValuePair<string, string> x) => x.Value == selectedMobileOperator).Key;
				}
			}
			jsonString += string.Format(CultureInfo.InvariantCulture, "\"caSelector\":\"{0}\"", new object[] { text2 });
			jsonString += "}";
			jobject.Add("caSelector", text2);
			return jobject;
		}

		// Token: 0x06000BA5 RID: 2981 RVA: 0x000411B8 File Offset: 0x0003F3B8
		private void SaveChangesBtn_Click(object sender, RoutedEventArgs e)
		{
			this.mSaveChangesBtn.IsEnabled = false;
			this.mIsProfileChanged = false;
			string text;
			JObject changedDeviceProfileObject = this.GetChangedDeviceProfileObject(out text);
			this.SendDeviceProfileChangeToGuest(text, changedDeviceProfileObject);
			bool? isChecked = this.mEnableRootAccessCheckBox.IsChecked;
			bool flag = this.mCurrentRootAccessStatus;
			if (!((isChecked.GetValueOrDefault() == flag) & (isChecked != null)))
			{
				string res = null;
				new Thread((ThreadStart)delegate
				{
					try
					{
						if (!this.mCurrentRootAccessStatus)
						{
							res = HTTPUtils.SendRequestToGuest("bindmount", null, this.ParentWindow.mVmName, 0, null, false, 1, 0, "bgp64");
						}
						else
						{
							res = HTTPUtils.SendRequestToGuest("unbindmount", null, this.ParentWindow.mVmName, 0, null, false, 1, 0, "bgp64");
						}
						if (string.Equals(JObject.Parse(res)["result"].ToString(), "ok", StringComparison.InvariantCulture))
						{
							this.AddToastPopup(LocaleStrings.GetLocalizedString("STRING_CHANGES_SAVED", ""));
							this.mCurrentRootAccessStatus = !this.mCurrentRootAccessStatus;
							this.SendStatsOfRootAccessStatusAsync("success", this.mCurrentRootAccessStatus);
							if (SecurityMetrics.SecurityMetricsInstanceList.ContainsKey(this.ParentWindow.mVmName) && this.mCurrentRootAccessStatus)
							{
								SecurityMetrics.SecurityMetricsInstanceList[this.ParentWindow.mVmName].AddSecurityBreach(SecurityBreach.DEVICE_ROOTED, string.Empty);
							}
						}
						else
						{
							this.AddToastPopup(LocaleStrings.GetLocalizedString("STRING_ROOT_ACCESS_FAILURE", ""));
							this.Dispatcher.Invoke(new Action(delegate
							{
								this.mEnableRootAccessCheckBox.IsChecked = new bool?(this.mCurrentRootAccessStatus);
							}), new object[0]);
							this.SendStatsOfRootAccessStatusAsync("failed", this.mCurrentRootAccessStatus);
						}
						ClientStats.SendMiscellaneousStatsAsync("Setting-save", RegistryManager.Instance.UserGuid, RegistryManager.Instance.ClientVersion, "Advanced-Settings", "", null, this.ParentWindow.mVmName, null, null);
					}
					catch (Exception ex)
					{
						Logger.Error("Exception in sending mount unmount request to Android: " + ex.ToString());
					}
				})
				{
					IsBackground = true
				}.Start();
			}
		}

		// Token: 0x06000BA6 RID: 2982 RVA: 0x00041240 File Offset: 0x0003F440
		private void AddToastPopup(string message)
		{
			base.Dispatcher.Invoke(new Action(delegate
			{
				if (this.mToastPopup == null)
				{
					this.mToastPopup = new CustomToastPopupControl(this);
				}
				Thickness thickness = new Thickness(0.0, 0.0, 0.0, 50.0);
				this.mToastPopup.Init(this, message, null, null, HorizontalAlignment.Center, VerticalAlignment.Bottom, new Thickness?(thickness), 12, null, null);
				this.mToastPopup.ShowPopup(1.3);
			}), new object[0]);
		}

		// Token: 0x06000BA7 RID: 2983 RVA: 0x00041280 File Offset: 0x0003F480
		private static void SendStatsOfDeviceProfileChangeAsync(string successString, JObject newDeviceProfile, JObject oldDeviceProfile)
		{
			ClientStats.SendMiscellaneousStatsAsync("DeviceProfileChangeStats", RegistryManager.Instance.UserGuid, RegistryManager.Instance.ClientVersion, successString, JsonConvert.SerializeObject(newDeviceProfile), JsonConvert.SerializeObject(oldDeviceProfile), RegistryManager.Instance.Version, "DeviceProfileSetting", null);
		}

		// Token: 0x06000BA8 RID: 2984 RVA: 0x000412C8 File Offset: 0x0003F4C8
		private void SendStatsOfRootAccessStatusAsync(string successString, bool rootedstatus)
		{
			string text = (rootedstatus ? "Rooted" : "Unrooted");
			ClientStats.SendMiscellaneousStatsAsync("DeviceRootingStats", RegistryManager.Instance.UserGuid, RegistryManager.Instance.ClientVersion, RegistryManager.Instance.Version, successString, text, this.ParentWindow.mVmName, null, null);
		}

		// Token: 0x06000BA9 RID: 2985 RVA: 0x00009683 File Offset: 0x00007883
		private void TryAgainBtn_Click(object sender, RoutedEventArgs e)
		{
			this.ChangeNoInternetGridVisibility(false);
			this.ChangeLoadingGridVisibility(true);
			this.GetPreDefinedProfilesFromCloud();
		}

		// Token: 0x06000BAA RID: 2986 RVA: 0x00040E90 File Offset: 0x0003F090
		private void mEnableRootAccessCheckBox_Click(object sender, RoutedEventArgs e)
		{
			string text;
			JObject changedDeviceProfileObject = this.GetChangedDeviceProfileObject(out text);
			UIElement uielement = this.mSaveChangesBtn;
			bool flag2;
			if (JToken.DeepEquals(this.mCurrentDeviceProfileObject, changedDeviceProfileObject))
			{
				bool? isChecked = this.mEnableRootAccessCheckBox.IsChecked;
				bool flag = this.mCurrentRootAccessStatus;
				flag2 = !((isChecked.GetValueOrDefault() == flag) & (isChecked != null));
			}
			else
			{
				flag2 = true;
			}
			uielement.IsEnabled = flag2;
		}

		// Token: 0x06000BAB RID: 2987 RVA: 0x0004131C File Offset: 0x0003F51C
		private void SendDeviceProfileChangeToGuest(string json, JObject changedDeviceProfileObject)
		{
			if (Utils.CheckIfDeviceProfileChanged(this.mCurrentDeviceProfileObject, changedDeviceProfileObject))
			{
				string command = string.Format(CultureInfo.InvariantCulture, "{0} {1}", new object[] { "changeDeviceProfile", json });
				Logger.Info("Command for device profile change: " + command);
				new Thread((ThreadStart)delegate
				{
					try
					{
						string text = VmCmdHandler.RunCommand(command, this.ParentWindow.mVmName);
						Logger.Info("Result for device profile change command: " + text);
						if (string.Equals(text, "ok", StringComparison.InvariantCulture))
						{
							this.AddToastPopup(LocaleStrings.GetLocalizedString("STRING_CHANGES_SAVED", ""));
							DeviceProfileControl.SendStatsOfDeviceProfileChangeAsync("success", changedDeviceProfileObject, this.mCurrentDeviceProfileObject);
							this.mCurrentDeviceProfileObject = changedDeviceProfileObject;
							Utils.UpdateValueInBootParams("pcode", changedDeviceProfileObject["pcode"].ToString(), this.ParentWindow.mVmName, false, "bgp64");
							Utils.UpdateValueInBootParams("caSelector", changedDeviceProfileObject["caSelector"].ToString(), this.ParentWindow.mVmName, false, "bgp64");
							if (SecurityMetrics.SecurityMetricsInstanceList.ContainsKey(this.ParentWindow.mVmName))
							{
								SecurityMetrics.SecurityMetricsInstanceList[this.ParentWindow.mVmName].AddSecurityBreach(SecurityBreach.DEVICE_PROFILE_CHANGED, string.Empty);
							}
						}
						else
						{
							this.AddToastPopup(LocaleStrings.GetLocalizedString("STRING_SWITCH_PROFILE_FAILED", ""));
							DeviceProfileControl.SendStatsOfDeviceProfileChangeAsync("failed", changedDeviceProfileObject, this.mCurrentDeviceProfileObject);
						}
						this.Dispatcher.Invoke(new Action(delegate
						{
							this.SetUIAccordingToCurrentDeviceProfile();
						}), new object[0]);
					}
					catch (Exception ex)
					{
						Logger.Error("Exception in change to predefined Pcode call to android: " + ex.ToString());
					}
				})
				{
					IsBackground = true
				}.Start();
			}
		}

		// Token: 0x06000BAC RID: 2988 RVA: 0x00040E90 File Offset: 0x0003F090
		private void MobileOperatorsCombobox_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			string text;
			JObject changedDeviceProfileObject = this.GetChangedDeviceProfileObject(out text);
			UIElement uielement = this.mSaveChangesBtn;
			bool flag2;
			if (JToken.DeepEquals(this.mCurrentDeviceProfileObject, changedDeviceProfileObject))
			{
				bool? isChecked = this.mEnableRootAccessCheckBox.IsChecked;
				bool flag = this.mCurrentRootAccessStatus;
				flag2 = !((isChecked.GetValueOrDefault() == flag) & (isChecked != null));
			}
			else
			{
				flag2 = true;
			}
			uielement.IsEnabled = flag2;
		}

		// Token: 0x06000BAD RID: 2989 RVA: 0x00009699 File Offset: 0x00007899
		public bool IsDirty()
		{
			return this.mSaveChangesBtn.IsEnabled || this.mIsProfileChanged;
		}

		// Token: 0x06000BAE RID: 2990 RVA: 0x000413B8 File Offset: 0x0003F5B8

		// Token: 0x0400070B RID: 1803
		private JObject mCurrentDeviceProfileObject;

		// Token: 0x0400070C RID: 1804
		private Dictionary<string, string> mPreDefinedProfilesList = new Dictionary<string, string>();

		// Token: 0x0400070D RID: 1805
		private Dictionary<string, ComboBoxItem> mDeviceProfileComboBoxItems = new Dictionary<string, ComboBoxItem>();

		// Token: 0x0400070E RID: 1806
		private Dictionary<string, string> mMobileOperatorsList = new Dictionary<string, string>();

		// Token: 0x0400070F RID: 1807
		private Dictionary<string, ComboBoxItem> mMobileOperatorComboboxItems = new Dictionary<string, ComboBoxItem>();

		// Token: 0x04000710 RID: 1808
		private CustomToastPopupControl mToastPopup;

		// Token: 0x04000711 RID: 1809
		private MainWindow ParentWindow;

		// Token: 0x04000712 RID: 1810
		private bool mGettingProfilesFromCloud;

		// Token: 0x04000713 RID: 1811
		private bool mCurrentRootAccessStatus;

		// Token: 0x04000714 RID: 1812
		private bool mIsProfileChanged;
	}
}


