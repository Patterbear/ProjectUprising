using System;
using UnityEngine;

namespace EB.Rendering
{
	// Token: 0x02000663 RID: 1635
	public class EBTrailRenderer
	{
		// Token: 0x06002D87 RID: 11655 RVA: 0x000BD7B4 File Offset: 0x000BB9B4
		public EBTrailRenderer(int maxVerts, GameObject parent)
		{
			this._GameObject = new GameObject("TrailRenderer", new Type[]
			{
				typeof(MeshFilter),
				typeof(MeshRenderer)
			});
			this._GameObject.hideFlags = HideFlags.HideAndDontSave;
			this._GameObject.transform.parent = parent.transform;
			this._MeshFilter = this._GameObject.GetComponent<MeshFilter>();
			this._Renderer = this._MeshFilter.GetComponent<Renderer>();
			if (!Application.isPlaying)
			{
				this._MeshFilter.sharedMesh = new Mesh();
				this.TrailMesh = this._MeshFilter.sharedMesh;
			}
			else
			{
				this._MeshFilter.mesh = new Mesh();
				this.TrailMesh = this._MeshFilter.mesh;
			}
			this.TrailMesh.MarkDynamic();
			this._TotalSubsections = 0;
			this._TextureYCount = this.TextureYSplit;
			this._HermiteBasis = new Vector4[4];
			this._HermiteBasis[0] = new Vector4(2f, -3f, 0f, 1f);
			this._HermiteBasis[1] = new Vector4(-2f, 3f, 0f, 0f);
			this._HermiteBasis[2] = new Vector4(1f, -2f, 1f, 0f);
			this._HermiteBasis[3] = new Vector4(1f, -1f, 0f, 0f);
			int num = maxVerts * 3 - 6;
			this.MaxVerts = maxVerts;
			this.MaxIndices = num;
			this._SegmentPositionTopBuffer = new CircularBuffer<Vector3>(maxVerts);
			this._SegmentPositionBottomBuffer = new CircularBuffer<Vector3>(maxVerts);
			this._SegmentSubsectionsBuffer = new CircularBuffer<int>(maxVerts);
			this._SegmentTimesBuffer = new CircularBuffer<float>(maxVerts);
			this.Vertices = new Vector3[maxVerts];
			this.UVs = new Vector3[maxVerts];
			this.Colors = new Color32[maxVerts];
			this.Indices = new int[num];
			for (int i = 0; i < num; i++)
			{
				this.Indices[i] = 0;
			}
		}

		// Token: 0x17000775 RID: 1909
		// (get) Token: 0x06002D88 RID: 11656 RVA: 0x000BDA64 File Offset: 0x000BBC64
		// (set) Token: 0x06002D89 RID: 11657 RVA: 0x000BDA6C File Offset: 0x000BBC6C
		public Mesh TrailMesh { get; private set; }

		// Token: 0x17000776 RID: 1910
		// (get) Token: 0x06002D8A RID: 11658 RVA: 0x000BDA78 File Offset: 0x000BBC78
		// (set) Token: 0x06002D8B RID: 11659 RVA: 0x000BDA80 File Offset: 0x000BBC80
		public Vector3[] Vertices { get; private set; }

		// Token: 0x17000777 RID: 1911
		// (get) Token: 0x06002D8C RID: 11660 RVA: 0x000BDA8C File Offset: 0x000BBC8C
		// (set) Token: 0x06002D8D RID: 11661 RVA: 0x000BDA94 File Offset: 0x000BBC94
		public Vector3[] UVs { get; private set; }

		// Token: 0x17000778 RID: 1912
		// (get) Token: 0x06002D8E RID: 11662 RVA: 0x000BDAA0 File Offset: 0x000BBCA0
		// (set) Token: 0x06002D8F RID: 11663 RVA: 0x000BDAA8 File Offset: 0x000BBCA8
		public Color32[] Colors { get; private set; }

		// Token: 0x17000779 RID: 1913
		// (get) Token: 0x06002D90 RID: 11664 RVA: 0x000BDAB4 File Offset: 0x000BBCB4
		// (set) Token: 0x06002D91 RID: 11665 RVA: 0x000BDABC File Offset: 0x000BBCBC
		public int[] Indices { get; private set; }

		// Token: 0x06002D92 RID: 11666 RVA: 0x000BDAC8 File Offset: 0x000BBCC8
		public void Reset()
		{
			this._isAlive = false;
			this._TotalSubsections = 0;
			this._LastAddedBottomPoint = Vector3.zero;
			this._LastAddedTopPoint = Vector3.zero;
			this._LastSegmentOffset = 0;
			this._TextureMoveTimer = 0f;
			this._AvgZ = 0f;
			this.TrailTime = this._InitialTrailTime;
			this._SegmentPositionTopBuffer.Reset();
			this._SegmentPositionBottomBuffer.Reset();
			this._SegmentSubsectionsBuffer.Reset();
			this._SegmentTimesBuffer.Reset();
			this.TrailMesh.Clear();
			this._PrevTick = Time.time;
		}

		// Token: 0x06002D93 RID: 11667 RVA: 0x000BDB64 File Offset: 0x000BBD64
		public void SetupTrail(float currentTime)
		{
			this._Quality = EBTrailRendererManager.Instance.GetQuality();
			this._isAlive = (this._Quality != EBTrailRenderer.eQUALITY.Off);
			this._Renderer.material = this.Mat;
			this.timeAtStart = currentTime;
			this._TimeToStartFade = currentTime + this.FadeStartTime;
			this._InitialTrailTime = this.TrailTime;
			this._TextureYCount = this.TextureYSplit;
			this._PrevTick = currentTime;
			this.DistanceThreshold = Mathf.Max(this.DistanceThreshold, EBTrailRendererManager.Instance.GetMinimumDistanceThreshold());
			this._SegmentLength = EBTrailRendererManager.Instance.GetSegmentLength();
		}

		// Token: 0x06002D94 RID: 11668 RVA: 0x000BDC04 File Offset: 0x000BBE04
		public void DestroyTrail()
		{
			if (Application.isPlaying)
			{
				UnityEngine.Object.Destroy(this._GameObject);
				UnityEngine.Object.Destroy(this.TrailMesh);
			}
			else
			{
				UnityEngine.Object.DestroyImmediate(this._GameObject);
				UnityEngine.Object.DestroyImmediate(this.TrailMesh);
			}
			this._SegmentPositionBottomBuffer = null;
			this._SegmentPositionTopBuffer = null;
			this._SegmentSubsectionsBuffer = null;
			this._SegmentTimesBuffer = null;
			this._HermiteBasis = null;
		}

		// Token: 0x06002D95 RID: 11669 RVA: 0x000BDC70 File Offset: 0x000BBE70
		~EBTrailRenderer()
		{
			this.TrailMesh = null;
			this._GameObject = null;
			this._SegmentPositionBottomBuffer = null;
			this._SegmentPositionTopBuffer = null;
			this._SegmentSubsectionsBuffer = null;
			this._SegmentTimesBuffer = null;
			this._HermiteBasis = null;
		}

		// Token: 0x06002D96 RID: 11670 RVA: 0x000BDCD8 File Offset: 0x000BBED8
		public bool Sim(float tick)
		{
			float deltaTime = tick - this._PrevTick;
			this._PrevTick = tick;
			if (this.UseLocalOffsets)
			{
				this.UpdateSections(this.Point1.transform.TransformPoint(this.Offset1), this.Point2.transform.TransformPoint(this.Offset2), tick);
			}
			else
			{
				this.UpdateSections(this.Point1.transform.position + this.Offset1, this.Point2.transform.position + this.Offset2, tick);
			}
			this.UpdateMesh(tick, deltaTime);
			return true;
		}

		// Token: 0x06002D97 RID: 11671 RVA: 0x000BDD80 File Offset: 0x000BBF80
		public bool IsAlive()
		{
			return this._isAlive;
		}

		// Token: 0x06002D98 RID: 11672 RVA: 0x000BDD88 File Offset: 0x000BBF88
		public bool Update(float timeOffset)
		{
			if (!this._isAlive)
			{
				return false;
			}
			if (this.UseLocalOffsets)
			{
				this.UpdateSections(this.Point1.transform.TransformPoint(this.Offset1), this.Point2.transform.TransformPoint(this.Offset2), Time.time - timeOffset);
			}
			else
			{
				this.UpdateSections(this.Point1.transform.position + this.Offset1, this.Point2.transform.position + this.Offset2, Time.time - timeOffset);
			}
			this.UpdateMesh(Time.time - timeOffset, Time.deltaTime);
			return true;
		}

		// Token: 0x06002D99 RID: 11673 RVA: 0x000BDE44 File Offset: 0x000BC044
		private void InsertPoints(Vector3 currentTopPosition, Vector3 currentBottomPosition, float time, int subsections = 1)
		{
			if (this._Quality == EBTrailRenderer.eQUALITY.Low)
			{
				subsections = 1;
			}
			this._SegmentPositionTopBuffer.Enqueue(currentTopPosition);
			this._SegmentPositionBottomBuffer.Enqueue(currentBottomPosition);
			this._SegmentSubsectionsBuffer.Enqueue(subsections);
			this._SegmentTimesBuffer.Enqueue(time);
			this._TotalSubsections += subsections;
		}

		// Token: 0x06002D9A RID: 11674 RVA: 0x000BDEA4 File Offset: 0x000BC0A4
		private void RemoveLastPoint()
		{
			this._SegmentPositionTopBuffer.Dequeue();
			this._SegmentPositionBottomBuffer.Dequeue();
			this._SegmentSubsectionsBuffer.Dequeue();
			this._SegmentTimesBuffer.Dequeue();
			if (this._SegmentSubsectionsBuffer.Count > 0)
			{
				this._TotalSubsections -= this._SegmentSubsectionsBuffer.Peek();
			}
		}

		// Token: 0x06002D9B RID: 11675 RVA: 0x000BDF0C File Offset: 0x000BC10C
		private void UpdateSections(Vector3 currentTopPosition, Vector3 currentBottomPosition, float time)
		{
			if (this._SegmentPositionTopBuffer.Count == 0 || this._SegmentPositionBottomBuffer.Count == 0)
			{
				if (this.IgnoreZ)
				{
					this._AvgZ = (currentBottomPosition.z + currentTopPosition.z) / 2f;
					currentBottomPosition = new Vector3(currentBottomPosition.x, currentBottomPosition.y, this._AvgZ);
					currentTopPosition = new Vector3(currentTopPosition.x, currentTopPosition.y, this._AvgZ);
				}
				this._LastAddedBottomPoint = currentBottomPosition;
				this._LastAddedTopPoint = currentTopPosition;
				this.InsertPoints(currentTopPosition, currentBottomPosition, time, 1);
				return;
			}
			if (this.IgnoreZ)
			{
				currentBottomPosition = new Vector3(currentBottomPosition.x, currentBottomPosition.y, this._AvgZ);
				currentTopPosition = new Vector3(currentTopPosition.x, currentTopPosition.y, this._AvgZ);
			}
			float b = Vector3.Distance(currentBottomPosition, this._LastAddedBottomPoint);
			float a = Vector3.Distance(currentTopPosition, this._LastAddedTopPoint);
			float num = Mathf.Max(a, b);
			if (num > this.DistanceThreshold)
			{
				int subsections = Mathf.CeilToInt(Mathf.Min(a, b) / this._SegmentLength);
				this.InsertPoints(currentTopPosition, currentBottomPosition, time, subsections);
				this._LastAddedBottomPoint = currentBottomPosition;
				this._LastAddedTopPoint = currentTopPosition;
			}
			while (this._SegmentPositionTopBuffer.Count > 0)
			{
				if (time - this.TrailTime <= this._SegmentTimesBuffer.Peek())
				{
					break;
				}
				this.RemoveLastPoint();
			}
		}

		// Token: 0x06002D9C RID: 11676 RVA: 0x000BE088 File Offset: 0x000BC288
		private void UpdateMesh(float time, float deltaTime)
		{
			this.TrailMesh.Clear();
			if (this._TotalSubsections < 1)
			{
				return;
			}
			int num = (this._TotalSubsections + 1) * 2;
			int num2 = 0;
			int count = this._SegmentPositionTopBuffer.Count;
			float num3 = 1f;
			if (num >= this.MaxVerts)
			{
				num3 = (float)this.MaxVerts / (float)num;
			}
			int num4 = Mathf.Max(0, count - 1);
			float time2 = 0f;
			if (this._Type == EBTrailRenderer.eTYPE.Catchup)
			{
				time2 = (time - this.timeAtStart) / this.FadeDuration;
				if (this._TimeToStartFade < time && this.TrailTime > 0f)
				{
					float num5 = (time - this._TimeToStartFade) / this.FadeDuration;
					this.TrailTime -= this.TrailTime * num5;
				}
				this.TrailTime = Mathf.Max(this.TrailTime, 0f);
				if (this.TrailTime <= 0f)
				{
					this._isAlive = false;
				}
			}
			if (this._Type == EBTrailRenderer.eTYPE.Uniform)
			{
				time2 = (time - this.timeAtStart) / this.FadeDuration;
				if (this._TimeToStartFade < time)
				{
					float num5 = (time - this._TimeToStartFade) / this.FadeDuration;
					if (num5 >= 1f)
					{
						this._isAlive = false;
					}
				}
			}
			if (this._Type == EBTrailRenderer.eTYPE.Drag)
			{
				float num5 = Math.Min(time / this.FadeDuration, 1f);
			}
			float num6 = 0f;
			if (this.TextureMetersSecond > 0f)
			{
				this._TextureMoveTimer += deltaTime * this.TextureMetersSecond;
			}
			Color lifeColor = this.LifeGradient.Evaluate(time2);
			int num7 = 0;
			for (int i = 0; i < num4; i++)
			{
				num7 += Mathf.Max(Mathf.FloorToInt(num3 * (float)this._SegmentSubsectionsBuffer[i]), 1);
			}
			for (int j = 0; j < num4; j++)
			{
				int num8 = Mathf.Max(Mathf.FloorToInt(num3 * (float)this._SegmentSubsectionsBuffer[j]), 1);
				if ((num2 + num8) * 6 > this.MaxIndices)
				{
					break;
				}
				switch (this._Quality)
				{
				case EBTrailRenderer.eQUALITY.Low:
					this.UpdateLow(time, j, num4, num8, num2, (float)num7, lifeColor, ref num6);
					break;
				case EBTrailRenderer.eQUALITY.Medium:
					this.UpdateMedium(time, j, num4, num8, num2, (float)num7, lifeColor, ref num6);
					break;
				case EBTrailRenderer.eQUALITY.High:
					this.UpdateHigh(time, j, num4, num8, num2, (float)num7, lifeColor, ref num6);
					break;
				}
				num2 += num8;
			}
			this._TextureYCount++;
			for (int k = 0; k < num2 - 1; k++)
			{
				this.Indices[k * 6] = k * 2;
				this.Indices[k * 6 + 1] = k * 2 + 1;
				this.Indices[k * 6 + 2] = k * 2 + 2;
				this.Indices[k * 6 + 3] = k * 2 + 2;
				this.Indices[k * 6 + 4] = k * 2 + 1;
				this.Indices[k * 6 + 5] = k * 2 + 3;
			}
			for (int l = Mathf.Max(num2 - 1, 0); l < Mathf.Max(this._LastSegmentOffset - 1, 0); l++)
			{
				this.Indices[l * 6] = 0;
				this.Indices[l * 6 + 1] = 0;
				this.Indices[l * 6 + 2] = 0;
				this.Indices[l * 6 + 3] = 0;
				this.Indices[l * 6 + 4] = 0;
				this.Indices[l * 6 + 5] = 0;
			}
			this.ChangedVertStart = 0;
			this.ChangedVertEnd = num2 * 2 + 1;
			this._LastSegmentOffset = num2;
			this.TrailMesh.vertices = this.Vertices;
			this.TrailMesh.normals = this.UVs;
			this.TrailMesh.colors32 = this.Colors;
			this.TrailMesh.triangles = this.Indices;
		}

		// Token: 0x06002D9D RID: 11677 RVA: 0x000BE498 File Offset: 0x000BC698
		private void UpdateHigh(float time, int i, int positionMax, int segments, int segmentOffset, float total, Color lifeColor, ref float totalDistance)
		{
			Vector3 b = this._SegmentPositionTopBuffer[Mathf.Max(i - 1, 0)];
			Vector3 vector = this._SegmentPositionTopBuffer[Mathf.Max(i, 0)];
			Vector3 vector2 = this._SegmentPositionTopBuffer[Mathf.Min(i + 1, positionMax)];
			Vector3 a = this._SegmentPositionTopBuffer[Mathf.Min(i + 2, positionMax)];
			Vector3 b2 = this._SegmentPositionBottomBuffer[Mathf.Max(i - 1, 0)];
			Vector3 vector3 = this._SegmentPositionBottomBuffer[Mathf.Max(i, 0)];
			Vector3 vector4 = this._SegmentPositionBottomBuffer[Mathf.Min(i + 1, positionMax)];
			Vector3 a2 = this._SegmentPositionBottomBuffer[Mathf.Min(i + 2, positionMax)];
			Vector3 t = this.CurveTension * (vector2 - b);
			Vector3 t2 = this.CurveTension * (a - vector);
			Vector3 t3 = this.CurveTension * (vector4 - b2);
			Vector3 t4 = this.CurveTension * (a2 - vector3);
			float a3 = (time - this._SegmentTimesBuffer[i]) / this.TrailTime;
			float b3 = (time - this._SegmentTimesBuffer[Mathf.Min(i + 1, positionMax)]) / this.TrailTime;
			float num = Vector3.Magnitude((vector + vector3) / 2f - (vector2 + vector4) / 2f);
			for (int j = 0; j < segments; j++)
			{
				float num2 = (float)j / (float)segments;
				float time2 = Mathf.Lerp(a3, b3, num2);
				int num3 = (segmentOffset + j) * 2;
				float num4 = this.WidthCurve.Evaluate(time2);
				float d = num4 * 0.5f;
				Vector3 a4 = this.InterpolateHermite(vector, vector2, t, t2, num2);
				Vector3 b4 = this.InterpolateHermite(vector3, vector4, t3, t4, num2);
				Vector3 a5 = (a4 + b4) / 2f;
				Vector3 a6 = a4 - b4;
				this.Vertices[num3] = a5 + a6 * d;
				this.Vertices[num3 + 1] = a5 - a6 * d;
				Vector3 planeMidpoint = this.GetPlaneMidpoint(vector, vector2, vector3, vector4);
				float num5 = Vector3.Distance(vector4, vector);
				float num6 = Vector3.Distance(vector4, planeMidpoint);
				float num7 = Vector3.Distance(vector2, vector3);
				float num8 = Vector3.Distance(vector2, planeMidpoint);
				float num9 = totalDistance + num2 * num;
				float num10 = num9 / this.TextureRepeat + this._TextureMoveTimer;
				float y = 0f;
				float y2 = 1f;
				if (this.TextureYSplit != 0)
				{
					y = ((float)this._TextureYCount - 1f) / (float)this.TextureYSplit;
					y2 = (float)this._TextureYCount / (float)this.TextureYSplit;
				}
				float num11 = num5 / num6;
				float num12 = num7 / num8;
				this.UVs[num3] = new Vector3(num10 * num11, y, num11);
				this.UVs[num3 + 1] = new Vector3(num10 * num12, y2, num12);
				Color c;
				if (this.SpanOverTrail)
				{
					float time3 = ((float)j + (float)segmentOffset + 1f) / total;
					if ((float)j + (float)segmentOffset == 0f)
					{
						time3 = 0f;
					}
					c = this.ColorGradient.Evaluate(time3);
				}
				else
				{
					c = this.ColorGradient.Evaluate(time2);
				}
				if (this.AddColor)
				{
					c.r += lifeColor.r;
					c.g += lifeColor.g;
					c.b += lifeColor.b;
				}
				c.a *= lifeColor.a;
				this.Colors[num3] = c;
				this.Colors[num3 + 1] = c;
			}
			totalDistance += num;
		}

		// Token: 0x06002D9E RID: 11678 RVA: 0x000BE8B8 File Offset: 0x000BCAB8
		private void UpdateMedium(float time, int i, int positionMax, int segments, int segmentOffset, float total, Color lifeColor, ref float totalDistance)
		{
			Vector3 b = this._SegmentPositionTopBuffer[Mathf.Max(i - 1, 0)];
			Vector3 vector = this._SegmentPositionTopBuffer[Mathf.Max(i, 0)];
			Vector3 vector2 = this._SegmentPositionTopBuffer[Mathf.Min(i + 1, positionMax)];
			Vector3 a = this._SegmentPositionTopBuffer[Mathf.Min(i + 2, positionMax)];
			Vector3 b2 = this._SegmentPositionBottomBuffer[Mathf.Max(i - 1, 0)];
			Vector3 vector3 = this._SegmentPositionBottomBuffer[Mathf.Max(i, 0)];
			Vector3 vector4 = this._SegmentPositionBottomBuffer[Mathf.Min(i + 1, positionMax)];
			Vector3 a2 = this._SegmentPositionBottomBuffer[Mathf.Min(i + 2, positionMax)];
			Vector3 t = this.CurveTension * (vector2 - b);
			Vector3 t2 = this.CurveTension * (a - vector);
			Vector3 t3 = this.CurveTension * (vector4 - b2);
			Vector3 t4 = this.CurveTension * (a2 - vector3);
			float a3 = (time - this._SegmentTimesBuffer[i]) / this.TrailTime;
			float b3 = (time - this._SegmentTimesBuffer[Mathf.Min(i + 1, positionMax)]) / this.TrailTime;
			float num = Vector3.Magnitude((vector + vector3) / 2f - (vector2 + vector4) / 2f);
			for (int j = 0; j < segments; j++)
			{
				float num2 = (float)j / (float)segments;
				float time2 = Mathf.Lerp(a3, b3, num2);
				int num3 = (segmentOffset + j) * 2;
				float num4 = this.WidthCurve.Evaluate(time2);
				float d = num4 * 0.5f;
				Vector3 a4 = this.InterpolateHermite(vector, vector2, t, t2, num2);
				Vector3 b4 = this.InterpolateHermite(vector3, vector4, t3, t4, num2);
				Vector3 a5 = (a4 + b4) / 2f;
				Vector3 a6 = a4 - b4;
				this.Vertices[num3] = a5 + a6 * d;
				this.Vertices[num3 + 1] = a5 - a6 * d;
				float num5 = totalDistance * num;
				float x = num5 / this.TextureRepeat + this._TextureMoveTimer;
				float y = 0f;
				float y2 = 1f;
				if (this.TextureYSplit != 0)
				{
					y = ((float)this._TextureYCount - 1f) / (float)this.TextureYSplit;
					y2 = (float)this._TextureYCount / (float)this.TextureYSplit;
				}
				this.UVs[num3] = new Vector3(x, y, 1f);
				this.UVs[num3 + 1] = new Vector3(x, y2, 1f);
				Color c;
				if (this.SpanOverTrail)
				{
					float time3 = ((float)j + (float)segmentOffset + 1f) / total;
					if ((float)j + (float)segmentOffset == 0f)
					{
						time3 = 0f;
					}
					c = this.ColorGradient.Evaluate(time3);
				}
				else
				{
					c = this.ColorGradient.Evaluate(time2);
				}
				if (this.AddColor)
				{
					c.r += lifeColor.r;
					c.g += lifeColor.g;
					c.b += lifeColor.b;
				}
				c.a *= lifeColor.a;
				this.Colors[num3] = c;
				this.Colors[num3 + 1] = c;
			}
			totalDistance += num;
		}

		// Token: 0x06002D9F RID: 11679 RVA: 0x000BEC90 File Offset: 0x000BCE90
		private void UpdateLow(float time, int i, int positionMax, int segments, int segmentOffset, float total, Color lifeColor, ref float totalDistance)
		{
			int i2 = Mathf.Min(i + 1, positionMax);
			Vector3 a = this._SegmentPositionTopBuffer[i];
			Vector3 b = this._SegmentPositionTopBuffer[i2];
			Vector3 b2 = this._SegmentPositionBottomBuffer[i];
			Vector3 b3 = this._SegmentPositionBottomBuffer[i2];
			float time2 = (time - this._SegmentTimesBuffer[i]) / this.TrailTime;
			float num = Vector3.Magnitude((a + b2 - b - b3) * 0.5f);
			int num2 = segmentOffset * 2;
			float num3 = this.WidthCurve.Evaluate(time2);
			float d = num3 * 0.5f;
			Vector3 a2 = (a + b2) * 0.5f;
			Vector3 b4 = (a - b2) * d;
			this.Vertices[num2] = a2 + b4;
			this.Vertices[num2 + 1] = a2 - b4;
			float num4 = totalDistance * num;
			float x = num4 / this.TextureRepeat + this._TextureMoveTimer;
			float y = 0f;
			float y2 = 1f;
			if (this.TextureYSplit != 0)
			{
				y = ((float)this._TextureYCount - 1f) / (float)this.TextureYSplit;
				y2 = (float)this._TextureYCount / (float)this.TextureYSplit;
			}
			this.UVs[num2] = new Vector3(x, y, 1f);
			this.UVs[num2 + 1] = new Vector3(x, y2, 1f);
			Color c;
			if (this.SpanOverTrail)
			{
				float time3 = 0f;
				if (segmentOffset != 0)
				{
					time3 = (1f + (float)segmentOffset) / total;
				}
				c = this.ColorGradient.Evaluate(time3);
			}
			else
			{
				c = this.ColorGradient.Evaluate(time2);
			}
			if (this.AddColor)
			{
				c.r += lifeColor.r;
				c.g += lifeColor.g;
				c.b += lifeColor.b;
			}
			c.a *= lifeColor.a;
			this.Colors[num2] = c;
			this.Colors[num2 + 1] = c;
			totalDistance += num;
		}

		// Token: 0x06002DA0 RID: 11680 RVA: 0x000BEF18 File Offset: 0x000BD118
		private Vector3 InterpolateHermite(Vector3 p1, Vector3 p2, Vector3 t1, Vector3 t2, float step)
		{
			Vector4 a = new Vector4(step * step * step, step * step, step, 1f);
			return p1 * Vector4.Dot(a, this._HermiteBasis[0]) + p2 * Vector4.Dot(a, this._HermiteBasis[1]) + t1 * Vector4.Dot(a, this._HermiteBasis[2]) + t2 * Vector4.Dot(a, this._HermiteBasis[3]);
		}

		// Token: 0x06002DA1 RID: 11681 RVA: 0x000BEFC4 File Offset: 0x000BD1C4
		private Vector3 GetPlaneMidpointCheap(Vector3 p1t1, Vector3 p1t2, Vector3 p2t1, Vector3 p2t2)
		{
			float num = Vector3.Distance(p1t1, p1t2);
			float num2 = Vector3.Distance(p2t1, p2t2);
			float num3 = (num <= num2) ? (num / num2) : (num2 / num);
			Vector3 a = (p1t1 + p1t2) * 0.5f;
			Vector3 vector = (p2t1 + p2t2) * 0.5f;
			Vector3 a2 = Vector3.zero;
			Vector3 vector2 = (a + vector) * 0.5f;
			if (num > num2)
			{
				a2 = vector - vector2;
			}
			else
			{
				a2 = a - vector2;
			}
			return vector2 + a2 * (1f - num3) * this.MidpointAdjust;
		}

		// Token: 0x06002DA2 RID: 11682 RVA: 0x000BF07C File Offset: 0x000BD27C
		private Vector3 GetPlaneMidpoint(Vector3 p1t1, Vector3 p1t2, Vector3 p2t1, Vector3 p2t2)
		{
			Vector3 lhs = p2t1 - p1t1;
			Vector3 rhs = p1t2 - p1t1;
			Vector3 b = Vector3.Cross(lhs, rhs);
			Vector3 vector = p1t1;
			Vector3 vector2 = p2t2;
			Vector3 vector3 = p1t1 + b;
			Vector3 vector4 = p1t2;
			Vector3 a = p2t1;
			Matrix4x4 m = default(Matrix4x4);
			m.SetColumn(0, new Vector4(1f, vector.x, vector.y, vector.z));
			m.SetColumn(1, new Vector4(1f, vector2.x, vector2.y, vector2.z));
			m.SetColumn(2, new Vector4(1f, vector3.x, vector3.y, vector3.z));
			m.SetColumn(3, new Vector4(1f, vector4.x, vector4.y, vector4.z));
			Matrix4x4 m2 = default(Matrix4x4);
			m2.SetColumn(0, new Vector4(1f, vector.x, vector.y, vector.z));
			m2.SetColumn(1, new Vector4(1f, vector2.x, vector2.y, vector2.z));
			m2.SetColumn(2, new Vector4(1f, vector3.x, vector3.y, vector3.z));
			m2.SetColumn(3, new Vector4(0f, a.x - vector4.x, a.y - vector4.y, a.z - vector4.z));
			float num = EBTrailRenderer.DeterminantTop(m);
			float num2 = EBTrailRenderer.DeterminantBottom(m2);
			float d = -num / num2;
			return vector4 + (a - vector4) * d;
		}

		// Token: 0x06002DA3 RID: 11683 RVA: 0x000BF248 File Offset: 0x000BD448
		public static float DeterminantTop(Matrix4x4 m)
		{
			return m.m12 * m.m21 * m.m30 - m.m13 * m.m21 * m.m30 - m.m11 * m.m22 * m.m30 + m.m13 * m.m22 * m.m30 + m.m11 * m.m23 * m.m30 - m.m12 * m.m23 * m.m30 - m.m12 * m.m20 * m.m31 + m.m13 * m.m20 * m.m31 + m.m10 * m.m22 * m.m31 - m.m13 * m.m22 * m.m31 - m.m10 * m.m23 * m.m31 + m.m12 * m.m23 * m.m31 + m.m11 * m.m20 * m.m32 - m.m13 * m.m20 * m.m32 - m.m10 * m.m21 * m.m32 + m.m13 * m.m21 * m.m32 + m.m10 * m.m23 * m.m32 - m.m11 * m.m23 * m.m32 - m.m11 * m.m20 * m.m33 + m.m12 * m.m20 * m.m33 + m.m10 * m.m21 * m.m33 - m.m12 * m.m21 * m.m33 - m.m10 * m.m22 * m.m33 + m.m11 * m.m22 * m.m33;
		}

		// Token: 0x06002DA4 RID: 11684 RVA: 0x000BF494 File Offset: 0x000BD694
		public static float DeterminantBottom(Matrix4x4 m)
		{
			return -m.m13 * m.m21 * m.m30 + m.m13 * m.m22 * m.m30 + m.m11 * m.m23 * m.m30 - m.m12 * m.m23 * m.m30 + m.m13 * m.m20 * m.m31 + -m.m13 * m.m22 * m.m31 - m.m10 * m.m23 * m.m31 + m.m12 * m.m23 * m.m31 + -m.m13 * m.m20 * m.m32 + m.m13 * m.m21 * m.m32 + m.m10 * m.m23 * m.m32 - m.m11 * m.m23 * m.m32 - m.m11 * m.m20 * m.m33 + m.m12 * m.m20 * m.m33 + m.m10 * m.m21 * m.m33 - m.m12 * m.m21 * m.m33 - m.m10 * m.m22 * m.m33 + m.m11 * m.m22 * m.m33;
		}

		// Token: 0x04001CD5 RID: 7381
		public EBTrailRenderer.eTYPE _Type;

		// Token: 0x04001CD6 RID: 7382
		public float DistanceThreshold = 2f;

		// Token: 0x04001CD7 RID: 7383
		public float TrailTime = 4f;

		// Token: 0x04001CD8 RID: 7384
		public float CurveTension = 0.75f;

		// Token: 0x04001CD9 RID: 7385
		public float FadeStartTime = 1f;

		// Token: 0x04001CDA RID: 7386
		public float FadeDuration = 0.5f;

		// Token: 0x04001CDB RID: 7387
		public float TextureRepeat = 1f;

		// Token: 0x04001CDC RID: 7388
		public float TextureMetersSecond;

		// Token: 0x04001CDD RID: 7389
		public AnimationCurve WidthCurve;

		// Token: 0x04001CDE RID: 7390
		public bool IgnoreZ;

		// Token: 0x04001CDF RID: 7391
		public bool SpanOverTrail;

		// Token: 0x04001CE0 RID: 7392
		public Gradient ColorGradient;

		// Token: 0x04001CE1 RID: 7393
		public bool AddColor;

		// Token: 0x04001CE2 RID: 7394
		public Gradient LifeGradient;

		// Token: 0x04001CE3 RID: 7395
		public Material Mat;

		// Token: 0x04001CE4 RID: 7396
		public GameObject Point1;

		// Token: 0x04001CE5 RID: 7397
		public GameObject Point2;

		// Token: 0x04001CE6 RID: 7398
		public Vector3 Offset1;

		// Token: 0x04001CE7 RID: 7399
		public Vector3 Offset2;

		// Token: 0x04001CE8 RID: 7400
		public bool UseLocalOffsets;

		// Token: 0x04001CE9 RID: 7401
		public int TextureYSplit;

		// Token: 0x04001CEA RID: 7402
		public float MidpointAdjust = 0.77f;

		// Token: 0x04001CEB RID: 7403
		public int ChangedVertStart;

		// Token: 0x04001CEC RID: 7404
		public int ChangedVertEnd;

		// Token: 0x04001CED RID: 7405
		private Renderer _Renderer;

		// Token: 0x04001CEE RID: 7406
		private MeshFilter _MeshFilter;

		// Token: 0x04001CEF RID: 7407
		private EBTrailRenderer.eQUALITY _Quality = EBTrailRenderer.eQUALITY.High;

		// Token: 0x04001CF0 RID: 7408
		private GameObject _GameObject;

		// Token: 0x04001CF1 RID: 7409
		private int MaxVerts;

		// Token: 0x04001CF2 RID: 7410
		private int MaxIndices;

		// Token: 0x04001CF3 RID: 7411
		private float _SegmentLength = 3f;

		// Token: 0x04001CF4 RID: 7412
		private Vector4[] _HermiteBasis;

		// Token: 0x04001CF5 RID: 7413
		private float _AvgZ;

		// Token: 0x04001CF6 RID: 7414
		private bool _isAlive;

		// Token: 0x04001CF7 RID: 7415
		private int _TotalSubsections;

		// Token: 0x04001CF8 RID: 7416
		private float _TimeToStartFade;

		// Token: 0x04001CF9 RID: 7417
		private Vector3 _LastAddedTopPoint = Vector3.zero;

		// Token: 0x04001CFA RID: 7418
		private Vector3 _LastAddedBottomPoint = Vector3.zero;

		// Token: 0x04001CFB RID: 7419
		private int _TextureYCount;

		// Token: 0x04001CFC RID: 7420
		private int _LastSegmentOffset;

		// Token: 0x04001CFD RID: 7421
		private float _TextureMoveTimer;

		// Token: 0x04001CFE RID: 7422
		private float _PrevTick;

		// Token: 0x04001CFF RID: 7423
		private float _InitialTrailTime;

		// Token: 0x04001D00 RID: 7424
		private float timeAtStart;

		// Token: 0x04001D01 RID: 7425
		private CircularBuffer<Vector3> _SegmentPositionTopBuffer;

		// Token: 0x04001D02 RID: 7426
		private CircularBuffer<Vector3> _SegmentPositionBottomBuffer;

		// Token: 0x04001D03 RID: 7427
		private CircularBuffer<int> _SegmentSubsectionsBuffer;

		// Token: 0x04001D04 RID: 7428
		private CircularBuffer<float> _SegmentTimesBuffer;

		// Token: 0x02000664 RID: 1636
		public enum eTYPE
		{
			// Token: 0x04001D0B RID: 7435
			Uniform,
			// Token: 0x04001D0C RID: 7436
			Drag,
			// Token: 0x04001D0D RID: 7437
			Catchup
		}

		// Token: 0x02000665 RID: 1637
		public enum eTIME_UNITS
		{
			// Token: 0x04001D0F RID: 7439
			Seconds,
			// Token: 0x04001D10 RID: 7440
			Frames
		}

		// Token: 0x02000666 RID: 1638
		public enum eQUALITY
		{
			// Token: 0x04001D12 RID: 7442
			Off = -1,
			// Token: 0x04001D13 RID: 7443
			Low,
			// Token: 0x04001D14 RID: 7444
			Medium,
			// Token: 0x04001D15 RID: 7445
			High
		}
	}
}
