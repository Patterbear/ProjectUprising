using System;
using System.Collections.Generic;

namespace GooglePlayGames.BasicApi.Multiplayer
{
	// Token: 0x02000695 RID: 1685
	public interface IRealTimeMultiplayerClient
	{
		// Token: 0x06002E84 RID: 11908
		void CreateQuickGame(int minOpponents, int maxOpponents, int variant, RealTimeMultiplayerListener listener);

		// Token: 0x06002E85 RID: 11909
		void CreateWithInvitationScreen(int minOpponents, int maxOppponents, int variant, RealTimeMultiplayerListener listener);

		// Token: 0x06002E86 RID: 11910
		void AcceptFromInbox(RealTimeMultiplayerListener listener);

		// Token: 0x06002E87 RID: 11911
		void AcceptInvitation(string invitationId, RealTimeMultiplayerListener listener);

		// Token: 0x06002E88 RID: 11912
		void SendMessageToAll(bool reliable, byte[] data);

		// Token: 0x06002E89 RID: 11913
		void SendMessageToAll(bool reliable, byte[] data, int offset, int length);

		// Token: 0x06002E8A RID: 11914
		void SendMessage(bool reliable, string participantId, byte[] data);

		// Token: 0x06002E8B RID: 11915
		void SendMessage(bool reliable, string participantId, byte[] data, int offset, int length);

		// Token: 0x06002E8C RID: 11916
		List<Participant> GetConnectedParticipants();

		// Token: 0x06002E8D RID: 11917
		Participant GetSelf();

		// Token: 0x06002E8E RID: 11918
		Participant GetParticipant(string participantId);

		// Token: 0x06002E8F RID: 11919
		void LeaveRoom();

		// Token: 0x06002E90 RID: 11920
		bool IsRoomConnected();

		// Token: 0x06002E91 RID: 11921
		void DeclineInvitation(string invitationId);
	}
}
