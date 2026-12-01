using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000307 RID: 775
public class InteractionSetComponent : MonoBehaviour
{
	// Token: 0x17000380 RID: 896
	// (get) Token: 0x060019CD RID: 6605 RVA: 0x000B1688 File Offset: 0x000AF888
	[HideInInspector]
	[SerializeField]
	public string BaseName
	{
		get
		{
			string text = base.gameObject.name;
			for (int num = text.IndexOf(" (Active)"); num != -1; num = text.IndexOf(" (Active)"))
			{
				text = text.Remove(num, " (Active)".Length);
			}
			return text;
		}
	}

	// Token: 0x17000381 RID: 897
	// (get) Token: 0x060019CE RID: 6606 RVA: 0x000B16D8 File Offset: 0x000AF8D8
	public int Weight
	{
		get
		{
			return this._weight;
		}
	}

	// Token: 0x040014A1 RID: 5281
	public const string activeTag = " (Active)";

	// Token: 0x040014A2 RID: 5282
	[HideInInspector]
	[SerializeField]
	public List<SelectionRequirement> selectionRequirements = new List<SelectionRequirement>();

	// Token: 0x040014A3 RID: 5283
	[SerializeField]
	private int _weight;
}
