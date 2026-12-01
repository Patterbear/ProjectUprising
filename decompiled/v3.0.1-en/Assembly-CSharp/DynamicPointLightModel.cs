using System;
using UnityEngine;

// Token: 0x0200070A RID: 1802
[Serializable]
public class DynamicPointLightModel : BaseDataModel
{
	// Token: 0x0600355B RID: 13659 RVA: 0x0012B978 File Offset: 0x00129B78
	public override string GetName()
	{
		return this.lightProfileName;
	}

	// Token: 0x0600355C RID: 13660 RVA: 0x0012B980 File Offset: 0x00129B80
	public override void SetName(string newName)
	{
		if (this.lightProfileName != newName)
		{
			base.SetTrueNeedSaveDictionaries();
		}
		this.lightProfileName = newName;
	}

	// Token: 0x0600355D RID: 13661 RVA: 0x0012B9A0 File Offset: 0x00129BA0
	public override int GetId()
	{
		return this.id;
	}

	// Token: 0x0600355E RID: 13662 RVA: 0x0012B9A8 File Offset: 0x00129BA8
	public override void SetId(int id)
	{
		this.id = id;
	}

	// Token: 0x04003D6A RID: 15722
	public int id;

	// Token: 0x04003D6B RID: 15723
	public string lightProfileName = "New Dynamic Light Model";

	// Token: 0x04003D6C RID: 15724
	public float intensityMultiplier = 1f;

	// Token: 0x04003D6D RID: 15725
	public Gradient gradient = new Gradient();

	// Token: 0x04003D6E RID: 15726
	public AnimationCurve intensity = new AnimationCurve();

	// Token: 0x04003D6F RID: 15727
	public float IntensityFallOffDistance = 1f;

	// Token: 0x04003D70 RID: 15728
	public DynamicPointLightInstance.LightPool pool;

	// Token: 0x04003D71 RID: 15729
	public float CycleTime = 1f;

	// Token: 0x04003D72 RID: 15730
	public bool AutoPlay = true;

	// Token: 0x04003D73 RID: 15731
	public bool OneShot = true;

	// Token: 0x04003D74 RID: 15732
	public bool isLowPriority;
}
