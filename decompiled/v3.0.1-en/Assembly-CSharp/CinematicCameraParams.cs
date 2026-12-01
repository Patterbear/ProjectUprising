using System;
using UnityEngine;

// Token: 0x0200029F RID: 671
[Serializable]
public class CinematicCameraParams : CameraParams
{
	// Token: 0x060015C5 RID: 5573 RVA: 0x0009E9EC File Offset: 0x0009CBEC
	public override int GetId()
	{
		return this.uid;
	}

	// Token: 0x060015C6 RID: 5574 RVA: 0x0009E9F4 File Offset: 0x0009CBF4
	public override void SetId(int id)
	{
		if (this.uid != id)
		{
			base.SetTrueNeedSaveDictionaries();
		}
		this.uid = id;
	}

	// Token: 0x060015C7 RID: 5575 RVA: 0x0009EA10 File Offset: 0x0009CC10
	public override string GetName()
	{
		return this.internalName;
	}

	// Token: 0x060015C8 RID: 5576 RVA: 0x0009EA18 File Offset: 0x0009CC18
	public override void SetName(string newName)
	{
		if (this.internalName != newName)
		{
			base.SetTrueNeedSaveDictionaries();
		}
		this.internalName = newName;
	}

	// Token: 0x060015C9 RID: 5577 RVA: 0x0009EA38 File Offset: 0x0009CC38
	public static CinematicCameraParams Create()
	{
		CinematicCameraParams cinematicCameraParams = (CinematicCameraParams)ScriptableObject.CreateInstance(typeof(CinematicCameraParams));
		cinematicCameraParams.name = cinematicCameraParams.internalName;
		return cinematicCameraParams;
	}

	// Token: 0x0400121B RID: 4635
	public int uid = -1;

	// Token: 0x0400121C RID: 4636
	[Parameter("Internal Name", "")]
	public string internalName = "New_CinematicCameraParams";

	// Token: 0x0400121D RID: 4637
	public bool isExpanded;

	// Token: 0x0400121E RID: 4638
	public float somedummyval = 5f;
}
