using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000715 RID: 1813
public class PhotosensitiveFXToggle : MonoBehaviour
{
	// Token: 0x0600358E RID: 13710 RVA: 0x0012D7F4 File Offset: 0x0012B9F4
	private void Start()
	{
		EventManager.instance.AddListener<PhotosensitiveFXToggleEvent>(new EventManager.EventDelegate<PhotosensitiveFXToggleEvent>(this.OnToggle), 0);
		this.SetChildrenActive(UserData.PhotosensitiveFXEnabled);
		this.RecursivelyGatherParticleSystems(base.transform);
	}

	// Token: 0x0600358F RID: 13711 RVA: 0x0012D830 File Offset: 0x0012BA30
	private void RecursivelyGatherParticleSystems(Transform root)
	{
		int childCount = root.childCount;
		for (int i = 0; i < childCount; i++)
		{
			Transform child = root.GetChild(i);
			if (child.GetComponent<ParticleSystem>() != null)
			{
				this.pSystems.Add(child.GetComponent<ParticleSystem>());
			}
			this.RecursivelyGatherParticleSystems(child);
		}
	}

	// Token: 0x06003590 RID: 13712 RVA: 0x0012D888 File Offset: 0x0012BA88
	private void SetChildrenActive(bool active)
	{
		int childCount = base.transform.childCount;
		for (int i = 0; i < childCount; i++)
		{
			base.transform.GetChild(i).gameObject.SetActive(active);
		}
		for (int j = 0; j < this.pSystems.Count; j++)
		{
			this.pSystems[j].Play();
		}
	}

	// Token: 0x06003591 RID: 13713 RVA: 0x0012D8F8 File Offset: 0x0012BAF8
	private void OnToggle(PhotosensitiveFXToggleEvent evt)
	{
		this.SetChildrenActive(evt.fxEnabled);
	}

	// Token: 0x06003592 RID: 13714 RVA: 0x0012D908 File Offset: 0x0012BB08
	public void OnDestroy()
	{
		EventManager.instance.RemoveListener<PhotosensitiveFXToggleEvent>(new EventManager.EventDelegate<PhotosensitiveFXToggleEvent>(this.OnToggle));
	}

	// Token: 0x04003D99 RID: 15769
	public List<ParticleSystem> pSystems = new List<ParticleSystem>();
}
