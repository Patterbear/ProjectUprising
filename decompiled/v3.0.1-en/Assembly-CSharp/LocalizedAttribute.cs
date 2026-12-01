using System;

// Token: 0x0200045F RID: 1119
[AttributeUsage(AttributeTargets.Field)]
public class LocalizedAttribute : Attribute
{
	// Token: 0x0600241F RID: 9247 RVA: 0x000DB574 File Offset: 0x000D9774
	public LocalizedAttribute(bool allowKeyValueReuse = false)
	{
		this.allowKeyValueReuse = allowKeyValueReuse;
	}

	// Token: 0x0400300A RID: 12298
	public bool allowKeyValueReuse;
}
