using System;
using UnityEngine;

// Token: 0x02000297 RID: 663
public class BezierSpline : MonoBehaviour
{
	// Token: 0x17000305 RID: 773
	// (get) Token: 0x06001592 RID: 5522 RVA: 0x0009DD4C File Offset: 0x0009BF4C
	// (set) Token: 0x06001593 RID: 5523 RVA: 0x0009DD54 File Offset: 0x0009BF54
	public bool IsSplineLooped
	{
		get
		{
			return this._isSplineLooped;
		}
		set
		{
			this.SetSplineLooped(value);
		}
	}

	// Token: 0x17000306 RID: 774
	// (get) Token: 0x06001594 RID: 5524 RVA: 0x0009DD60 File Offset: 0x0009BF60
	public int CurveCount
	{
		get
		{
			return (this.points.Length - 1) / 3;
		}
	}

	// Token: 0x17000307 RID: 775
	// (get) Token: 0x06001595 RID: 5525 RVA: 0x0009DD70 File Offset: 0x0009BF70
	public int ControlPointCount
	{
		get
		{
			return this.points.Length;
		}
	}

	// Token: 0x06001596 RID: 5526 RVA: 0x0009DD7C File Offset: 0x0009BF7C
	public Vector3 GetControlPoint(int index)
	{
		return this.points[index];
	}

	// Token: 0x06001597 RID: 5527 RVA: 0x0009DD90 File Offset: 0x0009BF90
	public BezierSpline.BezierControlPointMode GetControlPointMode(int index)
	{
		return this.modes[(index + 1) / 3];
	}

	// Token: 0x06001598 RID: 5528 RVA: 0x0009DDA0 File Offset: 0x0009BFA0
	public Vector3 GetCurveStartPoint(int curve)
	{
		int num = curve * 3;
		if (num >= 0 && num < this.points.Length)
		{
			return this.points[num];
		}
		return Vector3.zero;
	}

	// Token: 0x06001599 RID: 5529 RVA: 0x0009DDE0 File Offset: 0x0009BFE0
	public Vector3 GetCurveEndPoint(int curve)
	{
		int num = curve * 3 + 3;
		if (num >= 0 && num < this.points.Length)
		{
			return this.points[num];
		}
		return Vector3.zero;
	}

	// Token: 0x0600159A RID: 5530 RVA: 0x0009DE20 File Offset: 0x0009C020
	public Vector3 CalculatePointFromTime(float time)
	{
		int num;
		if (time >= 1f)
		{
			time = 1f;
			num = this.points.Length - 4;
		}
		else
		{
			time = Mathf.Clamp01(time) * (float)this.CurveCount;
			num = (int)time;
			time -= (float)num;
			num *= 3;
		}
		return base.transform.TransformPoint(BezierSpline.BezierCalculatePoint(this.points[num], this.points[num + 1], this.points[num + 2], this.points[num + 3], time));
	}

	// Token: 0x0600159B RID: 5531 RVA: 0x0009DEC8 File Offset: 0x0009C0C8
	public Vector3 CalculatePointFromDistance(float distance)
	{
		float time = Mathf.Clamp01(distance / this.GetSplineLength());
		return this.CalculatePointFromTime(time);
	}

	// Token: 0x0600159C RID: 5532 RVA: 0x0009DEEC File Offset: 0x0009C0EC
	public float GetSplineLength()
	{
		if (this.DoesSplineLengthRequireRecalculation())
		{
			this.RecalculateSplineLength();
		}
		return this._splineLength;
	}

	// Token: 0x0600159D RID: 5533 RVA: 0x0009DF08 File Offset: 0x0009C108
	public void SetControlPoint(int index, Vector3 point)
	{
		if (index % 3 == 0)
		{
			Vector3 b = point - this.points[index];
			if (this._isSplineLooped)
			{
				if (index == 0)
				{
					this.points[1] += b;
					this.points[this.points.Length - 2] += b;
					this.points[this.points.Length - 1] = point;
				}
				else if (index == this.points.Length - 1)
				{
					this.points[0] = point;
					this.points[1] += b;
					this.points[index - 1] += b;
				}
				else
				{
					this.points[index - 1] += b;
					this.points[index + 1] += b;
				}
			}
			else
			{
				if (index > 0)
				{
					this.points[index - 1] += b;
				}
				if (index + 1 < this.points.Length)
				{
					this.points[index + 1] += b;
				}
			}
		}
		this.points[index] = point;
		this.EnforceMode(index);
		this.SetSplineLengthRequiresRecalculation();
	}

	// Token: 0x0600159E RID: 5534 RVA: 0x0009E0C4 File Offset: 0x0009C2C4
	public void SetControlPointMode(int index, BezierSpline.BezierControlPointMode mode)
	{
		int num = (index + 1) / 3;
		this.modes[num] = mode;
		if (this._isSplineLooped)
		{
			if (num == 0)
			{
				this.modes[this.modes.Length - 1] = mode;
			}
			else if (num == this.modes.Length - 1)
			{
				this.modes[0] = mode;
			}
		}
		this.EnforceMode(index);
		this.SetSplineLengthRequiresRecalculation();
	}

	// Token: 0x0600159F RID: 5535 RVA: 0x0009E130 File Offset: 0x0009C330
	private void EnforceMode(int index)
	{
		int num = (index + 1) / 3;
		BezierSpline.BezierControlPointMode bezierControlPointMode = this.modes[num];
		if (bezierControlPointMode == BezierSpline.BezierControlPointMode.Free || (!this._isSplineLooped && (num == 0 || num == this.modes.Length - 1)))
		{
			return;
		}
		int num2 = num * 3;
		int num3;
		int num4;
		if (index <= num2)
		{
			num3 = num2 - 1;
			if (num3 < 0)
			{
				num3 = this.points.Length - 2;
			}
			num4 = num2 + 1;
			if (num4 >= this.points.Length)
			{
				num4 = 1;
			}
		}
		else
		{
			num3 = num2 + 1;
			if (num3 >= this.points.Length)
			{
				num3 = 1;
			}
			num4 = num2 - 1;
			if (num4 < 0)
			{
				num4 = this.points.Length - 2;
			}
		}
		Vector3 a = this.points[num2];
		Vector3 b = a - this.points[num3];
		if (bezierControlPointMode == BezierSpline.BezierControlPointMode.Aligned)
		{
			b = b.normalized * Vector3.Distance(a, this.points[num4]);
		}
		this.points[num4] = a + b;
		this.SetSplineLengthRequiresRecalculation();
	}

	// Token: 0x060015A0 RID: 5536 RVA: 0x0009E25C File Offset: 0x0009C45C
	public void AddCurve()
	{
		if (this.CurveCount == 0)
		{
			this.AddFirstCurve();
		}
		else
		{
			Vector3 vector = this.points[this.points.Length - 1];
			Array.Resize<Vector3>(ref this.points, this.points.Length + 3);
			vector.x += 1f;
			this.points[this.points.Length - 3] = vector;
			vector.x += 1f;
			this.points[this.points.Length - 2] = vector;
			vector.x += 1f;
			this.points[this.points.Length - 1] = vector;
			Array.Resize<BezierSpline.BezierControlPointMode>(ref this.modes, this.modes.Length + 1);
			this.modes[this.modes.Length - 1] = this.modes[this.modes.Length - 2];
			this.EnforceMode(this.points.Length - 4);
			if (this._isSplineLooped)
			{
				this.points[this.points.Length - 1] = this.points[0];
				this.modes[this.modes.Length - 1] = this.modes[0];
				this.EnforceMode(0);
			}
		}
		this.SetSplineLengthRequiresRecalculation();
	}

	// Token: 0x060015A1 RID: 5537 RVA: 0x0009E3DC File Offset: 0x0009C5DC
	public void RemoveCurve()
	{
		if (this.CurveCount > 0)
		{
			if (this.CurveCount > 1)
			{
				Array.Resize<Vector3>(ref this.points, this.points.Length - 3);
				Array.Resize<BezierSpline.BezierControlPointMode>(ref this.modes, this.modes.Length - 1);
			}
			else
			{
				Array.Resize<Vector3>(ref this.points, this.points.Length - 4);
				Array.Resize<BezierSpline.BezierControlPointMode>(ref this.modes, this.modes.Length - 2);
			}
			if (this._isSplineLooped && this.CurveCount > 0)
			{
				this.points[this.points.Length - 1] = this.points[0];
				this.modes[this.modes.Length - 1] = this.modes[0];
				this.EnforceMode(0);
			}
			this.SetSplineLengthRequiresRecalculation();
		}
	}

	// Token: 0x060015A2 RID: 5538 RVA: 0x0009E4C4 File Offset: 0x0009C6C4
	private void AddFirstCurve()
	{
		this.points = new Vector3[]
		{
			new Vector3(1f, 0f, 0f),
			new Vector3(2f, 0f, 0f),
			new Vector3(3f, 0f, 0f),
			new Vector3(4f, 0f, 0f)
		};
		this.modes = new BezierSpline.BezierControlPointMode[2];
		this.IsSplineLooped = this._isSplineLooped;
		this.SetSplineLengthRequiresRecalculation();
	}

	// Token: 0x060015A3 RID: 5539 RVA: 0x0009E57C File Offset: 0x0009C77C
	private void SetSplineLooped(bool newLoopedValue)
	{
		this._isSplineLooped = newLoopedValue;
		if (newLoopedValue && this.CurveCount > 0)
		{
			this.modes[this.modes.Length - 1] = this.modes[0];
			this.SetControlPoint(0, this.points[0]);
			this.SetSplineLengthRequiresRecalculation();
		}
	}

	// Token: 0x060015A4 RID: 5540 RVA: 0x0009E5DC File Offset: 0x0009C7DC
	private void SetSplineLengthRequiresRecalculation()
	{
		this._splineLength = -1f;
	}

	// Token: 0x060015A5 RID: 5541 RVA: 0x0009E5EC File Offset: 0x0009C7EC
	private bool DoesSplineLengthRequireRecalculation()
	{
		return this._splineLength < 0f;
	}

	// Token: 0x060015A6 RID: 5542 RVA: 0x0009E5FC File Offset: 0x0009C7FC
	private void RecalculateSplineLength()
	{
		this._splineLength = 0f;
		if (this.CurveCount > 0)
		{
			int num = 10;
			int num2 = num * this.CurveCount;
			Vector3 b = this.CalculatePointFromTime(0f);
			for (int i = 0; i < num2; i++)
			{
				Vector3 vector = this.CalculatePointFromTime((float)(i + 1) / (float)num2);
				this._splineLength += (vector - b).magnitude;
				b = vector;
			}
		}
	}

	// Token: 0x060015A7 RID: 5543 RVA: 0x0009E67C File Offset: 0x0009C87C
	private static Vector3 BezierCalculatePoint(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, float t)
	{
		t = Mathf.Clamp01(t);
		float num = 1f - t;
		return num * num * num * p0 + 3f * num * num * t * p1 + 3f * num * t * t * p2 + t * t * t * p3;
	}

	// Token: 0x040011FF RID: 4607
	private const float SplineLengthRequiresRecalculation = -1f;

	// Token: 0x04001200 RID: 4608
	[SerializeField]
	private Vector3[] points = new Vector3[0];

	// Token: 0x04001201 RID: 4609
	[SerializeField]
	private BezierSpline.BezierControlPointMode[] modes = new BezierSpline.BezierControlPointMode[0];

	// Token: 0x04001202 RID: 4610
	[SerializeField]
	private bool _isSplineLooped;

	// Token: 0x04001203 RID: 4611
	[SerializeField]
	private float _splineLength = -1f;

	// Token: 0x02000298 RID: 664
	public enum BezierControlPointMode
	{
		// Token: 0x04001205 RID: 4613
		Free,
		// Token: 0x04001206 RID: 4614
		Aligned,
		// Token: 0x04001207 RID: 4615
		Mirrored
	}
}
