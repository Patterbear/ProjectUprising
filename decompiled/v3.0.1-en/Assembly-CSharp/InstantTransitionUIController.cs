using System;
using System.Collections;
using UnityEngine;

// Token: 0x020007CF RID: 1999
public class InstantTransitionUIController : TransitionUIController
{
	// Token: 0x170007B8 RID: 1976
	// (get) Token: 0x060039DA RID: 14810 RVA: 0x001460AC File Offset: 0x001442AC
	private InstantTransitionModel Model
	{
		get
		{
			return this._model as InstantTransitionModel;
		}
	}

	// Token: 0x060039DB RID: 14811 RVA: 0x001460BC File Offset: 0x001442BC
	protected override void OnDestroy()
	{
		base.OnDestroy();
	}

	// Token: 0x060039DC RID: 14812 RVA: 0x001460C4 File Offset: 0x001442C4
	protected override IEnumerator StartTransition(bool shouldPlace)
	{
		yield return null;
		yield return base.StartCoroutine(base.StartTransition(shouldPlace));
		yield break;
	}

	// Token: 0x060039DD RID: 14813 RVA: 0x001460F0 File Offset: 0x001442F0
	protected override void UpdateTransition(float progress)
	{
	}

	// Token: 0x060039DE RID: 14814 RVA: 0x001460F4 File Offset: 0x001442F4
	protected override void CloseTransition()
	{
		base.Finish();
		UnityEngine.Object.Destroy(base.gameObject);
	}
}
