using System;
using System.Collections.Generic;
using EB;
using EB.Collections;
using UnityEngine;

// Token: 0x020009F1 RID: 2545
public class UIUpgradeRecipe : UpgradeBase
{
	// Token: 0x06004DA3 RID: 19875 RVA: 0x0018F280 File Offset: 0x0018D480
	protected override void Render()
	{
		this.Cleanup();
		UIRequirementItem uirequirementItem = this.CreateRequirementItem();
		uirequirementItem.SetupRecipe(base.Gear);
		this._recipeList.Add(new Tuple<UIRequirementItem, int>(uirequirementItem, 1));
		this.resourceReferences.Add(NGUITools.AddChild(this.table.gameObject, this._iconAddResource));
		Dictionary<int, UpgradeState> requirements = new Dictionary<int, UpgradeState>();
		base.UpgradeRequirements.ForEach(delegate(GearModel requirement)
		{
			UpgradeState upgradeState = requirements.ContainsKey(requirement.GetId()) ? requirements[requirement.GetId()] : null;
			if (upgradeState == null)
			{
				upgradeState = new UpgradeState();
				upgradeState.Gear = requirement;
				requirements.Add(requirement.GetId(), upgradeState);
			}
			upgradeState.Total++;
		});
		foreach (KeyValuePair<int, UpgradeState> keyValuePair in requirements)
		{
			UIRequirementItem uirequirementItem2 = this.CreateRequirementItem();
			uirequirementItem2.SetupRecipe(keyValuePair.Value.Gear, keyValuePair.Value.Total, base.Gear);
			this._recipeList.Add(new Tuple<UIRequirementItem, int>(uirequirementItem2, keyValuePair.Value.Total));
		}
		this.resourceReferences.Add(NGUITools.AddChild(this.table.gameObject, this._iconEqualResource));
		UIRequirementItem uirequirementItem3 = this.CreateRequirementItem();
		uirequirementItem3.SetupResult(base.NextUpgrade, base.MeetsRequirements);
		this._recipeList.Add(new Tuple<UIRequirementItem, int>(uirequirementItem3, 1));
		this.table.Reposition();
	}

	// Token: 0x06004DA4 RID: 19876 RVA: 0x0018F3FC File Offset: 0x0018D5FC
	private UIRequirementItem CreateRequirementItem()
	{
		GameObject gameObject = NGUITools.AddChild(this.table.gameObject, this._baseRequirementItemResource);
		this.resourceReferences.Add(gameObject);
		return gameObject.GetComponent<UIRequirementItem>();
	}

	// Token: 0x06004DA5 RID: 19877 RVA: 0x0018F434 File Offset: 0x0018D634
	private void Cleanup()
	{
		this.resourceReferences = new List<GameObject>();
		foreach (GameObject obj in this.resourceReferences)
		{
			UnityEngine.Object.Destroy(obj);
		}
		this.resourceReferences.Clear();
		this._recipeList.Clear();
	}

	// Token: 0x06004DA6 RID: 19878 RVA: 0x0018F4BC File Offset: 0x0018D6BC
	private void Awake()
	{
		this._iconAddResource = Assets.Load<GameObject>("UIPrefabs/Recipes/Icon_Add");
		this._iconEqualResource = Assets.Load<GameObject>("UIPrefabs/Recipes/Icon_Equal");
		this._baseRequirementItemResource = Assets.Load<GameObject>("UIPrefabs/GlobalUI_Elements/UI_BaseRequirementItem");
	}

	// Token: 0x06004DA7 RID: 19879 RVA: 0x0018F4FC File Offset: 0x0018D6FC
	private void OnDestroy()
	{
		Assets.Unload(this._iconAddResource);
		Assets.Unload(this._iconEqualResource);
		Assets.Unload(this._baseRequirementItemResource);
	}

	// Token: 0x06004DA8 RID: 19880 RVA: 0x0018F530 File Offset: 0x0018D730
	public void UpgradeMultiEvoNumber(int number)
	{
		if (number < 1)
		{
			return;
		}
		for (int i = 0; i < this._recipeList.Count; i++)
		{
			this._recipeList[i].Item1.feedbackLabel.LiteralText = (this._recipeList[i].Item2 * number).ToString();
		}
	}

	// Token: 0x040051FB RID: 20987
	public UITable table;

	// Token: 0x040051FC RID: 20988
	private List<GameObject> resourceReferences;

	// Token: 0x040051FD RID: 20989
	private GameObject _iconAddResource;

	// Token: 0x040051FE RID: 20990
	private GameObject _iconEqualResource;

	// Token: 0x040051FF RID: 20991
	private GameObject _baseRequirementItemResource;

	// Token: 0x04005200 RID: 20992
	private List<Tuple<UIRequirementItem, int>> _recipeList = new List<Tuple<UIRequirementItem, int>>();
}
