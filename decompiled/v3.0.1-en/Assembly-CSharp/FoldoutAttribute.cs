using System;

// Token: 0x02000911 RID: 2321
public class FoldoutAttribute : Attribute
{
	// Token: 0x06004616 RID: 17942 RVA: 0x00168EE4 File Offset: 0x001670E4
	public FoldoutAttribute(eStatFoldouts foldoutName)
	{
		this._foldout = foldoutName;
	}

	// Token: 0x04004B8F RID: 19343
	public eStatFoldouts _foldout;
}
