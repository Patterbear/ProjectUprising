using System;
using UnityEngine.Networking;

namespace BehaviorDesigner.Runtime.Tasks.Basic.UnityNetwork
{
	// Token: 0x02000108 RID: 264
	public class IsServer : Conditional
	{
		// Token: 0x06000505 RID: 1285 RVA: 0x00010B60 File Offset: 0x0000ED60
		public override TaskStatus OnUpdate()
		{
			return (!NetworkServer.active) ? TaskStatus.Failure : TaskStatus.Success;
		}
	}
}
