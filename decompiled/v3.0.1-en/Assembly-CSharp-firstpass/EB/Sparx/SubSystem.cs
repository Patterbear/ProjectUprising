using System;

namespace EB.Sparx
{
	// Token: 0x020005BF RID: 1471
	public abstract class SubSystem : Manager
	{
		// Token: 0x17000697 RID: 1687
		// (get) Token: 0x06002888 RID: 10376 RVA: 0x000A5314 File Offset: 0x000A3514
		// (set) Token: 0x06002889 RID: 10377 RVA: 0x000A531C File Offset: 0x000A351C
		public SubSystemState State { get; set; }

		// Token: 0x0600288A RID: 10378
		public abstract void Connect();

		// Token: 0x0600288B RID: 10379
		public abstract void Disconnect(bool isLogout);

		// Token: 0x0600288C RID: 10380 RVA: 0x000A5328 File Offset: 0x000A3528
		protected void FatalError(string error)
		{
			Debug.LogError("SubSystem Error: {0}", new object[]
			{
				error
			});
			this.State = SubSystemState.Error;
			base.Hub.FatalError(error);
		}
	}
}
