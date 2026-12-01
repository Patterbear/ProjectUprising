using System;
using System.Collections;

namespace EB
{
	// Token: 0x02000358 RID: 856
	public class EventEmitter : IDisposable
	{
		// Token: 0x0600150F RID: 5391 RVA: 0x000569A4 File Offset: 0x00054BA4
		public virtual void Dispose()
		{
			Hashtable events = this._events;
			lock (events)
			{
				this._events.Clear();
			}
		}

		// Token: 0x06001510 RID: 5392 RVA: 0x000569F4 File Offset: 0x00054BF4
		private EventEmitter.Handle Add(string name, Delegate cb)
		{
			Hashtable events = this._events;
			lock (events)
			{
				ArrayList arrayList = (ArrayList)this._events[name];
				if (arrayList == null)
				{
					arrayList = new ArrayList();
					this._events[name] = arrayList;
				}
				arrayList.Add(cb);
			}
			return new EventEmitter.Handle
			{
				C = cb,
				P = this,
				N = name
			};
		}

		// Token: 0x06001511 RID: 5393 RVA: 0x00056A8C File Offset: 0x00054C8C
		private void Call(string name, params object[] pars)
		{
			ArrayList tmp = this._tmp;
			lock (tmp)
			{
				this._tmp.Clear();
				Hashtable events = this._events;
				lock (events)
				{
					ArrayList arrayList = (ArrayList)this._events[name];
					if (arrayList != null)
					{
						foreach (object value in arrayList)
						{
							this._tmp.Add(value);
						}
					}
				}
				foreach (Delegate @delegate in this._tmp.ToArray())
				{
					@delegate.DynamicInvoke(pars);
				}
			}
		}

		// Token: 0x06001512 RID: 5394 RVA: 0x00056BC0 File Offset: 0x00054DC0
		public void Clear()
		{
			Hashtable events = this._events;
			lock (events)
			{
				this._events.Clear();
			}
		}

		// Token: 0x06001513 RID: 5395 RVA: 0x00056C10 File Offset: 0x00054E10
		public void RemoveAll(string name)
		{
			Hashtable events = this._events;
			lock (events)
			{
				ArrayList arrayList = (ArrayList)this._events[name];
				if (arrayList != null)
				{
					arrayList.Clear();
				}
			}
		}

		// Token: 0x06001514 RID: 5396 RVA: 0x00056C70 File Offset: 0x00054E70
		public void Remove(string name, Delegate cb)
		{
			Hashtable events = this._events;
			lock (events)
			{
				ArrayList arrayList = (ArrayList)this._events[name];
				if (arrayList != null)
				{
					if (!arrayList.Contains(cb))
					{
						Debug.LogError("Warning callback not found for name: " + name, new object[0]);
					}
					arrayList.Remove(cb);
				}
			}
		}

		// Token: 0x06001515 RID: 5397 RVA: 0x00056CF4 File Offset: 0x00054EF4
		public void Remove(EventEmitter.Handle handle)
		{
			this.Remove(handle.N, handle.C);
		}

		// Token: 0x06001516 RID: 5398 RVA: 0x00056D0C File Offset: 0x00054F0C
		public EventEmitter.Handle On(string name, Action callback)
		{
			return this.Add(name, callback);
		}

		// Token: 0x06001517 RID: 5399 RVA: 0x00056D18 File Offset: 0x00054F18
		public EventEmitter.Handle On<Arg1>(string name, Action<Arg1> callback)
		{
			return this.Add(name, callback);
		}

		// Token: 0x06001518 RID: 5400 RVA: 0x00056D24 File Offset: 0x00054F24
		public EventEmitter.Handle On<Arg1, Arg2>(string name, Action<Arg1, Arg2> callback)
		{
			return this.Add(name, callback);
		}

		// Token: 0x06001519 RID: 5401 RVA: 0x00056D30 File Offset: 0x00054F30
		public EventEmitter.Handle On<Arg1, Arg2, Arg3>(string name, Action<Arg1, Arg2, Arg3> callback)
		{
			return this.Add(name, callback);
		}

		// Token: 0x0600151A RID: 5402 RVA: 0x00056D3C File Offset: 0x00054F3C
		public EventEmitter.Handle Once(string name, Action callback)
		{
			EventEmitter.Handle h = default(EventEmitter.Handle);
			h = this.Add(name, new Action(delegate
			{
				h.Clear();
				callback();
			}));
			return h;
		}

		// Token: 0x0600151B RID: 5403 RVA: 0x00056D84 File Offset: 0x00054F84
		public EventEmitter.Handle Once<Arg1>(string name, Action<Arg1> callback)
		{
			EventEmitter.Handle h = default(EventEmitter.Handle);
			h = this.Add(name, new Action<Arg1>(delegate(Arg1 arg1)
			{
				h.Clear();
				callback(arg1);
			}));
			return h;
		}

		// Token: 0x0600151C RID: 5404 RVA: 0x00056DCC File Offset: 0x00054FCC
		public EventEmitter.Handle Once<Arg1, Arg2>(string name, Action<Arg1, Arg2> callback)
		{
			EventEmitter.Handle h = default(EventEmitter.Handle);
			h = this.Add(name, new Action<Arg1, Arg2>(delegate(Arg1 arg1, Arg2 arg2)
			{
				h.Clear();
				callback(arg1, arg2);
			}));
			return h;
		}

		// Token: 0x0600151D RID: 5405 RVA: 0x00056E14 File Offset: 0x00055014
		public EventEmitter.Handle Once<Arg1, Arg2, Arg3>(string name, Action<Arg1, Arg2, Arg3> callback)
		{
			EventEmitter.Handle h = default(EventEmitter.Handle);
			h = this.Add(name, new Action<Arg1, Arg2, Arg3>(delegate(Arg1 arg1, Arg2 arg2, Arg3 arg3)
			{
				h.Clear();
				callback(arg1, arg2, arg3);
			}));
			return h;
		}

		// Token: 0x0600151E RID: 5406 RVA: 0x00056E5C File Offset: 0x0005505C
		public void Emit(string name)
		{
			this.Call(name, new object[0]);
		}

		// Token: 0x0600151F RID: 5407 RVA: 0x00056E6C File Offset: 0x0005506C
		public void Emit<Arg1>(string name, Arg1 arg1)
		{
			this.Call(name, new object[]
			{
				arg1
			});
		}

		// Token: 0x06001520 RID: 5408 RVA: 0x00056E84 File Offset: 0x00055084
		public void Emit<Arg1, Arg2>(string name, Arg1 arg1, Arg2 arg2)
		{
			this.Call(name, new object[]
			{
				arg1,
				arg2
			});
		}

		// Token: 0x06001521 RID: 5409 RVA: 0x00056EA8 File Offset: 0x000550A8
		public void Emit<Arg1, Arg2, Arg3>(string name, Arg1 arg1, Arg2 arg2, Arg3 arg3)
		{
			this.Call(name, new object[]
			{
				arg1,
				arg2,
				arg3
			});
		}

		// Token: 0x04000DA9 RID: 3497
		private Hashtable _events = new Hashtable();

		// Token: 0x04000DAA RID: 3498
		private ArrayList _tmp = new ArrayList(16);

		// Token: 0x02000359 RID: 857
		public struct Handle
		{
			// Token: 0x06001522 RID: 5410 RVA: 0x00056ED4 File Offset: 0x000550D4
			public void Clear()
			{
				if (this.P != null)
				{
					this.P.Remove(this.N, this.C);
					this.P = null;
				}
			}

			// Token: 0x04000DAB RID: 3499
			public Delegate C;

			// Token: 0x04000DAC RID: 3500
			public EventEmitter P;

			// Token: 0x04000DAD RID: 3501
			public string N;
		}
	}
}
