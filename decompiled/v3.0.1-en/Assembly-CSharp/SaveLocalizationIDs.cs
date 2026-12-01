using System;
using UnityEngine;

// Token: 0x02000B0F RID: 2831
public class SaveLocalizationIDs : MonoBehaviour
{
	// Token: 0x060056C2 RID: 22210 RVA: 0x001BF324 File Offset: 0x001BD524
	private void Start()
	{
		this._labels = base.GetComponentsInChildren<UILabel>();
		this._ids = new string[this._labels.Length];
		for (int i = 0; i < this._labels.Length; i++)
		{
			this._ids[i] = this._labels[i].text;
		}
	}

	// Token: 0x060056C3 RID: 22211 RVA: 0x001BF380 File Offset: 0x001BD580
	public void Retranslate()
	{
		for (int i = 0; i < this._labels.Length; i++)
		{
			this._labels[i].text = this._ids[i];
		}
	}

	// Token: 0x04005B81 RID: 23425
	private UILabel[] _labels;

	// Token: 0x04005B82 RID: 23426
	private string[] _ids;
}
