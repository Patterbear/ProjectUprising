using System;
using EB.Sparx;

namespace EB
{
	// Token: 0x02000384 RID: 900
	public static class SparxAction
	{
		// Token: 0x06001639 RID: 5689 RVA: 0x0005CE0C File Offset: 0x0005B00C
		public static Action Wrap(Action cb)
		{
			return delegate()
			{
				if (Hub.Instance != null && Hub.Instance.State == HubState.Connected)
				{
					cb();
				}
			};
		}

		// Token: 0x0600163A RID: 5690 RVA: 0x0005CE34 File Offset: 0x0005B034
		public static Action<T> Wrap<T>(Action<T> cb)
		{
			return delegate(T obj)
			{
				if (Hub.Instance != null && Hub.Instance.State == HubState.Connected)
				{
					cb(obj);
				}
			};
		}

		// Token: 0x0600163B RID: 5691 RVA: 0x0005CE5C File Offset: 0x0005B05C
		public static Action<T, U> Wrap<T, U>(Action<T, U> cb)
		{
			return delegate(T obj1, U obj2)
			{
				if (Hub.Instance != null && Hub.Instance.State == HubState.Connected)
				{
					cb(obj1, obj2);
				}
			};
		}

		// Token: 0x0600163C RID: 5692 RVA: 0x0005CE84 File Offset: 0x0005B084
		public static Action<T, U, V> Wrap<T, U, V>(Action<T, U, V> cb)
		{
			return delegate(T obj1, U obj2, V obj3)
			{
				if (Hub.Instance != null && Hub.Instance.State == HubState.Connected)
				{
					cb(obj1, obj2, obj3);
				}
			};
		}
	}
}
