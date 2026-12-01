using System;
using System.Collections.Generic;

namespace UnityEngine.Networking
{
	// Token: 0x02000027 RID: 39
	internal class NetworkMessageHandlers
	{
		// Token: 0x06000269 RID: 617 RVA: 0x0000DA4C File Offset: 0x0000BC4C
		internal void RegisterHandlerSafe(short msgType, NetworkMessageDelegate handler)
		{
			if (handler == null)
			{
				if (LogFilter.logError)
				{
					Debug.LogError("RegisterHandlerSafe id:" + msgType + " handler is null");
				}
				return;
			}
			if (LogFilter.logDebug)
			{
				Debug.Log(string.Concat(new object[]
				{
					"RegisterHandlerSafe id:",
					msgType,
					" handler:",
					handler.Method.Name
				}));
			}
			if (this.m_MsgHandlers.ContainsKey(msgType))
			{
				return;
			}
			this.m_MsgHandlers.Add(msgType, handler);
		}

		// Token: 0x0600026A RID: 618 RVA: 0x0000DAE4 File Offset: 0x0000BCE4
		public void RegisterHandler(short msgType, NetworkMessageDelegate handler)
		{
			if (handler == null)
			{
				if (LogFilter.logError)
				{
					Debug.LogError("RegisterHandler id:" + msgType + " handler is null");
				}
				return;
			}
			if (msgType <= 31)
			{
				if (LogFilter.logError)
				{
					Debug.LogError("RegisterHandler: Cannot replace system message handler " + msgType);
				}
				return;
			}
			if (this.m_MsgHandlers.ContainsKey(msgType))
			{
				if (LogFilter.logDebug)
				{
					Debug.Log("RegisterHandler replacing " + msgType);
				}
				this.m_MsgHandlers.Remove(msgType);
			}
			if (LogFilter.logDebug)
			{
				Debug.Log(string.Concat(new object[]
				{
					"RegisterHandler id:",
					msgType,
					" handler:",
					handler.Method.Name
				}));
			}
			this.m_MsgHandlers.Add(msgType, handler);
		}

		// Token: 0x0600026B RID: 619 RVA: 0x0000DBD0 File Offset: 0x0000BDD0
		internal NetworkMessageDelegate GetHandler(short msgType)
		{
			if (this.m_MsgHandlers.ContainsKey(msgType))
			{
				return this.m_MsgHandlers[msgType];
			}
			return null;
		}

		// Token: 0x0600026C RID: 620 RVA: 0x0000DBF4 File Offset: 0x0000BDF4
		internal Dictionary<short, NetworkMessageDelegate> GetHandlers()
		{
			return this.m_MsgHandlers;
		}

		// Token: 0x0400014D RID: 333
		private Dictionary<short, NetworkMessageDelegate> m_MsgHandlers = new Dictionary<short, NetworkMessageDelegate>();
	}
}
