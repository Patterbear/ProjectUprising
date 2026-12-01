using System;
using System.Collections;

namespace EB
{
	// Token: 0x02000350 RID: 848
	public class Deferred : IDisposable
	{
		// Token: 0x060014B9 RID: 5305 RVA: 0x000549F4 File Offset: 0x00052BF4
		public Deferred(int capacity)
		{
			this._list = new ArrayList(capacity);
			this._copy = new ArrayList(capacity);
		}

		// Token: 0x060014BA RID: 5306 RVA: 0x00054A14 File Offset: 0x00052C14
		public void Defer(Delegate callback, params object[] args)
		{
			ArrayList list = this._list;
			lock (list)
			{
				this._list.Add(new Deferred.Info
				{
					Callback = callback,
					Args = args
				});
			}
		}

		// Token: 0x060014BB RID: 5307 RVA: 0x00054A80 File Offset: 0x00052C80
		public void Dispose()
		{
			ArrayList list = this._list;
			lock (list)
			{
				this._list.Clear();
			}
		}

		// Token: 0x060014BC RID: 5308 RVA: 0x00054AD0 File Offset: 0x00052CD0
		public void Dispatch()
		{
			ArrayList list = this._list;
			lock (list)
			{
				if (this._list.Count == 0)
				{
					return;
				}
				this._copy.Clear();
				foreach (object value in this._list)
				{
					this._copy.Add(value);
				}
				this._list.Clear();
			}
			foreach (object obj in this._copy)
			{
				Deferred.Info info = (Deferred.Info)obj;
				info.Callback.DynamicInvoke(info.Args);
			}
			this._copy.Clear();
		}

		// Token: 0x04000D95 RID: 3477
		private ArrayList _list;

		// Token: 0x04000D96 RID: 3478
		private ArrayList _copy;

		// Token: 0x02000351 RID: 849
		private struct Info
		{
			// Token: 0x04000D97 RID: 3479
			public Delegate Callback;

			// Token: 0x04000D98 RID: 3480
			public object[] Args;
		}
	}
}
