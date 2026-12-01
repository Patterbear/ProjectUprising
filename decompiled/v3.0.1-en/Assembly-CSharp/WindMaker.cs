using System;
using UnityEngine;

// Token: 0x020005E0 RID: 1504
[ExecuteInEditMode]
public class WindMaker : MonoBehaviour
{
	// Token: 0x06002F81 RID: 12161 RVA: 0x001119B0 File Offset: 0x0010FBB0
	private void Update()
	{
		this.UpdateWindDirection();
	}

	// Token: 0x06002F82 RID: 12162 RVA: 0x001119B8 File Offset: 0x0010FBB8
	private void UpdateWindDirection()
	{
		this._CurrentRotation = base.transform.rotation;
		if (this._CurrentRotation != this._OldRotation)
		{
			this._OldRotation = this._CurrentRotation;
			this._WindDirection = new Vector4(base.transform.forward.x, base.transform.forward.y, base.transform.forward.z, 0f);
			Shader.SetGlobalVector("_WindDirection", this._WindDirection);
		}
	}

	// Token: 0x04003873 RID: 14451
	private Vector4 _WindDirection;

	// Token: 0x04003874 RID: 14452
	public Quaternion _CurrentRotation;

	// Token: 0x04003875 RID: 14453
	private Quaternion _OldRotation;
}
