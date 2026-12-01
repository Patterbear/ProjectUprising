using System;

// Token: 0x02000B0A RID: 2826
public static class eFrameTypeExtensions
{
	// Token: 0x060056A6 RID: 22182 RVA: 0x001BE97C File Offset: 0x001BCB7C
	public static bool IsAbility(this BaseItemIcon.eFrameType frameType)
	{
		return frameType == BaseItemIcon.eFrameType.Ability || frameType == BaseItemIcon.eFrameType.Passive;
	}

	// Token: 0x060056A7 RID: 22183 RVA: 0x001BE98C File Offset: 0x001BCB8C
	public static string GetBackgroundSlotSpriteName(this BaseItemIcon.eFrameType frameType)
	{
		switch (frameType)
		{
		case BaseItemIcon.eFrameType.Component:
			return "SWK_BG_SocketSlot";
		case BaseItemIcon.eFrameType.Ability:
			return "SWK_BG_AbilitySlot";
		case BaseItemIcon.eFrameType.Passive:
			return "SWK_BG_PassiveAbilitySlot";
		default:
			return "SWK_BG_GearSlot";
		}
	}

	// Token: 0x060056A8 RID: 22184 RVA: 0x001BE9CC File Offset: 0x001BCBCC
	public static string GetBackgroundFrameSpriteName(this BaseItemIcon.eFrameType frameType)
	{
		switch (frameType)
		{
		case BaseItemIcon.eFrameType.Component:
			return "SWK_Frame_GearEmpty";
		case BaseItemIcon.eFrameType.Ability:
			return "SWK_BG_AbilitySlot";
		case BaseItemIcon.eFrameType.Passive:
			return "SWK_BG_PassiveAbilitySlot";
		default:
			return "SWK_Frame_GearEmpty";
		}
	}

	// Token: 0x060056A9 RID: 22185 RVA: 0x001BEA0C File Offset: 0x001BCC0C
	public static string GetRarityFrameSpriteName(this BaseItemIcon.eFrameType frameType, eItemRarity rarity)
	{
		switch (frameType)
		{
		case BaseItemIcon.eFrameType.Component:
			return rarity.GetComponentFrameSpriteName();
		case BaseItemIcon.eFrameType.Ability:
		case BaseItemIcon.eFrameType.Passive:
			return string.Empty;
		default:
			return rarity.GetItemFrameSpriteName();
		}
	}
}
