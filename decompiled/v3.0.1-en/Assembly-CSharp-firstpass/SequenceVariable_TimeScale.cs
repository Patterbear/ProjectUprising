using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000451 RID: 1105
[MenuItem(Path = "Variables/TimeScale", VariableType = typeof(float))]
public class SequenceVariable_TimeScale : Variable
{
	// Token: 0x170002F6 RID: 758
	// (get) Token: 0x06001AD3 RID: 6867 RVA: 0x0007353C File Offset: 0x0007173C
	// (set) Token: 0x06001AD4 RID: 6868 RVA: 0x00073548 File Offset: 0x00071748
	public override object Value
	{
		get
		{
			return Time.timeScale;
		}
		set
		{
			Time.timeScale = (float)value;
			base.ValueChanged();
		}
	}

	// Token: 0x06001AD5 RID: 6869 RVA: 0x0007355C File Offset: 0x0007175C
	public override void Init()
	{
		base.Init();
	}

	// Token: 0x06001AD6 RID: 6870 RVA: 0x00073564 File Offset: 0x00071764
	public override void Dispose()
	{
		base.Dispose();
	}
}
