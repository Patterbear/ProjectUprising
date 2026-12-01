using System;
using System.Collections;
using UnityEngine;

// Token: 0x020002B8 RID: 696
public class ClickableComponent : MonoBehaviour
{
	// Token: 0x14000022 RID: 34
	// (add) Token: 0x060016DA RID: 5850 RVA: 0x000A31B8 File Offset: 0x000A13B8
	// (remove) Token: 0x060016DB RID: 5851 RVA: 0x000A31D4 File Offset: 0x000A13D4
	public event Action onModelClicked;

	// Token: 0x17000324 RID: 804
	// (get) Token: 0x060016DC RID: 5852 RVA: 0x000A31F0 File Offset: 0x000A13F0
	// (set) Token: 0x060016DD RID: 5853 RVA: 0x000A31F8 File Offset: 0x000A13F8
	public RaceModel race
	{
		get
		{
			return this._raceName;
		}
		set
		{
			this._raceName = value;
		}
	}

	// Token: 0x17000325 RID: 805
	// (get) Token: 0x060016DE RID: 5854 RVA: 0x000A3204 File Offset: 0x000A1404
	// (set) Token: 0x060016DF RID: 5855 RVA: 0x000A320C File Offset: 0x000A140C
	public eGender gender
	{
		get
		{
			return this._myGender;
		}
		set
		{
			this._myGender = value;
		}
	}

	// Token: 0x060016E0 RID: 5856 RVA: 0x000A3218 File Offset: 0x000A1418
	private IEnumerator Start()
	{
		this._collider = base.GetComponent<Collider>();
		yield return new WaitForSeconds(0.5f);
		Transform rootTransform = base.GetComponent<InventoryPlayerUIController>().SkinnedRigPrefab.transform.FindChild(eSkeletonBone.Root.SkeletonPath());
		Vector3 newPosition = base.transform.InverseTransformPoint(rootTransform.position);
		newPosition.y = (this._collider as BoxCollider).center.y;
		(this._collider as BoxCollider).center = newPosition;
		yield break;
	}

	// Token: 0x060016E1 RID: 5857 RVA: 0x000A3234 File Offset: 0x000A1434
	private void Update()
	{
		if (this._collider == null)
		{
			return;
		}
		if (Input.GetMouseButtonDown(0))
		{
			Camera main = Camera.main;
			if (main == null)
			{
				return;
			}
			Ray ray = main.ScreenPointToRay(Input.mousePosition);
			RaycastHit raycastHit;
			if (Physics.Raycast(ray, out raycastHit, 1000f) && raycastHit.transform == base.transform)
			{
				if (this.onModelClicked != null)
				{
					this.onModelClicked();
				}
				FusionAudio.PostEvent(FusionAudio.eEvent.SFX_UI_SpeciesSelect_Toast, true);
			}
		}
	}

	// Token: 0x040012AD RID: 4781
	private Collider _collider;

	// Token: 0x040012AE RID: 4782
	private RaceModel _raceName;

	// Token: 0x040012AF RID: 4783
	private eGender _myGender;
}
