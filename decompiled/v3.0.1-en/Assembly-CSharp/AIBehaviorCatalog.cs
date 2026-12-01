using System;
using System.Collections.Generic;
using BehaviorDesigner.Runtime;
using EB;
using UnityEngine;

// Token: 0x02000191 RID: 401
public class AIBehaviorCatalog
{
	// Token: 0x06000F02 RID: 3842 RVA: 0x0007F1D4 File Offset: 0x0007D3D4
	private AIBehaviorCatalog()
	{
		UnityEngine.Object[] array = FusionLoader.LoadAll<ExternalBehaviorTree>("Bundles/AI/Behaviors/", eFileExtension.ASSET);
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] is ExternalBehaviorTree && !array[i].name.Contains("SubTree"))
			{
				this._aiBehaviorTrees.Add((ExternalBehaviorTree)array[i]);
			}
		}
	}

	// Token: 0x17000230 RID: 560
	// (get) Token: 0x06000F04 RID: 3844 RVA: 0x0007F250 File Offset: 0x0007D450
	public static AIBehaviorCatalog Instance
	{
		get
		{
			if (AIBehaviorCatalog._instance == null)
			{
				AIBehaviorCatalog._instance = new AIBehaviorCatalog();
			}
			return AIBehaviorCatalog._instance;
		}
	}

	// Token: 0x06000F05 RID: 3845 RVA: 0x0007F26C File Offset: 0x0007D46C
	public ExternalBehaviorTree[] GetAllTrees()
	{
		return this._aiBehaviorTrees.ToArray();
	}

	// Token: 0x06000F06 RID: 3846 RVA: 0x0007F27C File Offset: 0x0007D47C
	public ExternalBehaviorTree GetTree(string name)
	{
		for (int i = 0; i < this._aiBehaviorTrees.Count; i++)
		{
			if (this._aiBehaviorTrees[i].name == name)
			{
				return this._aiBehaviorTrees[i];
			}
		}
		return null;
	}

	// Token: 0x04000BF5 RID: 3061
	private static AIBehaviorCatalog _instance;

	// Token: 0x04000BF6 RID: 3062
	private List<ExternalBehaviorTree> _aiBehaviorTrees = new List<ExternalBehaviorTree>();
}
