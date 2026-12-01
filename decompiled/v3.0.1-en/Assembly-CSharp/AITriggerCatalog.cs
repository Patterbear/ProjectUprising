using System;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x02000192 RID: 402
public class AITriggerCatalog
{
	// Token: 0x06000F07 RID: 3847 RVA: 0x0007F2D0 File Offset: 0x0007D4D0
	private AITriggerCatalog()
	{
		UnityEngine.Object[] array = FusionLoader.LoadAll<FsmTemplate>("Bundles/AI/Triggers/", eFileExtension.ASSET);
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] is FsmTemplate)
			{
				this._aiTriggers.Add((FsmTemplate)array[i]);
			}
		}
	}

	// Token: 0x17000231 RID: 561
	// (get) Token: 0x06000F09 RID: 3849 RVA: 0x0007F334 File Offset: 0x0007D534
	public static AITriggerCatalog Instance
	{
		get
		{
			if (AITriggerCatalog._instance == null)
			{
				AITriggerCatalog._instance = new AITriggerCatalog();
			}
			return AITriggerCatalog._instance;
		}
	}

	// Token: 0x06000F0A RID: 3850 RVA: 0x0007F350 File Offset: 0x0007D550
	public FsmTemplate[] GetAllTriggers()
	{
		return this._aiTriggers.ToArray();
	}

	// Token: 0x06000F0B RID: 3851 RVA: 0x0007F360 File Offset: 0x0007D560
	public FsmTemplate GetTrigger(string name)
	{
		for (int i = 0; i < this._aiTriggers.Count; i++)
		{
			if (this._aiTriggers[i].name == name)
			{
				return this._aiTriggers[i];
			}
		}
		return null;
	}

	// Token: 0x04000BF7 RID: 3063
	private static AITriggerCatalog _instance;

	// Token: 0x04000BF8 RID: 3064
	private List<FsmTemplate> _aiTriggers = new List<FsmTemplate>();
}
