using System;
using UnityEngine;

// Token: 0x02000364 RID: 868
public class SwitchComponent : AnimatedInteractableComponent
{
	// Token: 0x06001F19 RID: 7961 RVA: 0x000C955C File Offset: 0x000C775C
	public override void Awake()
	{
		base.Awake();
		if (this.currentSide == SwitchComponent.eSide.RightUp)
		{
			this._animator.Play("Base Layer.Idle Right");
		}
		foreach (Transform transform in this.interactionPoints)
		{
			if (transform.name == "Left")
			{
				this.leftPoint = transform;
			}
			if (transform.name == "Right")
			{
				this.rightPoint = transform;
			}
		}
	}

	// Token: 0x06001F1A RID: 7962 RVA: 0x000C9618 File Offset: 0x000C7818
	public override void Interact(GameObject player)
	{
		CharacterRecord currentCharacter = CharacterManager.Instance.CurrentCharacter;
		eClass characterClass = currentCharacter.GeneralRecord.characterClass;
		eGender gender = currentCharacter.GeneralRecord.gender;
		string text = string.Concat(new string[]
		{
			"SFX_",
			characterClass.ToString(),
			"_",
			gender.ToString(),
			"_Interact_Lever",
			this.switchType.ToString()
		});
		if (this.currentSide == SwitchComponent.eSide.LeftDown)
		{
			text += "Pull";
		}
		else
		{
			text += "Push";
		}
		if (!string.IsNullOrEmpty(text))
		{
			FusionAudio.PostEventStr(text, player, true);
		}
		FusionAudio.PostEvent(FusionAudio.eEvent.SFX_Interact_Switch, player);
		if (this.currentSide == SwitchComponent.eSide.LeftDown)
		{
			this._triggerString = "LeftToRight";
		}
		else
		{
			this._triggerString = "RightToLeft";
		}
		if (this.switchType == SwitchComponent.eSwitchType.Floor)
		{
			SwitchComponent.eSide eSide = SwitchComponent.eSide.RightUp;
			if (this.leftPoint != null && this.rightPoint == null)
			{
				eSide = SwitchComponent.eSide.LeftDown;
			}
			else if (this.leftPoint != null && this.rightPoint != null && GameUtils.GetDistSqXZ(player.transform.position, this.leftPoint.position) < GameUtils.GetDistSqXZ(player.transform.position, this.rightPoint.position))
			{
				eSide = SwitchComponent.eSide.LeftDown;
			}
			if (eSide == this.currentSide)
			{
				this.interactAnimation = eInteractVariety.SwitchFloorPush;
			}
			else
			{
				this.interactAnimation = eInteractVariety.SwitchFloorPull;
			}
		}
		else if (this.switchType == SwitchComponent.eSwitchType.Wall)
		{
			if (this.currentSide == SwitchComponent.eSide.LeftDown)
			{
				this.interactAnimation = eInteractVariety.SwitchWallPush;
			}
			else
			{
				this.interactAnimation = eInteractVariety.SwitchWallPull;
			}
		}
		base.Interact(player);
	}

	// Token: 0x06001F1B RID: 7963 RVA: 0x000C97FC File Offset: 0x000C79FC
	public override bool CanBeCancelled()
	{
		return true;
	}

	// Token: 0x06001F1C RID: 7964 RVA: 0x000C9800 File Offset: 0x000C7A00
	public override void FinishInteract()
	{
		if (this._isInteracting)
		{
			base.FinishInteract();
			if (this.currentSide == SwitchComponent.eSide.LeftDown)
			{
				this.currentSide = SwitchComponent.eSide.RightUp;
			}
			else
			{
				this.currentSide = SwitchComponent.eSide.LeftDown;
			}
		}
	}

	// Token: 0x06001F1D RID: 7965 RVA: 0x000C9834 File Offset: 0x000C7A34
	protected override string GetInteractionPointsPrefab()
	{
		SwitchComponent.eSwitchType eSwitchType = this.switchType;
		if (eSwitchType == SwitchComponent.eSwitchType.Floor)
		{
			return "Prop_GroundSwitch_Locators";
		}
		if (eSwitchType != SwitchComponent.eSwitchType.Wall)
		{
			return string.Empty;
		}
		return "Prop_WallSwitch_Locators";
	}

	// Token: 0x040017C5 RID: 6085
	public Transform leftPoint;

	// Token: 0x040017C6 RID: 6086
	public Transform rightPoint;

	// Token: 0x040017C7 RID: 6087
	public SwitchComponent.eSide currentSide;

	// Token: 0x040017C8 RID: 6088
	public SwitchComponent.eSwitchType switchType;

	// Token: 0x02000365 RID: 869
	public enum eSide
	{
		// Token: 0x040017CA RID: 6090
		LeftDown,
		// Token: 0x040017CB RID: 6091
		RightUp
	}

	// Token: 0x02000366 RID: 870
	public enum eSwitchType
	{
		// Token: 0x040017CD RID: 6093
		Floor,
		// Token: 0x040017CE RID: 6094
		Wall
	}
}
