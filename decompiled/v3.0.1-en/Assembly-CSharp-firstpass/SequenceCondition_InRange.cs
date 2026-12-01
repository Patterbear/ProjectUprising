using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000443 RID: 1091
[MenuItem(Path = "Conditions/In Range")]
public class SequenceCondition_InRange : Condition
{
	// Token: 0x06001AA8 RID: 6824 RVA: 0x00072C04 File Offset: 0x00070E04
	public override bool Update()
	{
		GameObject gameObject = (GameObject)this.A.Value;
		GameObject gameObject2 = (GameObject)this.B.Value;
		if (gameObject == null)
		{
			EB.Debug.LogError("SequenceCondition_Distance: A is null", new object[0]);
			return false;
		}
		if (gameObject2 == null)
		{
			EB.Debug.LogError("SequenceCondition_Distance: B is null", new object[0]);
			return false;
		}
		Vector3 vector = gameObject.transform.position - gameObject2.transform.position;
		if (this.OnlyXZ)
		{
			vector.y = 0f;
		}
		float magnitude = vector.magnitude;
		if (magnitude <= this.Distance)
		{
			this.InRange.Invoke();
		}
		else
		{
			this.OutOfRange.Invoke();
		}
		return false;
	}

	// Token: 0x04001221 RID: 4641
	[EB.Sequence.Property]
	public float Distance;

	// Token: 0x04001222 RID: 4642
	[EB.Sequence.Property]
	public bool OnlyXZ = true;

	// Token: 0x04001223 RID: 4643
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable A = Variable.Null;

	// Token: 0x04001224 RID: 4644
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable B = Variable.Null;

	// Token: 0x04001225 RID: 4645
	[Trigger]
	public Trigger InRange = new Trigger();

	// Token: 0x04001226 RID: 4646
	[Trigger]
	public Trigger OutOfRange = new Trigger();
}
