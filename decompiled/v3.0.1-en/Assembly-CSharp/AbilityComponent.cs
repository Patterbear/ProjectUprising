using System;
using System.Collections.Generic;
using EB.Sparx;
using UnityEngine;

// Token: 0x0200028C RID: 652
public class AbilityComponent : BaseComponent
{
	// Token: 0x14000019 RID: 25
	// (add) Token: 0x060014F9 RID: 5369 RVA: 0x0009A3C0 File Offset: 0x000985C0
	// (remove) Token: 0x060014FA RID: 5370 RVA: 0x0009A3DC File Offset: 0x000985DC
	public event AbilityComponent.OnAbilitiesChanged AbilitiesChangedEvent;

	// Token: 0x170002FE RID: 766
	// (get) Token: 0x060014FB RID: 5371 RVA: 0x0009A3F8 File Offset: 0x000985F8
	public double RandomValue
	{
		get
		{
			return this._randomGenerator.NextDouble();
		}
	}

	// Token: 0x170002FF RID: 767
	// (get) Token: 0x060014FC RID: 5372 RVA: 0x0009A408 File Offset: 0x00098608
	public Ability[] AbilitiesArray
	{
		get
		{
			return this._abilities;
		}
	}

	// Token: 0x060014FD RID: 5373 RVA: 0x0009A410 File Offset: 0x00098610
	private static int ArrayIndexForSlot(eSlotNumber slot)
	{
		switch (slot)
		{
		case eSlotNumber.Mobility:
			return 0;
		case eSlotNumber.Charge:
			return 1;
		case eSlotNumber.AOE:
			return 2;
		case eSlotNumber.Ultimate:
			return 3;
		case eSlotNumber.Passive:
			return 4;
		case eSlotNumber.Passive2:
			return 5;
		default:
			return -1;
		}
	}

	// Token: 0x17000300 RID: 768
	// (get) Token: 0x060014FE RID: 5374 RVA: 0x0009A454 File Offset: 0x00098654
	public AbilityInstance[] ActiveAbilities
	{
		get
		{
			AbilityInstance[] array = new AbilityInstance[AbilityModel.NumAbilitySlots];
			int num = 0;
			foreach (Ability ability in this._abilities)
			{
				if (ability != null)
				{
					array[num] = new AbilityInstance(ability.Model);
				}
				num++;
			}
			return array;
		}
	}

	// Token: 0x060014FF RID: 5375 RVA: 0x0009A4AC File Offset: 0x000986AC
	private void OnEnable()
	{
		EventManager.instance.AddListener<LevelStartEvent>(new EventManager.EventDelegate<LevelStartEvent>(this.OnLevelStart), 0);
		if (!CharacterConstants.UseAbilitiesFromRecord)
		{
			SpiritInventoryComponent component = base.GetComponent<SpiritInventoryComponent>();
			if (component != null)
			{
				component.SpiritActivatedEvent += this.OnSpiritActivated;
				component.SpiritDeactivatedEvent += this.OnSpiritDeactivated;
			}
		}
	}

	// Token: 0x06001500 RID: 5376 RVA: 0x0009A514 File Offset: 0x00098714
	private void OnDisable()
	{
		SpiritInventoryComponent component = base.GetComponent<SpiritInventoryComponent>();
		if (component != null)
		{
			component.SpiritActivatedEvent -= this.OnSpiritActivated;
			component.SpiritDeactivatedEvent -= this.OnSpiritDeactivated;
		}
		EventManager.instance.RemoveListener<LevelStartEvent>(new EventManager.EventDelegate<LevelStartEvent>(this.OnLevelStart));
	}

	// Token: 0x06001501 RID: 5377 RVA: 0x0009A570 File Offset: 0x00098770
	private void OnDestroy()
	{
		if (this._abilities != null)
		{
			for (int i = 0; i < this._abilities.Length; i++)
			{
				if (this._abilities[i] != null)
				{
					this._abilities[i].UnloadSounds();
					this._abilities[i].EndPassiveEffects();
				}
			}
		}
		ItemInventoryComponent component = base.GetComponent<ItemInventoryComponent>();
		if (component != null && component.EquipmentSwapSystem != null)
		{
			component.EquipmentSwapSystem.onEquipmentChange -= this.OnEquipmentChanged;
		}
		EventManager.instance.RemoveListener<IntroCompleteEvent>(new EventManager.EventDelegate<IntroCompleteEvent>(this.OnIntroComplete));
		EventManager.instance.RemoveListener<DialogueEvent>(new EventManager.EventDelegate<DialogueEvent>(this.OnDungeonStartDialogueEvent));
	}

	// Token: 0x06001502 RID: 5378 RVA: 0x0009A630 File Offset: 0x00098830
	public void Awake()
	{
		this._viewRPC = base.FindReplicationViewForComponent<AbilityComponent>();
		this._disabledGestureFlags = new bool[AbilityModel.NumAbilitySlots];
		this._disabledUIFlags = new bool[AbilityModel.NumAbilitySlots];
		EventManager.instance.AddListener<IntroCompleteEvent>(new EventManager.EventDelegate<IntroCompleteEvent>(this.OnIntroComplete), 0);
	}

	// Token: 0x06001503 RID: 5379 RVA: 0x0009A680 File Offset: 0x00098880
	public void Initialize(CharacterModel characterModel)
	{
		this._characterModel = characterModel;
		if (this._characterModel.isPlayer)
		{
			this._characterRecord = CharacterManager.Instance.CurrentCharacter;
		}
		if (this._abilities != null)
		{
			for (int i = 0; i < this._abilities.Length; i++)
			{
				if (this._abilities[i] != null)
				{
					this._abilities[i].UnloadSounds();
					this._abilities[i].EndPassiveEffects();
				}
			}
		}
		this._hasLoadedAndCreatedAbilties = false;
		this._abilities = new Ability[AbilityModel.NumAbilitySlots];
		ItemInventoryComponent component = base.GetComponent<ItemInventoryComponent>();
		if (component != null)
		{
			component.EquipmentSwapSystem.onEquipmentChange += this.OnEquipmentChanged;
		}
	}

	// Token: 0x06001504 RID: 5380 RVA: 0x0009A740 File Offset: 0x00098940
	private void OnEquipmentChanged(Equipment inNewEquipment, Equipment.eSlot inEquipmentSlot)
	{
		this.RefreshUI();
	}

	// Token: 0x06001505 RID: 5381 RVA: 0x0009A748 File Offset: 0x00098948
	public void LoadAndCreateAbilities()
	{
		if (!this._hasLoadedAndCreatedAbilties)
		{
			if (global::PlayerManager.IsLocalPlayer(base.gameObject))
			{
				if (CharacterConstants.UseAbilitiesFromRecord)
				{
					this.LoadAbilitiesFromCharacterRecord();
				}
				else
				{
					this.LoadAbilitiesFromSpirits();
				}
			}
			else if (this._characterModel != null && this._characterModel.abilities != null)
			{
				int num = 0;
				CharacterModel.LevelSpecificAbilities current = this._characterModel.abilities.GetCurrent();
				List<AbilityModel> list = (current == null) ? null : current.abilities;
				if (list != null)
				{
					foreach (AbilityModel abilityModel in list)
					{
						if (num >= AbilityModel.NumAbilitySlots)
						{
							break;
						}
						if (null != abilityModel)
						{
							this.CreateAbility(abilityModel, num);
						}
						num++;
					}
				}
			}
			if (this._abilities != null)
			{
				foreach (Ability ability in this._abilities)
				{
					if (ability != null)
					{
						ability.Reset();
					}
				}
			}
			this._hasLoadedAndCreatedAbilties = true;
		}
	}

	// Token: 0x06001506 RID: 5382 RVA: 0x0009A89C File Offset: 0x00098A9C
	public void LoadAbilitiesFromCharacterRecord()
	{
		for (int i = 0; i < this._characterRecord.AbilitiesRecord.NumAbilitySlots; i++)
		{
			AbilityModel abilityModel = this._characterRecord.AbilitiesRecord.GetAbilityModelInSlot((eSlotNumber)i);
			if (abilityModel == null)
			{
				abilityModel = this.GetDefaultAbility((eSlotNumber)i);
			}
			if (abilityModel != null)
			{
				this.SwitchAbility(abilityModel);
			}
		}
	}

	// Token: 0x06001507 RID: 5383 RVA: 0x0009A904 File Offset: 0x00098B04
	public void ClearNewAbilities(bool save = false)
	{
		this._characterRecord.AbilitiesRecord.ClearNewAbilities();
		if (save)
		{
			this.SaveAbilities();
		}
	}

	// Token: 0x06001508 RID: 5384 RVA: 0x0009A924 File Offset: 0x00098B24
	public void MarkAbilityNew(AbilityInstance ability, bool save = false)
	{
		this._characterRecord.AbilitiesRecord.MarkAbilityAsNew(ability);
		if (save)
		{
			this.SaveAbilities();
		}
	}

	// Token: 0x06001509 RID: 5385 RVA: 0x0009A944 File Offset: 0x00098B44
	public void MarkAbilityOld(AbilityInstance ability, bool save = false)
	{
		this._characterRecord.AbilitiesRecord.MarkAbilityAsNotNew(ability);
		if (save)
		{
			this.SaveAbilities();
		}
	}

	// Token: 0x0600150A RID: 5386 RVA: 0x0009A964 File Offset: 0x00098B64
	public bool IsAbilityNew(AbilityInstance ability)
	{
		return this._characterRecord.AbilitiesRecord.IsAbilityNew(ability);
	}

	// Token: 0x0600150B RID: 5387 RVA: 0x0009A978 File Offset: 0x00098B78
	public int GetAbilitiesCount()
	{
		return (this._characterRecord != null) ? this._characterRecord.AbilitiesRecord.abilities.Count : ((!(this._characterModel == null)) ? this._characterModel.abilities.GetCurrent().abilities.Count : 0);
	}

	// Token: 0x0600150C RID: 5388 RVA: 0x0009A9DC File Offset: 0x00098BDC
	private List<AbilityInstance> GetAbilities()
	{
		return (this._characterRecord != null) ? this._characterRecord.AbilitiesRecord.abilities : new List<AbilityInstance>();
	}

	// Token: 0x0600150D RID: 5389 RVA: 0x0009AA04 File Offset: 0x00098C04
	public List<AbilityInstance> GetMutableAbilities()
	{
		return (this._characterRecord != null) ? new List<AbilityInstance>(this._characterRecord.AbilitiesRecord.abilities) : new List<AbilityInstance>();
	}

	// Token: 0x0600150E RID: 5390 RVA: 0x0009AA3C File Offset: 0x00098C3C
	public List<AbilityInstance> GetSelectedAbilities()
	{
		List<AbilityInstance> list = new List<AbilityInstance>();
		if (this._characterRecord == null)
		{
			return list;
		}
		List<AbilityInstance> abilities = this.GetAbilities();
		int[] selectedAbilities = this._characterRecord.AbilitiesRecord.selectedAbilities;
		for (int i = 0; i < selectedAbilities.Length; i++)
		{
			if (selectedAbilities[i] != 0)
			{
				for (int j = 0; j < abilities.Count; j++)
				{
					if (selectedAbilities[i] == abilities[j].AbilityId)
					{
						list.Add(abilities[j]);
						break;
					}
				}
			}
		}
		return list;
	}

	// Token: 0x0600150F RID: 5391 RVA: 0x0009AADC File Offset: 0x00098CDC
	public void EndAllAbilities()
	{
		for (int i = 0; i < this._abilities.Length; i++)
		{
			if (this._abilities[i] != null)
			{
				this._abilities[i].EndFinish();
			}
		}
	}

	// Token: 0x06001510 RID: 5392 RVA: 0x0009AB1C File Offset: 0x00098D1C
	public void SetAbilitiesEnabled(bool enabled)
	{
		this._abilitiesEnabled = enabled;
	}

	// Token: 0x06001511 RID: 5393 RVA: 0x0009AB28 File Offset: 0x00098D28
	public void SetGestureEnabled(eSlotNumber gesture, bool enabled)
	{
		int num = AbilityComponent.ArrayIndexForSlot(gesture);
		this._disabledGestureFlags[num] = !enabled;
	}

	// Token: 0x06001512 RID: 5394 RVA: 0x0009AB48 File Offset: 0x00098D48
	public void SetUIEnabled(eSlotNumber gesture, bool enabled)
	{
		int num = AbilityComponent.ArrayIndexForSlot(gesture);
		this._disabledUIFlags[num] = !enabled;
		this.RefreshUI();
		UIHierarchyHelper.Instance.hudStaticContainer.GetComponent<UIPanel>().Refresh();
	}

	// Token: 0x06001513 RID: 5395 RVA: 0x0009AB84 File Offset: 0x00098D84
	public void OnLevelStart(LevelStartEvent e)
	{
		this.SyncStartingAbilities();
	}

	// Token: 0x06001514 RID: 5396 RVA: 0x0009AB8C File Offset: 0x00098D8C
	public bool IsAvailable(int abilityIndex)
	{
		Ability ability = this._abilities[abilityIndex];
		bool flag = !this._disabledGestureFlags[abilityIndex] && this._abilitiesEnabled;
		return ability.IsAvailable() == Ability.eCastResult.ReadyToCast && flag && ability.MeetsRequirements;
	}

	// Token: 0x06001515 RID: 5397 RVA: 0x0009ABD4 File Offset: 0x00098DD4
	public Ability.eCastResult CastAbility(int abilityIndex, GameObject target, Vector3? position)
	{
		if (abilityIndex < 0 || abilityIndex >= this._abilities.Length)
		{
			return Ability.eCastResult.InvalidAbility;
		}
		Ability ability = this._abilities[abilityIndex];
		if (ability != null)
		{
			return ability.Cast(target, position);
		}
		return Ability.eCastResult.InvalidAbility;
	}

	// Token: 0x06001516 RID: 5398 RVA: 0x0009AC14 File Offset: 0x00098E14
	public Ability FindAbility(string abilityName)
	{
		for (int i = 0; i < this._abilities.Length; i++)
		{
			Ability ability = this._abilities[i];
			if (ability != null && ability.Model.abilityName.Equals(abilityName) && !this._disabledGestureFlags[i] && this._abilitiesEnabled)
			{
				return ability;
			}
		}
		return null;
	}

	// Token: 0x06001517 RID: 5399 RVA: 0x0009AC7C File Offset: 0x00098E7C
	public Ability GetAbility(int abilityIndex)
	{
		if (this._abilities == null)
		{
			return null;
		}
		if (abilityIndex < 0 || abilityIndex >= this._abilities.Length)
		{
			if (abilityIndex != -1)
			{
				Debug.LogWarning(base.gameObject.name + " trying to get ability for invalid index " + abilityIndex);
			}
			return null;
		}
		Ability ability = this._abilities[abilityIndex];
		if (ability != null && !this._disabledGestureFlags[abilityIndex] && this._abilitiesEnabled)
		{
			return ability;
		}
		return null;
	}

	// Token: 0x06001518 RID: 5400 RVA: 0x0009AD00 File Offset: 0x00098F00
	public Ability GetAbilityInSlot(eSlotNumber slotNumber)
	{
		int num = AbilityComponent.ArrayIndexForSlot(slotNumber);
		if (num == -1 || this._disabledGestureFlags[num] || !this._abilitiesEnabled)
		{
			return null;
		}
		return this.GetAbility(num);
	}

	// Token: 0x06001519 RID: 5401 RVA: 0x0009AD3C File Offset: 0x00098F3C
	public List<Ability> GetActiveAbilities()
	{
		List<Ability> list = new List<Ability>();
		for (int i = 0; i < this._abilities.Length; i++)
		{
			if (this._abilities[i] != null && this._abilities[i].IsActive && !this._disabledGestureFlags[i] && this._abilitiesEnabled)
			{
				list.Add(this._abilities[i]);
			}
		}
		return list;
	}

	// Token: 0x0600151A RID: 5402 RVA: 0x0009ADB0 File Offset: 0x00098FB0
	public int AbilityIndexForGesture(AbilityModel.eGesture gesture)
	{
		Ability ability = this.AbilityForGesture(gesture);
		return (ability != null) ? ability.Index : -1;
	}

	// Token: 0x0600151B RID: 5403 RVA: 0x0009ADD8 File Offset: 0x00098FD8
	public Ability AbilityForGesture(AbilityModel.eGesture gesture)
	{
		for (int i = 0; i < this._abilities.Length; i++)
		{
			if (this._abilities[i] != null && !this._disabledGestureFlags[i] && this._abilitiesEnabled && (this._abilities[i].Model.gesture == gesture || (gesture == AbilityModel.eGesture.DragFromSelf && this._abilities[i].Model.gesture == AbilityModel.eGesture.DragReverse)))
			{
				return this._abilities[i];
			}
		}
		return null;
	}

	// Token: 0x0600151C RID: 5404 RVA: 0x0009AE64 File Offset: 0x00099064
	public bool IsInRange(int abilityIndex, GameObject target)
	{
		Ability ability = this._abilities[abilityIndex];
		return ability.IsInRange(target);
	}

	// Token: 0x0600151D RID: 5405 RVA: 0x0009AE84 File Offset: 0x00099084
	public bool IsInRange(int abilityIndex, Vector3 position)
	{
		Ability ability = this._abilities[abilityIndex];
		return ability.IsInRange(position);
	}

	// Token: 0x0600151E RID: 5406 RVA: 0x0009AEA4 File Offset: 0x000990A4
	public void Update()
	{
		if (this._abilities != null)
		{
			foreach (Ability ability in this._abilities)
			{
				if (ability != null)
				{
					ability.Update();
				}
			}
		}
	}

	// Token: 0x0600151F RID: 5407 RVA: 0x0009AEE8 File Offset: 0x000990E8
	public int GetEquippedAbilityIdFromSlot(eSlotNumber slot)
	{
		return this._characterRecord.AbilitiesRecord.GetAbilityIdInSlot(slot);
	}

	// Token: 0x06001520 RID: 5408 RVA: 0x0009AEFC File Offset: 0x000990FC
	public AbilityInstance GetEquippedAbilityFromSlot(eSlotNumber slot)
	{
		int equippedAbilityIdFromSlot = this.GetEquippedAbilityIdFromSlot(slot);
		if (equippedAbilityIdFromSlot != 0)
		{
			return this.GetAbilityInstanceById(equippedAbilityIdFromSlot);
		}
		AbilityModel defaultAbility = this.GetDefaultAbility(slot);
		if (defaultAbility != null)
		{
			return new AbilityInstance(defaultAbility);
		}
		return null;
	}

	// Token: 0x06001521 RID: 5409 RVA: 0x0009AF3C File Offset: 0x0009913C
	public bool IsEmptyOrDefault(eSlotNumber slot)
	{
		return this.GetEquippedAbilityIdFromSlot(slot) == 0;
	}

	// Token: 0x06001522 RID: 5410 RVA: 0x0009AF48 File Offset: 0x00099148
	public bool MeetsAbilityWeaponRequirements(AbilityModel model)
	{
		if (model.weaponRequirements.Count == 0)
		{
			return true;
		}
		Equipment equipmentInSlot = base.GetComponent<ItemInventoryComponent>().GetEquipmentInSlot(Equipment.eSlot.Weapon);
		return equipmentInSlot != null && model.weaponRequirements.Contains(equipmentInSlot.EquipmentModel.weaponVariety);
	}

	// Token: 0x06001523 RID: 5411 RVA: 0x0009AF94 File Offset: 0x00099194
	public bool HasMismatchWithWeapons()
	{
		List<AbilityInstance> selectedAbilities = this.GetSelectedAbilities();
		for (int i = 0; i < selectedAbilities.Count; i++)
		{
			if (selectedAbilities[i] != null)
			{
				if (!this.MeetsAbilityWeaponRequirements(selectedAbilities[i].Model))
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x06001524 RID: 5412 RVA: 0x0009AFEC File Offset: 0x000991EC
	public AbilityInstance GetAbilityInstanceById(int id)
	{
		foreach (AbilityInstance abilityInstance in this._characterRecord.AbilitiesRecord.abilities)
		{
			if (abilityInstance.AbilityId == id)
			{
				return abilityInstance;
			}
		}
		return null;
	}

	// Token: 0x06001525 RID: 5413 RVA: 0x0009B06C File Offset: 0x0009926C
	public bool HasAbilityInstanceById(int id)
	{
		foreach (AbilityInstance abilityInstance in this._characterRecord.AbilitiesRecord.abilities)
		{
			if (abilityInstance.AbilityId == id)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06001526 RID: 5414 RVA: 0x0009B0EC File Offset: 0x000992EC
	public bool IsAbilityEquipped(AbilityInstance instance)
	{
		return this._characterRecord.AbilitiesRecord.IsAbilityEquipped(instance);
	}

	// Token: 0x06001527 RID: 5415 RVA: 0x0009B100 File Offset: 0x00099300
	public void EquipAbility(AbilityInstance ability, eSlotNumber slot)
	{
		this._characterRecord.AbilitiesRecord.EquipAbility(ability);
		this.EquipAbilityIntoSlot(ability.Model, slot);
		this.MarkAbilityOld(ability, false);
		EventManager.instance.Raise(new AbilityEquippedEvent(ability.Model));
		EventManager.instance.Raise(new TutorialEvent(eTutorialEventType.AbilityEquipped));
	}

	// Token: 0x06001528 RID: 5416 RVA: 0x0009B158 File Offset: 0x00099358
	public void UnequipAbility(eSlotNumber slot)
	{
		this._characterRecord.AbilitiesRecord.UnequipAbility(slot);
		this.UnequipAbilityFromSlot(slot);
	}

	// Token: 0x06001529 RID: 5417 RVA: 0x0009B174 File Offset: 0x00099374
	public void IncrementAbilitySet(int valueToAdd)
	{
		int num = this._characterRecord.AbilitiesRecord.currentAbilitySet;
		int numAbilitySets = this._characterRecord.AbilitiesRecord.NumAbilitySets;
		num += valueToAdd;
		if (num < 0)
		{
			num = numAbilitySets + num;
		}
		else if (num >= numAbilitySets)
		{
			num -= numAbilitySets;
		}
		this._characterRecord.AbilitiesRecord.SetCurrentAbilitySet(num);
		this.SendAbilitiesChangedEvent();
	}

	// Token: 0x0600152A RID: 5418 RVA: 0x0009B1DC File Offset: 0x000993DC
	public void SaveAbilities()
	{
		this._characterRecord.AbilitiesRecord.Update(new Action<eResponseCode>(this.AbilitiesSaved), false);
		this.SendAbilitiesChangedEvent();
	}

	// Token: 0x0600152B RID: 5419 RVA: 0x0009B204 File Offset: 0x00099404
	private void AbilitiesSaved(eResponseCode response)
	{
		if (this == null)
		{
			return;
		}
		this.SendAbilitiesChangedEvent();
	}

	// Token: 0x0600152C RID: 5420 RVA: 0x0009B21C File Offset: 0x0009941C
	public void RefreshUI()
	{
		if (global::PlayerManager.IsLocalPlayer(base.gameObject))
		{
			if (AbilityButtonLogic.SlotToButton == null)
			{
				return;
			}
			int num = 1;
			for (int i = 0; i < this._abilities.Length; i++)
			{
				if (!AbilityModel.IsPassiveSlot((eSlotNumber)num))
				{
					AbilityButtonLogic abilityButtonLogic;
					AbilityButtonLogic.SlotToButton.TryGetValue((eSlotNumber)num, out abilityButtonLogic);
					if (abilityButtonLogic == null)
					{
						if (this._abilities[i] != null)
						{
							this._abilities[i].ButtonComponent = null;
						}
					}
					else
					{
						bool state = !this._disabledUIFlags[i] && this._abilitiesEnabled;
						if (this._abilities[i] != null)
						{
							this._abilities[i].ButtonComponent = abilityButtonLogic;
						}
						else if (num == 4)
						{
							state = false;
						}
						else
						{
							abilityButtonLogic.SetUnequipped(false);
						}
						NGUITools.SetActive(abilityButtonLogic.gameObject, state);
						if (num == 1 + AbilityComponent.ArrayIndexForSlot(eSlotNumber.Ultimate))
						{
							Transform transform = abilityButtonLogic.transform.FindChild("Progress_Ultimate");
							ProgressBarLogic component = transform.GetComponent<ProgressBarLogic>();
							component.ActivateProgressBar();
						}
					}
					num++;
				}
			}
		}
	}

	// Token: 0x0600152D RID: 5421 RVA: 0x0009B338 File Offset: 0x00099538
	public List<AbilityModel> GetSelectedAbilityModels()
	{
		List<AbilityModel> list = new List<AbilityModel>();
		foreach (Ability ability in this._abilities)
		{
			if (ability != null)
			{
				list.Add(ability.Model);
			}
		}
		return list;
	}

	// Token: 0x0600152E RID: 5422 RVA: 0x0009B380 File Offset: 0x00099580
	public void ApplyPassives()
	{
		foreach (Ability ability in this._abilities)
		{
			if (ability != null)
			{
				ability.CastPassiveEffects(base.gameObject);
			}
		}
	}

	// Token: 0x0600152F RID: 5423 RVA: 0x0009B3C0 File Offset: 0x000995C0
	public void RefreshAbilitiesCooldown()
	{
		if (this._abilities != null)
		{
			for (int i = 0; i < this._abilities.Length; i++)
			{
				Ability ability = this._abilities[i];
				if (ability != null)
				{
					ability.RefreshCooldown();
				}
			}
		}
	}

	// Token: 0x06001530 RID: 5424 RVA: 0x0009B408 File Offset: 0x00099608
	public void FlourishAbilityButton(int abilityIndex)
	{
		if (this._abilities[abilityIndex] != null && null != this._abilities[abilityIndex].ButtonComponent)
		{
			this._abilities[abilityIndex].ButtonComponent.Flourish();
		}
	}

	// Token: 0x06001531 RID: 5425 RVA: 0x0009B444 File Offset: 0x00099644
	public void TeachGesture(eSlotNumber slot, Action completionCallback)
	{
		Ability abilityInSlot = this.GetAbilityInSlot(slot);
		if (abilityInSlot != null && GameConstants.DisplayGestureTutorials && !abilityInSlot.Model.IsPassive)
		{
			GestureUIData gestureData = GlobalUIData.Instance.GetGestureData(slot);
			string textTitle = string.Empty;
			if (string.IsNullOrEmpty(gestureData.modalTitle))
			{
				textTitle = string.Format("ID_UI_SPIRIT_GESTURE_UNLOCK_{0}", (eSpiritEquipSlotType)slot);
			}
			else
			{
				textTitle = gestureData.modalTitle;
			}
			UIModalAbilityModel uimodalAbilityModel = new UIModalAbilityModel();
			uimodalAbilityModel.textTitle = textTitle;
			uimodalAbilityModel.iconPath = abilityInSlot.Model.BackgroundIconPath;
			uimodalAbilityModel.Slot = slot;
			uimodalAbilityModel.buttons[eModalButtons.Accept].text = "ID_UI_OK";
			uimodalAbilityModel.action = delegate(eModalButtons result)
			{
				if (completionCallback != null)
				{
					completionCallback();
				}
			};
			uimodalAbilityModel.CreateAndShow();
		}
		else if (completionCallback != null)
		{
			completionCallback();
		}
	}

	// Token: 0x06001532 RID: 5426 RVA: 0x0009B53C File Offset: 0x0009973C
	public bool AbilitySlotIsBusy(eSlotNumber slot)
	{
		int num = AbilityComponent.ArrayIndexForSlot(slot);
		if (num != -1 && this._abilities[num] != null)
		{
			Ability ability = this._abilities[num];
			if (ability.IsBusy)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06001533 RID: 5427 RVA: 0x0009B57C File Offset: 0x0009977C
	public AbilityModel GetDefaultAbility(eSlotNumber slot)
	{
		return (!(this._characterModel == null)) ? this._characterModel.GetDefaultAbility(slot) : null;
	}

	// Token: 0x06001534 RID: 5428 RVA: 0x0009B5A4 File Offset: 0x000997A4
	public void SetSeed(int seed)
	{
		this._randomGenerator = new System.Random(seed);
	}

	// Token: 0x06001535 RID: 5429 RVA: 0x0009B5B4 File Offset: 0x000997B4
	private void LoadAbilitiesFromSpirits()
	{
		if (!global::PlayerManager.IsLocalPlayer(base.gameObject))
		{
			return;
		}
		if (CharacterConstants.UseAbilitiesFromRecord)
		{
			return;
		}
		SpiritInventoryComponent component = base.GetComponent<SpiritInventoryComponent>();
		if (component == null)
		{
			return;
		}
		component.EachActiveSpirit(delegate(int spiritSlotIndex, SpiritInstance spirit)
		{
			eSlotNumber eSlotNumber = SpiritInventoryComponent.AbilitySlotForSpiritSlot(spiritSlotIndex);
			if (eSlotNumber == eSlotNumber.None)
			{
				return;
			}
			if (spirit == null)
			{
				this.OnSpiritDeactivated(eSlotNumber);
			}
			else
			{
				this.OnSpiritActivated(spirit, eSlotNumber);
			}
		});
	}

	// Token: 0x06001536 RID: 5430 RVA: 0x0009B604 File Offset: 0x00099804
	private void OnSpiritActivated(SpiritInstance spirit, eSlotNumber slotNumber)
	{
		int num = AbilityComponent.ArrayIndexForSlot(slotNumber);
		if (num == -1 || !spirit.Model.EquippableInSlot(slotNumber))
		{
			this.EquipDefaultAbility(slotNumber);
			return;
		}
		eClass classId = base.GetComponent<PlayerController>().ClassId;
		AbilityModel ability = spirit.Model.GetAbility(classId, slotNumber);
		this.EquipAbilityIntoSlot(ability, slotNumber);
	}

	// Token: 0x06001537 RID: 5431 RVA: 0x0009B65C File Offset: 0x0009985C
	private void OnSpiritDeactivated(eSlotNumber slotNumber)
	{
		this.UnequipAbilityFromSlot(slotNumber);
	}

	// Token: 0x06001538 RID: 5432 RVA: 0x0009B668 File Offset: 0x00099868
	private bool EquipDefaultAbility(eSlotNumber slotNumber)
	{
		AbilityModel abilityModel = (!(this._characterModel == null)) ? this._characterModel.GetDefaultAbility(slotNumber) : null;
		if (abilityModel != null)
		{
			this.SwitchAbility(AbilityComponent.ArrayIndexForSlot(slotNumber), abilityModel);
			this.RefreshUI();
			return true;
		}
		return false;
	}

	// Token: 0x06001539 RID: 5433 RVA: 0x0009B6BC File Offset: 0x000998BC
	private void UnequipAbilityFromSlot(eSlotNumber slot)
	{
		int num = AbilityComponent.ArrayIndexForSlot(slot);
		if (num == -1)
		{
			return;
		}
		if (!this.EquipDefaultAbility(slot))
		{
			this.SwitchAbility(num, null);
		}
		this.RefreshUI();
	}

	// Token: 0x0600153A RID: 5434 RVA: 0x0009B6F4 File Offset: 0x000998F4
	private void EquipAbilityIntoSlot(AbilityModel ability, eSlotNumber slotNumber)
	{
		int index = AbilityComponent.ArrayIndexForSlot(slotNumber);
		if (ability != null)
		{
			this.SwitchAbility(index, ability);
		}
		else
		{
			this.EquipDefaultAbility(slotNumber);
		}
		this.RefreshUI();
	}

	// Token: 0x0600153B RID: 5435 RVA: 0x0009B730 File Offset: 0x00099930
	private void SyncStartingAbilities()
	{
		if (global::PlayerManager.IsLocalPlayer(base.gameObject) && this._abilities != null && this._viewRPC != null)
		{
			int num = 0;
			foreach (Ability ability in this._abilities)
			{
				if (ability == null)
				{
					this._viewRPC.RPC("SwitchAbilityRPC", RPCMode.Others, new object[]
					{
						num,
						-1
					});
				}
				else
				{
					this._viewRPC.RPC("SwitchAbilityRPC", RPCMode.Others, new object[]
					{
						num,
						ability.Model.GetId()
					});
				}
				num++;
			}
		}
	}

	// Token: 0x0600153C RID: 5436 RVA: 0x0009B7F8 File Offset: 0x000999F8
	private void OnIntroComplete(IntroCompleteEvent evt)
	{
		EventManager.instance.RemoveListener<IntroCompleteEvent>(new EventManager.EventDelegate<IntroCompleteEvent>(this.OnIntroComplete));
		if (GameStateManager.Instance.State == eGameState.Dungeon)
		{
			if (StoryTaskMonitor.GetDungeonStartConversation() == null)
			{
				this.DisplayNewAbilityModals();
			}
			else
			{
				EventManager.instance.AddListener<DialogueEvent>(new EventManager.EventDelegate<DialogueEvent>(this.OnDungeonStartDialogueEvent), 0);
			}
		}
	}

	// Token: 0x0600153D RID: 5437 RVA: 0x0009B860 File Offset: 0x00099A60
	private void OnDungeonStartDialogueEvent(DialogueEvent evt)
	{
		if (evt.GetEventType() == DialogueEvent.EventType.stop)
		{
			EventManager.instance.RemoveListener<DialogueEvent>(new EventManager.EventDelegate<DialogueEvent>(this.OnDungeonStartDialogueEvent));
			this.DisplayNewAbilityModals();
		}
	}

	// Token: 0x0600153E RID: 5438 RVA: 0x0009B898 File Offset: 0x00099A98
	public void DisplayNewAbilityModals()
	{
		if (this._characterRecord == null)
		{
			return;
		}
		if (!GameConstants.DisplayGestureTutorials)
		{
			return;
		}
		if (!GlobalUIData.Instance.IsFirstLevelFinished())
		{
			return;
		}
		foreach (KeyValuePair<int, bool> keyValuePair in this._characterRecord.ProgressFlagsRecord.abilityUsedFlags)
		{
			eSlotNumber key = (eSlotNumber)keyValuePair.Key;
			if (key != eSlotNumber.Mobility && this.GetAbilityInSlot(key) != null && !keyValuePair.Value)
			{
				this._characterRecord.ProgressFlagsRecord.abilityUsedFlags[keyValuePair.Key] = true;
				this.TeachGesture(key, new Action(this.DisplayNewAbilityModals));
				break;
			}
		}
	}

	// Token: 0x0600153F RID: 5439 RVA: 0x0009B984 File Offset: 0x00099B84
	public void SwitchAbility(AbilityModel abilityModel)
	{
		int num = AbilityComponent.ArrayIndexForSlot(abilityModel.slotNumber);
		if (num != -1)
		{
			this.SwitchAbility(num, abilityModel);
		}
	}

	// Token: 0x06001540 RID: 5440 RVA: 0x0009B9AC File Offset: 0x00099BAC
	public void SwitchAbility(int index, AbilityModel abilityModel)
	{
		if (NetworkOwnershipComponent.IsGameObjectLocallyOwned(base.gameObject, null))
		{
			int num = (!(abilityModel == null)) ? abilityModel.GetId() : -1;
			this.SwitchAbilityRPC(index, num);
			if (null != this._viewRPC)
			{
				this._viewRPC.RPC("SwitchAbilityRPC", RPCMode.Others, new object[]
				{
					index,
					num
				});
			}
		}
	}

	// Token: 0x06001541 RID: 5441 RVA: 0x0009BA28 File Offset: 0x00099C28
	[FusionRPC]
	private void SwitchAbilityRPC(int slotIndex, int abilityModelId)
	{
		if (this._abilities == null)
		{
			return;
		}
		if (abilityModelId == -1)
		{
			if (this._abilities[slotIndex] != null)
			{
				this._abilities[slotIndex].UnloadSounds();
				this._abilities[slotIndex].EndPassiveEffects();
				this._abilities[slotIndex] = null;
			}
		}
		else
		{
			this.CreateAbility(AbilityCatalog.Instance.GetModel(abilityModelId), slotIndex);
		}
		this.SendAbilitiesChangedEvent();
	}

	// Token: 0x06001542 RID: 5442 RVA: 0x0009BA98 File Offset: 0x00099C98
	private void CreateAbility(AbilityModel abilityModel, int abilityIndex)
	{
		if (this._abilities == null)
		{
			return;
		}
		if (abilityModel != null)
		{
			if (this._abilities[abilityIndex] != null)
			{
				this._abilities[abilityIndex].UnloadSounds();
				this._abilities[abilityIndex].EndPassiveEffects();
			}
			this._abilities[abilityIndex] = new Ability(abilityModel, base.gameObject, abilityIndex);
			this._abilities[abilityIndex].Reset();
			this._abilities[abilityIndex].CastPassiveEffects(base.gameObject);
		}
	}

	// Token: 0x06001543 RID: 5443 RVA: 0x0009BB1C File Offset: 0x00099D1C
	private void SendAbilitiesChangedEvent()
	{
		this.RefreshUI();
		if (this.AbilitiesChangedEvent != null)
		{
			this.AbilitiesChangedEvent();
		}
	}

	// Token: 0x06001544 RID: 5444 RVA: 0x0009BB3C File Offset: 0x00099D3C
	public void Preload()
	{
		if (GameStateManager.Instance.IsInHostileDungeon)
		{
			AbilityButtonLogic.Preload();
			foreach (Ability ability in this._abilities)
			{
				if (ability != null)
				{
					ability.Model.PreloadEffects();
					ability.Model.PreloadAudio();
					UITextureAsync.PreloadTexture(ability.Model.BackgroundIconPath);
				}
			}
		}
	}

	// Token: 0x040011AF RID: 4527
	private const int INVALID_ABILITY_ID = -1;

	// Token: 0x040011B0 RID: 4528
	private bool _hasLoadedAndCreatedAbilties;

	// Token: 0x040011B1 RID: 4529
	private Ability[] _abilities;

	// Token: 0x040011B2 RID: 4530
	private CharacterRecord _characterRecord;

	// Token: 0x040011B3 RID: 4531
	private CharacterModel _characterModel;

	// Token: 0x040011B4 RID: 4532
	private ReplicationView _viewRPC;

	// Token: 0x040011B5 RID: 4533
	private bool[] _disabledGestureFlags;

	// Token: 0x040011B6 RID: 4534
	private bool[] _disabledUIFlags;

	// Token: 0x040011B7 RID: 4535
	private bool _abilitiesEnabled = true;

	// Token: 0x040011B8 RID: 4536
	private System.Random _randomGenerator;

	// Token: 0x02000B51 RID: 2897
	// (Invoke) Token: 0x06005880 RID: 22656
	public delegate void OnAbilitiesChanged();
}
