using System;
using UnityEngine;

// Token: 0x02000341 RID: 833
public class SelfSelectReticleComponent : MonoBehaviour
{
	// Token: 0x06001CC8 RID: 7368 RVA: 0x000C1168 File Offset: 0x000BF368
	private void Awake()
	{
		if (this.projector != null)
		{
			this._projectorMaterialInstance = new Material(this.projector.material);
			this.projector.material = this._projectorMaterialInstance;
		}
	}

	// Token: 0x06001CC9 RID: 7369 RVA: 0x000C11B0 File Offset: 0x000BF3B0
	private void OnDestroy()
	{
		if (this.projector != null)
		{
			UnityEngine.Object.Destroy(this._projectorMaterialInstance);
			this._projectorMaterialInstance = null;
		}
	}

	// Token: 0x06001CCA RID: 7370 RVA: 0x000C11D8 File Offset: 0x000BF3D8
	private void Update()
	{
		if (this._shouldShow)
		{
			this._alpha = Mathf.Min(this._alpha + Time.deltaTime * this.speed, 1f);
		}
		else
		{
			this._alpha = Mathf.Max(0f, this._alpha - Time.deltaTime * this.speed);
			if (this._alpha <= 0f)
			{
				base.gameObject.SetActive(false);
			}
		}
		if (this._shouldHide && this._alpha >= 1f)
		{
			this._shouldShow = false;
			this._shouldHide = false;
		}
		this._projectorMaterialInstance.color = new Color(1f, 1f, 1f, this._alpha);
	}

	// Token: 0x06001CCB RID: 7371 RVA: 0x000C12A8 File Offset: 0x000BF4A8
	public void Show()
	{
		base.gameObject.SetActive(true);
		this._shouldShow = true;
		this._shouldHide = false;
	}

	// Token: 0x06001CCC RID: 7372 RVA: 0x000C12C4 File Offset: 0x000BF4C4
	public void Hide()
	{
		this._shouldHide = true;
	}

	// Token: 0x0400168B RID: 5771
	public Projector projector;

	// Token: 0x0400168C RID: 5772
	public float speed = 5f;

	// Token: 0x0400168D RID: 5773
	private bool _shouldShow;

	// Token: 0x0400168E RID: 5774
	private bool _shouldHide;

	// Token: 0x0400168F RID: 5775
	private float _alpha;

	// Token: 0x04001690 RID: 5776
	private Material _projectorMaterialInstance;
}
