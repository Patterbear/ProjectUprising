using System;

namespace UnityEngine.Networking
{
	// Token: 0x02000057 RID: 87
	public class PlayerController
	{
		// Token: 0x06000421 RID: 1057 RVA: 0x000166A4 File Offset: 0x000148A4
		public PlayerController()
		{
		}

		// Token: 0x06000422 RID: 1058 RVA: 0x000166B4 File Offset: 0x000148B4
		internal PlayerController(GameObject go, short playerControllerId)
		{
			this.gameObject = go;
			this.unetView = go.GetComponent<NetworkIdentity>();
			this.playerControllerId = playerControllerId;
		}

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x06000423 RID: 1059 RVA: 0x000166E0 File Offset: 0x000148E0
		public bool IsValid
		{
			get
			{
				return this.playerControllerId != -1;
			}
		}

		// Token: 0x06000424 RID: 1060 RVA: 0x000166F0 File Offset: 0x000148F0
		public override string ToString()
		{
			return string.Format("ID={0} NetworkIdentity NetID={1} Player={2}", new object[]
			{
				this.playerControllerId,
				(!(this.unetView != null)) ? "null" : this.unetView.netId.ToString(),
				(!(this.gameObject != null)) ? "null" : this.gameObject.name
			});
		}

		// Token: 0x04000218 RID: 536
		internal const short kMaxLocalPlayers = 8;

		// Token: 0x04000219 RID: 537
		public const int MaxPlayersPerClient = 32;

		// Token: 0x0400021A RID: 538
		public short playerControllerId = -1;

		// Token: 0x0400021B RID: 539
		public NetworkIdentity unetView;

		// Token: 0x0400021C RID: 540
		public GameObject gameObject;
	}
}
