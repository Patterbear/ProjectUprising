using System;
using System.Collections;
using System.Collections.Generic;

// Token: 0x02000A52 RID: 2642
public class RelicCartBonusUI : FusionScreenUI
{
	// Token: 0x140000DC RID: 220
	// (add) Token: 0x06005059 RID: 20569 RVA: 0x0019CD98 File Offset: 0x0019AF98
	// (remove) Token: 0x0600505A RID: 20570 RVA: 0x0019CDB4 File Offset: 0x0019AFB4
	public event Action ContinueEvent;

	// Token: 0x17000D00 RID: 3328
	// (get) Token: 0x0600505B RID: 20571 RVA: 0x0019CDD0 File Offset: 0x0019AFD0
	public override bool AutoCloseWindow
	{
		get
		{
			return false;
		}
	}

	// Token: 0x0600505C RID: 20572 RVA: 0x0019CDD4 File Offset: 0x0019AFD4
	public void OnEnable()
	{
		this.gachaWidget.GearRevealStartEvent += this.OnRevealStart;
		this.gachaWidget.GearRevealEndEvent += this.OnRevealEnd;
		EventManager.instance.AddListener<UnhandledBackButtonEvent>(new EventManager.EventDelegate<UnhandledBackButtonEvent>(this.OnBackButton), true);
	}

	// Token: 0x0600505D RID: 20573 RVA: 0x0019CE28 File Offset: 0x0019B028
	public void OnDisable()
	{
		this.gachaWidget.GearRevealStartEvent -= this.OnRevealStart;
		this.gachaWidget.GearRevealEndEvent -= this.OnRevealEnd;
		EventManager.instance.RemoveListener<UnhandledBackButtonEvent>(new EventManager.EventDelegate<UnhandledBackButtonEvent>(this.OnBackButton));
	}

	// Token: 0x0600505E RID: 20574 RVA: 0x0019CE7C File Offset: 0x0019B07C
	public void OnContinue()
	{
		if (this.ContinueEvent != null)
		{
			this.ContinueEvent();
		}
	}

	// Token: 0x0600505F RID: 20575 RVA: 0x0019CE94 File Offset: 0x0019B094
	public void RevealGear(List<GearInstance> gear)
	{
		base.StartCoroutine(this.RevealGearCoroutine(gear));
	}

	// Token: 0x06005060 RID: 20576 RVA: 0x0019CEA4 File Offset: 0x0019B0A4
	private IEnumerator RevealGearCoroutine(List<GearInstance> gear)
	{
		this.gachaWidget.Initialize(gear, false);
		this.gachaWidget.Animate(false);
		foreach (GearInstance inst in gear)
		{
			SpiritInstance si = inst as SpiritInstance;
			if (si != null)
			{
				CharacterManager.Instance.CurrentCharacter.SpiritsRecord.MarkSpiritAsSeen(si.Model);
			}
		}
		CharacterManager.Instance.CurrentCharacter.SpiritsRecord.Update(null, false);
		while (!this.gachaWidget.IsDone)
		{
			yield return null;
		}
		yield break;
	}

	// Token: 0x06005061 RID: 20577 RVA: 0x0019CED0 File Offset: 0x0019B0D0
	private void OnRevealStart()
	{
		this.Show(false, 0f);
	}

	// Token: 0x06005062 RID: 20578 RVA: 0x0019CEE0 File Offset: 0x0019B0E0
	private void OnRevealEnd()
	{
		this.Show(true, 0f);
	}

	// Token: 0x06005063 RID: 20579 RVA: 0x0019CEF0 File Offset: 0x0019B0F0
	private void OnBackButton(UnhandledBackButtonEvent evt)
	{
		evt.Use();
		this.OnContinue();
	}

	// Token: 0x040054F7 RID: 21751
	public UILabel titleLabel;

	// Token: 0x040054F8 RID: 21752
	public UISuccessDialogueGachaWidget gachaWidget;
}
