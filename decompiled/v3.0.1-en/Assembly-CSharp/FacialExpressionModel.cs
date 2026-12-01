using System;
using UnityEngine;

// Token: 0x02000576 RID: 1398
[TestWith("FacialExpressionTests")]
[Serializable]
public class FacialExpressionModel : BaseDataModel
{
	// Token: 0x1700063D RID: 1597
	// (get) Token: 0x06002D2E RID: 11566 RVA: 0x00106CCC File Offset: 0x00104ECC
	public Texture2D FacialExpression
	{
		get
		{
			if (this.facialExpressionRef == null)
			{
				return null;
			}
			return this.facialExpressionRef.Value as Texture2D;
		}
	}

	// Token: 0x06002D2F RID: 11567 RVA: 0x00106CEC File Offset: 0x00104EEC
	public override string GetName()
	{
		return this.facialExpressionCatalogName;
	}

	// Token: 0x06002D30 RID: 11568 RVA: 0x00106CF4 File Offset: 0x00104EF4
	public override void SetName(string newName)
	{
		if (this.facialExpressionCatalogName != newName)
		{
			base.SetTrueNeedSaveDictionaries();
		}
		this.facialExpressionCatalogName = newName;
	}

	// Token: 0x06002D31 RID: 11569 RVA: 0x00106D14 File Offset: 0x00104F14
	public override int GetId()
	{
		return this.id;
	}

	// Token: 0x06002D32 RID: 11570 RVA: 0x00106D1C File Offset: 0x00104F1C
	public override void SetId(int id)
	{
		if (this.id != id)
		{
			base.SetTrueNeedSaveDictionaries();
		}
		this.id = id;
	}

	// Token: 0x040035FD RID: 13821
	public string facialExpressionCatalogName = "New Facial Expression";

	// Token: 0x040035FE RID: 13822
	public int id;

	// Token: 0x040035FF RID: 13823
	public string facialExpressionName = string.Empty;

	// Token: 0x04003600 RID: 13824
	public ResourcesReference facialExpressionRef;
}
