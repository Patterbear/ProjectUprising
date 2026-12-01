using System;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000942 RID: 2370
public class ListedChatMessageModel
{
	// Token: 0x17000BE1 RID: 3041
	// (get) Token: 0x060047A4 RID: 18340 RVA: 0x00171A2C File Offset: 0x0016FC2C
	public bool CanDisplay
	{
		get
		{
			return !ProfileManager.Instance.IsPlayerMuted(this.playerId);
		}
	}

	// Token: 0x04004CEC RID: 19692
	public static readonly Color RelicMerchantColor = new Color(0.17f, 0.71f, 0.95f);

	// Token: 0x04004CED RID: 19693
	public Id playerId;

	// Token: 0x04004CEE RID: 19694
	public string message;

	// Token: 0x04004CEF RID: 19695
	public string timestamp;

	// Token: 0x04004CF0 RID: 19696
	public string userName;

	// Token: 0x04004CF1 RID: 19697
	public string heroName;

	// Token: 0x04004CF2 RID: 19698
	public Color? heroColor;

	// Token: 0x04004CF3 RID: 19699
	public int heroLevel;

	// Token: 0x04004CF4 RID: 19700
	public string heroSpriteName;

	// Token: 0x04004CF5 RID: 19701
	public string guildId;

	// Token: 0x04004CF6 RID: 19702
	public GuildEmblem guildEmblem;

	// Token: 0x04004CF7 RID: 19703
	public bool announcement;
}
