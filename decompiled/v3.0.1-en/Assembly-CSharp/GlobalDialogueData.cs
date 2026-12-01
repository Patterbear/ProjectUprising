using System;
using EB;
using UnityEngine;

// Token: 0x0200043F RID: 1087
[System.Serializable]
public class GlobalDialogueData : ScriptableObject
{
	// Token: 0x170004FB RID: 1275
	// (get) Token: 0x06002327 RID: 8999 RVA: 0x000D6DD4 File Offset: 0x000D4FD4
	public static GlobalDialogueData Instance
	{
		get
		{
			if (GlobalDialogueData._instance == null)
			{
				GlobalDialogueData._instance = FusionLoader.Load<GlobalDialogueData>(GlobalDialogueData.GetDataPath(), eFileExtension.ASSET);
			}
			return GlobalDialogueData._instance;
		}
	}

	// Token: 0x06002328 RID: 9000 RVA: 0x000D6DFC File Offset: 0x000D4FFC
	public static string GetDataPath()
	{
		return "Bundles/DataModels/GlobalDialogueData";
	}

	// Token: 0x04002F6C RID: 12140
	public static GlobalDialogueData _instance;

	// Token: 0x04002F6D RID: 12141
	public CameraLerp defaultDialogueLerp;
}
