using System;
using EB;
using UnityEngine;

// Token: 0x02000372 RID: 882
public static class TitleSequenceEnumExtensions
{
	// Token: 0x06001F56 RID: 8022 RVA: 0x000CA244 File Offset: 0x000C8444
	public static GameObject[] LoadTitleSequencePrefabs(this eTitleSequence title)
	{
		string[] titlePaths = title.GetTitlePaths();
		GameObject[] array = new GameObject[titlePaths.Length];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = UIHierarchyHelper.Instance.LoadAndPlace(titlePaths[i], UIHierarchyHelper.eUIType.None, new UIAnchor.Side?(UIAnchor.Side.Center), true);
			if (array[i] != null)
			{
				array[i].SetActive(false);
			}
			else
			{
				DebugSystem.LogError("Failed to place title sequence");
			}
		}
		return array;
	}

	// Token: 0x06001F57 RID: 8023 RVA: 0x000CA2B4 File Offset: 0x000C84B4
	public static string[] GetTitlePaths(this eTitleSequence title)
	{
		Language localizationLanguage = Localizer.GetLocalizationLanguage();
		switch (title)
		{
		case eTitleSequence.Act1Title:
			return TitleSequenceEnumExtensions.LocalizedTitlePaths(TitleSequenceEnumExtensions._act1Title, localizationLanguage);
		case eTitleSequence.Act2Title:
			return TitleSequenceEnumExtensions.LocalizedTitlePaths(TitleSequenceEnumExtensions._act2Title, localizationLanguage);
		case eTitleSequence.Act2CityFall:
			return TitleSequenceEnumExtensions.LocalizedTitlePaths(TitleSequenceEnumExtensions._act2CityFall, localizationLanguage);
		default:
			return TitleSequenceEnumExtensions.LocalizedTitlePaths(TitleSequenceEnumExtensions._act1Title, localizationLanguage);
		}
	}

	// Token: 0x06001F58 RID: 8024 RVA: 0x000CA314 File Offset: 0x000C8514
	public static FusionAudio.eEvent GetSequenceAudioEvent(this eTitleSequence title)
	{
		switch (title)
		{
		case eTitleSequence.Act2Title:
			return FusionAudio.eEvent.Music_TitleSequenceAct2;
		case eTitleSequence.Act2CityFall:
			return FusionAudio.eEvent.Music_TitleSequenceAct2CityFall;
		}
		return FusionAudio.eEvent.Music_TitleSequence;
	}

	// Token: 0x06001F59 RID: 8025 RVA: 0x000CA34C File Offset: 0x000C854C
	public static FusionAudio.eEvent GetShipAudioEvent(this eTitleSequence title)
	{
		switch (title)
		{
		case eTitleSequence.Act2Title:
			return FusionAudio.eEvent.Music_TitleShipAct2;
		case eTitleSequence.Act2CityFall:
			return FusionAudio.eEvent.Music_TitleShipAct2CityFall;
		}
		return FusionAudio.eEvent.Music_TitleShip;
	}

	// Token: 0x06001F5A RID: 8026 RVA: 0x000CA388 File Offset: 0x000C8588
	private static string[] LocalizedTitlePaths(TitleSequenceData[] data, Language language)
	{
		switch (language)
		{
		case Language.English:
			return TitleSequenceEnumExtensions.AddLocalizedToPaths(data, "_EN");
		case Language.French:
			return TitleSequenceEnumExtensions.AddLocalizedToPaths(data, "_FR");
		case Language.Italian:
			return TitleSequenceEnumExtensions.AddLocalizedToPaths(data, "_IT");
		case Language.German:
			return TitleSequenceEnumExtensions.AddLocalizedToPaths(data, "_DE");
		case Language.Spanish:
			return TitleSequenceEnumExtensions.AddLocalizedToPaths(data, "_ES");
		case Language.Portuguese:
			return TitleSequenceEnumExtensions.AddLocalizedToPaths(data, "_PT");
		case Language.Russian:
			return TitleSequenceEnumExtensions.AddLocalizedToPaths(data, "_RU");
		case Language.Korean:
			return TitleSequenceEnumExtensions.AddLocalizedToPaths(data, "_KO");
		case Language.Japanese:
			return TitleSequenceEnumExtensions.AddLocalizedToPaths(data, "_JA");
		case Language.Turkish:
			return TitleSequenceEnumExtensions.AddLocalizedToPaths(data, "_TR");
		}
		return TitleSequenceEnumExtensions.AddLocalizedToPaths(data, "_EN");
	}

	// Token: 0x06001F5B RID: 8027 RVA: 0x000CA468 File Offset: 0x000C8668
	private static string[] AddLocalizedToPaths(TitleSequenceData[] data, string loc)
	{
		string[] array = new string[data.Length];
		for (int i = 0; i < array.Length; i++)
		{
			switch (data[i].loc)
			{
			case eTitleLocalizationStyle.none:
				array[i] = data[i].path;
				break;
			case eTitleLocalizationStyle.localizated:
				array[i] = data[i].path;
				break;
			case eTitleLocalizationStyle.legacy:
				array[i] = data[i].path + loc;
				break;
			default:
				array[i] = data[i].path;
				break;
			}
		}
		return array;
	}

	// Token: 0x040017F8 RID: 6136
	public const string uiTitlePauseScreen = "Bundles/TitleSequences/UI_TitleSequence_Overlay";

	// Token: 0x040017F9 RID: 6137
	private static readonly TitleSequenceData[] _act1Title = new TitleSequenceData[]
	{
		new TitleSequenceData("Bundles/TitleSequences/UI_TitleSequence_Act1_Crawl", eTitleLocalizationStyle.localizated),
		new TitleSequenceData("Bundles/TitleSequences/UI_TitleSequence_StarField", eTitleLocalizationStyle.none),
		new TitleSequenceData("Bundles/TitleSequences/UI_TitleSequence_Act1_Cine", eTitleLocalizationStyle.none)
	};

	// Token: 0x040017FA RID: 6138
	private static readonly TitleSequenceData[] _act2Title = new TitleSequenceData[]
	{
		new TitleSequenceData("Bundles/TitleSequences/UI_TitleSequence_Act2_Crawl", eTitleLocalizationStyle.localizated),
		new TitleSequenceData("Bundles/TitleSequences/UI_TitleSequence_StarField", eTitleLocalizationStyle.none),
		new TitleSequenceData("Bundles/TitleSequences/UI_TitleSequence_Act2_Cine", eTitleLocalizationStyle.none)
	};

	// Token: 0x040017FB RID: 6139
	private static readonly TitleSequenceData[] _act2CityFall = new TitleSequenceData[]
	{
		new TitleSequenceData("Bundles/TitleSequences/UI_SequenceCine_Act2_CityFalling", eTitleLocalizationStyle.none)
	};
}
