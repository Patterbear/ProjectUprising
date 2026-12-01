using System;
using System.Collections.Generic;

namespace GooglePlayGames.BasicApi.Multiplayer
{
	// Token: 0x02000699 RID: 1689
	public class MatchOutcome
	{
		// Token: 0x06002EA7 RID: 11943 RVA: 0x000C55C0 File Offset: 0x000C37C0
		public void SetParticipantResult(string participantId, MatchOutcome.ParticipantResult result, int placement)
		{
			if (!this.mParticipantIds.Contains(participantId))
			{
				this.mParticipantIds.Add(participantId);
			}
			this.mPlacements[participantId] = placement;
			this.mResults[participantId] = result;
		}

		// Token: 0x06002EA8 RID: 11944 RVA: 0x000C5604 File Offset: 0x000C3804
		public void SetParticipantResult(string participantId, MatchOutcome.ParticipantResult result)
		{
			this.SetParticipantResult(participantId, result, -1);
		}

		// Token: 0x06002EA9 RID: 11945 RVA: 0x000C5610 File Offset: 0x000C3810
		public void SetParticipantResult(string participantId, int placement)
		{
			this.SetParticipantResult(participantId, MatchOutcome.ParticipantResult.Unset, placement);
		}

		// Token: 0x17000784 RID: 1924
		// (get) Token: 0x06002EAA RID: 11946 RVA: 0x000C561C File Offset: 0x000C381C
		public List<string> ParticipantIds
		{
			get
			{
				return this.mParticipantIds;
			}
		}

		// Token: 0x06002EAB RID: 11947 RVA: 0x000C5624 File Offset: 0x000C3824
		public MatchOutcome.ParticipantResult GetResultFor(string participantId)
		{
			return (!this.mResults.ContainsKey(participantId)) ? MatchOutcome.ParticipantResult.Unset : this.mResults[participantId];
		}

		// Token: 0x06002EAC RID: 11948 RVA: 0x000C564C File Offset: 0x000C384C
		public int GetPlacementFor(string participantId)
		{
			return (!this.mPlacements.ContainsKey(participantId)) ? -1 : this.mPlacements[participantId];
		}

		// Token: 0x06002EAD RID: 11949 RVA: 0x000C5674 File Offset: 0x000C3874
		public override string ToString()
		{
			string str = "[MatchOutcome";
			foreach (string text in this.mParticipantIds)
			{
				str += string.Format(" {0}->({1},{2})", text, this.GetResultFor(text), this.GetPlacementFor(text));
			}
			return str + "]";
		}

		// Token: 0x04001DCD RID: 7629
		public const int PlacementUnset = -1;

		// Token: 0x04001DCE RID: 7630
		private List<string> mParticipantIds = new List<string>();

		// Token: 0x04001DCF RID: 7631
		private Dictionary<string, int> mPlacements = new Dictionary<string, int>();

		// Token: 0x04001DD0 RID: 7632
		private Dictionary<string, MatchOutcome.ParticipantResult> mResults = new Dictionary<string, MatchOutcome.ParticipantResult>();

		// Token: 0x0200069A RID: 1690
		public enum ParticipantResult
		{
			// Token: 0x04001DD2 RID: 7634
			Unset = -1,
			// Token: 0x04001DD3 RID: 7635
			None,
			// Token: 0x04001DD4 RID: 7636
			Win,
			// Token: 0x04001DD5 RID: 7637
			Loss,
			// Token: 0x04001DD6 RID: 7638
			Tie
		}
	}
}
