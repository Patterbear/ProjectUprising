using System;
using UnityEngine;

// Token: 0x0200096A RID: 2410
public class DamageTextUI : MonoBehaviour
{
	// Token: 0x17000BFC RID: 3068
	// (get) Token: 0x06004898 RID: 18584 RVA: 0x0017652C File Offset: 0x0017472C
	public Transform FloatTransform
	{
		get
		{
			return this._floatTransform;
		}
	}

	// Token: 0x17000BFD RID: 3069
	// (get) Token: 0x06004899 RID: 18585 RVA: 0x00176534 File Offset: 0x00174734
	public GameObject DamageStrong
	{
		get
		{
			return this._damageStrong;
		}
	}

	// Token: 0x17000BFE RID: 3070
	// (get) Token: 0x0600489A RID: 18586 RVA: 0x0017653C File Offset: 0x0017473C
	public UISprite DamageStrongWidget
	{
		get
		{
			return this._damageStrongWidget;
		}
	}

	// Token: 0x17000BFF RID: 3071
	// (get) Token: 0x0600489B RID: 18587 RVA: 0x00176544 File Offset: 0x00174744
	public GameObject DamageWeak
	{
		get
		{
			return this._damageWeak;
		}
	}

	// Token: 0x17000C00 RID: 3072
	// (get) Token: 0x0600489C RID: 18588 RVA: 0x0017654C File Offset: 0x0017474C
	public UISprite DamageWeakWidget
	{
		get
		{
			return this._damageWeakWidget;
		}
	}

	// Token: 0x17000C01 RID: 3073
	// (get) Token: 0x0600489D RID: 18589 RVA: 0x00176554 File Offset: 0x00174754
	public GameObject DamageNeutral
	{
		get
		{
			return this._damageNeutral;
		}
	}

	// Token: 0x17000C02 RID: 3074
	// (get) Token: 0x0600489E RID: 18590 RVA: 0x0017655C File Offset: 0x0017475C
	public UISprite DamageNeutralWidget
	{
		get
		{
			return this._damageNeutralWidget;
		}
	}

	// Token: 0x0600489F RID: 18591 RVA: 0x00176564 File Offset: 0x00174764
	public void HideChildren()
	{
		if (this._damageStrong != null)
		{
			this._damageStrong.SetActive(false);
		}
		if (this._damageStrongWidget != null)
		{
			this._damageStrongWidget.gameObject.SetActive(false);
		}
		if (this._damageWeak != null)
		{
			this._damageWeak.SetActive(false);
		}
		if (this._damageWeakWidget != null)
		{
			this._damageWeakWidget.gameObject.SetActive(false);
		}
		if (this._damageNeutral != null)
		{
			this._damageNeutral.SetActive(false);
		}
		if (this._damageNeutralWidget != null)
		{
			this._damageNeutralWidget.gameObject.SetActive(false);
		}
	}

	// Token: 0x04004DD7 RID: 19927
	[SerializeField]
	private Transform _floatTransform;

	// Token: 0x04004DD8 RID: 19928
	[SerializeField]
	private GameObject _damageStrong;

	// Token: 0x04004DD9 RID: 19929
	[SerializeField]
	private UISprite _damageStrongWidget;

	// Token: 0x04004DDA RID: 19930
	[SerializeField]
	private GameObject _damageWeak;

	// Token: 0x04004DDB RID: 19931
	[SerializeField]
	private UISprite _damageWeakWidget;

	// Token: 0x04004DDC RID: 19932
	[SerializeField]
	private GameObject _damageNeutral;

	// Token: 0x04004DDD RID: 19933
	[SerializeField]
	private UISprite _damageNeutralWidget;
}
