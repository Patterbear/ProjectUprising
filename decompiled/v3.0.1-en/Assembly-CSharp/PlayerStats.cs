using System;
using EB;
using EB.Sparx;

// Token: 0x02000281 RID: 641
public class PlayerStats
{
	// Token: 0x060014A1 RID: 5281 RVA: 0x00097920 File Offset: 0x00095B20
	public PlayerStats(Id id)
	{
		if (Hub.Instance.GameManager.Game == null)
		{
			return;
		}
		Player player = Hub.Instance.GameManager.Game.GetPlayer(id);
		if (player == null)
		{
			return;
		}
		this.level = Dot.Integer("level", player.Attributes, 0);
		this.name = Dot.String("name", player.Attributes, string.Empty);
	}

	// Token: 0x04001183 RID: 4483
	public float damageDealt;

	// Token: 0x04001184 RID: 4484
	public float damageTaken;

	// Token: 0x04001185 RID: 4485
	public int kills;

	// Token: 0x04001186 RID: 4486
	public string name;

	// Token: 0x04001187 RID: 4487
	public int level;

	// Token: 0x04001188 RID: 4488
	public bool isDead;

	// Token: 0x04001189 RID: 4489
	public bool isDisconnected;
}
