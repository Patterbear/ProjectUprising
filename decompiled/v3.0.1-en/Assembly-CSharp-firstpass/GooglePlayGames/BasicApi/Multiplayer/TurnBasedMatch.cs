using System;
using System.Collections.Generic;
using GooglePlayGames.OurUtils;

namespace GooglePlayGames.BasicApi.Multiplayer
{
	// Token: 0x0200069F RID: 1695
	public class TurnBasedMatch
	{
		// Token: 0x06002EC5 RID: 11973 RVA: 0x000C596C File Offset: 0x000C3B6C
		internal TurnBasedMatch(string matchId, byte[] data, bool canRematch, string selfParticipantId, List<Participant> participants, int availableAutomatchSlots, string pendingParticipantId, TurnBasedMatch.MatchTurnStatus turnStatus, TurnBasedMatch.MatchStatus matchStatus, int variant)
		{
			this.mMatchId = matchId;
			this.mData = data;
			this.mCanRematch = canRematch;
			this.mSelfParticipantId = selfParticipantId;
			this.mParticipants = participants;
			this.mParticipants.Sort();
			this.mAvailableAutomatchSlots = availableAutomatchSlots;
			this.mPendingParticipantId = pendingParticipantId;
			this.mTurnStatus = turnStatus;
			this.mMatchStatus = matchStatus;
			this.mVariant = variant;
		}

		// Token: 0x1700078D RID: 1933
		// (get) Token: 0x06002EC6 RID: 11974 RVA: 0x000C59D8 File Offset: 0x000C3BD8
		public string MatchId
		{
			get
			{
				return this.mMatchId;
			}
		}

		// Token: 0x1700078E RID: 1934
		// (get) Token: 0x06002EC7 RID: 11975 RVA: 0x000C59E0 File Offset: 0x000C3BE0
		public byte[] Data
		{
			get
			{
				return this.mData;
			}
		}

		// Token: 0x1700078F RID: 1935
		// (get) Token: 0x06002EC8 RID: 11976 RVA: 0x000C59E8 File Offset: 0x000C3BE8
		public bool CanRematch
		{
			get
			{
				return this.mCanRematch;
			}
		}

		// Token: 0x17000790 RID: 1936
		// (get) Token: 0x06002EC9 RID: 11977 RVA: 0x000C59F0 File Offset: 0x000C3BF0
		public string SelfParticipantId
		{
			get
			{
				return this.mSelfParticipantId;
			}
		}

		// Token: 0x17000791 RID: 1937
		// (get) Token: 0x06002ECA RID: 11978 RVA: 0x000C59F8 File Offset: 0x000C3BF8
		public Participant Self
		{
			get
			{
				return this.GetParticipant(this.mSelfParticipantId);
			}
		}

		// Token: 0x06002ECB RID: 11979 RVA: 0x000C5A08 File Offset: 0x000C3C08
		public Participant GetParticipant(string participantId)
		{
			foreach (Participant participant in this.mParticipants)
			{
				if (participant.ParticipantId.Equals(participantId))
				{
					return participant;
				}
			}
			Logger.w("Participant not found in turn-based match: " + participantId);
			return null;
		}

		// Token: 0x17000792 RID: 1938
		// (get) Token: 0x06002ECC RID: 11980 RVA: 0x000C5A94 File Offset: 0x000C3C94
		public List<Participant> Participants
		{
			get
			{
				return this.mParticipants;
			}
		}

		// Token: 0x17000793 RID: 1939
		// (get) Token: 0x06002ECD RID: 11981 RVA: 0x000C5A9C File Offset: 0x000C3C9C
		public string PendingParticipantId
		{
			get
			{
				return this.mPendingParticipantId;
			}
		}

		// Token: 0x17000794 RID: 1940
		// (get) Token: 0x06002ECE RID: 11982 RVA: 0x000C5AA4 File Offset: 0x000C3CA4
		public Participant PendingParticipant
		{
			get
			{
				return (this.mPendingParticipantId != null) ? this.GetParticipant(this.mPendingParticipantId) : null;
			}
		}

		// Token: 0x17000795 RID: 1941
		// (get) Token: 0x06002ECF RID: 11983 RVA: 0x000C5AC4 File Offset: 0x000C3CC4
		public TurnBasedMatch.MatchTurnStatus TurnStatus
		{
			get
			{
				return this.mTurnStatus;
			}
		}

		// Token: 0x17000796 RID: 1942
		// (get) Token: 0x06002ED0 RID: 11984 RVA: 0x000C5ACC File Offset: 0x000C3CCC
		public TurnBasedMatch.MatchStatus Status
		{
			get
			{
				return this.mMatchStatus;
			}
		}

		// Token: 0x17000797 RID: 1943
		// (get) Token: 0x06002ED1 RID: 11985 RVA: 0x000C5AD4 File Offset: 0x000C3CD4
		public int Variant
		{
			get
			{
				return this.mVariant;
			}
		}

		// Token: 0x17000798 RID: 1944
		// (get) Token: 0x06002ED2 RID: 11986 RVA: 0x000C5ADC File Offset: 0x000C3CDC
		public int AvailableAutomatchSlots
		{
			get
			{
				return this.mAvailableAutomatchSlots;
			}
		}

		// Token: 0x06002ED3 RID: 11987 RVA: 0x000C5AE4 File Offset: 0x000C3CE4
		public override string ToString()
		{
			return string.Format("[TurnBasedMatch: mMatchId={0}, mData={1}, mCanRematch={2}, mSelfParticipantId={3}, mParticipants={4}, mPendingParticipantId={5}, mTurnStatus={6}, mMatchStatus={7}, mVariant={8}]", new object[]
			{
				this.mMatchId,
				this.mData,
				this.mCanRematch,
				this.mSelfParticipantId,
				this.mParticipants,
				this.mPendingParticipantId,
				this.mTurnStatus,
				this.mMatchStatus,
				this.mVariant
			});
		}

		// Token: 0x04001DE8 RID: 7656
		private string mMatchId;

		// Token: 0x04001DE9 RID: 7657
		private byte[] mData;

		// Token: 0x04001DEA RID: 7658
		private bool mCanRematch;

		// Token: 0x04001DEB RID: 7659
		private int mAvailableAutomatchSlots;

		// Token: 0x04001DEC RID: 7660
		private string mSelfParticipantId;

		// Token: 0x04001DED RID: 7661
		private List<Participant> mParticipants;

		// Token: 0x04001DEE RID: 7662
		private string mPendingParticipantId;

		// Token: 0x04001DEF RID: 7663
		private TurnBasedMatch.MatchTurnStatus mTurnStatus;

		// Token: 0x04001DF0 RID: 7664
		private TurnBasedMatch.MatchStatus mMatchStatus;

		// Token: 0x04001DF1 RID: 7665
		private int mVariant;

		// Token: 0x020006A0 RID: 1696
		public enum MatchStatus
		{
			// Token: 0x04001DF3 RID: 7667
			Active,
			// Token: 0x04001DF4 RID: 7668
			AutoMatching,
			// Token: 0x04001DF5 RID: 7669
			Cancelled,
			// Token: 0x04001DF6 RID: 7670
			Complete,
			// Token: 0x04001DF7 RID: 7671
			Expired,
			// Token: 0x04001DF8 RID: 7672
			Unknown,
			// Token: 0x04001DF9 RID: 7673
			Deleted
		}

		// Token: 0x020006A1 RID: 1697
		public enum MatchTurnStatus
		{
			// Token: 0x04001DFB RID: 7675
			Complete,
			// Token: 0x04001DFC RID: 7676
			Invited,
			// Token: 0x04001DFD RID: 7677
			MyTurn,
			// Token: 0x04001DFE RID: 7678
			TheirTurn,
			// Token: 0x04001DFF RID: 7679
			Unknown
		}
	}
}
