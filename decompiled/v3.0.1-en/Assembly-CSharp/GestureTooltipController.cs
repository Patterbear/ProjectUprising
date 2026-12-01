using System;

// Token: 0x02000941 RID: 2369
public class GestureTooltipController : TooltipController, ITooltipController<eSpiritEquipSlotType>, ITooltipController
{
	// Token: 0x060047A1 RID: 18337 RVA: 0x001718EC File Offset: 0x0016FAEC
	public void SetTooltipData(eSpiritEquipSlotType slot)
	{
		this.typeLabel.text = string.Format("ID_UI_ABILITY_TYPE_{0}", slot.ToString());
		switch (slot)
		{
		case eSpiritEquipSlotType.Auto:
			this.gestureIcon.spriteName = "Icon_Gesture_Tap";
			this.gestureDescription.text = "ID_UI_ABILITY_TAP_ENEMY_TO_BEGIN";
			break;
		case eSpiritEquipSlotType.Mobility:
			this.gestureIcon.spriteName = "Icon_Gesture_DoubleTap";
			this.gestureDescription.text = "ID_UI_ABILITY_DOUBLE_TAP_INSTRUCTION";
			break;
		case eSpiritEquipSlotType.Charge:
			this.gestureIcon.spriteName = "Icon_Gesture_DragHero";
			this.gestureDescription.text = CharacterManager.Instance.CurrentCharacter.GeneralRecord.characterClass.GetChargeSlotDescription();
			break;
		case eSpiritEquipSlotType.AOE:
			this.gestureIcon.spriteName = "Icon_Gesture_TapHero";
			this.gestureDescription.text = "ID_UI_ABILITY_DOUBLE_TAP_CHAR_INSTRUCTION";
			break;
		case eSpiritEquipSlotType.Ultimate:
			this.gestureIcon.spriteName = "Icon_Gesture_Ultimate";
			this.gestureDescription.text = "ID_UI_ABILITY_ULTIMATE_INSTRUCTION";
			break;
		}
	}

	// Token: 0x04004CE9 RID: 19689
	public UISprite gestureIcon;

	// Token: 0x04004CEA RID: 19690
	public UILabel typeLabel;

	// Token: 0x04004CEB RID: 19691
	public UILabel gestureDescription;
}
