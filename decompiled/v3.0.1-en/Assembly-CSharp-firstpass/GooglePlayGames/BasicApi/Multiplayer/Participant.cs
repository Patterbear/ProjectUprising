using System;

namespace GooglePlayGames.BasicApi.Multiplayer
{
	// Token: 0x0200069B RID: 1691
	public class Participant : IComparable<Participant>
	{
		// Token: 0x06002EAE RID: 11950 RVA: 0x000C5710 File Offset: 0x000C3910
		internal Participant(string displayName, string participantId, Participant.ParticipantStatus status, Player player, bool connectedToRoom)
		{
			this.mDisplayName = displayName;
			this.mParticipantId = participantId;
			this.mStatus = status;
			this.mPlayer = player;
			this.mIsConnectedToRoom = connectedToRoom;
		}

		// Token: 0x17000785 RID: 1925
		// (get) Token: 0x06002EAF RID: 11951 RVA: 0x000C5768 File Offset: 0x000C3968
		public string DisplayName
		{
			get
			{
				return this.mDisplayName;
			}
		}

		// Token: 0x17000786 RID: 1926
		// (get) Token: 0x06002EB0 RID: 11952 RVA: 0x000C5770 File Offset: 0x000C3970
		public string ParticipantId
		{
			get
			{
				return this.mParticipantId;
			}
		}

		// Token: 0x17000787 RID: 1927
		// (get) Token: 0x06002EB1 RID: 11953 RVA: 0x000C5778 File Offset: 0x000C3978
		public Participant.ParticipantStatus Status
		{
			get
			{
				return this.mStatus;
			}
		}

		// Token: 0x17000788 RID: 1928
		// (get) Token: 0x06002EB2 RID: 11954 RVA: 0x000C5780 File Offset: 0x000C3980
		public Player Player
		{
			get
			{
				return this.mPlayer;
			}
		}

		// Token: 0x17000789 RID: 1929
		// (get) Token: 0x06002EB3 RID: 11955 RVA: 0x000C5788 File Offset: 0x000C3988
		public bool IsConnectedToRoom
		{
			get
			{
				return this.mIsConnectedToRoom;
			}
		}

		// Token: 0x1700078A RID: 1930
		// (get) Token: 0x06002EB4 RID: 11956 RVA: 0x000C5790 File Offset: 0x000C3990
		public bool IsAutomatch
		{
			get
			{
				return this.mPlayer == null;
			}
		}

		// Token: 0x06002EB5 RID: 11957 RVA: 0x000C579C File Offset: 0x000C399C
		public override string ToString()
		{
			return string.Format("[Participant: '{0}' (id {1}), status={2}, player={3}, connected={4}]", new object[]
			{
				this.mDisplayName,
				this.mParticipantId,
				this.mStatus.ToString(),
				(this.mPlayer != null) ? this.mPlayer.ToString() : "NULL",
				this.mIsConnectedToRoom
			});
		}

		// Token: 0x06002EB6 RID: 11958 RVA: 0x000C5810 File Offset: 0x000C3A10
		public int CompareTo(Participant other)
		{
			return this.mParticipantId.CompareTo(other.mParticipantId);
		}

		// Token: 0x06002EB7 RID: 11959 RVA: 0x000C5824 File Offset: 0x000C3A24
		public override bool Equals(object obj)
		{
			if (obj == null)
			{
				return false;
			}
			if (object.ReferenceEquals(this, obj))
			{
				return true;
			}
			if (obj.GetType() != typeof(Participant))
			{
				return false;
			}
			Participant participant = (Participant)obj;
			return this.mParticipantId.Equals(participant.mParticipantId);
		}

		// Token: 0x06002EB8 RID: 11960 RVA: 0x000C5878 File Offset: 0x000C3A78
		public override int GetHashCode()
		{
			return (this.mParticipantId == null) ? 0 : this.mParticipantId.GetHashCode();
		}

		// Token: 0x04001DD7 RID: 7639
		private string mDisplayName = string.Empty;

		// Token: 0x04001DD8 RID: 7640
		private string mParticipantId = string.Empty;

		// Token: 0x04001DD9 RID: 7641
		private Participant.ParticipantStatus mStatus = Participant.ParticipantStatus.Unknown;

		// Token: 0x04001DDA RID: 7642
		private Player mPlayer;

		// Token: 0x04001DDB RID: 7643
		private bool mIsConnectedToRoom;

		// Token: 0x0200069C RID: 1692
		public enum ParticipantStatus
		{
			// Token: 0x04001DDD RID: 7645
			NotInvitedYet,
			// Token: 0x04001DDE RID: 7646
			Invited,
			// Token: 0x04001DDF RID: 7647
			Joined,
			// Token: 0x04001DE0 RID: 7648
			Declined,
			// Token: 0x04001DE1 RID: 7649
			Left,
			// Token: 0x04001DE2 RID: 7650
			Finished,
			// Token: 0x04001DE3 RID: 7651
			Unresponsive,
			// Token: 0x04001DE4 RID: 7652
			Unknown,
			// Token: 0x04001DE5 RID: 7653
			ConnectionEstablished
		}
	}
}
