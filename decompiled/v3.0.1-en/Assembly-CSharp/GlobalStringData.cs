using System;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x02000443 RID: 1091
[System.Serializable]
public class GlobalStringData : ScriptableObject
{
	// Token: 0x170004FD RID: 1277
	// (get) Token: 0x06002330 RID: 9008 RVA: 0x000D6F18 File Offset: 0x000D5118
	// (set) Token: 0x06002331 RID: 9009 RVA: 0x000D6F20 File Offset: 0x000D5120
	public bool GlobalStringDataVisible
	{
		get
		{
			return this._isGlobalStringDataVisible;
		}
		set
		{
			this._isGlobalStringDataVisible = value;
		}
	}

	// Token: 0x06002332 RID: 9010 RVA: 0x000D6F2C File Offset: 0x000D512C
	public static string GetKeyFromCommentedKey(string key)
	{
		return Localizer.GetKeyfromCommentedKey(key);
	}

	// Token: 0x06002333 RID: 9011 RVA: 0x000D6F34 File Offset: 0x000D5134
	public static string GetLocalizedString(string key, bool replaceTokens = true)
	{
		if (replaceTokens)
		{
			return StringUtils.ReplaceTokens(Localizer.GetString(key));
		}
		return Localizer.GetString(key);
	}

	// Token: 0x06002334 RID: 9012 RVA: 0x000D6F50 File Offset: 0x000D5150
	public static string GetLocalizedGender(eGender playerGender)
	{
		string str = string.Format("{0}{1}", "ID_", playerGender.ToString());
		return StringUtils.GetLocalized(str);
	}

	// Token: 0x06002335 RID: 9013 RVA: 0x000D6F80 File Offset: 0x000D5180
	public static string GetLocalizedClass(eClass playerClass)
	{
		string str = string.Format("{0}{1}", "ID_", playerClass.ToString().ToUpper());
		return StringUtils.GetLocalized(str);
	}

	// Token: 0x06002336 RID: 9014 RVA: 0x000D6FB4 File Offset: 0x000D51B4
	public static string GetLocalizedQuantity(string key, int quantity)
	{
		if (quantity == 1)
		{
			return Localizer.Format(key, new object[]
			{
				quantity
			});
		}
		return Localizer.Format(key + "_PLURAL", new object[]
		{
			quantity
		});
	}

	// Token: 0x170004FE RID: 1278
	// (get) Token: 0x06002337 RID: 9015 RVA: 0x000D7000 File Offset: 0x000D5200
	public static GlobalStringData Instance
	{
		get
		{
			if (GlobalStringData._instance == null)
			{
				GlobalStringData._instance = FusionLoader.Load<GlobalStringData>("Bundles/DataModels/GlobalStringData", eFileExtension.ASSET);
			}
			return GlobalStringData._instance;
		}
	}

	// Token: 0x06002338 RID: 9016 RVA: 0x000D7028 File Offset: 0x000D5228
	public string GetRandomLoadingTip()
	{
		List<GlobalStringData.LoadingScreenTip> list = new List<GlobalStringData.LoadingScreenTip>();
		int num = 0;
		for (int i = 0; i < this.loadingScreenTips.Count; i++)
		{
			if (this.loadingScreenTips[i] != null && this.loadingScreenTips[i].Evaluate())
			{
				list.Add(this.loadingScreenTips[i]);
				num += this.loadingScreenTips[i].weight;
			}
		}
		int num2 = UnityEngine.Random.Range(0, num);
		int num3 = 0;
		for (int j = 0; j < list.Count; j++)
		{
			if (num2 >= num3 && num2 < num3 + list[j].weight)
			{
				return list[j].tip;
			}
			num3 += list[j].weight;
		}
		return string.Empty;
	}

	// Token: 0x04002F76 RID: 12150
	public List<GlobalStringData.LoadingScreenTip> loadingScreenTips;

	// Token: 0x04002F77 RID: 12151
	public List<string> actNames;

	// Token: 0x04002F78 RID: 12152
	[Parameter("Inventory Full", "Game Messages")]
	public string inventoryFullText;

	// Token: 0x04002F79 RID: 12153
	public List<string> generalStringPairs = new List<string>();

	// Token: 0x04002F7A RID: 12154
	private Dictionary<string, string> _generalStringTable;

	// Token: 0x04002F7B RID: 12155
	private bool _isGlobalStringDataVisible;

	// Token: 0x04002F7C RID: 12156
	public static GlobalStringData _instance;

	// Token: 0x02000444 RID: 1092
	[System.Serializable]
	public class LoadingScreenTip
	{
		// Token: 0x0600233A RID: 9018 RVA: 0x000D7120 File Offset: 0x000D5320
		public bool Evaluate()
		{
			return this.conditions.EvaluateConditions();
		}

		// Token: 0x04002F7D RID: 12157
		public string tip;

		// Token: 0x04002F7E RID: 12158
		public int weight = 1;

		// Token: 0x04002F7F RID: 12159
		public ConditionSets conditions;
	}
}
