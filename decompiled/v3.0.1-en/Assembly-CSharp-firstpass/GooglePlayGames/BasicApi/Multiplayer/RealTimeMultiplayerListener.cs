using System;

namespace GooglePlayGames.BasicApi.Multiplayer
{
	// Token: 0x0200069E RID: 1694
	public interface RealTimeMultiplayerListener
	{
		// Token: 0x06002EBF RID: 11967
		void OnRoomSetupProgress(float percent);

		// Token: 0x06002EC0 RID: 11968
		void OnRoomConnected(bool success);

		// Token: 0x06002EC1 RID: 11969
		void OnLeftRoom();

		// Token: 0x06002EC2 RID: 11970
		void OnPeersConnected(string[] participantIds);

		// Token: 0x06002EC3 RID: 11971
		void OnPeersDisconnected(string[] participantIds);

		// Token: 0x06002EC4 RID: 11972
		void OnRealTimeMessageReceived(bool isReliable, string senderId, byte[] data);
	}
}
