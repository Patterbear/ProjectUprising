using System;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x0200043E RID: 1086
[System.Serializable]
public class GlobalConditionalConversationData : ScriptableObject
{
	// Token: 0x170004FA RID: 1274
	// (get) Token: 0x06002324 RID: 8996 RVA: 0x000D6D9C File Offset: 0x000D4F9C
	public static GlobalConditionalConversationData Instance
	{
		get
		{
			if (GlobalConditionalConversationData._instance == null)
			{
				GlobalConditionalConversationData._instance = FusionLoader.Load<GlobalConditionalConversationData>(GlobalConditionalConversationData.GetDataPath(), eFileExtension.ASSET);
			}
			return GlobalConditionalConversationData._instance;
		}
	}

	// Token: 0x06002325 RID: 8997 RVA: 0x000D6DC4 File Offset: 0x000D4FC4
	public static string GetDataPath()
	{
		return "Bundles/DataModels/GlobalConditionalConversationData";
	}

	// Token: 0x04002F6A RID: 12138
	public static GlobalConditionalConversationData _instance;

	// Token: 0x04002F6B RID: 12139
	public List<int> globalConditions = new List<int>();
}
