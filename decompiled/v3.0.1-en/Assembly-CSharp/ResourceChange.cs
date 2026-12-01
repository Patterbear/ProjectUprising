using System;
using UnityEngine;

// Token: 0x02000906 RID: 2310
public class ResourceChange
{
	// Token: 0x060045CA RID: 17866 RVA: 0x00168464 File Offset: 0x00166664
	public ResourceChange(GameObject owner, float amount, float timestamp, object metadata)
	{
		this._owner = owner;
		this._amount = amount;
		this._timestamp = timestamp;
		this._metadata = metadata;
	}

	// Token: 0x060045CB RID: 17867 RVA: 0x0016848C File Offset: 0x0016668C
	public ResourceChange(GameObject owner, float amount, float timestamp)
	{
		this._owner = owner;
		this._amount = amount;
		this._timestamp = timestamp;
	}

	// Token: 0x060045CC RID: 17868 RVA: 0x001684AC File Offset: 0x001666AC
	public ResourceChange(GameObject owner, float amount)
	{
		this._owner = owner;
		this._amount = amount;
		this._timestamp = Time.time;
	}

	// Token: 0x17000B9B RID: 2971
	// (get) Token: 0x060045CD RID: 17869 RVA: 0x001684D0 File Offset: 0x001666D0
	public float Amount
	{
		get
		{
			return this._amount;
		}
	}

	// Token: 0x17000B9C RID: 2972
	// (get) Token: 0x060045CE RID: 17870 RVA: 0x001684D8 File Offset: 0x001666D8
	public GameObject Owner
	{
		get
		{
			return this._owner;
		}
	}

	// Token: 0x17000B9D RID: 2973
	// (get) Token: 0x060045CF RID: 17871 RVA: 0x001684E0 File Offset: 0x001666E0
	public float Timestamp
	{
		get
		{
			return this._timestamp;
		}
	}

	// Token: 0x17000B9E RID: 2974
	// (get) Token: 0x060045D0 RID: 17872 RVA: 0x001684E8 File Offset: 0x001666E8
	public object Metadata
	{
		get
		{
			return this._metadata;
		}
	}

	// Token: 0x04004B0A RID: 19210
	private float _amount;

	// Token: 0x04004B0B RID: 19211
	private GameObject _owner;

	// Token: 0x04004B0C RID: 19212
	private float _timestamp;

	// Token: 0x04004B0D RID: 19213
	private object _metadata;
}
