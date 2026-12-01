using System;
using System.Reflection;

// Token: 0x02000436 RID: 1078
public static class TypeExtensions
{
	// Token: 0x0600229E RID: 8862 RVA: 0x000D3DA4 File Offset: 0x000D1FA4
	public static T GetValue<T>(this Type type, string name, object instance)
	{
		FieldInfo field = type.GetField(name);
		if (field != null)
		{
			return (T)((object)field.GetValue(instance));
		}
		return default(T);
	}
}
