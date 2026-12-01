using System;

namespace GooglePlayGames.BasicApi.Multiplayer
{
	// Token: 0x02000697 RID: 1687
	public class Invitation
	{
		// Token: 0x06002EA0 RID: 11936 RVA: 0x000C5500 File Offset: 0x000C3700
		internal Invitation(Invitation.InvType invType, string invId, Participant inviter, int variant)
		{
			this.mInvitationType = invType;
			this.mInvitationId = invId;
			this.mInviter = inviter;
			this.mVariant = variant;
		}

		// Token: 0x17000780 RID: 1920
		// (get) Token: 0x06002EA1 RID: 11937 RVA: 0x000C5528 File Offset: 0x000C3728
		public Invitation.InvType InvitationType
		{
			get
			{
				return this.mInvitationType;
			}
		}

		// Token: 0x17000781 RID: 1921
		// (get) Token: 0x06002EA2 RID: 11938 RVA: 0x000C5530 File Offset: 0x000C3730
		public string InvitationId
		{
			get
			{
				return this.mInvitationId;
			}
		}

		// Token: 0x17000782 RID: 1922
		// (get) Token: 0x06002EA3 RID: 11939 RVA: 0x000C5538 File Offset: 0x000C3738
		public Participant Inviter
		{
			get
			{
				return this.mInviter;
			}
		}

		// Token: 0x17000783 RID: 1923
		// (get) Token: 0x06002EA4 RID: 11940 RVA: 0x000C5540 File Offset: 0x000C3740
		public int Variant
		{
			get
			{
				return this.mVariant;
			}
		}

		// Token: 0x06002EA5 RID: 11941 RVA: 0x000C5548 File Offset: 0x000C3748
		public override string ToString()
		{
			return string.Format("[Invitation: InvitationType={0}, InvitationId={1}, Inviter={2}, Variant={3}]", new object[]
			{
				this.InvitationType,
				this.InvitationId,
				this.Inviter,
				this.Variant
			});
		}

		// Token: 0x04001DC5 RID: 7621
		private Invitation.InvType mInvitationType;

		// Token: 0x04001DC6 RID: 7622
		private string mInvitationId;

		// Token: 0x04001DC7 RID: 7623
		private Participant mInviter;

		// Token: 0x04001DC8 RID: 7624
		private int mVariant;

		// Token: 0x02000698 RID: 1688
		public enum InvType
		{
			// Token: 0x04001DCA RID: 7626
			RealTime,
			// Token: 0x04001DCB RID: 7627
			TurnBased,
			// Token: 0x04001DCC RID: 7628
			Unknown
		}
	}
}
