using System;

// Token: 0x02000585 RID: 1413
public static class eMaterialTypeExtensions
{
	// Token: 0x06002DB4 RID: 11700 RVA: 0x00108EDC File Offset: 0x001070DC
	public static string GetLabel(this eMaterialType type)
	{
		return string.Format("ID_UI_MATERIAL_TYPE_{0}", type.ToString());
	}
}
