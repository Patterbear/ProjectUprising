using System;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x02000A00 RID: 2560
public class LocalizationDebugMenuHUDLogic : FusionScreenUI
{
	// Token: 0x17000CBD RID: 3261
	// (get) Token: 0x06004E17 RID: 19991 RVA: 0x00191444 File Offset: 0x0018F644
	public override bool IsFullscreen
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000CBE RID: 3262
	// (get) Token: 0x06004E18 RID: 19992 RVA: 0x00191448 File Offset: 0x0018F648
	public override bool HasUIBlocker
	{
		get
		{
			return true;
		}
	}

	// Token: 0x17000CBF RID: 3263
	// (get) Token: 0x06004E19 RID: 19993 RVA: 0x0019144C File Offset: 0x0018F64C
	// (set) Token: 0x06004E1A RID: 19994 RVA: 0x00191454 File Offset: 0x0018F654
	public static int FontSize
	{
		get
		{
			return LocalizationDebugMenuHUDLogic._fontSize;
		}
		set
		{
			LocalizationDebugMenuHUDLogic._fontSize = value;
			if (LocalizationDebugMenuHUDLogic.HasTestScreenBeenCreated())
			{
				LocalizationDebugMenuHUDLogic._testScreen.SetDisplaySettings();
			}
		}
	}

	// Token: 0x17000CC0 RID: 3264
	// (get) Token: 0x06004E1B RID: 19995 RVA: 0x00191470 File Offset: 0x0018F670
	// (set) Token: 0x06004E1C RID: 19996 RVA: 0x00191478 File Offset: 0x0018F678
	public static int FontToDisplay
	{
		get
		{
			return LocalizationDebugMenuHUDLogic._fontToDisplay;
		}
		private set
		{
			LocalizationDebugMenuHUDLogic._fontToDisplay = value;
			if (LocalizationDebugMenuHUDLogic.HasTestScreenBeenCreated())
			{
				LocalizationDebugMenuHUDLogic._testScreen.SetDisplaySettings();
			}
		}
	}

	// Token: 0x17000CC1 RID: 3265
	// (get) Token: 0x06004E1D RID: 19997 RVA: 0x00191494 File Offset: 0x0018F694
	// (set) Token: 0x06004E1E RID: 19998 RVA: 0x0019149C File Offset: 0x0018F69C
	public static Color FontColor
	{
		get
		{
			return LocalizationDebugMenuHUDLogic._fontColor;
		}
		set
		{
			LocalizationDebugMenuHUDLogic._fontColor = value;
		}
	}

	// Token: 0x06004E1F RID: 19999 RVA: 0x001914A4 File Offset: 0x0018F6A4
	public static void DisplayNexFont()
	{
		if (LocalizationDebugMenuHUDLogic.HasTestScreenBeenCreated())
		{
			LocalizationDebugMenuHUDLogic._fontToDisplay = ++LocalizationDebugMenuHUDLogic._fontToDisplay % LocalizationDebugMenuHUDLogic._testScreen.fontScreens.Count;
			LocalizationDebugMenuHUDLogic._testScreen.SetDisplaySettings();
		}
	}

	// Token: 0x06004E20 RID: 20000 RVA: 0x001914E8 File Offset: 0x0018F6E8
	public static string GetCurrentFontDisplayed()
	{
		if (LocalizationDebugMenuHUDLogic.HasTestScreenBeenCreated() && LocalizationDebugMenuHUDLogic._fontToDisplay >= 0 && LocalizationDebugMenuHUDLogic._fontToDisplay < LocalizationDebugMenuHUDLogic._testScreen.fontScreens.Count)
		{
			return LocalizationDebugMenuHUDLogic._testScreen.fontScreens[LocalizationDebugMenuHUDLogic._fontToDisplay];
		}
		return string.Empty;
	}

	// Token: 0x06004E21 RID: 20001 RVA: 0x00191540 File Offset: 0x0018F740
	public static void ShowLocalizationDebugMenuHUDLogic()
	{
		LocalizationDebugMenuHUDLogic.CreateLocalizationDebugMenuHUDLogic();
		NGUITools.SetActive(LocalizationDebugMenuHUDLogic._testScreen.gameObject, true);
		LocalizationDebugMenuHUDLogic._testScreen.SetUpDisplayStrings();
	}

	// Token: 0x06004E22 RID: 20002 RVA: 0x00191564 File Offset: 0x0018F764
	public static void ResetDisplayStrings()
	{
		if (LocalizationDebugMenuHUDLogic.HasTestScreenBeenCreated())
		{
			LocalizationDebugMenuHUDLogic._testScreen.SetUpDisplayStrings();
		}
	}

	// Token: 0x06004E23 RID: 20003 RVA: 0x0019157C File Offset: 0x0018F77C
	public static bool HasTestScreenBeenCreated()
	{
		return null != LocalizationDebugMenuHUDLogic._testScreen;
	}

	// Token: 0x06004E24 RID: 20004 RVA: 0x0019158C File Offset: 0x0018F78C
	private static void CreateLocalizationDebugMenuHUDLogic()
	{
		if (null == LocalizationDebugMenuHUDLogic._testScreen)
		{
			GameObject gameObject = UIHierarchyHelper.Instance.LoadAndPlace("UIPrefabs/Localization_Debug/UI_LocalizationDebugMenu", UIHierarchyHelper.eUIType.NewPanel, null, false);
			if (null != gameObject)
			{
				LocalizationDebugMenuHUDLogic._testScreen = gameObject.GetComponent<LocalizationDebugMenuHUDLogic>();
			}
		}
	}

	// Token: 0x06004E25 RID: 20005 RVA: 0x001915DC File Offset: 0x0018F7DC
	private void CreateGridLines(int numGridLines)
	{
		this.grid.MakeAllDisplayLinesInvisible();
		for (int i = 0; i < numGridLines; i++)
		{
			GameObject gameObject = Assets.Load<GameObject>("UIPrefabs/Localization_Debug/UI_ListedLocalizationText");
			this.PopulateFontList(gameObject.GetComponent<ListedLocalizationTextUI>());
			this.grid.GetOrCreateDisplayLine(i, gameObject);
		}
	}

	// Token: 0x06004E26 RID: 20006 RVA: 0x0019162C File Offset: 0x0018F82C
	private void PopulateFontList(ListedLocalizationTextUI textUI)
	{
		if (this.fontScreens.Count != 0)
		{
			return;
		}
		for (int i = 0; i < textUI.fontDisplays.Count; i++)
		{
			this.fontScreens.Add(textUI.fontDisplays[i].name);
		}
	}

	// Token: 0x06004E27 RID: 20007 RVA: 0x00191684 File Offset: 0x0018F884
	private void SetUpDisplayStrings()
	{
		List<string> list = new List<string>
		{
			"ID_localization.canary.language.1",
			"ID_localization.canary.language.2",
			"ID_localization.canary.language.3",
			"ID_localization.canary.special.1",
			"ID_localization.canary.special.2",
			"ID_localization.canary.newlines.1",
			"ID_localization.canary.newlines.2",
			"ID_localization.canary.newlines.3",
			"ID_localization.canary.newlines.4"
		};
		List<string> list2 = new List<string>
		{
			"ID_localization.canary.parameters.1",
			"ID_localization.canary.parameters.2",
			"ID_localization.canary.parameters.3"
		};
		this.CreateGridLines(list.Count + list2.Count);
		this.CacheLabels();
		this.SetDisplaySettings();
		for (int i = 0; i < this._fontScreenInternals.Count; i++)
		{
			int num = 0;
			for (int j = 0; j < list.Count; j++)
			{
				this._fontScreenInternals[i]._IdLabels[num++].LiteralText = list[j];
			}
			int num2 = num;
			for (int k = 0; k < num2; k++)
			{
				this._fontScreenInternals[i]._textLabels[k].text = this._fontScreenInternals[i]._IdLabels[k].text;
			}
			this._fontScreenInternals[i]._IdLabels[num].LiteralText = list2[0];
			this._fontScreenInternals[i]._textLabels[num].SetFormattedText(this._fontScreenInternals[i]._IdLabels[num].text, new object[]
			{
				0.0
			});
			num++;
			this._fontScreenInternals[i]._IdLabels[num].LiteralText = list2[1];
			this._fontScreenInternals[i]._textLabels[num].SetFormattedText(this._fontScreenInternals[i]._IdLabels[num].text, new object[]
			{
				0.0,
				1.1
			});
			num++;
			this._fontScreenInternals[i]._IdLabels[num].LiteralText = list2[2];
			this._fontScreenInternals[i]._textLabels[num].SetFormattedText(this._fontScreenInternals[i]._IdLabels[num].text, new object[]
			{
				0.0,
				1.1,
				2.2
			});
			num++;
		}
	}

	// Token: 0x06004E28 RID: 20008 RVA: 0x001919A0 File Offset: 0x0018FBA0
	private void CacheLabels()
	{
		this._fontScreenInternals.Clear();
		for (int i = 0; i < this.fontScreens.Count; i++)
		{
			this._fontScreenInternals.Add(new LocalizationDebugMenuHUDLogic.DisplayFontScreen());
			for (int j = 0; j < this.grid.transform.childCount; j++)
			{
				GameObject gameObject = this.grid.transform.GetChild(j).gameObject;
				ListedLocalizationTextUI component = gameObject.GetComponent<ListedLocalizationTextUI>();
				Transform transform = component.fontDisplays[i].transform.GetChild(0).FindChild("ID");
				if (null != transform)
				{
					this._fontScreenInternals[i]._IdLabels.Add(transform.gameObject.GetComponent<UILabel>());
				}
				Transform transform2 = component.fontDisplays[i].transform.GetChild(0).FindChild("Label");
				if (null != transform2)
				{
					this._fontScreenInternals[i]._textLabels.Add(transform2.gameObject.GetComponent<UILabel>());
				}
			}
		}
	}

	// Token: 0x06004E29 RID: 20009 RVA: 0x00191ACC File Offset: 0x0018FCCC
	private void SetDisplaySettings()
	{
		for (int i = 0; i < this._fontScreenInternals.Count; i++)
		{
			for (int j = 0; j < this._fontScreenInternals[i]._textLabels.Count; j++)
			{
				this._fontScreenInternals[i]._textLabels[j].fontSize = LocalizationDebugMenuHUDLogic._fontSize;
				this._fontScreenInternals[i]._textLabels[j].color = LocalizationDebugMenuHUDLogic._fontColor;
				NGUITools.SetActive(this._fontScreenInternals[i]._textLabels[j].gameObject, i == LocalizationDebugMenuHUDLogic._fontToDisplay);
				NGUITools.SetActive(this._fontScreenInternals[i]._IdLabels[j].gameObject, i == LocalizationDebugMenuHUDLogic._fontToDisplay);
			}
		}
	}

	// Token: 0x0400526B RID: 21099
	public UIGrid grid;

	// Token: 0x0400526C RID: 21100
	private List<string> fontScreens = new List<string>();

	// Token: 0x0400526D RID: 21101
	private List<LocalizationDebugMenuHUDLogic.DisplayFontScreen> _fontScreenInternals = new List<LocalizationDebugMenuHUDLogic.DisplayFontScreen>();

	// Token: 0x0400526E RID: 21102
	private static LocalizationDebugMenuHUDLogic _testScreen;

	// Token: 0x0400526F RID: 21103
	private static int _fontSize = 26;

	// Token: 0x04005270 RID: 21104
	private static int _fontToDisplay = 0;

	// Token: 0x04005271 RID: 21105
	private static Color _fontColor = Color.yellow;

	// Token: 0x02000A01 RID: 2561
	private class DisplayFontScreen
	{
		// Token: 0x04005272 RID: 21106
		public List<UILabel> _IdLabels = new List<UILabel>();

		// Token: 0x04005273 RID: 21107
		public List<UILabel> _textLabels = new List<UILabel>();
	}
}
