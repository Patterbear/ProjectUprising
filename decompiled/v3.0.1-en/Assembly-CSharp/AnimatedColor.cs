using System;
using UnityEngine;

// Token: 0x02000158 RID: 344
[ExecuteInEditMode]
[RequireComponent(typeof(UIWidget))]
public class AnimatedColor : MonoBehaviour
{
	// Token: 0x06000C73 RID: 3187 RVA: 0x0006D948 File Offset: 0x0006BB48
	private void OnEnable()
	{
		this.mWidget = base.GetComponent<UIWidget>();
		this.LateUpdate();
	}

	// Token: 0x06000C74 RID: 3188 RVA: 0x0006D95C File Offset: 0x0006BB5C
	private void LateUpdate()
	{
		this.mWidget.color = this.color;
	}

	// Token: 0x040009E0 RID: 2528
	public Color color = Color.white;

	// Token: 0x040009E1 RID: 2529
	private UIWidget mWidget;
}
