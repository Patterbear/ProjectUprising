using System;
using System.Collections;
using System.IO;

namespace EB.Net
{
	// Token: 0x0200040C RID: 1036
	public class TalkWebSocket : WebSocket
	{
		// Token: 0x0600192C RID: 6444 RVA: 0x0006B280 File Offset: 0x00069480
		public TalkWebSocket()
		{
			this._nextId = 1;
			base.OnMessage += this.MessageHandler;
		}

		// Token: 0x14000029 RID: 41
		// (add) Token: 0x0600192D RID: 6445 RVA: 0x0006B2B8 File Offset: 0x000694B8
		// (remove) Token: 0x0600192E RID: 6446 RVA: 0x0006B2D4 File Offset: 0x000694D4
		public event Action<string, ArrayList, Action<string, object>> OnRPC;

		// Token: 0x0600192F RID: 6447 RVA: 0x0006B2F0 File Offset: 0x000694F0
		public override void Dispose()
		{
			base.Dispose();
			this._callbacks.Clear();
		}

		// Token: 0x06001930 RID: 6448 RVA: 0x0006B304 File Offset: 0x00069504
		public override void Reset()
		{
			this._callbacks.Clear();
			base.Reset();
		}

		// Token: 0x06001931 RID: 6449 RVA: 0x0006B318 File Offset: 0x00069518
		public void RPC(string name, ArrayList args, Action<string, object> callback)
		{
			int num = 0;
			Hashtable callbacks = this._callbacks;
			lock (callbacks)
			{
				num = this._nextId++;
				this._callbacks[num] = callback;
			}
			this.SendMsg(new object[]
			{
				0,
				num,
				name,
				args
			});
		}

		// Token: 0x06001932 RID: 6450 RVA: 0x0006B3A8 File Offset: 0x000695A8
		protected override void Error(string error)
		{
			Hashtable callbacks = this._callbacks;
			Hashtable callbacks2;
			lock (callbacks)
			{
				callbacks2 = this._callbacks;
				this._callbacks = new Hashtable();
			}
			foreach (object obj in callbacks2)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				Debug.Log("Doing Error Callbacks", new object[0]);
				Action<string, object> action = (Action<string, object>)dictionaryEntry.Value;
				action(error, null);
			}
			base.Error(error);
		}

		// Token: 0x06001933 RID: 6451 RVA: 0x0006B480 File Offset: 0x00069680
		private void MessageHandler(string message)
		{
			try
			{
				object obj = JSON.Parse(message);
				if (obj is ArrayList)
				{
					ArrayList arrayList = obj as ArrayList;
					if (arrayList.Count != 4)
					{
						throw new IOException("Invalid message: " + message);
					}
					Debug.Log("<-N " + message, new object[0]);
					int type = (int)((double)arrayList[0]);
					int id = (int)((double)arrayList[1]);
					if (type == 0 || type == 2)
					{
						string obj2 = arrayList[2] as string;
						ArrayList obj3 = arrayList[3] as ArrayList;
						Action<string, object> action = delegate(string error, object result)
						{
							if (type == 0)
							{
								this.SendMsg(new object[]
								{
									1,
									id,
									error,
									result
								});
							}
						};
						if (this.OnRPC != null)
						{
							this.OnRPC(obj2, obj3, action);
						}
						else
						{
							action("no handler for rpc", null);
						}
					}
					else if (type == 1)
					{
						object obj4 = arrayList[2];
						string obj5 = (obj4 == null) ? null : obj4.ToString();
						object obj6 = arrayList[3];
						object obj7 = null;
						Hashtable callbacks = this._callbacks;
						lock (callbacks)
						{
							obj7 = this._callbacks[id];
							this._callbacks.Remove(id);
						}
						if (obj7 != null)
						{
							((Action<string, object>)obj7)(obj5, obj6);
						}
						else
						{
							Debug.LogError("Callback missing for id " + id, new object[0]);
						}
					}
					else
					{
						Debug.LogError("Unknown message type " + type, new object[0]);
					}
				}
			}
			catch (Exception arg)
			{
				this.Error("wstalk exception: " + arg);
			}
		}

		// Token: 0x06001934 RID: 6452 RVA: 0x0006B6BC File Offset: 0x000698BC
		private void SendMsg(object data)
		{
			string text = JSON.Stringify(data);
			Debug.Log("->N " + text, new object[0]);
			base.SendUTF8(text);
		}

		// Token: 0x06001935 RID: 6453 RVA: 0x0006B6F0 File Offset: 0x000698F0
		protected override void DidClose(WebSocket.Impl impl)
		{
			base.DidClose(impl);
			ArrayList arrayList = new ArrayList();
			Hashtable callbacks = this._callbacks;
			lock (callbacks)
			{
				foreach (object value in this._callbacks.Values)
				{
					arrayList.Add(value);
				}
				this._callbacks.Clear();
			}
			foreach (object obj in arrayList)
			{
				Action<string, object> action = (Action<string, object>)obj;
				if (action != null)
				{
					action("Lost connection", null);
				}
			}
		}

		// Token: 0x040010DF RID: 4319
		private const int TYPE_CALL = 0;

		// Token: 0x040010E0 RID: 4320
		private const int TYPE_RESULT = 1;

		// Token: 0x040010E1 RID: 4321
		private const int TYPE_ASYNC = 2;

		// Token: 0x040010E2 RID: 4322
		private int _nextId;

		// Token: 0x040010E3 RID: 4323
		private Hashtable _callbacks = new Hashtable();
	}
}
