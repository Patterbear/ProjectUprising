using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000739 RID: 1849
public class AbilityDragDropItem : FusionDragDropItem
{
	// Token: 0x06003620 RID: 13856 RVA: 0x00131438 File Offset: 0x0012F638
	protected override void OnDragDropStart()
	{
		base.OnDragDropStart();
		this.selectionFrames.ForEach(delegate(UISprite sprite)
		{
			sprite.color = this.selectedColor;
		});
	}

	// Token: 0x04003EC6 RID: 16070
	public List<UISprite> selectionFrames;

	// Token: 0x04003EC7 RID: 16071
	public Color selectedColor = Color.white;
}
