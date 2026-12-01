using System;
using System.Reflection;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x0200072E RID: 1838
public class FusionTuning : MonoBehaviour
{
	// Token: 0x17000743 RID: 1859
	// (get) Token: 0x060035C5 RID: 13765 RVA: 0x0012F5B0 File Offset: 0x0012D7B0
	// (set) Token: 0x060035C6 RID: 13766 RVA: 0x0012F5B8 File Offset: 0x0012D7B8
	public static FusionTuning Instance { get; private set; }

	// Token: 0x060035C7 RID: 13767 RVA: 0x0012F5C0 File Offset: 0x0012D7C0
	public void Awake()
	{
		FusionTuning.Instance = this;
		base.name = "FusionTuning";
	}

	// Token: 0x060035C8 RID: 13768 RVA: 0x0012F5D4 File Offset: 0x0012D7D4
	public void LoadTuningData()
	{
		TuningManager tuningManager = Hub.Instance.TuningManager;
		foreach (FieldInfo fieldInfo in base.GetType().GetFields(BindingFlags.Instance | BindingFlags.Public))
		{
			if (fieldInfo.FieldType.IsPrimitive || fieldInfo.FieldType == typeof(string) || fieldInfo.FieldType.IsEnum)
			{
				string name = "tuning." + StringUtil.SafeKey(fieldInfo.Name);
				tuningManager.Apply(this, fieldInfo, name);
			}
		}
	}

	// Token: 0x04003E70 RID: 15984
	[EB.Serializable(Tag = "se")]
	public int SignificantEvents = 6;

	// Token: 0x04003E71 RID: 15985
	[EB.Serializable(Tag = "dp")]
	public float DaysUntilPrompt = 1f;

	// Token: 0x04003E72 RID: 15986
	[EB.Serializable(Tag = "up")]
	public int UsesUntilPrompt = 2;

	// Token: 0x04003E73 RID: 15987
	[EB.Serializable(Tag = "tr")]
	public float TimeBeforeReminding = 1f;

	// Token: 0x04003E74 RID: 15988
	[EB.Serializable(Tag = "iou")]
	public bool ImmediateOverworldUI = true;
}
