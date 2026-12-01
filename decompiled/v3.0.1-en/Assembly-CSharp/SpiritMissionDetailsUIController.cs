using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using Shared;
using UnityEngine;

// Token: 0x02000A66 RID: 2662
public class SpiritMissionDetailsUIController : SpiritMissionUIController
{
	// Token: 0x17000D10 RID: 3344
	// (get) Token: 0x06005180 RID: 20864 RVA: 0x001A2B10 File Offset: 0x001A0D10
	public FusionMission mission
	{
		get
		{
			return this._mission;
		}
	}

	// Token: 0x06005181 RID: 20865 RVA: 0x001A2B18 File Offset: 0x001A0D18
	public void Start()
	{
		this.slotGroup.OnSpiritEquipped += this.SelectSpirit;
	}

	// Token: 0x06005182 RID: 20866 RVA: 0x001A2B34 File Offset: 0x001A0D34
	public void Update()
	{
		if (this._mission.Status == eMissionStatus.Added && this._mission.ExpiredAt < EB.Time.Now)
		{
			base.Close();
		}
	}

	// Token: 0x06005183 RID: 20867 RVA: 0x001A2B70 File Offset: 0x001A0D70
	public void OnAutoFillCrewClick()
	{
		FusionMissionData spiritMissionData = SpiritMissionHelper.GetSpiritMissionData(this.mission);
		Dictionary<SpiritInstance, double> calculatedSoloChances = new Dictionary<SpiritInstance, double>();
		ArrayList arrayList = new ArrayList();
		List<SpiritInstance> spirits = GameUtils.GetCurrentRecord().SpiritsRecord.spirits;
		List<SpiritInstance> list = new List<SpiritInstance>();
		int count = spirits.Count;
		for (int i = 0; i < count; i++)
		{
			SpiritInstance spiritInstance = spirits[i];
			if (!spiritInstance.IsOnMission && !spiritInstance.Missing)
			{
				list.Add(spiritInstance);
				arrayList.Clear();
				arrayList.Add(SpiritMissionHelper.GetSpiritData(spiritInstance));
				FusionMissionResult fusionMissionResult = FusionMissionHelper.calculateChance(spiritMissionData, arrayList);
				calculatedSoloChances.Add(spiritInstance, fusionMissionResult.chance);
			}
		}
		list.Sort(delegate(SpiritInstance x, SpiritInstance y)
		{
			double num = calculatedSoloChances[x];
			double num2 = calculatedSoloChances[y];
			if (num > num2)
			{
				return -1;
			}
			if (num2 > num)
			{
				return 1;
			}
			if (x.XP < y.XP)
			{
				return -1;
			}
			if (y.XP < x.XP)
			{
				return 1;
			}
			return 0;
		});
		int j;
		for (j = 0; j < list.Count; j++)
		{
			if (this._spiritsToSend.Count >= this._mission.NumberSpiritsRequired)
			{
				break;
			}
			if (this.CurrentSuccessChance() >= 1f)
			{
				break;
			}
			if (!this._spiritsToSend.Contains(list[j]))
			{
				this.AddSpirit(list[j]);
			}
		}
		bool flag = this._spiritsToSend.Count < this._mission.NumberSpiritsRequired;
		if (flag && j < list.Count)
		{
			for (int k = list.Count - 1; k >= j; k--)
			{
				if (this._spiritsToSend.Count >= this.mission.NumberSpiritsRequired)
				{
					break;
				}
				if (!this._spiritsToSend.Contains(list[k]))
				{
					this.AddSpirit(list[k]);
				}
			}
		}
	}

	// Token: 0x06005184 RID: 20868 RVA: 0x001A2D54 File Offset: 0x001A0F54
	protected override void OnDestroy()
	{
		base.OnDestroy();
		CharacterManager.Instance.CurrentCharacter.SpiritsRecord.ClearNewSpirits();
		CharacterManager.Instance.CurrentCharacter.SpiritsRecord.Update(null, false);
	}

	// Token: 0x06005185 RID: 20869 RVA: 0x001A2D94 File Offset: 0x001A0F94
	public virtual void SetMission(FusionMission mission)
	{
		this._mission = mission;
		this.missionStats.SetMission(this._mission);
		this.tooltipData.TooltipData = this._mission;
		this.buttonController.parameter = this._mission.Queue.ToString();
		if (this.dangerousIcon != null)
		{
			this.dangerousIcon.SetActive(this._mission.Dangerous);
		}
		this.slotGroup.SetSlotCount(this._mission.NumberSpiritsRequired);
		this.costContainer.SetActive(mission.HasCosts);
		this.startLabel.gameObject.SetActive(!mission.HasCosts);
		if (mission.HasCosts)
		{
			for (int i = 0; i < mission.Costs.Count; i++)
			{
				UICurrency uicurrency = (i >= this.currencyCosts.Count) ? null : this.currencyCosts[i];
				if (uicurrency != null)
				{
					uicurrency.SetRedeemer(mission.Costs[i], false);
				}
			}
		}
		this._weaknesses = new List<SpiritMissionWeaknessUIComponent>();
		foreach (eElement elementWeakness in this._mission.ElementWeaknesses)
		{
			SpiritMissionWeaknessUIComponent spiritMissionWeaknessUIComponent = this.CreateWeakness();
			spiritMissionWeaknessUIComponent.SetElementWeakness(elementWeakness);
			this._weaknesses.Add(spiritMissionWeaknessUIComponent);
		}
		foreach (SpiritModel.eType typeWeakness in this._mission.TypeWeaknesses)
		{
			SpiritMissionWeaknessUIComponent spiritMissionWeaknessUIComponent2 = this.CreateWeakness();
			spiritMissionWeaknessUIComponent2.SetTypeWeakness(typeWeakness);
			this._weaknesses.Add(spiritMissionWeaknessUIComponent2);
		}
		foreach (SpiritModel.eGender genderWeakness in this._mission.GenderWeaknesses)
		{
			SpiritMissionWeaknessUIComponent spiritMissionWeaknessUIComponent3 = this.CreateWeakness();
			spiritMissionWeaknessUIComponent3.SetGenderWeakness(genderWeakness);
			this._weaknesses.Add(spiritMissionWeaknessUIComponent3);
		}
		foreach (SpiritModel.eBackground backgroundWeakness in this._mission.BackgroundWeaknesses)
		{
			SpiritMissionWeaknessUIComponent spiritMissionWeaknessUIComponent4 = this.CreateWeakness();
			spiritMissionWeaknessUIComponent4.SetBackgroundWeakness(backgroundWeakness);
			this._weaknesses.Add(spiritMissionWeaknessUIComponent4);
		}
		if (mission.Status == eMissionStatus.Added)
		{
			this.dragDropInv.ToggleToEdit();
			this.slotGroup.ToggleToEdit();
		}
		else
		{
			this.dragDropInv.ToggleToObserve();
			this.slotGroup.ToggleToObserve();
			int num = 0;
			foreach (int num2 in mission.SpiritUIDs)
			{
				SpiritInstance spiritInstanceByUID = global::PlayerManager.LocalPlayerController().SpiritInventory.GetSpiritInstanceByUID(num2);
				if (spiritInstanceByUID != null)
				{
					this.slotGroup.AssignSpiritToSlot(spiritInstanceByUID, num);
				}
				else
				{
					UnityEngine.Debug.LogError(string.Concat(new object[]
					{
						"Tried to populate a spirit (",
						num2,
						") to slot #: ",
						num
					}));
				}
				num++;
			}
			this.RefreshSelectedSpirits();
		}
		this.startButton.gameObject.SetActive(mission.Status == eMissionStatus.Added);
		this.weaknessGrid.Reposition();
		if (this.noWeaknessesLabel != null)
		{
			this.noWeaknessesLabel.SetActive(this._weaknesses.Count == 0);
		}
		this.UpdateSuccessChance();
	}

	// Token: 0x06005186 RID: 20870 RVA: 0x001A31EC File Offset: 0x001A13EC
	public void SelectSpirit(SpiritInstance spirit)
	{
		this.RefreshSelectedSpirits();
	}

	// Token: 0x06005187 RID: 20871 RVA: 0x001A31F4 File Offset: 0x001A13F4
	public void RemoveSpirit(SpiritInstance spirit)
	{
		this.slotGroup.RemoveGear(spirit);
	}

	// Token: 0x06005188 RID: 20872 RVA: 0x001A3204 File Offset: 0x001A1404
	public void AddSpirit(SpiritInstance spirit)
	{
		if (this._spiritsToSend.Count < this._mission.NumberSpiritsRequired)
		{
			this.slotGroup.EquipGear(spirit, true);
		}
	}

	// Token: 0x06005189 RID: 20873 RVA: 0x001A3230 File Offset: 0x001A1430
	public void ToggleSpirit(SpiritInstance spirit)
	{
		if (this._spiritsToSend.Contains(spirit))
		{
			this.RemoveSpirit(spirit);
			EventManager.instance.Raise(new SpiritToggledForMissionEvent(false));
		}
		else
		{
			this.AddSpirit(spirit);
			EventManager.instance.Raise(new SpiritToggledForMissionEvent(true));
		}
	}

	// Token: 0x0600518A RID: 20874 RVA: 0x001A3284 File Offset: 0x001A1484
	public void ShowDangerousWarning()
	{
		UIModalModel uimodalModel = new UIModalModel();
		uimodalModel.visualStyle = eModalVisualStyle.CrewConfirmation;
		uimodalModel.textTitle = "ID_UI_MODAL_DANGEROUS_TITLE";
		uimodalModel.textBody = "ID_UI_MODAL_DANGEROUS_WARNING";
		uimodalModel.buttons[eModalButtons.Accept].text = "ID_UI_MODAL_DANGEROUS_ACCEPTBUTTON";
		uimodalModel.action = delegate(eModalButtons button)
		{
			if ((button & eModalButtons.Accept) > (eModalButtons)0)
			{
				this.StartMission(true);
			}
		};
		uimodalModel.CreateAndShow();
	}

	// Token: 0x0600518B RID: 20875 RVA: 0x001A32E4 File Offset: 0x001A14E4
	public void StartMission(bool ignoreDangerous = false)
	{
		if (this == null)
		{
			return;
		}
		PlayerController playerController = global::PlayerManager.LocalPlayerController();
		SpiritInventoryComponent spiritInventoryComponent = null;
		if (playerController != null)
		{
			spiritInventoryComponent = playerController.gameObject.GetComponent<SpiritInventoryComponent>();
		}
		if (!this._manager.CanStartMissionForSet(this._mission.Set))
		{
			this.ShowActiveWarning();
			return;
		}
		if (spiritInventoryComponent.AreSpiritsOverflowing)
		{
			this.ShowSpiritWarning();
			return;
		}
		if (!ignoreDangerous && this._mission.Dangerous)
		{
			this.ShowDangerousWarning();
			return;
		}
		if (!StoreHelper.CanAffordCosts(this._mission.Costs))
		{
			this.ShowCostWarning();
			return;
		}
		this.BeginMission();
	}

	// Token: 0x0600518C RID: 20876 RVA: 0x001A3394 File Offset: 0x001A1594
	private void BeginMission()
	{
		this.startButton.enabled = false;
		List<int> list = new List<int>();
		foreach (SpiritInstance spiritInstance in this._spiritsToSend)
		{
			list.Add(spiritInstance.UID);
		}
		this._manager.Start(this._characterId, this._mission.Id, list.ToArray(), delegate(eResponseCode response, List<FusionMission> missions)
		{
			if (this == null)
			{
				return;
			}
			if (response.CheckAndShowModal(null))
			{
				base.Close();
				EventManager.instance.Raise(new SpiritMissionEvent(SpiritMissionEvent.eEventType.Start, this._mission, false));
				if (this.openMissionsListOnStart)
				{
					GameObject gameObject = UIHierarchyHelper.Instance.LoadAndPlace("UIPrefabs/Crew/UI_CrewRunMenu_Container", UIHierarchyHelper.eUIType.None, new UIAnchor.Side?(UIAnchor.Side.Center), false);
					gameObject.GetComponent<FusionScreenUI>().SetLaunchParameter("RunStarted" + this._mission.Queue.ToString());
				}
			}
		});
	}

	// Token: 0x0600518D RID: 20877 RVA: 0x001A3440 File Offset: 0x001A1640
	private void ShowCostWarning()
	{
		List<RedeemerItem> buyableCosts = StoreHelper.GetBuyableCosts(this._mission.Costs);
		if (buyableCosts.Count > 0)
		{
			InlineBuyModalModel inlineBuyModalModel = new InlineBuyModalModel(buyableCosts[0], new System.Action(this.BeginMission), "ID_UI_NeedMoreCurrency");
			inlineBuyModalModel.CreateAndShow();
			return;
		}
		UIModalModel uimodalModel = new UIModalModel();
		uimodalModel.visualStyle = eModalVisualStyle.GeneralConfirmation;
		uimodalModel.hasTextBodyBeenPreLocalized = true;
		RedeemerItem redeemerItem = this._mission.Costs[0];
		string localized = StringUtils.GetLocalized(StoreHelper.CurrencyToName(redeemerItem));
		string localized2 = StringUtils.GetLocalized("ID_UI_MODAL_SPIRITMISSIONS_CANTAFFORDCOST");
		uimodalModel.textBody = string.Format(localized2, localized, redeemerItem.Quantity, StoreHelper.CurrencyToQuantityOwned(redeemerItem));
		uimodalModel.buttons[eModalButtons.Accept].text = "ID_UI_OK";
		uimodalModel.CreateAndShow();
	}

	// Token: 0x0600518E RID: 20878 RVA: 0x001A3514 File Offset: 0x001A1714
	private void ShowActiveWarning()
	{
		UIModalModel uimodalModel = new UIModalModel();
		uimodalModel.visualStyle = eModalVisualStyle.GeneralConfirmation;
		string localizedString = GlobalStringData.GetLocalizedString("ID_UI_" + this._mission.Set.ToString().ToUpper() + "_QUEUES", true);
		string localizedString2 = GlobalStringData.GetLocalizedString("ID_UI_MODAL_SPIRITMISSIONS_NOACTIVEROOM", true);
		uimodalModel.textBody = string.Format(localizedString2, localizedString);
		uimodalModel.hasTextBodyBeenPreLocalized = true;
		uimodalModel.buttons[eModalButtons.Accept].text = "ID_UI_OK";
		uimodalModel.CreateAndShow();
	}

	// Token: 0x0600518F RID: 20879 RVA: 0x001A359C File Offset: 0x001A179C
	private void ShowSpiritWarning()
	{
		UIModalModel uimodalModel = new UIModalModel();
		uimodalModel.visualStyle = eModalVisualStyle.GeneralConfirmation;
		uimodalModel.textBody = "ID_UI_MODAL_SPIRITMISSIONS_FULL";
		uimodalModel.buttons[eModalButtons.Accept].text = "ID_UI_MODAL_SPIRITSFULL_ACCEPTBUTTON";
		uimodalModel.action = delegate(eModalButtons button)
		{
			if ((button & eModalButtons.Accept) > (eModalButtons)0)
			{
				UIHierarchyHelper.Instance.LoadAndPlace("UIPrefabs/Crew/UI_SWATCrew_Container", UIHierarchyHelper.eUIType.None, new UIAnchor.Side?(UIAnchor.Side.Center), false);
			}
		};
		uimodalModel.CreateAndShow();
	}

	// Token: 0x06005190 RID: 20880 RVA: 0x001A3604 File Offset: 0x001A1804
	public void RefreshSelectedSpirits()
	{
		this._spiritsToSend.Clear();
		for (int i = 0; i < this.slotGroup.SlotCount; i++)
		{
			SpiritInstance instanceForSlot = this.slotGroup.GetInstanceForSlot(i);
			if (instanceForSlot != null)
			{
				this._spiritsToSend.Add(instanceForSlot);
			}
		}
		this.dragDropInv.SelectGear(this._spiritsToSend);
		this.CheckWeaknesses(this._weaknesses);
		this.UpdateSuccessChance();
	}

	// Token: 0x06005191 RID: 20881 RVA: 0x001A367C File Offset: 0x001A187C
	private SpiritMissionWeaknessUIComponent CreateWeakness()
	{
		return NGUITools.AddChild(this.weaknessGrid.gameObject, this.weaknessPrefab.Value as GameObject).GetComponent<SpiritMissionWeaknessUIComponent>();
	}

	// Token: 0x06005192 RID: 20882 RVA: 0x001A36A4 File Offset: 0x001A18A4
	private void CheckWeaknesses(List<SpiritMissionWeaknessUIComponent> weaknesses)
	{
		this.ResetWeaknesses();
		List<SpiritInstance> met = SpiritMissionHelper.WeaknessMet(this._mission.BackgroundWeaknesses, this._spiritsToSend);
		List<SpiritMissionWeaknessUIComponent> weaknesses2 = this._weaknesses.FindAll((SpiritMissionWeaknessUIComponent weakness) => weakness.Weakness is SpiritModel.eBackground);
		this.SetWeaknessesState(met, weaknesses2);
		List<SpiritInstance> met2 = SpiritMissionHelper.WeaknessMet(this._mission.GenderWeaknesses, this._spiritsToSend);
		List<SpiritMissionWeaknessUIComponent> weaknesses3 = this._weaknesses.FindAll((SpiritMissionWeaknessUIComponent weakness) => weakness.Weakness is SpiritModel.eGender);
		this.SetWeaknessesState(met2, weaknesses3);
		List<SpiritInstance> met3 = SpiritMissionHelper.WeaknessMet(this._mission.TypeWeaknesses, this._spiritsToSend);
		List<SpiritMissionWeaknessUIComponent> weaknesses4 = this._weaknesses.FindAll((SpiritMissionWeaknessUIComponent weakness) => weakness.Weakness is SpiritModel.eType);
		this.SetWeaknessesState(met3, weaknesses4);
		List<SpiritInstance> met4 = SpiritMissionHelper.WeaknessMet(this._mission.ElementWeaknesses, this._spiritsToSend);
		List<SpiritMissionWeaknessUIComponent> weaknesses5 = this._weaknesses.FindAll((SpiritMissionWeaknessUIComponent weakness) => weakness.Weakness is eElement);
		this.SetWeaknessesState(met4, weaknesses5);
	}

	// Token: 0x06005193 RID: 20883 RVA: 0x001A37E0 File Offset: 0x001A19E0
	protected void ResetWeaknesses()
	{
		foreach (SpiritMissionWeaknessUIComponent spiritMissionWeaknessUIComponent in this._weaknesses)
		{
			spiritMissionWeaknessUIComponent.SetCountered(false);
		}
	}

	// Token: 0x06005194 RID: 20884 RVA: 0x001A3848 File Offset: 0x001A1A48
	protected void SetWeaknessesState(List<SpiritInstance> met, List<SpiritMissionWeaknessUIComponent> weaknesses)
	{
		List<SpiritInstance> list = new List<SpiritInstance>(met);
		foreach (SpiritMissionWeaknessUIComponent spiritMissionWeaknessUIComponent in weaknesses)
		{
			foreach (SpiritInstance spiritInstance in list)
			{
				bool flag = spiritMissionWeaknessUIComponent.CheckAgainstSpirit(spiritInstance);
				if (flag)
				{
					spiritMissionWeaknessUIComponent.SetCountered(flag);
					list.Remove(spiritInstance);
					break;
				}
			}
		}
	}

	// Token: 0x06005195 RID: 20885 RVA: 0x001A391C File Offset: 0x001A1B1C
	protected virtual void UpdateSuccessChance()
	{
		float num = this.CurrentSuccessChance();
		if (this.showPercent)
		{
			this.successChanceLabel.LiteralText = UIUtils.FormatPercentageString((num * 100f).ToString());
		}
		else
		{
			this.successChanceLabel.text = SpiritMissionHelper.ChanceToTranslation(num);
		}
		this.successChanceLabel.color = SpiritMissionHelper.ChanceToColor(num);
		if (this.successChanceBar != null)
		{
			this.successChanceBar.color = SpiritMissionHelper.ChanceToAlternativeColor(num);
		}
		this.startButton.isEnabled = (this._spiritsToSend.Count == this._mission.NumberSpiritsRequired);
		this.autoFillButton.isEnabled = (this._spiritsToSend.Count < this._mission.NumberSpiritsRequired);
	}

	// Token: 0x06005196 RID: 20886 RVA: 0x001A39EC File Offset: 0x001A1BEC
	protected float CurrentSuccessChance()
	{
		if (this._mission == null || this._spiritsToSend == null)
		{
			return 0f;
		}
		return SpiritMissionHelper.CalculateSuccessChance(this._mission, this._spiritsToSend);
	}

	// Token: 0x04005605 RID: 22021
	public SpiritMissionStatsUIComponent missionStats;

	// Token: 0x04005606 RID: 22022
	public SpiritMissionSlotGroupUIComponent slotGroup;

	// Token: 0x04005607 RID: 22023
	public SpiritMissionDragDropInventoryUIComponent dragDropInv;

	// Token: 0x04005608 RID: 22024
	public FusionUIButtonController buttonController;

	// Token: 0x04005609 RID: 22025
	public UIGrid weaknessGrid;

	// Token: 0x0400560A RID: 22026
	[Tutorial("Success Chance", null, null, true, -1, null)]
	public UISprite successChanceBar;

	// Token: 0x0400560B RID: 22027
	public UILabel successChanceLabel;

	// Token: 0x0400560C RID: 22028
	public FusionMissionTooltipData tooltipData;

	// Token: 0x0400560D RID: 22029
	[Tutorial("Start Button", null, null, true, -1, null)]
	public UIButton startButton;

	// Token: 0x0400560E RID: 22030
	public UILabel startLabel;

	// Token: 0x0400560F RID: 22031
	[Tutorial("Weaknesses Container", null, null, true, -1, null)]
	public GameObject weaknessContainer;

	// Token: 0x04005610 RID: 22032
	public GameObject dangerousIcon;

	// Token: 0x04005611 RID: 22033
	public GameObject noWeaknessesLabel;

	// Token: 0x04005612 RID: 22034
	public UIButton autoFillButton;

	// Token: 0x04005613 RID: 22035
	[ResourcesReference(typeof(GameObject), false)]
	public ResourcesReference weaknessPrefab;

	// Token: 0x04005614 RID: 22036
	public GameObject costContainer;

	// Token: 0x04005615 RID: 22037
	public List<UICurrency> currencyCosts;

	// Token: 0x04005616 RID: 22038
	public bool showPercent;

	// Token: 0x04005617 RID: 22039
	public bool openMissionsListOnStart;

	// Token: 0x04005618 RID: 22040
	private FusionMission _mission;

	// Token: 0x04005619 RID: 22041
	private List<SpiritInstance> _spiritsToSend = new List<SpiritInstance>();

	// Token: 0x0400561A RID: 22042
	private List<SpiritMissionWeaknessUIComponent> _weaknesses = new List<SpiritMissionWeaknessUIComponent>();
}
