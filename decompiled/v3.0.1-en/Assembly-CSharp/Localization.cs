using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000139 RID: 313
public static class Localization
{
	// Token: 0x17000123 RID: 291
	// (get) Token: 0x06000AB3 RID: 2739 RVA: 0x0005E15C File Offset: 0x0005C35C
	// (set) Token: 0x06000AB4 RID: 2740 RVA: 0x0005E184 File Offset: 0x0005C384
	public static Dictionary<string, string[]> dictionary
	{
		get
		{
			if (!Localization.localizationHasBeenSet)
			{
				Localization.language = PlayerPrefs.GetString("Language", "English");
			}
			return Localization.mDictionary;
		}
		set
		{
			Localization.localizationHasBeenSet = (value != null);
			Localization.mDictionary = value;
		}
	}

	// Token: 0x17000124 RID: 292
	// (get) Token: 0x06000AB5 RID: 2741 RVA: 0x0005E198 File Offset: 0x0005C398
	public static string[] knownLanguages
	{
		get
		{
			if (!Localization.localizationHasBeenSet)
			{
				Localization.LoadDictionary(PlayerPrefs.GetString("Language", "English"));
			}
			return Localization.mLanguages;
		}
	}

	// Token: 0x17000125 RID: 293
	// (get) Token: 0x06000AB6 RID: 2742 RVA: 0x0005E1CC File Offset: 0x0005C3CC
	// (set) Token: 0x06000AB7 RID: 2743 RVA: 0x0005E220 File Offset: 0x0005C420
	public static string language
	{
		get
		{
			if (string.IsNullOrEmpty(Localization.mLanguage))
			{
				string[] knownLanguages = Localization.knownLanguages;
				Localization.mLanguage = PlayerPrefs.GetString("Language", (knownLanguages == null) ? "English" : knownLanguages[0]);
				Localization.LoadAndSelect(Localization.mLanguage);
			}
			return Localization.mLanguage;
		}
		set
		{
			if (Localization.mLanguage != value)
			{
				Localization.mLanguage = value;
				Localization.LoadAndSelect(value);
			}
		}
	}

	// Token: 0x06000AB8 RID: 2744 RVA: 0x0005E240 File Offset: 0x0005C440
	private static bool LoadDictionary(string value)
	{
		TextAsset textAsset = (!Localization.localizationHasBeenSet) ? (Resources.Load("Localization", typeof(TextAsset)) as TextAsset) : null;
		Localization.localizationHasBeenSet = true;
		if (textAsset != null && Localization.LoadCSV(textAsset))
		{
			return true;
		}
		if (string.IsNullOrEmpty(value))
		{
			return false;
		}
		textAsset = (Resources.Load(value, typeof(TextAsset)) as TextAsset);
		if (textAsset != null)
		{
			Localization.Load(textAsset);
			return true;
		}
		return false;
	}

	// Token: 0x06000AB9 RID: 2745 RVA: 0x0005E2D0 File Offset: 0x0005C4D0
	private static bool LoadAndSelect(string value)
	{
		if (!string.IsNullOrEmpty(value))
		{
			if (Localization.mDictionary.Count == 0 && !Localization.LoadDictionary(value))
			{
				return false;
			}
			if (Localization.SelectLanguage(value))
			{
				return true;
			}
		}
		if (Localization.mOldDictionary.Count > 0)
		{
			return true;
		}
		Localization.mOldDictionary.Clear();
		Localization.mDictionary.Clear();
		if (string.IsNullOrEmpty(value))
		{
			PlayerPrefs.DeleteKey("Language");
		}
		return false;
	}

	// Token: 0x06000ABA RID: 2746 RVA: 0x0005E350 File Offset: 0x0005C550
	public static void Load(TextAsset asset)
	{
		ByteReader byteReader = new ByteReader(asset);
		Localization.Set(asset.name, byteReader.ReadDictionary());
	}

	// Token: 0x06000ABB RID: 2747 RVA: 0x0005E378 File Offset: 0x0005C578
	public static bool LoadCSV(TextAsset asset)
	{
		ByteReader byteReader = new ByteReader(asset);
		BetterList<string> betterList = byteReader.ReadCSV();
		if (betterList.size < 2)
		{
			return false;
		}
		betterList[0] = "KEY";
		if (!string.Equals(betterList[0], "KEY"))
		{
			Debug.LogError("Invalid localization CSV file. The first value is expected to be 'KEY', followed by language columns.\nInstead found '" + betterList[0] + "'", asset);
			return false;
		}
		Localization.mLanguages = new string[betterList.size - 1];
		for (int i = 0; i < Localization.mLanguages.Length; i++)
		{
			Localization.mLanguages[i] = betterList[i + 1];
		}
		Localization.mDictionary.Clear();
		while (betterList != null)
		{
			Localization.AddCSV(betterList);
			betterList = byteReader.ReadCSV();
		}
		return true;
	}

	// Token: 0x06000ABC RID: 2748 RVA: 0x0005E440 File Offset: 0x0005C640
	private static bool SelectLanguage(string language)
	{
		Localization.mLanguageIndex = -1;
		if (Localization.mDictionary.Count == 0)
		{
			return false;
		}
		string[] array;
		if (Localization.mDictionary.TryGetValue("KEY", out array))
		{
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i] == language)
				{
					Localization.mOldDictionary.Clear();
					Localization.mLanguageIndex = i;
					Localization.mLanguage = language;
					PlayerPrefs.SetString("Language", Localization.mLanguage);
					UIRoot.Broadcast("OnLocalize");
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x06000ABD RID: 2749 RVA: 0x0005E4D0 File Offset: 0x0005C6D0
	private static void AddCSV(BetterList<string> values)
	{
		if (values.size < 2)
		{
			return;
		}
		string[] array = new string[values.size - 1];
		for (int i = 1; i < values.size; i++)
		{
			array[i - 1] = values[i];
		}
		try
		{
			Localization.mDictionary.Add(values[0], array);
		}
		catch (Exception ex)
		{
			Debug.LogError("Unable to add '" + values[0] + "' to the Localization dictionary.\n" + ex.Message);
		}
	}

	// Token: 0x06000ABE RID: 2750 RVA: 0x0005E578 File Offset: 0x0005C778
	public static void Set(string languageName, Dictionary<string, string> dictionary)
	{
		Localization.mLanguage = languageName;
		PlayerPrefs.SetString("Language", Localization.mLanguage);
		Localization.mOldDictionary = dictionary;
		Localization.localizationHasBeenSet = false;
		Localization.mLanguageIndex = -1;
		Localization.mLanguages = new string[]
		{
			languageName
		};
		UIRoot.Broadcast("OnLocalize");
	}

	// Token: 0x06000ABF RID: 2751 RVA: 0x0005E5C8 File Offset: 0x0005C7C8
	public static string Get(string key)
	{
		if (!Localization.localizationHasBeenSet)
		{
			Localization.language = PlayerPrefs.GetString("Language", "English");
		}
		string key2 = key + " Mobile";
		string[] array;
		string result;
		if (Localization.mLanguageIndex != -1 && Localization.mDictionary.TryGetValue(key2, out array))
		{
			if (Localization.mLanguageIndex < array.Length)
			{
				return array[Localization.mLanguageIndex];
			}
		}
		else if (Localization.mOldDictionary.TryGetValue(key2, out result))
		{
			return result;
		}
		if (Localization.mLanguageIndex != -1 && Localization.mDictionary.TryGetValue(key, out array))
		{
			if (Localization.mLanguageIndex < array.Length)
			{
				return array[Localization.mLanguageIndex];
			}
		}
		else if (Localization.mOldDictionary.TryGetValue(key, out result))
		{
			return result;
		}
		return key;
	}

	// Token: 0x17000126 RID: 294
	// (get) Token: 0x06000AC0 RID: 2752 RVA: 0x0005E698 File Offset: 0x0005C898
	[Obsolete("Localization is now always active. You no longer need to check this property.")]
	public static bool isActive
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06000AC1 RID: 2753 RVA: 0x0005E69C File Offset: 0x0005C89C
	[Obsolete("Use Localization.Get instead")]
	public static string Localize(string key)
	{
		return Localization.Get(key);
	}

	// Token: 0x06000AC2 RID: 2754 RVA: 0x0005E6A4 File Offset: 0x0005C8A4
	public static bool Exists(string key)
	{
		if (!Localization.localizationHasBeenSet)
		{
			Localization.language = PlayerPrefs.GetString("Language", "English");
		}
		string key2 = key + " Mobile";
		return Localization.mDictionary.ContainsKey(key2) || Localization.mOldDictionary.ContainsKey(key2) || Localization.mDictionary.ContainsKey(key) || Localization.mOldDictionary.ContainsKey(key);
	}

	// Token: 0x040008D3 RID: 2259
	public static bool localizationHasBeenSet = false;

	// Token: 0x040008D4 RID: 2260
	private static string[] mLanguages = null;

	// Token: 0x040008D5 RID: 2261
	private static Dictionary<string, string> mOldDictionary = new Dictionary<string, string>();

	// Token: 0x040008D6 RID: 2262
	private static Dictionary<string, string[]> mDictionary = new Dictionary<string, string[]>();

	// Token: 0x040008D7 RID: 2263
	private static int mLanguageIndex = -1;

	// Token: 0x040008D8 RID: 2264
	private static string mLanguage;
}
