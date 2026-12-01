using System;
using System.Collections;

namespace EB.GameTalk.RPC
{
	// Token: 0x020003EF RID: 1007
	public class Global
	{
		// Token: 0x06001871 RID: 6257 RVA: 0x000676C0 File Offset: 0x000658C0
		[GameTalkRPC]
		public void RegisterName(ArrayList args, Action<string, object> cb)
		{
			Debug.Log("Global.RegisterName" + args[0], new object[0]);
			cb(null, "This is a test");
		}
	}
}
