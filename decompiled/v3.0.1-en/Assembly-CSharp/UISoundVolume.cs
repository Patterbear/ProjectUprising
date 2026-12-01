using System;
using UnityEngine;

// Token: 0x02000124 RID: 292
[AddComponentMenu("NGUI/Interaction/Sound Volume")]
[RequireComponent(typeof(UISlider))]
public class UISoundVolume : MonoBehaviour
{
	// Token: 0x06000A1D RID: 2589 RVA: 0x0005A318 File Offset: 0x00058518
	private void Awake()
	{
		this.mSlider = base.GetComponent<UISlider>();
		this.mSlider.value = NGUITools.soundVolume;
		EventDelegate.Add(this.mSlider.onChange, new EventDelegate.Callback(this.OnChange));
	}

	// Token: 0x06000A1E RID: 2590 RVA: 0x0005A360 File Offset: 0x00058560
	private void OnChange()
	{
		NGUITools.soundVolume = UIProgressBar.current.value;
	}

	// Token: 0x04000843 RID: 2115
	private UISlider mSlider;
}
