using System;
using UnityEngine;

// Token: 0x02000A87 RID: 2695
public class UISpiritFuseVFX : MonoBehaviour
{
	// Token: 0x060052F6 RID: 21238 RVA: 0x001AC508 File Offset: 0x001AA708
	public void MoveParent(Vector3 destination)
	{
		this._parent = base.transform.parent;
		this._start = this._parent.position;
		this._end = destination;
		this._time = 0f;
		this._started = true;
	}

	// Token: 0x060052F7 RID: 21239 RVA: 0x001AC548 File Offset: 0x001AA748
	public void Update()
	{
		if (!this._started)
		{
			return;
		}
		float num = this.scaleCurve.Evaluate(this._time);
		this._time += Time.deltaTime;
		this._parent.position = Vector3.Lerp(this._start, this._end, this.positionCurve.Evaluate(this._time));
		this._parent.localScale = new Vector3(num, num, num);
	}

	// Token: 0x060052F8 RID: 21240 RVA: 0x001AC5C8 File Offset: 0x001AA7C8
	public void OnDestroy()
	{
		this._started = false;
		if (this._parent != null)
		{
			this._parent.position = this._start;
			this._parent.localScale = new Vector3(1f, 1f, 1f);
		}
	}

	// Token: 0x0400579F RID: 22431
	public AnimationCurve scaleCurve;

	// Token: 0x040057A0 RID: 22432
	public AnimationCurve positionCurve;

	// Token: 0x040057A1 RID: 22433
	public float initialWait;

	// Token: 0x040057A2 RID: 22434
	public float zoomTime;

	// Token: 0x040057A3 RID: 22435
	public float powerUpVFXTime;

	// Token: 0x040057A4 RID: 22436
	private Vector3 _start;

	// Token: 0x040057A5 RID: 22437
	private Vector3 _end;

	// Token: 0x040057A6 RID: 22438
	private float _time;

	// Token: 0x040057A7 RID: 22439
	private bool _started;

	// Token: 0x040057A8 RID: 22440
	private Transform _parent;
}
