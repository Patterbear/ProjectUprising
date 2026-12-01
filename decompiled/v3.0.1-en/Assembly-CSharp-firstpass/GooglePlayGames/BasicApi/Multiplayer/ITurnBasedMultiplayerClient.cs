using System;

namespace GooglePlayGames.BasicApi.Multiplayer
{
	// Token: 0x02000696 RID: 1686
	public interface ITurnBasedMultiplayerClient
	{
		// Token: 0x06002E92 RID: 11922
		void CreateQuickMatch(int minOpponents, int maxOpponents, int variant, Action<bool, TurnBasedMatch> callback);

		// Token: 0x06002E93 RID: 11923
		void CreateWithInvitationScreen(int minOpponents, int maxOpponents, int variant, Action<bool, TurnBasedMatch> callback);

		// Token: 0x06002E94 RID: 11924
		void AcceptFromInbox(Action<bool, TurnBasedMatch> callback);

		// Token: 0x06002E95 RID: 11925
		void AcceptInvitation(string invitationId, Action<bool, TurnBasedMatch> callback);

		// Token: 0x06002E96 RID: 11926
		void RegisterMatchDelegate(MatchDelegate del);

		// Token: 0x06002E97 RID: 11927
		void TakeTurn(string matchId, byte[] data, string pendingParticipantId, Action<bool> callback);

		// Token: 0x06002E98 RID: 11928
		int GetMaxMatchDataSize();

		// Token: 0x06002E99 RID: 11929
		void Finish(string matchId, byte[] data, MatchOutcome outcome, Action<bool> callback);

		// Token: 0x06002E9A RID: 11930
		void AcknowledgeFinished(string matchId, Action<bool> callback);

		// Token: 0x06002E9B RID: 11931
		void Leave(string matchId, Action<bool> callback);

		// Token: 0x06002E9C RID: 11932
		void LeaveDuringTurn(string matchId, string pendingParticipantId, Action<bool> callback);

		// Token: 0x06002E9D RID: 11933
		void Cancel(string matchId, Action<bool> callback);

		// Token: 0x06002E9E RID: 11934
		void Rematch(string matchId, Action<bool, TurnBasedMatch> callback);

		// Token: 0x06002E9F RID: 11935
		void DeclineInvitation(string invitationId);
	}
}
