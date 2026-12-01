using System;
using System.Collections;
using System.Reflection;

namespace EB
{
	// Token: 0x0200032F RID: 815
	public static class AOT
	{
		// Token: 0x06001316 RID: 4886 RVA: 0x0004EB50 File Offset: 0x0004CD50
		public static IEnumerator GetEnumerator(object obj)
		{
			if (obj == null)
			{
				return null;
			}
			Type[] interfaces = obj.GetType().GetInterfaces();
			Type type = Array.Find<Type>(interfaces, (Type x) => !x.IsGenericType && x == typeof(IEnumerable));
			if (type == null)
			{
				Debug.LogError("Object does not implement IEnumerable interface: " + obj.GetType(), new object[0]);
				return null;
			}
			MethodInfo method = type.GetMethod("GetEnumerator");
			if (method == null)
			{
				Debug.LogError("Failed to get method on: " + obj.GetType(), new object[0]);
				return null;
			}
			IEnumerator result = null;
			try
			{
				result = (IEnumerator)method.Invoke(obj, null);
			}
			catch
			{
			}
			return result;
		}

		// Token: 0x06001317 RID: 4887 RVA: 0x0004EC20 File Offset: 0x0004CE20
		public static IDictionaryEnumerator GetDictionaryEnumerator(object obj)
		{
			if (obj == null)
			{
				return null;
			}
			Type[] interfaces = obj.GetType().GetInterfaces();
			Type type = Array.Find<Type>(interfaces, (Type x) => !x.IsGenericType && x == typeof(IDictionary));
			if (type == null)
			{
				Debug.LogError("Object does not implement IEnumerable interface: " + obj.GetType(), new object[0]);
				return null;
			}
			MethodInfo method = type.GetMethod("GetEnumerator");
			if (method == null)
			{
				Debug.LogError("Failed to get method on: " + obj.GetType(), new object[0]);
				return null;
			}
			IDictionaryEnumerator result = null;
			try
			{
				result = (IDictionaryEnumerator)method.Invoke(obj, null);
			}
			catch
			{
			}
			return result;
		}
	}
}
