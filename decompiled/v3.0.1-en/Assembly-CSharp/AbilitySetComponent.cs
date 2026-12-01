using System;
using UnityEngine;

// Token: 0x0200073C RID: 1852
public class AbilitySetComponent : MonoBehaviour
{
	// Token: 0x06003636 RID: 13878 RVA: 0x00131870 File Offset: 0x0012FA70
	public void Awake()
	{
		if (CharacterManager.Instance.CurrentCharacter != null)
		{
			this._abilitiesRecord = CharacterManager.Instance.CurrentCharacter.AbilitiesRecord;
		}
		this._abilityComponent = PlayerManager.GetLocalPlayerComponent<AbilityComponent>();
		if (this._abilityComponent != null)
		{
			this._abilityComponent.AbilitiesChangedEvent += this.OnAbilitiesChanged;
		}
		this.UpdateLabel();
	}

	// Token: 0x06003637 RID: 13879 RVA: 0x001318DC File Offset: 0x0012FADC
	public void OnDestroy()
	{
		if (this._abilityComponent != null)
		{
			this._abilityComponent.AbilitiesChangedEvent -= this.OnAbilitiesChanged;
		}
	}

	// Token: 0x06003638 RID: 13880 RVA: 0x00131914 File Offset: 0x0012FB14
	public void OnArrowLeft()
	{
		if (this._abilityComponent != null)
		{
			this._abilityComponent.IncrementAbilitySet(-1);
		}
	}

	// Token: 0x06003639 RID: 13881 RVA: 0x00131934 File Offset: 0x0012FB34
	public void OnArrowRight()
	{
		if (this._abilityComponent != null)
		{
			this._abilityComponent.IncrementAbilitySet(1);
		}
	}

	// Token: 0x0600363A RID: 13882 RVA: 0x00131954 File Offset: 0x0012FB54
	private void OnAbilitiesChanged()
	{
		this.UpdateLabel();
	}

	// Token: 0x0600363B RID: 13883 RVA: 0x0013195C File Offset: 0x0012FB5C
	private void UpdateLabel()
	{
		if (this._abilitiesRecord != null)
		{
			this.setLabel.SetFormattedText("ID_UI_ABILITYSET", new object[]
			{
				this._abilitiesRecord.currentAbilitySet + 1
			});
		}
	}

	// Token: 0x04003ED4 RID: 16084
	public UILabel setLabel;

	// Token: 0x04003ED5 RID: 16085
	private SecureCharacterRecordEntryAbilities _abilitiesRecord;

	// Token: 0x04003ED6 RID: 16086
	private AbilityComponent _abilityComponent;
}
