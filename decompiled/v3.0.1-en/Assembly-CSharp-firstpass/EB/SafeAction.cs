using System;
using UnityEngine;

namespace EB
{
	// Token: 0x02000385 RID: 901
	public static class SafeAction
	{
		// Token: 0x0600163D RID: 5693 RVA: 0x0005CEAC File Offset: 0x0005B0AC
		public static Action Wrap(MonoBehaviour b, Action cb)
		{
			return delegate()
			{
				if (b != null)
				{
					cb();
				}
			};
		}

		// Token: 0x0600163E RID: 5694 RVA: 0x0005CEDC File Offset: 0x0005B0DC
		public static Action<T> Wrap<T>(MonoBehaviour b, Action<T> cb)
		{
			return delegate(T obj)
			{
				if (b != null)
				{
					cb(obj);
				}
			};
		}

		// Token: 0x0600163F RID: 5695 RVA: 0x0005CF0C File Offset: 0x0005B10C
		public static Action<T, U> Wrap<T, U>(MonoBehaviour b, Action<T, U> cb)
		{
			return delegate(T obj1, U obj2)
			{
				if (b != null)
				{
					cb(obj1, obj2);
				}
			};
		}

		// Token: 0x06001640 RID: 5696 RVA: 0x0005CF3C File Offset: 0x0005B13C
		public static Action<T, U, V> Wrap<T, U, V>(MonoBehaviour b, Action<T, U, V> cb)
		{
			return delegate(T obj1, U obj2, V obj3)
			{
				if (b != null)
				{
					cb(obj1, obj2, obj3);
				}
			};
		}

		// Token: 0x06001641 RID: 5697 RVA: 0x0005CF6C File Offset: 0x0005B16C
		public static Action<T, U, V, X> Wrap<T, U, V, X>(MonoBehaviour b, Action<T, U, V, X> cb)
		{
			return delegate(T obj1, U obj2, V obj3, X obj4)
			{
				if (b != null)
				{
					cb(obj1, obj2, obj3, obj4);
				}
			};
		}

		// Token: 0x06001642 RID: 5698 RVA: 0x0005CF9C File Offset: 0x0005B19C
		public static Function<R> WrapFunction<R>(MonoBehaviour b, Function<R> cb, R valueIfNull)
		{
			return delegate()
			{
				R result = valueIfNull;
				if (b != null)
				{
					result = cb();
				}
				return result;
			};
		}

		// Token: 0x06001643 RID: 5699 RVA: 0x0005CFD4 File Offset: 0x0005B1D4
		public static Function<R, A1> WrapFunction<R, A1>(MonoBehaviour b, Function<R, A1> cb, R valueIfNull)
		{
			return delegate(A1 a1)
			{
				R result = valueIfNull;
				if (b != null)
				{
					result = cb(a1);
				}
				return result;
			};
		}

		// Token: 0x06001644 RID: 5700 RVA: 0x0005D00C File Offset: 0x0005B20C
		public static Function<R, A1, A2> WrapFunction<R, A1, A2>(MonoBehaviour b, Function<R, A1, A2> cb, R valueIfNull)
		{
			return delegate(A1 a1, A2 a2)
			{
				R result = valueIfNull;
				if (b != null)
				{
					result = cb(a1, a2);
				}
				return result;
			};
		}
	}
}
