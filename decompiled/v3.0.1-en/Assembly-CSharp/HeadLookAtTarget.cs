using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020001FE RID: 510
[ExecuteInEditMode]
public class HeadLookAtTarget : MonoBehaviour
{
	// Token: 0x060011B1 RID: 4529 RVA: 0x0008A054 File Offset: 0x00088254
	private void Awake()
	{
		if (!HeadLookAtTarget._lookAtTargets.ContainsKey(this.TargetName))
		{
			HeadLookAtTarget._lookAtTargets.Add(this.TargetName, this);
		}
		else
		{
			DebugSystem.LogError("HeadLookAtTarget: Duplicate entry for HeadLookAtTarget " + this.TargetName);
		}
	}

	// Token: 0x060011B2 RID: 4530 RVA: 0x0008A0A4 File Offset: 0x000882A4
	private void OnDestroy()
	{
		if (HeadLookAtTarget._lookAtTargets.ContainsKey(this.TargetName))
		{
			HeadLookAtTarget._lookAtTargets.Remove(this.TargetName);
		}
	}

	// Token: 0x060011B3 RID: 4531 RVA: 0x0008A0D8 File Offset: 0x000882D8
	public static HeadLookAtTarget FindByName(string name)
	{
		HeadLookAtTarget result = null;
		if (string.IsNullOrEmpty(name) || !HeadLookAtTarget._lookAtTargets.TryGetValue(name, out result))
		{
			DebugSystem.LogError("HeadLookAtTarget: Can't find target with name: " + name);
		}
		return result;
	}

	// Token: 0x04000DE5 RID: 3557
	public string TargetName;

	// Token: 0x04000DE6 RID: 3558
	private static Dictionary<string, HeadLookAtTarget> _lookAtTargets = new Dictionary<string, HeadLookAtTarget>();
}
