using System;
using UnityEngine;

// Token: 0x02000392 RID: 914
public class DataModelAttribute : PropertyAttribute
{
	// Token: 0x06002041 RID: 8257 RVA: 0x000CEC80 File Offset: 0x000CCE80
	public DataModelAttribute(Type type, string fieldName, bool allowNull = false)
	{
		this.editorType = type;
		this.editorFieldName = fieldName;
		this.editorAllowNull = allowNull;
	}

	// Token: 0x0400188E RID: 6286
	public readonly Type editorType;

	// Token: 0x0400188F RID: 6287
	public readonly string editorFieldName;

	// Token: 0x04001890 RID: 6288
	public readonly bool editorAllowNull;
}
