using System;
using UnityEngine;

// Token: 0x02000489 RID: 1161
public class ResourcesReferenceAttribute : PropertyAttribute
{
	// Token: 0x06002580 RID: 9600 RVA: 0x000E1D68 File Offset: 0x000DFF68
	public ResourcesReferenceAttribute(Type type, bool isValidated = false)
	{
		this.editorType = type;
		this.editorIsValidated = isValidated;
	}

	// Token: 0x0400309D RID: 12445
	public readonly Type editorType;

	// Token: 0x0400309E RID: 12446
	public readonly bool editorIsValidated;
}
