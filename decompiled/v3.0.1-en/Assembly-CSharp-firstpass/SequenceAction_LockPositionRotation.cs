using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000432 RID: 1074
[MenuItem(Path = "Actions/Lock Position Rotation")]
public class SequenceAction_LockPositionRotation : EB.Sequence.Runtime.Action
{
	// Token: 0x06001A73 RID: 6771 RVA: 0x00071A14 File Offset: 0x0006FC14
	[Entry]
	public void Start()
	{
		if (this.Target.Value != null)
		{
			this._gameObject = (GameObject)this.Target.Value;
			this.Activate();
			this._started.Invoke();
		}
		else
		{
			EB.Debug.LogError("GameObject does not exist attached to SequenceAction_LockPositionRotation!", new object[0]);
		}
	}

	// Token: 0x06001A74 RID: 6772 RVA: 0x00071A70 File Offset: 0x0006FC70
	public override bool Update()
	{
		if (this._gameObject != null)
		{
			if (this._lockHeight)
			{
				this._gameObject.transform.position = new Vector3(this._gameObject.transform.position.x, this._originalPosition.y, this._gameObject.transform.position.z);
			}
			else if (this._lockLocalHeight)
			{
				this._gameObject.transform.localPosition = new Vector3(this._gameObject.transform.localPosition.x, this._originalLocalPosition.y, this._gameObject.transform.localPosition.z);
			}
			if (this._onlyRotateAroundX)
			{
				this._gameObject.transform.eulerAngles = new Vector3(this._gameObject.transform.eulerAngles.x, this._originalEulerAngles.y, this._originalEulerAngles.z);
			}
			else if (this._onlyRotateAroundY)
			{
				this._gameObject.transform.eulerAngles = new Vector3(this._originalEulerAngles.x, this._gameObject.transform.eulerAngles.y, this._originalEulerAngles.z);
			}
			else if (this._onlyRotateAroundZ)
			{
				this._gameObject.transform.eulerAngles = new Vector3(this._originalEulerAngles.x, this._originalEulerAngles.y, this._gameObject.transform.eulerAngles.z);
			}
		}
		return true;
	}

	// Token: 0x040011C7 RID: 4551
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable Target = Variable.Null;

	// Token: 0x040011C8 RID: 4552
	[EB.Sequence.Property]
	public bool _lockHeight;

	// Token: 0x040011C9 RID: 4553
	[EB.Sequence.Property]
	public bool _lockLocalHeight;

	// Token: 0x040011CA RID: 4554
	[EB.Sequence.Property]
	public bool _onlyRotateAroundX;

	// Token: 0x040011CB RID: 4555
	[EB.Sequence.Property]
	public bool _onlyRotateAroundY;

	// Token: 0x040011CC RID: 4556
	[EB.Sequence.Property]
	public bool _onlyRotateAroundZ;

	// Token: 0x040011CD RID: 4557
	private Vector3 _originalLocalPosition;

	// Token: 0x040011CE RID: 4558
	private Vector3 _originalPosition;

	// Token: 0x040011CF RID: 4559
	private Vector3 _originalEulerAngles;

	// Token: 0x040011D0 RID: 4560
	private GameObject _gameObject;

	// Token: 0x040011D1 RID: 4561
	[Trigger]
	public Trigger _started = new Trigger();
}
