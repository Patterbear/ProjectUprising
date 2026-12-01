using System;
using UnityEngine;

// Token: 0x020008C9 RID: 2249
public class ElementInfoController : MonoBehaviour, ITooltippable<ElementTooltipData>, ITooltippable
{
	// Token: 0x17000AB3 RID: 2739
	// (get) Token: 0x06004336 RID: 17206 RVA: 0x00160770 File Offset: 0x0015E970
	// (set) Token: 0x06004337 RID: 17207 RVA: 0x00160778 File Offset: 0x0015E978
	public ElementTooltipData TooltipData { get; set; }

	// Token: 0x06004338 RID: 17208 RVA: 0x00160784 File Offset: 0x0015E984
	public void OnTooltipped(ITooltipController tooltip)
	{
	}
}
