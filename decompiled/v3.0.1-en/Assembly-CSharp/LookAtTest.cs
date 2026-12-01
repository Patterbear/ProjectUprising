using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200031E RID: 798
[ExecuteInEditMode]
public class LookAtTest : MonoBehaviour
{
	// Token: 0x06001B19 RID: 6937 RVA: 0x000B78F0 File Offset: 0x000B5AF0
	private void Start()
	{
		this.target = HeadLookAtTarget.FindByName("LookTarget").gameObject;
	}

	// Token: 0x06001B1A RID: 6938 RVA: 0x000B7908 File Offset: 0x000B5B08
	private void Update()
	{
		this.controllers.ForEach(delegate(HeadLookAtController controller)
		{
			controller.EnableLookAt = this.tracking;
			controller.SetLookAtTarget((!(this.target != null)) ? null : this.target.transform, default(Vector3));
		});
	}

	// Token: 0x04001566 RID: 5478
	public bool tracking;

	// Token: 0x04001567 RID: 5479
	public List<HeadLookAtController> controllers;

	// Token: 0x04001568 RID: 5480
	public GameObject target;
}
