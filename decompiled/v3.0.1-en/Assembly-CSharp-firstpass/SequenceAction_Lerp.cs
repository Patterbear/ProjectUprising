using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000430 RID: 1072
[MenuItem(Path = "Actions/Lerp")]
public class SequenceAction_Lerp : EB.Sequence.Runtime.Action
{
	// Token: 0x06001A6B RID: 6763 RVA: 0x000717DC File Offset: 0x0006F9DC
	[Entry]
	public void Start()
	{
		this._t = 0f;
		this.Duration = Mathf.Max(this.Duration, 0.01f);
		this.Activate();
	}

	// Token: 0x06001A6C RID: 6764 RVA: 0x00071814 File Offset: 0x0006FA14
	public override bool Update()
	{
		this._t += UnityEngine.Time.deltaTime;
		float num = Mathf.Clamp01(this._t / this.Duration);
		this.Lerp(num);
		if (num > 0.99f)
		{
			this.Finished.Invoke();
			return false;
		}
		return true;
	}

	// Token: 0x06001A6D RID: 6765 RVA: 0x00071868 File Offset: 0x0006FA68
	private void Lerp(float t)
	{
		GameObject gameObject = (GameObject)this.From.Value;
		GameObject gameObject2 = (GameObject)this.To.Value;
		GameObject gameObject3 = (GameObject)this.Target.Value;
		if (gameObject3 != null && gameObject != null && gameObject2 != null)
		{
			gameObject3.transform.position = Vector3.Lerp(gameObject.transform.position, gameObject2.transform.position, t);
			gameObject3.transform.rotation = Quaternion.Slerp(gameObject.transform.rotation, gameObject2.transform.rotation, t);
		}
		if (this.useScale)
		{
			if (gameObject3 != null && gameObject != null)
			{
				gameObject3.transform.localScale = Vector3.Lerp(gameObject.transform.localScale, new Vector3(this.scaleTarget, this.scaleTarget, this.scaleTarget), t);
			}
			else
			{
				EB.Debug.Log("SequenceAction_Lerp - scale cannot be used - target or from missing", new object[0]);
			}
		}
	}

	// Token: 0x040011BD RID: 4541
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable From = Variable.Null;

	// Token: 0x040011BE RID: 4542
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable To = Variable.Null;

	// Token: 0x040011BF RID: 4543
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable Target = Variable.Null;

	// Token: 0x040011C0 RID: 4544
	[EB.Sequence.Property]
	public float Duration = 1f;

	// Token: 0x040011C1 RID: 4545
	[EB.Sequence.Property]
	public bool useScale;

	// Token: 0x040011C2 RID: 4546
	[EB.Sequence.Property]
	public float scaleTarget = 1f;

	// Token: 0x040011C3 RID: 4547
	private float _t;

	// Token: 0x040011C4 RID: 4548
	[Trigger]
	public Trigger Finished = new Trigger();
}
