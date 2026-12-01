using System;
using UnityEngine;

// Token: 0x0200097B RID: 2427
public class ExperienceHUDLogic : MonoBehaviour
{
	// Token: 0x06004966 RID: 18790 RVA: 0x0017BDA8 File Offset: 0x00179FA8
	private void Start()
	{
		this.CacheObjects();
	}

	// Token: 0x06004967 RID: 18791 RVA: 0x0017BDB0 File Offset: 0x00179FB0
	private void OnDestroy()
	{
	}

	// Token: 0x06004968 RID: 18792 RVA: 0x0017BDB4 File Offset: 0x00179FB4
	public void Update()
	{
		if (null == this._xpComponent)
		{
			this.CacheObjects();
		}
	}

	// Token: 0x06004969 RID: 18793 RVA: 0x0017BDD0 File Offset: 0x00179FD0
	private void CacheObjects()
	{
		this._foregroundSprite.fillAmount = 0f;
		GameObject gameObject = PlayerManager.LocalPlayerGameObject();
		if (gameObject != null)
		{
			this._xpComponent = gameObject.GetComponent<MiscInventoryComponent>();
			MiscInventoryComponent.SetupLevelSliderAndLabel(this._xpComponent.XP, this._foregroundSprite, this._xpLabel);
			return;
		}
	}

	// Token: 0x04004EB6 RID: 20150
	public UISprite _foregroundSprite;

	// Token: 0x04004EB7 RID: 20151
	public UILabel _xpLabel;

	// Token: 0x04004EB8 RID: 20152
	private MiscInventoryComponent _xpComponent;
}
