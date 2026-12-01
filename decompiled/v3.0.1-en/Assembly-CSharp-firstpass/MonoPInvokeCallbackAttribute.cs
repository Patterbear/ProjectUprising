using System;

// Token: 0x02000398 RID: 920
public class MonoPInvokeCallbackAttribute : Attribute
{
	// Token: 0x060016C0 RID: 5824 RVA: 0x0005F48C File Offset: 0x0005D68C
	public MonoPInvokeCallbackAttribute(Type t)
	{
		this.type = t;
	}

	// Token: 0x04000EB9 RID: 3769
	protected Type type;
}
