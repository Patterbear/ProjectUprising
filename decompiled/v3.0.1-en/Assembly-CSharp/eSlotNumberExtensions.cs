using System;

// Token: 0x020001F3 RID: 499
public static class eSlotNumberExtensions
{
	// Token: 0x060010C3 RID: 4291 RVA: 0x00086314 File Offset: 0x00084514
	public static string GetLocalizedLabelForSlot(this eSlotNumber slot)
	{
		return "ID_SLOT_" + slot;
	}

	// Token: 0x060010C4 RID: 4292 RVA: 0x00086328 File Offset: 0x00084528
	public static string GetLocalizedStringForSlot(this eSlotNumber slot)
	{
		return StringUtils.GetLocalized(slot.GetLocalizedLabelForSlot());
	}

	// Token: 0x060010C5 RID: 4293 RVA: 0x00086338 File Offset: 0x00084538
	public static string GetAssociatedUISprite(this eSlotNumber slot)
	{
		switch (slot)
		{
		case eSlotNumber.None:
			return "SWK_Icon_Gesture_Tap";
		case eSlotNumber.Mobility:
			return "SWK_Icon_Gesture_DoubleTap";
		case eSlotNumber.Charge:
			return "SWK_Icon_Gesture_DragHero";
		case eSlotNumber.AOE:
			return "SWK_Icon_Gesture_TapHero";
		case eSlotNumber.Ultimate:
			return "SWK_Icon_Gesture_Ultimate";
		case eSlotNumber.Passive:
			return "SWK_Icon_PartyMemberEmpty";
		case eSlotNumber.Passive2:
			return "SWK_Icon_PartyMemberEmpty";
		default:
			return string.Empty;
		}
	}

	// Token: 0x060010C6 RID: 4294 RVA: 0x000863A0 File Offset: 0x000845A0
	public static string GetAutoAttackUISprite()
	{
		return "SWK_Icon_Gesture_Tap";
	}

	// Token: 0x060010C7 RID: 4295 RVA: 0x000863A8 File Offset: 0x000845A8
	public static string GetAutoAttackLocalizedString()
	{
		return "ID_SLOT_AutoAttack";
	}
}
