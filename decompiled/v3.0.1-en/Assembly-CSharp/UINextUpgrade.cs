using System;
using EB;
using UnityEngine;

// Token: 0x02000774 RID: 1908
public class UINextUpgrade : UpgradeBase
{
	// Token: 0x1700077E RID: 1918
	// (get) Token: 0x060037E3 RID: 14307 RVA: 0x0013BD48 File Offset: 0x00139F48
	// (set) Token: 0x060037E4 RID: 14308 RVA: 0x0013BD50 File Offset: 0x00139F50
	public bool isUpgrading { get; protected set; }

	// Token: 0x060037E5 RID: 14309 RVA: 0x0013BD5C File Offset: 0x00139F5C
	public void ShowUpgrade()
	{
		if (base.Gear == null)
		{
			DebugSystem.LogError("Attempting to show upgrade when there is no Gear assigned!");
			return;
		}
		if (base.HasValidUpgrade)
		{
			GameObject gameObject = UIHierarchyHelper.Instance.LoadAndPlace("UIPrefabs/Recipes/UI_UpgradeModal_Container", UIHierarchyHelper.eUIType.NewPanel, new UIAnchor.Side?(UIAnchor.Side.Center), false);
			this.screenScript = gameObject.GetComponent<UIUpgradeScreen>();
			this.screenScript.Gear = base.Gear;
			UIUpgradeScreen uiupgradeScreen = this.screenScript;
			uiupgradeScreen.onUpgraded = (System.Action<bool, GearInstance>)Delegate.Combine(uiupgradeScreen.onUpgraded, new System.Action<bool, GearInstance>(this.OnItemUpgraded));
			UIUpgradeScreen uiupgradeScreen2 = this.screenScript;
			uiupgradeScreen2.onUpgrading = (System.Action<GearInstance>)Delegate.Combine(uiupgradeScreen2.onUpgrading, new System.Action<GearInstance>(this.OnItemUpgrading));
		}
		else
		{
			switch (base.Gear.GearModel.GearType)
			{
			case eGearType.Spirit:
				UIModalModel.ShowDialog("ID_UI_SPIRIT_CantEvolve_Title", "ID_UI_SPIRIT_CantEvolve_Body_MaxedOut", null, false, true, true);
				break;
			case eGearType.Equipment:
			case eGearType.Component:
				UIModalModel.ShowDialog("ID_UI_ITEM_CantEvolve_Title", "ID_UI_ITEM_CantEvolve_Body_MaxedOut", null, false, true, true);
				break;
			}
		}
	}

	// Token: 0x060037E6 RID: 14310 RVA: 0x0013BE6C File Offset: 0x0013A06C
	protected override void Render()
	{
		base.gameObject.SetActive(base.HasValidUpgrade);
		if (base.HasValidUpgrade)
		{
			this.gearIcon.SetGearInstance(base.NextUpgrade, true, true, true);
			if (base.MeetsRequirements)
			{
				this.AddHighlight();
			}
			else if (!base.MeetsRequirements)
			{
				this.RemoveHighlight();
			}
			this.completed.SetActive(base.MeetsRequirements);
			this.details.SetActive(!base.MeetsRequirements);
		}
	}

	// Token: 0x060037E7 RID: 14311 RVA: 0x0013BEF8 File Offset: 0x0013A0F8
	private void AddHighlight()
	{
		if (this.highlightVfx != null)
		{
			return;
		}
		if (this._highlightVfxResource == null)
		{
			this._highlightVfxResource = Assets.Load<GameObject>("Bundles/VFX/FX_SWAT_UI/SW_FX_UI_ButtonCircle_green");
		}
		this.highlightVfx = (UnityEngine.Object.Instantiate(this._highlightVfxResource, this.completed.transform.position, this.completed.transform.rotation) as GameObject);
		this.highlightVfx.GetComponent<UIInsert>().Depth = this.vfxDepth;
		this.highlightVfx.transform.parent = this.completed.transform;
	}

	// Token: 0x060037E8 RID: 14312 RVA: 0x0013BFA0 File Offset: 0x0013A1A0
	private void RemoveHighlight()
	{
		if (this.highlightVfx == null)
		{
			return;
		}
		UnityEngine.Object.Destroy(this.highlightVfx);
	}

	// Token: 0x060037E9 RID: 14313 RVA: 0x0013BFC0 File Offset: 0x0013A1C0
	private void Awake()
	{
		this.gearIcon.onClick += this.OnItemClicked;
	}

	// Token: 0x060037EA RID: 14314 RVA: 0x0013BFDC File Offset: 0x0013A1DC
	private void OnDestroy()
	{
		Assets.Unload(this._highlightVfxResource);
		this.gearIcon.onClick -= this.OnItemClicked;
		base.Gear = null;
	}

	// Token: 0x060037EB RID: 14315 RVA: 0x0013C014 File Offset: 0x0013A214
	private void OnItemClicked(BaseItemIcon icon)
	{
		this.ShowUpgrade();
	}

	// Token: 0x060037EC RID: 14316 RVA: 0x0013C01C File Offset: 0x0013A21C
	private void OnItemUpgrading(GearInstance gear)
	{
		this.isUpgrading = true;
		this.onUpgrading(gear);
	}

	// Token: 0x060037ED RID: 14317 RVA: 0x0013C034 File Offset: 0x0013A234
	private void OnItemUpgraded(bool success, GearInstance gear)
	{
		if (this.screenScript != null)
		{
			UIUpgradeScreen uiupgradeScreen = this.screenScript;
			uiupgradeScreen.onUpgraded = (System.Action<bool, GearInstance>)Delegate.Remove(uiupgradeScreen.onUpgraded, new System.Action<bool, GearInstance>(this.OnItemUpgraded));
			UIUpgradeScreen uiupgradeScreen2 = this.screenScript;
			uiupgradeScreen2.onUpgrading = (System.Action<GearInstance>)Delegate.Remove(uiupgradeScreen2.onUpgrading, new System.Action<GearInstance>(this.OnItemUpgrading));
			this.screenScript = null;
		}
		this.isUpgrading = false;
		this.onUpgraded(success, gear);
	}

	// Token: 0x040040CE RID: 16590
	public BaseItemIcon gearIcon;

	// Token: 0x040040CF RID: 16591
	public GameObject completed;

	// Token: 0x040040D0 RID: 16592
	public GameObject details;

	// Token: 0x040040D1 RID: 16593
	public int vfxDepth = 145;

	// Token: 0x040040D2 RID: 16594
	public System.Action<bool, GearInstance> onUpgraded;

	// Token: 0x040040D3 RID: 16595
	public System.Action<GearInstance> onUpgrading;

	// Token: 0x040040D4 RID: 16596
	private System.Action<GearInstance> onClick;

	// Token: 0x040040D5 RID: 16597
	private GameObject highlightVfx;

	// Token: 0x040040D6 RID: 16598
	private GameObject _highlightVfxResource;

	// Token: 0x040040D7 RID: 16599
	private UIUpgradeScreen screenScript;
}
