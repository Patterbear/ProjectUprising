using System;
using UnityEngine;

// Token: 0x020002EB RID: 747
[DialogueActionUsage(true)]
[Serializable]
public class DialogueActionWeaponUsage : DialogueActionBase
{
	// Token: 0x060018A8 RID: 6312 RVA: 0x000AA2EC File Offset: 0x000A84EC
	protected override void Execute()
	{
		GameObject gameObject = CharacterComponent.FindCharacter(this.character, this.characterConversationTag);
		if (null != gameObject)
		{
			CombatAnimationSwapSystem componentInChildren = gameObject.GetComponentInChildren<CombatAnimationSwapSystem>();
			if (componentInChildren != null)
			{
				componentInChildren.SetWeaponHolsterAnimationsEnabled(this.PlayHolsterAnimations);
			}
			EquipmentSwapSystem componentInChildren2 = gameObject.GetComponentInChildren<EquipmentSwapSystem>();
			if (componentInChildren2 != null)
			{
				componentInChildren2.RenderBaseOrOverrideEquipment(Equipment.eSlot.Weapon, this.PlayHolsterAnimations);
			}
		}
	}

	// Token: 0x040013E9 RID: 5097
	[Parameter("Character", "")]
	public CharacterModel character;

	// Token: 0x040013EA RID: 5098
	[Parameter("Conversation Tag", "")]
	public SpawnerLocationComponent.eConversationTag characterConversationTag;

	// Token: 0x040013EB RID: 5099
	[Parameter("Play Holster Animations", "")]
	public bool PlayHolsterAnimations = true;
}
