using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace EB
{
	// Token: 0x0200039E RID: 926
	public static class Version
	{
		// Token: 0x06001713 RID: 5907 RVA: 0x000611E8 File Offset: 0x0005F3E8
		public static string GetUDID()
		{
			string text = PlayerPrefs.GetString("device_udid", string.Empty);
			if (string.IsNullOrEmpty(text))
			{
				text = Guid.NewGuid().ToString();
				Debug.Log("New DeviceId " + text, new object[0]);
				PlayerPrefs.SetString("device_udid", text);
				PlayerPrefs.Save();
			}
			return text;
		}

		// Token: 0x06001714 RID: 5908 RVA: 0x00061248 File Offset: 0x0005F448
		public static Hashtable GetDeviceInfo()
		{
			Hashtable hashtable = new Hashtable();
			hashtable["os"] = SystemInfo.operatingSystem;
			hashtable["cpu"] = SystemInfo.processorType;
			hashtable["numcpu"] = SystemInfo.processorCount;
			hashtable["mem"] = SystemInfo.systemMemorySize;
			hashtable["gpu"] = SystemInfo.graphicsDeviceName;
			hashtable["gmem"] = SystemInfo.graphicsMemorySize;
			hashtable["gcaps"] = SystemInfo.graphicsDeviceVersion;
			hashtable["asr"] = AudioSettings.outputSampleRate;
			hashtable["width"] = Screen.width;
			hashtable["height"] = Screen.height;
			hashtable["dpi"] = Screen.dpi;
			hashtable["mac"] = Version.GetMACAddress();
			hashtable["device_id"] = Version.GetAndroidDeviceID();
			AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.explodingbarrel.android.UnityAndroidDeviceInfo");
			if (androidJavaClass != null)
			{
				string json = androidJavaClass.CallStatic<string>("GetDeviceInfo", new object[0]);
				try
				{
					Hashtable hashtable2 = JSON.Parse(json) as Hashtable;
					hashtable["model"] = hashtable2["model"];
					hashtable["product"] = hashtable2["product"];
					hashtable["dname"] = hashtable2["device"];
					hashtable["buildnumber"] = hashtable2["display"];
					hashtable["bootloader"] = hashtable2["bootloader"];
					hashtable["brand"] = hashtable2["brand"];
					hashtable["manufacturer"] = hashtable2["manufacturer"];
				}
				catch (Exception)
				{
				}
				hashtable["umodel"] = SystemInfo.deviceModel;
			}
			return hashtable;
		}

		// Token: 0x06001715 RID: 5909 RVA: 0x00061450 File Offset: 0x0005F650
		public static string GetVersion()
		{
			if (string.IsNullOrEmpty(Version._version))
			{
				TextAsset textAsset = Assets.Load<TextAsset>("version");
				if (textAsset != null && textAsset.text.Length > 0)
				{
					Version._version = textAsset.text.Replace("\n", string.Empty);
				}
				else
				{
					Version._version = "0.0.0.0";
					Debug.LogError("Could not load version text file. Defaulting to 0.0.0.0", new object[0]);
				}
			}
			return Version._version;
		}

		// Token: 0x06001716 RID: 5910 RVA: 0x000614D4 File Offset: 0x0005F6D4
		public static string GetBuildInfo()
		{
			if (string.IsNullOrEmpty(Version._buildInfo))
			{
				TextAsset textAsset = Assets.Load<TextAsset>("buildInfo");
				if (textAsset != null && !string.IsNullOrEmpty(textAsset.text))
				{
					Version._buildInfo = textAsset.text;
				}
			}
			return Version._buildInfo;
		}

		// Token: 0x06001717 RID: 5911 RVA: 0x00061528 File Offset: 0x0005F728
		public static string GetLocale()
		{
			return Version.GetLanguageCode() + "_" + Version.GetCountryCode();
		}

		// Token: 0x06001718 RID: 5912 RVA: 0x00061540 File Offset: 0x0005F740
		public static Language GetDefaultLanguageFromLanguageCode()
		{
			string text = Version.GetPreferredLanguageCode();
			Debug.Log("----------Language: " + text, new object[0]);
			if (Symbols.LanguageCode.ContainsKey(text))
			{
				return Symbols.LanguageCode[text];
			}
			do
			{
				int a = text.LastIndexOf('-');
				int b = text.LastIndexOf('_');
				int num = Mathf.Max(a, b);
				if (num <= 0)
				{
					goto IL_99;
				}
				text = text.Substring(0, num);
				Debug.Log("----------Language not found, attempting: " + text, new object[0]);
			}
			while (!Symbols.LanguageCode.ContainsKey(text));
			return Symbols.LanguageCode[text];
			IL_99:
			if (Symbols.LanguageCode.ContainsKey(text))
			{
				return Symbols.LanguageCode[text];
			}
			return Symbols.LanguageCode["en"];
		}

		// Token: 0x06001719 RID: 5913 RVA: 0x0006161C File Offset: 0x0005F81C
		public static Country GetCountry()
		{
			string countryCode = Version.GetCountryCode();
			return Version.GetCountryFromCountryCode(countryCode);
		}

		// Token: 0x0600171A RID: 5914 RVA: 0x00061638 File Offset: 0x0005F838
		public static bool IsNorthAmerica()
		{
			return Version.IsCountryUS() || Version.GetCountry() == Country.Canada;
		}

		// Token: 0x0600171B RID: 5915 RVA: 0x00061650 File Offset: 0x0005F850
		public static bool IsCountryUS()
		{
			string countryCode = Version.GetCountryCode();
			return Symbols.CountryCode.ContainsKey(countryCode) && Symbols.CountryCode[countryCode] == Country.USA;
		}

		// Token: 0x0600171C RID: 5916 RVA: 0x00061688 File Offset: 0x0005F888
		public static Country GetCountryFromCountryCode(string country)
		{
			Debug.Log("----------Country: " + country, new object[0]);
			if (Symbols.CountryCode.ContainsKey(country))
			{
				return Symbols.CountryCode[country];
			}
			return Symbols.CountryCode["US"];
		}

		// Token: 0x0600171D RID: 5917 RVA: 0x000616D8 File Offset: 0x0005F8D8
		public static string GetPreferredLanguageCode()
		{
			return Version.GetLanguageCode();
		}

		// Token: 0x0600171E RID: 5918 RVA: 0x000616E0 File Offset: 0x0005F8E0
		public static string GetLanguageCode()
		{
			SystemLanguage systemLanguage = Application.systemLanguage;
			switch (systemLanguage)
			{
			case SystemLanguage.Italian:
				return Localizer.GetLanguageCode(Language.Italian);
			case SystemLanguage.Japanese:
				return Localizer.GetLanguageCode(Language.Japanese);
			case SystemLanguage.Korean:
				return Localizer.GetLanguageCode(Language.Korean);
			default:
				switch (systemLanguage)
				{
				case SystemLanguage.English:
					return Localizer.GetLanguageCode(Language.English);
				default:
					switch (systemLanguage)
					{
					case SystemLanguage.Spanish:
						return Localizer.GetLanguageCode(Language.Spanish);
					default:
					{
						if (systemLanguage != SystemLanguage.Chinese)
						{
							return Localizer.GetLanguageCode(Language.English);
						}
						AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
						AndroidJavaObject @static = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
						AndroidJavaObject androidJavaObject = @static.Call<AndroidJavaObject>("getResources", new object[0]);
						AndroidJavaObject androidJavaObject2 = androidJavaObject.Call<AndroidJavaObject>("getConfiguration", new object[0]);
						AndroidJavaObject androidJavaObject3 = androidJavaObject2.Get<AndroidJavaObject>("locale");
						string text = androidJavaObject3.Call<string>("toString", new object[0]);
						string text2 = text;
						if (text2 != null)
						{
							if (Version.<>f__switch$map5 == null)
							{
								Version.<>f__switch$map5 = new Dictionary<string, int>(17)
								{
									{
										"zh",
										0
									},
									{
										"zh_CN",
										0
									},
									{
										"zh_rCN",
										0
									},
									{
										"zh_Hans",
										0
									},
									{
										"zh_Hans_CN",
										0
									},
									{
										"zh_Hans_HK",
										0
									},
									{
										"zh_Hans_MO",
										0
									},
									{
										"zh_Hans_SG",
										0
									},
									{
										"zh_SG",
										0
									},
									{
										"zh_TW",
										1
									},
									{
										"zh_rTW",
										1
									},
									{
										"zh_Hant",
										1
									},
									{
										"zh_Hant_HK",
										1
									},
									{
										"zh_HK",
										1
									},
									{
										"zh_Hant_MO",
										1
									},
									{
										"zh_MO",
										1
									},
									{
										"zh_Hant_TW",
										1
									}
								};
							}
							int num;
							if (Version.<>f__switch$map5.TryGetValue(text2, out num))
							{
								if (num == 0)
								{
									return Localizer.GetLanguageCode(Language.ChineseSimplified);
								}
								if (num == 1)
								{
									return Localizer.GetLanguageCode(Language.ChineseTraditional);
								}
							}
						}
						return Localizer.GetLanguageCode(Language.ChineseSimplified);
					}
					case SystemLanguage.Turkish:
						return Localizer.GetLanguageCode(Language.Turkish);
					}
					break;
				case SystemLanguage.French:
					return Localizer.GetLanguageCode(Language.French);
				case SystemLanguage.German:
					return Localizer.GetLanguageCode(Language.German);
				}
				break;
			case SystemLanguage.Portuguese:
				return Localizer.GetLanguageCode(Language.Portuguese);
			case SystemLanguage.Russian:
				return Localizer.GetLanguageCode(Language.Russian);
			}
		}

		// Token: 0x0600171F RID: 5919 RVA: 0x0006195C File Offset: 0x0005FB5C
		public static string GetCountryCode()
		{
			AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
			AndroidJavaObject @static = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
			AndroidJavaObject androidJavaObject = @static.Call<AndroidJavaObject>("getResources", new object[0]);
			AndroidJavaObject androidJavaObject2 = androidJavaObject.Call<AndroidJavaObject>("getConfiguration", new object[0]);
			AndroidJavaObject androidJavaObject3 = androidJavaObject2.Get<AndroidJavaObject>("locale");
			return androidJavaObject3.Call<string>("getCountry", new object[0]);
		}

		// Token: 0x06001720 RID: 5920 RVA: 0x000619C4 File Offset: 0x0005FBC4
		public static int GetChangeList()
		{
			string version = Version.GetVersion();
			int result;
			try
			{
				string[] array = version.Split(new char[]
				{
					'.'
				});
				result = int.Parse(array[array.Length - 1]);
			}
			catch
			{
				result = 0;
			}
			return result;
		}

		// Token: 0x06001721 RID: 5921 RVA: 0x00061A2C File Offset: 0x0005FC2C
		public static string GetAndroidDeviceID()
		{
			string result = string.Empty;
			AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.explodingbarrel.android.UnityAndroidDeviceInfo");
			if (androidJavaClass != null)
			{
				result = androidJavaClass.CallStatic<string>("GetDeviceID", new object[0]);
			}
			return result;
		}

		// Token: 0x06001722 RID: 5922 RVA: 0x00061A64 File Offset: 0x0005FC64
		public static string GetMACAddress()
		{
			string text = string.Empty;
			AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.explodingbarrel.android.UnityAndroidDeviceInfo");
			if (androidJavaClass != null)
			{
				text = androidJavaClass.CallStatic<string>("WifiMacAddress", new object[0]);
				text = text.Replace(":", string.Empty);
			}
			return text;
		}

		// Token: 0x06001723 RID: 5923 RVA: 0x00061AAC File Offset: 0x0005FCAC
		public static int GetTimeZoneOffset()
		{
			if (Version._TimeZoneOffset == -1)
			{
				Version._TimeZoneOffset = (int)TimeZone.CurrentTimeZone.GetUtcOffset(DateTime.Now).TotalSeconds;
			}
			return Version._TimeZoneOffset;
		}

		// Token: 0x04000EC9 RID: 3785
		public const string DefaultCountryCode = "US";

		// Token: 0x04000ECA RID: 3786
		public const Country DefaultCountry = Country.USA;

		// Token: 0x04000ECB RID: 3787
		public const string DefaultLocaleCode = "en";

		// Token: 0x04000ECC RID: 3788
		public const Language DefaultLanguage = Language.English;

		// Token: 0x04000ECD RID: 3789
		private const string _defaultVersionString = "0.0.0.0";

		// Token: 0x04000ECE RID: 3790
		public static string BrowserAgent = string.Empty;

		// Token: 0x04000ECF RID: 3791
		private static string _version = string.Empty;

		// Token: 0x04000ED0 RID: 3792
		private static string _buildInfo = string.Empty;

		// Token: 0x04000ED1 RID: 3793
		private static int _TimeZoneOffset = -1;
	}
}
