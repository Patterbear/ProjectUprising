using System;
using EB.Sparx;

namespace EB.Replication
{
	// Token: 0x02000417 RID: 1047
	public class GameListener : GameListener
	{
		// Token: 0x060019AE RID: 6574 RVA: 0x0006D854 File Offset: 0x0006BA54
		public void OnJoinedGame(Game game)
		{
			Manager.SetGame(game);
			Util.BroadcastMessage("OnJoinedGame");
		}

		// Token: 0x060019AF RID: 6575 RVA: 0x0006D868 File Offset: 0x0006BA68
		public void OnLeaveGame(Game game, string reason)
		{
			Manager.ClearGame();
			Util.BroadcastMessage("OnLeaveGame", reason);
		}

		// Token: 0x060019B0 RID: 6576 RVA: 0x0006D87C File Offset: 0x0006BA7C
		public void OnUpdate(Game game)
		{
			Manager.Update();
		}

		// Token: 0x060019B1 RID: 6577 RVA: 0x0006D884 File Offset: 0x0006BA84
		public void OnPlayerJoined(Game game, Player player)
		{
			Util.BroadcastMessage("OnPlayerJoined", player);
		}

		// Token: 0x060019B2 RID: 6578 RVA: 0x0006D894 File Offset: 0x0006BA94
		public void OnPlayerLeft(Game game, Player player)
		{
			Manager.OnPlayerLeft(game, player);
			Util.BroadcastMessage("OnPlayerLeft", player);
		}

		// Token: 0x060019B3 RID: 6579 RVA: 0x0006D8A8 File Offset: 0x0006BAA8
		public void OnAttributesUpdated(Game game)
		{
			Util.BroadcastMessage("OnAttributesUpdated");
		}

		// Token: 0x060019B4 RID: 6580 RVA: 0x0006D8B4 File Offset: 0x0006BAB4
		public void OnReceive(Game game, Player player, Packet packet)
		{
			Manager.Receive((player == null) ? 0U : player.PlayerId, packet.Data);
		}

		// Token: 0x060019B5 RID: 6581 RVA: 0x0006D8D4 File Offset: 0x0006BAD4
		public void OnGameStarted(Game game)
		{
			Util.BroadcastMessage("OnGameStarted");
		}

		// Token: 0x060019B6 RID: 6582 RVA: 0x0006D8E0 File Offset: 0x0006BAE0
		public void OnGameEnded(Game game)
		{
			Util.BroadcastMessage("OnGameEnded");
		}

		// Token: 0x060019B7 RID: 6583 RVA: 0x0006D8EC File Offset: 0x0006BAEC
		public void OnJoinGameFailed(string err)
		{
			Util.BroadcastMessage("OnJoinGameFailed", err);
		}
	}
}
