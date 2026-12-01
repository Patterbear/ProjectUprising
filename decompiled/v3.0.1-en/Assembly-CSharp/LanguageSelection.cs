using System;
using UnityEngine;

// Token: 0x020000F1 RID: 241
[AddComponentMenu("NGUI/Interaction/Language Selection")]
[RequireComponent(typeof(UIPopupList))]
public class LanguageSelection : MonoBehaviour
{
	// Token: 0x060008AD RID: 2221 RVA: 0x00050510 File Offset: 0x0004E710
	private void Start()
	{
		this.mList = base.GetComponent<UIPopupList>();
		if (Localization.knownLanguages != null)
		{
			this.mList.items.Clear();
			int i = 0;
			int num = Localization.knownLanguages.Length;
			while (i < num)
			{
				this.mList.items.Add(Localization.knownLanguages[i]);
				i++;
			}
			this.mList.value = Localization.language;
		}
		EventDelegate.Add(this.mList.onChange, new EventDelegate.Callback(this.OnChange));
	}

	// Token: 0x060008AE RID: 2222 RVA: 0x000505A4 File Offset: 0x0004E7A4
	private void OnChange()
	{
		Localization.language = UIPopupList.current.value;
	}

	// Token: 0x040006AD RID: 1709
	private UIPopupList mList;
}
