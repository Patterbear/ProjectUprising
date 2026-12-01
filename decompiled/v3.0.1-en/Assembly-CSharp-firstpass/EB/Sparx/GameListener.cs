using System;

namespace EB.Sparx
{
	// Token: 0x020004E9 RID: 1257
	public interface GameListener
	{
		// Token: 0x0600202D RID: 8237
		void OnJoinedGame(Game game);

		// Token: 0x0600202E RID: 8238
		void OnLeaveGame(Game game, string reason);

		// Token: 0x0600202F RID: 8239
		void OnPlayerJoined(Game game, Player player);

		// Token: 0x06002030 RID: 8240
		void OnPlayerLeft(Game game, Player player);

		// Token: 0x06002031 RID: 8241
		void OnAttributesUpdated(Game game);

		// Token: 0x06002032 RID: 8242
		void OnReceive(Game game, Player player, Packet packet);

		// Token: 0x06002033 RID: 8243
		void OnGameStarted(Game game);

		// Token: 0x06002034 RID: 8244
		void OnGameEnded(Game game);

		// Token: 0x06002035 RID: 8245
		void OnJoinGameFailed(string err);

		// Token: 0x06002036 RID: 8246
		void OnUpdate(Game game);
	}
}
