using System;
using EB;
using UnityEngine;

// Token: 0x02000997 RID: 2455
public class GoldHUDLogic : MonoBehaviour
{
	// Token: 0x06004A5D RID: 19037 RVA: 0x0017FB4C File Offset: 0x0017DD4C
	private void Start()
	{
		GameObject gameObject = PlayerManager.LocalPlayerGameObject();
		if (gameObject != null)
		{
			this._miscInventoryComponent = gameObject.GetComponent<MiscInventoryComponent>();
			this._miscInventoryComponent.onGoldChange += this.OnGoldChange;
			this._uiLabel = base.gameObject.GetComponent<UILabel>();
			this._uiLabel.LiteralText = string.Format("{0:#,###0}", this._miscInventoryComponent.Gold);
			return;
		}
		EB.Debug.LogError("Could not obtain localPlayer GameObject", new object[0]);
	}

	// Token: 0x06004A5E RID: 19038 RVA: 0x0017FBDC File Offset: 0x0017DDDC
	public void OnGoldChange(long gold)
	{
		this._uiLabel.LiteralText = string.Format("{0:#,###0}", gold);
	}

	// Token: 0x04004F77 RID: 20343
	private UILabel _uiLabel;

	// Token: 0x04004F78 RID: 20344
	private MiscInventoryComponent _miscInventoryComponent;
}
