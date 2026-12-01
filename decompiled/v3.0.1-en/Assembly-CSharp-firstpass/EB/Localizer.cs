using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using UnityEngine;

namespace EB
{
	// Token: 0x02000371 RID: 881
	public static class Localizer
	{
		// Token: 0x1700023F RID: 575
		// (get) Token: 0x06001592 RID: 5522 RVA: 0x0005A074 File Offset: 0x00058274
		public static Dictionary<string, string> Strings
		{
			get
			{
				return Localizer._strings;
			}
		}

		// Token: 0x17000240 RID: 576
		// (get) Token: 0x06001593 RID: 5523 RVA: 0x0005A07C File Offset: 0x0005827C
		// (set) Token: 0x06001594 RID: 5524 RVA: 0x0005A084 File Offset: 0x00058284
		public static Language Current { get; private set; }

		// Token: 0x17000241 RID: 577
		// (get) Token: 0x06001595 RID: 5525 RVA: 0x0005A08C File Offset: 0x0005828C
		private static bool _haveNONBundledStringsBeenLoaded
		{
			get
			{
				return Localizer._strings.Count > 0;
			}
		}

		// Token: 0x06001596 RID: 5526 RVA: 0x0005A09C File Offset: 0x0005829C
		public static void Clear()
		{
			Localizer._status.Clear();
			Localizer._strings.Clear();
			Localizer._haveBundledStringsBeenLoaded = false;
		}

		// Token: 0x06001597 RID: 5527 RVA: 0x0005A0B8 File Offset: 0x000582B8
		public static string GetLocalization(object data)
		{
			if (data == null)
			{
				return string.Empty;
			}
			if (data is string)
			{
				return (string)data;
			}
			if (data is IDictionary)
			{
				IDictionary dictionary = (IDictionary)data;
				string sparxLanguageCode = Localizer.GetSparxLanguageCode(Localizer.Current);
				string key = "en";
				if (dictionary.Contains(sparxLanguageCode))
				{
					object obj = dictionary[sparxLanguageCode];
					if (obj != null)
					{
						string text = obj.ToString();
						if (!string.IsNullOrEmpty(text))
						{
							return text;
						}
					}
				}
				if (dictionary.Contains(key))
				{
					object obj2 = dictionary[key];
					if (obj2 != null)
					{
						string text2 = obj2.ToString();
						if (!string.IsNullOrEmpty(text2))
						{
							return text2;
						}
					}
				}
			}
			return string.Empty;
		}

		// Token: 0x06001598 RID: 5528 RVA: 0x0005A170 File Offset: 0x00058370
		public static Language GetLocalizationLanguage()
		{
			return Version.GetDefaultLanguageFromLanguageCode();
		}

		// Token: 0x06001599 RID: 5529 RVA: 0x0005A178 File Offset: 0x00058378
		public static IDictionary LoadAllFromResources(Language locale, bool loadNonBundled, bool loadCommonBundled, bool loadBundled)
		{
			string sparxLanguageCode = Localizer.GetSparxLanguageCode(locale);
			Localizer.Current = locale;
			if (loadNonBundled)
			{
				FusionLoader.CallbackAll(string.Format("{0}/{1}", "PreBundleLoad/Languages", sparxLanguageCode), typeof(TextAsset), delegate(UnityEngine.Object objectAsset)
				{
					TextAsset textAsset = (TextAsset)objectAsset;
					string @string = Encoding.GetString(textAsset.bytes);
					Localizer.LoadStringsInternal(@string);
					return false;
				}, eFileExtension.TXT, true);
			}
			if (loadCommonBundled)
			{
				FusionLoader.CallbackAll("Bundles/Languages/common", typeof(TextAsset), delegate(UnityEngine.Object objectAsset)
				{
					TextAsset textAsset = (TextAsset)objectAsset;
					string @string = Encoding.GetString(textAsset.bytes);
					Localizer.LoadStringsInternal(@string);
					Assets.Unload(textAsset);
					return false;
				}, eFileExtension.TXT, true);
			}
			if (loadBundled)
			{
				FusionLoader.CallbackAll(string.Format("{0}/{1}", "Bundles/Languages", sparxLanguageCode), typeof(TextAsset), delegate(UnityEngine.Object objectAsset)
				{
					TextAsset textAsset = (TextAsset)objectAsset;
					string @string = Encoding.GetString(textAsset.bytes);
					Localizer.LoadStringsInternal(@string);
					Assets.Unload(textAsset);
					return false;
				}, eFileExtension.TXT, true);
			}
			return Localizer._strings;
		}

		// Token: 0x0600159A RID: 5530 RVA: 0x0005A258 File Offset: 0x00058458
		public static void Dump()
		{
			foreach (string text in Localizer._strings.Keys)
			{
				Debug.Log(string.Concat(new string[]
				{
					"String (",
					text,
					") ",
					Encoding.ToHexString(Encoding.GetBytes(text), 0),
					" ",
					Localizer._strings[text]
				}), new object[0]);
			}
		}

		// Token: 0x0600159B RID: 5531 RVA: 0x0005A30C File Offset: 0x0005850C
		public static string GetLanguageCode(Language locale)
		{
			foreach (KeyValuePair<string, Language> keyValuePair in Symbols.LanguageCode)
			{
				if (keyValuePair.Value == locale)
				{
					return keyValuePair.Key;
				}
			}
			return locale.ToString().ToLower();
		}

		// Token: 0x0600159C RID: 5532 RVA: 0x0005A398 File Offset: 0x00058598
		public static string GetSparxLanguageCode(Language locale)
		{
			foreach (KeyValuePair<string, Language> keyValuePair in Symbols.OldLanguageCode)
			{
				if (keyValuePair.Value == locale)
				{
					return keyValuePair.Key;
				}
			}
			return locale.ToString().ToLower();
		}

		// Token: 0x0600159D RID: 5533 RVA: 0x0005A424 File Offset: 0x00058624
		public static Language GetLanguageFromFBLocale(string fbLocale)
		{
			Language result = Language.English;
			if (!Symbols.FacebookLocaleCode.TryGetValue(fbLocale, out result))
			{
				return Language.English;
			}
			return result;
		}

		// Token: 0x0600159E RID: 5534 RVA: 0x0005A448 File Offset: 0x00058648
		public static Country GetCountryFromFBLocale(string fbLocale)
		{
			Country result = Country.USA;
			if (!Symbols.CountryCode.TryGetValue(fbLocale, out result))
			{
				return Country.USA;
			}
			return result;
		}

		// Token: 0x0600159F RID: 5535 RVA: 0x0005A470 File Offset: 0x00058670
		public static Hashtable LoadStrings(Language locale, string database)
		{
			Localizer.Current = locale;
			string sparxLanguageCode = Localizer.GetSparxLanguageCode(locale);
			string path = string.Format("Bundles/Languages/{0}/{1}", sparxLanguageCode, database);
			TextAsset textAsset = Assets.Load<TextAsset>(path);
			if (textAsset != null)
			{
				string @string = Encoding.GetString(textAsset.bytes);
				Hashtable hashtable = Localizer.LoadStringsInternal(@string);
				Debug.Log(string.Concat(new object[]
				{
					"Localizer loaded ",
					hashtable.Count,
					" strings for database ",
					database
				}), new object[0]);
				Assets.Unload(textAsset);
				return hashtable;
			}
			Debug.LogWarning(string.Concat(new object[]
			{
				"[CoreLocalizeer] Failed to load local: ",
				locale,
				" for database ",
				database
			}), new object[0]);
			return null;
		}

		// Token: 0x060015A0 RID: 5536 RVA: 0x0005A538 File Offset: 0x00058738
		public static bool HasString(string id)
		{
			Dictionary<string, string> strings = Localizer._strings;
			bool result;
			lock (strings)
			{
				result = Localizer._strings.ContainsKey(id);
			}
			return result;
		}

		// Token: 0x060015A1 RID: 5537 RVA: 0x0005A58C File Offset: 0x0005878C
		public static bool GetString(string id, out string value)
		{
			if (!Application.isPlaying)
			{
				Debug.LogError("[CoreLocalizer] GetString() should only be called at run time. Try a different method that is Editor Specific.", new object[0]);
			}
			if (string.IsNullOrEmpty(id))
			{
				Debug.LogError("empty or null string id", new object[0]);
				value = "MS_NULL";
				return false;
			}
			if (Localizer.ShowStringIds)
			{
				value = id;
				return true;
			}
			if (id.StartsWith("^"))
			{
				value = id.Substring(1);
				return true;
			}
			Dictionary<string, string> strings = Localizer._strings;
			lock (strings)
			{
				Localizer.LoadStrings();
				if (Localizer._strings.TryGetValue(id, out value))
				{
					if (!Localizer.HidePlaceHolder || Localizer.GetStatus(id) != LocStatus.Placeholder)
					{
						value = Localizer.ExtractValue(value);
						if (string.IsNullOrEmpty(value))
						{
							value = string.Format("EMPTY VALUE FOR ID: {0}", id);
						}
						return true;
					}
				}
			}
			Debug.LogWarning("Missing String (" + id + ") ", new object[0]);
			value = "MS_" + id;
			return false;
		}

		// Token: 0x060015A2 RID: 5538 RVA: 0x0005A6BC File Offset: 0x000588BC
		public static bool IsID(string value)
		{
			return !string.IsNullOrEmpty(value) && value.StartsWith("ID_");
		}

		// Token: 0x060015A3 RID: 5539 RVA: 0x0005A6D8 File Offset: 0x000588D8
		public static string GetStringFromCommentedKey(string id)
		{
			return Localizer.GetString(Localizer.GetKeyfromCommentedKey(id));
		}

		// Token: 0x060015A4 RID: 5540 RVA: 0x0005A6E8 File Offset: 0x000588E8
		public static string GetKeyfromCommentedKey(string id)
		{
			int num = id.IndexOf(Localizer._commentSeperator);
			if (num > -1)
			{
				return id.Substring(0, num);
			}
			return id;
		}

		// Token: 0x060015A5 RID: 5541 RVA: 0x0005A714 File Offset: 0x00058914
		public static string GetString(string id)
		{
			string result;
			Localizer.GetString(id, out result);
			return result;
		}

		// Token: 0x060015A6 RID: 5542 RVA: 0x0005A72C File Offset: 0x0005892C
		public static LocStatus GetStatus(string id)
		{
			Dictionary<string, string> strings = Localizer._strings;
			lock (strings)
			{
				LocStatus result;
				if (Localizer._status.TryGetValue(id, out result))
				{
					return result;
				}
			}
			return LocStatus.Missing;
		}

		// Token: 0x060015A7 RID: 5543 RVA: 0x0005A78C File Offset: 0x0005898C
		public static Color GetColor(string id)
		{
			switch (Localizer.GetStatus(id))
			{
			case LocStatus.Missing:
				return Color.red;
			case LocStatus.Placeholder:
				return Color.yellow;
			case LocStatus.For_Translation:
				return Color.yellow;
			case LocStatus.Translated:
				return Color.blue;
			}
			return Color.white;
		}

		// Token: 0x060015A8 RID: 5544 RVA: 0x0005A7E0 File Offset: 0x000589E0
		public static string FormatWithArgLocalization(string id, params object[] args)
		{
			if (Localizer.ShowStringIds)
			{
				return Localizer.GetString(id);
			}
			try
			{
				return string.Format(Localizer._provider, Localizer.GetString(id), args);
			}
			catch
			{
			}
			return "BAD_FORMATING_" + id;
		}

		// Token: 0x060015A9 RID: 5545 RVA: 0x0005A84C File Offset: 0x00058A4C
		public static string Format(string id, params object[] args)
		{
			if (Localizer.ShowStringIds)
			{
				return Localizer.GetString(id);
			}
			return string.Format(Localizer.GetString(id), args);
		}

		// Token: 0x060015AA RID: 5546 RVA: 0x0005A86C File Offset: 0x00058A6C
		private static Hashtable LoadStringsInternal(string data)
		{
			LocFile locFile = new LocFile(Localizer._strings, Localizer._status);
			return locFile.Read(data, null);
		}

		// Token: 0x060015AB RID: 5547 RVA: 0x0005A894 File Offset: 0x00058A94
		public static string FormatTimeHundredthsSeconds(int totalHundredthsSeconds)
		{
			int num = Mathf.FloorToInt((float)(totalHundredthsSeconds / 100));
			int num2 = totalHundredthsSeconds - totalHundredthsSeconds * 100;
			int num3 = Mathf.FloorToInt((float)(num / 60));
			return string.Concat(new string[]
			{
				(num3 >= 10 || num3 < 0) ? string.Empty : "0",
				(num3 <= 0) ? string.Empty : (num3.ToString() + "+"),
				(num >= 10 || num < 0 || num3 <= 0) ? string.Empty : "0",
				num.ToString(),
				Localizer.GetString("ID_SPARX_LOCALIZER_FORMAT_TIME_SEPARATOR"),
				((totalHundredthsSeconds % 100 >= 10) ? (string.Empty + totalHundredthsSeconds % 100) : "0").ToString()
			});
		}

		// Token: 0x060015AC RID: 5548 RVA: 0x0005A984 File Offset: 0x00058B84
		public static string FormatMilliSecondsTime(float totalSeconds, bool showSecondsAndMilliSeconds)
		{
			StringBuilder stringBuilder = StringBuilderPool.Acquire();
			int totalSeconds2 = (!showSecondsAndMilliSeconds) ? Mathf.RoundToInt(totalSeconds) : Mathf.FloorToInt(totalSeconds);
			stringBuilder.Append(Localizer.FormatTime(totalSeconds2, false, true));
			if (showSecondsAndMilliSeconds)
			{
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append(Localizer.GetString("ID_SPARX_LOCALIZER_FORMAT_TIME_SEPARATOR"));
				}
				stringBuilder.Append((totalSeconds % 60f).ToString("00.000"));
			}
			return StringBuilderPool.ReleaseAndReturn(stringBuilder);
		}

		// Token: 0x060015AD RID: 5549 RVA: 0x0005AA04 File Offset: 0x00058C04
		public static string FormatTime(int totalSeconds, bool showSeconds, bool showDays = true)
		{
			int num = Mathf.FloorToInt((float)(totalSeconds / 86400));
			totalSeconds -= num * 86400;
			int num2 = Mathf.FloorToInt((float)(totalSeconds / 3600));
			totalSeconds -= num2 * 3600;
			int num3 = Mathf.FloorToInt((float)(totalSeconds / 60));
			totalSeconds -= num3 * 60;
			int num4 = totalSeconds;
			string @string = Localizer.GetString("ID_SPARX_LOCALIZER_FORMAT_TIME_SEPARATOR");
			if (!showDays)
			{
				num2 += num * 24;
				num = 0;
			}
			StringBuilder stringBuilder = StringBuilderPool.Acquire();
			if (num > 0)
			{
				stringBuilder.Append(num);
				stringBuilder.Append(Localizer.GetString("ID_SPARX_LOCALIZER_FORMAT_TIME_DAY"));
				stringBuilder.Append(' ');
			}
			if (num2 > 0 || num > 0)
			{
				stringBuilder.Append(num2);
				stringBuilder.Append(@string);
			}
			if (num3 < 10 && (num2 > 0 || num > 0))
			{
				stringBuilder.Append("0");
			}
			stringBuilder.Append(num3);
			if (showSeconds)
			{
				stringBuilder.Append(@string);
				stringBuilder.Append(num4.ToString("00"));
			}
			return StringBuilderPool.ReleaseAndReturn(stringBuilder);
		}

		// Token: 0x060015AE RID: 5550 RVA: 0x0005AB20 File Offset: 0x00058D20
		private static CultureInfo GetDefaultCulture()
		{
			return new CultureInfo("en-US");
		}

		// Token: 0x060015AF RID: 5551 RVA: 0x0005AB2C File Offset: 0x00058D2C
		public static void SplitIntegralAndFractional(float value, out string integralPart, out string fractionalPart, int decimalPlaces)
		{
			integralPart = string.Format(Localizer.GetCultureInfo(), "{0:0}", new object[]
			{
				value
			});
			string format = string.Format("F{0}", decimalPlaces);
			fractionalPart = value.ToString(format, Localizer.GetCultureInfo());
			fractionalPart = fractionalPart.Substring(integralPart.Length);
		}

		// Token: 0x060015B0 RID: 5552 RVA: 0x0005AB8C File Offset: 0x00058D8C
		public static CultureInfo GetCultureInfo()
		{
			if (Localizer._culture == null)
			{
				Localizer._culture = Localizer.GetDefaultCulture();
			}
			return Localizer._culture;
		}

		// Token: 0x060015B1 RID: 5553 RVA: 0x0005ABA8 File Offset: 0x00058DA8
		public static string FormatNumber(float value, bool removeDecimal)
		{
			string text = string.Format(Localizer.GetCultureInfo(), "{0:N}", new object[]
			{
				value
			});
			if (removeDecimal)
			{
				int num = text.IndexOf('.');
				if (num >= 0)
				{
					return text.Substring(0, num);
				}
			}
			return text;
		}

		// Token: 0x060015B2 RID: 5554 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public static string FormatInteger(int value, bool separators = true)
		{
			return (!separators) ? value.ToString() : value.ToString("N0", Localizer.GetCultureInfo());
		}

		// Token: 0x060015B3 RID: 5555 RVA: 0x0005AC28 File Offset: 0x00058E28
		public static string FormatLong(long value, bool separators = true)
		{
			return (!separators) ? value.ToString() : value.ToString("N0", Localizer.GetCultureInfo());
		}

		// Token: 0x060015B4 RID: 5556 RVA: 0x0005AC5C File Offset: 0x00058E5C
		public static string FormatDuration(int seconds, bool showSeconds)
		{
			string text = string.Empty;
			showSeconds = (showSeconds || seconds < 60);
			if (seconds >= 86400)
			{
				int num = seconds / 86400;
				if (num > 1)
				{
					text = text + Localizer.Format("ID_SPARX_LOCALIZER_FORMAT_DURATION_DAYS", new object[]
					{
						num
					}) + " ";
				}
				else
				{
					text = text + Localizer.Format("ID_SPARX_LOCALIZER_FORMAT_DURATION_DAY", new object[]
					{
						1
					}) + " ";
				}
				seconds %= 86400;
			}
			if (seconds >= 3600)
			{
				int num2 = seconds / 3600;
				if (num2 > 1)
				{
					text = text + Localizer.Format("ID_SPARX_LOCALIZER_FORMAT_DURATION_HOURS", new object[]
					{
						num2
					}) + " ";
				}
				else
				{
					text = text + Localizer.Format("ID_SPARX_LOCALIZER_FORMAT_DURATION_HOUR", new object[]
					{
						1
					}) + " ";
				}
				seconds %= 3600;
			}
			if (seconds >= 60)
			{
				int num3 = seconds / 60;
				if (num3 > 1)
				{
					text = text + Localizer.Format("ID_SPARX_LOCALIZER_FORMAT_DURATION_MINUTES", new object[]
					{
						num3
					}) + " ";
				}
				else
				{
					text = text + Localizer.Format("ID_SPARX_LOCALIZER_FORMAT_DURATION_MINUTE", new object[]
					{
						1
					}) + " ";
				}
				seconds %= 60;
			}
			if (seconds > 0 && showSeconds)
			{
				if (seconds > 1)
				{
					text += Localizer.Format("ID_SPARX_LOCALIZER_FORMAT_DURATION_SECONDS", new object[]
					{
						seconds
					});
				}
				else
				{
					text += Localizer.Format("ID_SPARX_LOCALIZER_FORMAT_DURATION_SECOND", new object[]
					{
						1
					});
				}
			}
			return text.Trim();
		}

		// Token: 0x060015B5 RID: 5557 RVA: 0x0005AE2C File Offset: 0x0005902C
		private static void LoadStrings()
		{
			if (Application.isPlaying && !Localizer.HaveStringsBeenLoaded())
			{
				bool flag = Localizer.AreBundledLanguagesStringsAvailable();
				bool flag2 = flag && !Localizer._haveBundledStringsBeenLoaded;
				Localizer.LoadAllFromResources(Localizer.GetLocalizationLanguage(), !Localizer._haveNONBundledStringsBeenLoaded, flag2, flag2);
				Localizer._haveBundledStringsBeenLoaded = flag;
			}
		}

		// Token: 0x17000242 RID: 578
		// (get) Token: 0x060015B6 RID: 5558 RVA: 0x0005AE80 File Offset: 0x00059080
		public static Regex StringVariantRegex
		{
			get
			{
				if (Localizer._stringVariantRegex == null)
				{
					Localizer._stringVariantRegex = new Regex(Localizer._stringVariantPatternMatch);
				}
				return Localizer._stringVariantRegex;
			}
		}

		// Token: 0x060015B7 RID: 5559 RVA: 0x0005AEA0 File Offset: 0x000590A0
		public static void ExtractValueAndVariantTag(string valueAndVariantTag, out string outVal, out int outVariantTag)
		{
			outVal = valueAndVariantTag;
			outVariantTag = Localizer.NullVariantTag;
			Match match = Localizer.StringVariantRegex.Match(outVal);
			if (match != null)
			{
				outVal = Localizer.ExtractValue(outVal);
				try
				{
					outVariantTag = Convert.ToInt32(match.Value.Replace(Localizer.VariantTagSeperator, string.Empty));
				}
				catch
				{
				}
			}
		}

		// Token: 0x060015B8 RID: 5560 RVA: 0x0005AF18 File Offset: 0x00059118
		public static string ExtractValue(string valueAndVariantTag)
		{
			return Localizer.StringVariantRegex.Replace(valueAndVariantTag, string.Empty);
		}

		// Token: 0x060015B9 RID: 5561 RVA: 0x0005AF2C File Offset: 0x0005912C
		private static bool AreBundledLanguagesStringsAvailable()
		{
			string id = "languages_" + Localizer.GetSparxLanguageCode(Localizer.GetLocalizationLanguage());
			return AssetBundleManager.Instance.IsBundleLoaded(id);
		}

		// Token: 0x060015BA RID: 5562 RVA: 0x0005AF5C File Offset: 0x0005915C
		private static bool HaveStringsBeenLoaded()
		{
			return Localizer._haveNONBundledStringsBeenLoaded && Localizer._haveBundledStringsBeenLoaded;
		}

		// Token: 0x04000E47 RID: 3655
		public const string LoadDirectoryNoBundles = "PreBundleLoad/Languages";

		// Token: 0x04000E48 RID: 3656
		public const string CommonBundlesLoadDirectory = "Bundles/Languages/common";

		// Token: 0x04000E49 RID: 3657
		public const string BundlesLoadDirectory = "Bundles/Languages";

		// Token: 0x04000E4A RID: 3658
		private const int SecondsInMin = 60;

		// Token: 0x04000E4B RID: 3659
		private const int SecondsInHour = 3600;

		// Token: 0x04000E4C RID: 3660
		private const int SecondsInDay = 86400;

		// Token: 0x04000E4D RID: 3661
		public static bool ShowStatuses = false;

		// Token: 0x04000E4E RID: 3662
		public static bool ShowStringIds = false;

		// Token: 0x04000E4F RID: 3663
		public static bool HidePlaceHolder = true;

		// Token: 0x04000E50 RID: 3664
		private static Dictionary<string, string> _strings = new Dictionary<string, string>();

		// Token: 0x04000E51 RID: 3665
		public static Dictionary<string, LocStatus> _status = new Dictionary<string, LocStatus>();

		// Token: 0x04000E52 RID: 3666
		private static Localizer.FormatProvider _provider = new Localizer.FormatProvider();

		// Token: 0x04000E53 RID: 3667
		private static bool _haveBundledStringsBeenLoaded = false;

		// Token: 0x04000E54 RID: 3668
		private static readonly string _commentSeperator = "||";

		// Token: 0x04000E55 RID: 3669
		private static CultureInfo _culture = null;

		// Token: 0x04000E56 RID: 3670
		public static readonly int NullVariantTag = -1;

		// Token: 0x04000E57 RID: 3671
		public static readonly string VariantTagSeperator = "////";

		// Token: 0x04000E58 RID: 3672
		private static readonly string _stringVariantPatternMatch = Localizer.VariantTagSeperator + "\\d+$";

		// Token: 0x04000E59 RID: 3673
		private static Regex _stringVariantRegex;

		// Token: 0x02000372 RID: 882
		private class FormatProvider : IFormatProvider, ICustomFormatter
		{
			// Token: 0x060015BF RID: 5567 RVA: 0x0005B000 File Offset: 0x00059200
			public object GetFormat(Type formatType)
			{
				return this;
			}

			// Token: 0x060015C0 RID: 5568 RVA: 0x0005B004 File Offset: 0x00059204
			public string Format(string format, object arg, IFormatProvider formatProvider)
			{
				string text = string.Empty;
				if (arg != null)
				{
					text = arg.ToString();
				}
				else
				{
					text = "null";
				}
				if (text.StartsWith("ID_"))
				{
					text = Localizer.GetString(text);
				}
				return text;
			}
		}
	}
}
