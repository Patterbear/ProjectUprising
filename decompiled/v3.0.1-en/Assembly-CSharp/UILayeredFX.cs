using System;
using UnityEngine;

// Token: 0x02000B18 RID: 2840
public class UILayeredFX : MonoBehaviour
{
	// Token: 0x060056E2 RID: 22242 RVA: 0x001BFAA0 File Offset: 0x001BDCA0
	private void Start()
	{
		this._parentRect = NGUITools.FindInParents<UIRect>(base.gameObject);
	}

	// Token: 0x060056E3 RID: 22243 RVA: 0x001BFAB4 File Offset: 0x001BDCB4
	private void Update()
	{
		float finalAlpha = this._parentRect.finalAlpha;
		if (finalAlpha < 1f && this._isEnabled)
		{
			foreach (object obj in base.transform)
			{
				Transform transform = (Transform)obj;
				transform.gameObject.SetActive(false);
			}
			this._isEnabled = false;
		}
		else if (finalAlpha == 1f && !this._isEnabled)
		{
			foreach (object obj2 in base.transform)
			{
				Transform transform2 = (Transform)obj2;
				transform2.gameObject.SetActive(true);
			}
			this._isEnabled = true;
		}
	}

	// Token: 0x04005B9A RID: 23450
	private UIRect _parentRect;

	// Token: 0x04005B9B RID: 23451
	private bool _isEnabled = true;
}
