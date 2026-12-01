using System;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x02000927 RID: 2343
public class UIArmoryDetails : FusionScreenUI
{
	// Token: 0x060046AE RID: 18094 RVA: 0x0016C638 File Offset: 0x0016A838
	public static UIArmoryDetails OpenAtMetaSet(ArmoryMetaSetModel metaSet)
	{
		UIArmoryDetails component = UIHierarchyHelper.Instance.LoadAndPlace("UIPrefabs/Armory/UI_ArmoryDetail_Container", UIHierarchyHelper.eUIType.None, null, false).GetComponent<UIArmoryDetails>();
		component.SetData(metaSet);
		return component;
	}

	// Token: 0x060046AF RID: 18095 RVA: 0x0016C670 File Offset: 0x0016A870
	public void GoToNextSet()
	{
		this.SetData(this._nextSet);
	}

	// Token: 0x060046B0 RID: 18096 RVA: 0x0016C680 File Offset: 0x0016A880
	public void GoToPreviousSet()
	{
		this.SetData(this._previousSet);
	}

	// Token: 0x060046B1 RID: 18097 RVA: 0x0016C690 File Offset: 0x0016A890
	public void SetData(ArmoryMetaSetModel metaSet)
	{
		List<int> armoryModelIDs = GlobalArmoryData.Instance.GetArmoryModelIDs(metaSet.Type, true);
		int num = armoryModelIDs.IndexOf(metaSet.GetId());
		this._nextSet = ((num + 1 >= armoryModelIDs.Count) ? null : ArmoryMetaSetCatalog.Instance.GetModel(armoryModelIDs[num + 1]));
		this._previousSet = ((num <= 0) ? null : ArmoryMetaSetCatalog.Instance.GetModel(armoryModelIDs[num - 1]));
		NGUITools.SetActive(this.rightArrow.gameObject, this._nextSet != null);
		NGUITools.SetActive(this.leftArrow.gameObject, this._previousSet != null);
		this.screenTitle.text = metaSet.displayName;
		if (this._armoryPanels == null)
		{
			this._armoryPanels = new UIArmoryDetailsPanel[3];
			GameObject gameObject = Assets.Load<GameObject>("UIPrefabs/Armory/UI_ListedGearDetails_Container");
			for (int i = 0; i < this._armoryPanels.Length; i++)
			{
				this._armoryPanels[i] = NGUITools.AddChild(this.panelsGrid.gameObject, gameObject).GetComponent<UIArmoryDetailsPanel>();
			}
			Assets.Unload(gameObject);
		}
		for (int j = 0; j < metaSet.sets.Count; j++)
		{
			NGUITools.SetActive(this._armoryPanels[j].gameObject, metaSet.sets[j] != null);
			if (metaSet.sets[j] != null)
			{
				this._armoryPanels[j].SetArmorySet(metaSet.sets[j], metaSet);
			}
		}
		for (int k = metaSet.sets.Count; k < this._armoryPanels.Length; k++)
		{
			NGUITools.SetActive(this._armoryPanels[k].gameObject, false);
		}
		this.panelsGrid.Reposition();
	}

	// Token: 0x04004C20 RID: 19488
	public UIGrid panelsGrid;

	// Token: 0x04004C21 RID: 19489
	public UIButton rightArrow;

	// Token: 0x04004C22 RID: 19490
	public UIButton leftArrow;

	// Token: 0x04004C23 RID: 19491
	public UILabel screenTitle;

	// Token: 0x04004C24 RID: 19492
	private UIArmoryDetailsPanel[] _armoryPanels;

	// Token: 0x04004C25 RID: 19493
	private ArmoryMetaSetModel _nextSet;

	// Token: 0x04004C26 RID: 19494
	private ArmoryMetaSetModel _previousSet;
}
