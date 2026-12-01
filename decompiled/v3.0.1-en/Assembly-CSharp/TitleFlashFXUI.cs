using System;
using UnityEngine;

// Token: 0x02000AB6 RID: 2742
public class TitleFlashFXUI : MonoBehaviour
{
	// Token: 0x06005438 RID: 21560 RVA: 0x001B2BB8 File Offset: 0x001B0DB8
	private void Awake()
	{
		this.titleGlowBG.alpha = 0f;
		this.titleLinesBG.alpha = 0f;
	}

	// Token: 0x06005439 RID: 21561 RVA: 0x001B2BE8 File Offset: 0x001B0DE8
	public void StartTitleFlashFX()
	{
		UIInsert componentInChildren = this.flashFXParticleHolder.GetComponentInChildren<UIInsert>();
		componentInChildren.LoadFromPrefab("Bundles/VFX/FX_SWAT_UI/SW_FX_UI_TitleFlash");
		this.titleGlowBG.GetComponent<TweenAlpha>().ResetToBeginning();
		this.titleGlowBG.GetComponent<TweenAlpha>().enabled = true;
		this.titleLinesBG.GetComponent<TweenAlpha>().ResetToBeginning();
		this.titleLinesBG.GetComponent<TweenAlpha>().enabled = true;
	}

	// Token: 0x040058DF RID: 22751
	public UIWidget titleGlowBG;

	// Token: 0x040058E0 RID: 22752
	public UIWidget titleLinesBG;

	// Token: 0x040058E1 RID: 22753
	public GameObject flashFXParticleHolder;

	// Token: 0x040058E2 RID: 22754
	public float revealTime = 0.3f;
}
