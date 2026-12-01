using System;
using EB.Replication;
using EB.Sparx;

// Token: 0x0200060C RID: 1548
public class GameListenerFusion : EB.Sparx.GameListener
{
	// Token: 0x14000093 RID: 147
	// (add) Token: 0x060031D5 RID: 12757 RVA: 0x0011C8E0 File Offset: 0x0011AAE0
	// (remove) Token: 0x060031D6 RID: 12758 RVA: 0x0011C8FC File Offset: 0x0011AAFC
	public event GameListenerFusion.JoinedGameHandler JoinedGameEvent;

	// Token: 0x14000094 RID: 148
	// (add) Token: 0x060031D7 RID: 12759 RVA: 0x0011C918 File Offset: 0x0011AB18
	// (remove) Token: 0x060031D8 RID: 12760 RVA: 0x0011C934 File Offset: 0x0011AB34
	public event GameListenerFusion.LeaveGameHandler LeaveGameEvent;

	// Token: 0x14000095 RID: 149
	// (add) Token: 0x060031D9 RID: 12761 RVA: 0x0011C950 File Offset: 0x0011AB50
	// (remove) Token: 0x060031DA RID: 12762 RVA: 0x0011C96C File Offset: 0x0011AB6C
	public event GameListenerFusion.PlayerJoinedHandler PlayerJoinedEvent;

	// Token: 0x14000096 RID: 150
	// (add) Token: 0x060031DB RID: 12763 RVA: 0x0011C988 File Offset: 0x0011AB88
	// (remove) Token: 0x060031DC RID: 12764 RVA: 0x0011C9A4 File Offset: 0x0011ABA4
	public event GameListenerFusion.PlayerLeftHandler PlayerLeftEvent;

	// Token: 0x14000097 RID: 151
	// (add) Token: 0x060031DD RID: 12765 RVA: 0x0011C9C0 File Offset: 0x0011ABC0
	// (remove) Token: 0x060031DE RID: 12766 RVA: 0x0011C9DC File Offset: 0x0011ABDC
	public event GameListenerFusion.GameEventHandler GameStartedEvent;

	// Token: 0x14000098 RID: 152
	// (add) Token: 0x060031DF RID: 12767 RVA: 0x0011C9F8 File Offset: 0x0011ABF8
	// (remove) Token: 0x060031E0 RID: 12768 RVA: 0x0011CA14 File Offset: 0x0011AC14
	public event GameListenerFusion.GameEventHandler GameEndedEvent;

	// Token: 0x14000099 RID: 153
	// (add) Token: 0x060031E1 RID: 12769 RVA: 0x0011CA30 File Offset: 0x0011AC30
	// (remove) Token: 0x060031E2 RID: 12770 RVA: 0x0011CA4C File Offset: 0x0011AC4C
	public event Action<string> JoinGameFailedEvent;

	// Token: 0x060031E3 RID: 12771 RVA: 0x0011CA68 File Offset: 0x0011AC68
	public void OnJoinedGame(Game game)
	{
		EB.Replication.Manager.SetGame(game);
		if (this.JoinedGameEvent != null)
		{
			this.JoinedGameEvent(game);
		}
	}

	// Token: 0x060031E4 RID: 12772 RVA: 0x0011CA88 File Offset: 0x0011AC88
	public void OnLeaveGame(Game game, string reason)
	{
		EB.Replication.Manager.ClearGame();
		if (this.LeaveGameEvent != null)
		{
			this.LeaveGameEvent(game, reason);
		}
	}

	// Token: 0x060031E5 RID: 12773 RVA: 0x0011CAA8 File Offset: 0x0011ACA8
	public void OnPlayerJoined(Game game, Player player)
	{
		EB.Replication.Manager.OnPlayerJoined(game, player);
		if (this.PlayerJoinedEvent != null)
		{
			this.PlayerJoinedEvent(game, player);
		}
	}

	// Token: 0x060031E6 RID: 12774 RVA: 0x0011CACC File Offset: 0x0011ACCC
	public void OnPlayerLeft(Game game, Player player)
	{
		EB.Replication.Manager.OnPlayerLeft(game, player);
		if (this.PlayerLeftEvent != null)
		{
			this.PlayerLeftEvent(game, player);
		}
	}

	// Token: 0x060031E7 RID: 12775 RVA: 0x0011CAF0 File Offset: 0x0011ACF0
	public void OnAttributesUpdated(Game game)
	{
	}

	// Token: 0x060031E8 RID: 12776 RVA: 0x0011CAF4 File Offset: 0x0011ACF4
	public void OnReceive(Game game, Player player, Packet packet)
	{
		EB.Replication.Manager.Receive((player == null) ? 0U : player.PlayerId, packet.Data);
	}

	// Token: 0x060031E9 RID: 12777 RVA: 0x0011CB14 File Offset: 0x0011AD14
	public void OnGameStarted(Game game)
	{
		if (this.GameStartedEvent != null)
		{
			this.GameStartedEvent(game);
		}
	}

	// Token: 0x060031EA RID: 12778 RVA: 0x0011CB30 File Offset: 0x0011AD30
	public void OnGameEnded(Game game)
	{
		if (this.GameEndedEvent != null)
		{
			this.GameEndedEvent(game);
		}
	}

	// Token: 0x060031EB RID: 12779 RVA: 0x0011CB4C File Offset: 0x0011AD4C
	public void OnJoinGameFailed(string err)
	{
		if (this.JoinGameFailedEvent != null)
		{
			this.JoinGameFailedEvent(err);
		}
	}

	// Token: 0x060031EC RID: 12780 RVA: 0x0011CB68 File Offset: 0x0011AD68
	public void OnUpdate(Game game)
	{
	}

	// Token: 0x02000B90 RID: 2960
	// (Invoke) Token: 0x0600597C RID: 22908
	public delegate void JoinedGameHandler(Game game);

	// Token: 0x02000B91 RID: 2961
	// (Invoke) Token: 0x06005980 RID: 22912
	public delegate void LeaveGameHandler(Game game, string reason);

	// Token: 0x02000B92 RID: 2962
	// (Invoke) Token: 0x06005984 RID: 22916
	public delegate void PlayerJoinedHandler(Game game, Player player);

	// Token: 0x02000B93 RID: 2963
	// (Invoke) Token: 0x06005988 RID: 22920
	public delegate void PlayerLeftHandler(Game game, Player player);

	// Token: 0x02000B94 RID: 2964
	// (Invoke) Token: 0x0600598C RID: 22924
	public delegate void GameEventHandler(Game game);
}
