using System;
using System.Collections.Generic;
using UnityEngine;

namespace EB.Rendering
{
	// Token: 0x020002E0 RID: 736
	public class TrailRenderer
	{
		// Token: 0x06001142 RID: 4418 RVA: 0x00048880 File Offset: 0x00046A80
		public TrailRenderer(int max_vert, GameObject parent)
		{
			this._GameObject = new GameObject("TrailRenderer", new Type[]
			{
				typeof(MeshFilter),
				typeof(MeshRenderer)
			});
			this._GameObject.hideFlags = HideFlags.HideAndDontSave;
			this._GameObject.transform.parent = parent.transform;
			this._GameObject.layer = LayerMask.NameToLayer("TransparentFX");
			this._MeshFilter = this._GameObject.GetComponent<MeshFilter>();
			this._Renderer = this._MeshFilter.GetComponent<Renderer>();
			if (!Application.isPlaying)
			{
				this._MeshFilter.sharedMesh = new Mesh();
				this._Mesh = this._MeshFilter.sharedMesh;
			}
			else
			{
				this._MeshFilter.mesh = new Mesh();
				this._Mesh = this._MeshFilter.mesh;
			}
			this._TotalSubsections = 0;
			this._TextureCount = 0;
			this._TextureYCount = 0;
			this._TextureXCount = 0;
			this._HermiteBasis = new Vector4[4];
			this._HermiteBasis[0] = new Vector4(2f, -3f, 0f, 1f);
			this._HermiteBasis[1] = new Vector4(-2f, 3f, 0f, 0f);
			this._HermiteBasis[2] = new Vector4(1f, -2f, 1f, 0f);
			this._HermiteBasis[3] = new Vector4(1f, -1f, 0f, 0f);
			int num = max_vert * 3 - 6;
			this._MaxVerts = max_vert;
			this._MaxIndices = num;
			this._SegmentPositionTopBuffer = new CircularBuffer<Vector3>(max_vert);
			this._SegmentPositionBottomBuffer = new CircularBuffer<Vector3>(max_vert);
			this._SegmentSubsectionsBuffer = new CircularBuffer<int>(max_vert);
			this._SegmentTimesBuffer = new CircularBuffer<float>(max_vert);
			this._vertices = new Vector3[max_vert];
			this._uvs = new List<Vector3>(max_vert);
			this._colors = new Color[max_vert];
			this._indices = new int[num];
			for (int i = 0; i < num; i++)
			{
				this._indices[i] = 0;
			}
			for (int j = 0; j < max_vert; j++)
			{
				this._uvs.Add(Vector3.zero);
			}
		}

		// Token: 0x170001D6 RID: 470
		// (get) Token: 0x06001143 RID: 4419 RVA: 0x00048B24 File Offset: 0x00046D24
		// (set) Token: 0x06001144 RID: 4420 RVA: 0x00048B2C File Offset: 0x00046D2C
		public Vector3[] _vertices { get; private set; }

		// Token: 0x170001D7 RID: 471
		// (get) Token: 0x06001145 RID: 4421 RVA: 0x00048B38 File Offset: 0x00046D38
		// (set) Token: 0x06001146 RID: 4422 RVA: 0x00048B40 File Offset: 0x00046D40
		public List<Vector3> _uvs { get; private set; }

		// Token: 0x170001D8 RID: 472
		// (get) Token: 0x06001147 RID: 4423 RVA: 0x00048B4C File Offset: 0x00046D4C
		// (set) Token: 0x06001148 RID: 4424 RVA: 0x00048B54 File Offset: 0x00046D54
		public Color[] _colors { get; private set; }

		// Token: 0x170001D9 RID: 473
		// (get) Token: 0x06001149 RID: 4425 RVA: 0x00048B60 File Offset: 0x00046D60
		// (set) Token: 0x0600114A RID: 4426 RVA: 0x00048B68 File Offset: 0x00046D68
		public int[] _indices { get; private set; }

		// Token: 0x170001DA RID: 474
		// (get) Token: 0x0600114B RID: 4427 RVA: 0x00048B74 File Offset: 0x00046D74
		// (set) Token: 0x0600114C RID: 4428 RVA: 0x00048B7C File Offset: 0x00046D7C
		public Mesh _Mesh { get; private set; }

		// Token: 0x0600114D RID: 4429 RVA: 0x00048B88 File Offset: 0x00046D88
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
			for (int i = 0; i < this._MaxIndices; i++)
			{
				this._indices[i] = 0;
			}
			this._Mesh.Clear();
			this._PrevTick = Time.time;
		}

		// Token: 0x0600114E RID: 4430 RVA: 0x00048C44 File Offset: 0x00046E44
		public void StartFadingNow()
		{
			this._TimeToStartFade = Time.time;
		}

		// Token: 0x0600114F RID: 4431 RVA: 0x00048C54 File Offset: 0x00046E54
		public void SetupTrail(float currentTime)
		{
			this._Quality = MeshRendererManager.Instance.GetQuality();
			this._isAlive = (this._Quality != TrailRenderer.eTRAIL_QUALITY.Off);
			this._Renderer.material = this.TrailConfigInstance.Material;
			this._TimeAtStart = currentTime;
			this._TimeToStartFade = currentTime + this.TrailConfigInstance.FadeStartTime;
			this._InitialTrailTime = this.TrailTime;
			this._TextureCount = 0;
			this._TextureYCount = 0;
			this._TextureXCount = 0;
			this._PrevTick = currentTime;
			this.TrailConfigInstance.DistanceThreshold = Mathf.Max(this.TrailConfigInstance.DistanceThreshold, MeshRendererManager.Instance.GetMinimumDistanceThreshold());
			this._SegmentLength = MeshRendererManager.Instance.GetTrailSegmentLength();
		}

		// Token: 0x06001150 RID: 4432 RVA: 0x00048D10 File Offset: 0x00046F10
		public void DestroyTrail()
		{
			if (Application.isPlaying)
			{
				UnityEngine.Object.Destroy(this._GameObject);
				UnityEngine.Object.Destroy(this._Mesh);
			}
			else
			{
				UnityEngine.Object.DestroyImmediate(this._GameObject);
				UnityEngine.Object.DestroyImmediate(this._Mesh);
			}
			this._SegmentPositionBottomBuffer = null;
			this._SegmentPositionTopBuffer = null;
			this._SegmentSubsectionsBuffer = null;
			this._SegmentTimesBuffer = null;
			this._HermiteBasis = null;
		}

		// Token: 0x06001151 RID: 4433 RVA: 0x00048D7C File Offset: 0x00046F7C
		~TrailRenderer()
		{
			this._Mesh = null;
			this._GameObject = null;
			this._SegmentPositionBottomBuffer = null;
			this._SegmentPositionTopBuffer = null;
			this._SegmentSubsectionsBuffer = null;
			this._SegmentTimesBuffer = null;
			this._HermiteBasis = null;
		}

		// Token: 0x06001152 RID: 4434 RVA: 0x00048DE4 File Offset: 0x00046FE4
		public bool Sim(float tick)
		{
			float deltaTime = tick - this._PrevTick;
			this._PrevTick = tick;
			if (this.TrailConfigInstance.UseLocalOffsets)
			{
				this.UpdateSections(this.TrailConfigInstance.Point1.transform.TransformPoint(this.TrailConfigInstance.Offset1), this.TrailConfigInstance.Point2.transform.TransformPoint(this.TrailConfigInstance.Offset2), tick);
			}
			else
			{
				this.UpdateSections(this.TrailConfigInstance.Point1.transform.position + this.TrailConfigInstance.Offset1, this.TrailConfigInstance.Point2.transform.position + this.TrailConfigInstance.Offset2, tick);
			}
			this.UpdateMesh(tick, deltaTime);
			return true;
		}

		// Token: 0x06001153 RID: 4435 RVA: 0x00048EB8 File Offset: 0x000470B8
		public bool Update(float timeOffset)
		{
			if (!this._isAlive)
			{
				return false;
			}
			if (this.TrailConfigInstance.UseLocalOffsets)
			{
				this.UpdateSections(this.TrailConfigInstance.Point1.transform.TransformPoint(this.TrailConfigInstance.Offset1), this.TrailConfigInstance.Point2.transform.TransformPoint(this.TrailConfigInstance.Offset2), Time.time - timeOffset);
			}
			else
			{
				this.UpdateSections(this.TrailConfigInstance.Point1.transform.position + this.TrailConfigInstance.Offset1, this.TrailConfigInstance.Point2.transform.position + this.TrailConfigInstance.Offset2, Time.time - timeOffset);
			}
			this.UpdateMesh(Time.time - timeOffset, Time.deltaTime);
			if (this._GameObject != null)
			{
				this._GameObject.transform.localPosition = Vector3.zero;
			}
			return true;
		}

		// Token: 0x06001154 RID: 4436 RVA: 0x00048FC4 File Offset: 0x000471C4
		private void InsertPoints(Vector3 currentTopPosition, Vector3 currentBottomPosition, float time, int subsections = 1)
		{
			if (this._Quality == TrailRenderer.eTRAIL_QUALITY.Low)
			{
				subsections = 1;
			}
			this._SegmentPositionTopBuffer.Enqueue(currentTopPosition);
			this._SegmentPositionBottomBuffer.Enqueue(currentBottomPosition);
			this._SegmentSubsectionsBuffer.Enqueue(subsections);
			this._SegmentTimesBuffer.Enqueue(time);
			this._TotalSubsections += subsections;
		}

		// Token: 0x06001155 RID: 4437 RVA: 0x00049024 File Offset: 0x00047224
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

		// Token: 0x06001156 RID: 4438 RVA: 0x0004908C File Offset: 0x0004728C
		private void UpdateSections(Vector3 currentTopPosition, Vector3 currentBottomPosition, float time)
		{
			if (this._SegmentPositionTopBuffer.Count == 0 || this._SegmentPositionBottomBuffer.Count == 0)
			{
				if (this.TrailConfigInstance.IgnoreZ)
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
			if (this.TrailConfigInstance.IgnoreZ)
			{
				currentBottomPosition = new Vector3(currentBottomPosition.x, currentBottomPosition.y, this._AvgZ);
				currentTopPosition = new Vector3(currentTopPosition.x, currentTopPosition.y, this._AvgZ);
			}
			float b = Vector3.Distance(currentBottomPosition, this._LastAddedBottomPoint);
			float a = Vector3.Distance(currentTopPosition, this._LastAddedTopPoint);
			float num = Mathf.Max(a, b);
			if (num > this.TrailConfigInstance.DistanceThreshold)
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

		// Token: 0x06001157 RID: 4439 RVA: 0x00049218 File Offset: 0x00047418
		private void UpdateMesh(float time, float deltaTime)
		{
			this._Mesh.Clear();
			if (this._TotalSubsections < 1)
			{
				return;
			}
			int num = (this._TotalSubsections + 1) * 2;
			int num2 = 0;
			int count = this._SegmentPositionTopBuffer.Count;
			float num3 = 1f;
			if (num >= this._MaxVerts)
			{
				num3 = (float)this._MaxVerts / (float)num;
			}
			int num4 = Mathf.Max(0, count - 1);
			float num5 = 0f;
			if (this.TrailConfigInstance.TrailType == TrailRenderer.eTRAIL_TYPE.CatchupOneShot)
			{
				num5 = (time - this._TimeAtStart) / (this.TrailConfigInstance.FadeStartTime + this.TrailConfigInstance.FadeDuration);
				if (this._TimeToStartFade < time && this.TrailTime > 0f)
				{
					float num6 = (time - this._TimeToStartFade) / this.TrailConfigInstance.FadeDuration;
					if (this.TrailConfigInstance.CatchUpType == TrailRenderer.eCATCHUP_TYPE.Linear)
					{
						this.TrailTime = this._InitialTrailTime - this._InitialTrailTime * num6;
					}
					else
					{
						this.TrailTime = this._InitialTrailTime - this._InitialTrailTime * Mathf.Pow(num6, this.TrailConfigInstance.Exponent);
					}
				}
				this.TrailTime = Mathf.Max(this.TrailTime, 0f);
				if (this.TrailTime <= 0f)
				{
					this._isAlive = false;
				}
			}
			if (this.TrailConfigInstance.TrailType == TrailRenderer.eTRAIL_TYPE.OneShot)
			{
				num5 = (time - this._TimeAtStart) / this._InitialTrailTime;
				if (num5 >= 1f)
				{
					this._isAlive = false;
				}
			}
			if (!this._isAlive)
			{
				return;
			}
			if (this.TrailConfigInstance.TrailType == TrailRenderer.eTRAIL_TYPE.Infinite)
			{
				num5 = Mathf.PingPong(time, 1f);
			}
			float num7 = 0f;
			if (this.TrailConfigInstance.AnimationType != TrailRenderer.eANIMATION_TYPE.None)
			{
				this._TextureMoveTimer += deltaTime * this.TrailConfigInstance.TextureMetersSecond;
			}
			else
			{
				this._TextureMoveTimer = 0f;
			}
			Color lifeColor = Color.white;
			if (this.TrailConfigInstance.AddLifeColor)
			{
				lifeColor = this.TrailConfigInstance.LifeGradient.Evaluate(num5);
			}
			int num8 = 0;
			for (int i = 0; i < num4; i++)
			{
				num8 += Mathf.Max(Mathf.FloorToInt(num3 * (float)this._SegmentSubsectionsBuffer[i]), 1);
			}
			for (int j = 0; j < num4; j++)
			{
				int num9 = Mathf.Max(Mathf.FloorToInt(num3 * (float)this._SegmentSubsectionsBuffer[j]), 1);
				if ((num2 + num9) * 6 > this._MaxIndices)
				{
					break;
				}
				switch (this._Quality)
				{
				case TrailRenderer.eTRAIL_QUALITY.Low:
					this.UpdateLow(time, j, num4, num9, num2, (float)num8, lifeColor, ref num7);
					break;
				case TrailRenderer.eTRAIL_QUALITY.Medium:
					this.UpdateMedium(time, j, num4, num9, num2, (float)num8, lifeColor, ref num7);
					break;
				case TrailRenderer.eTRAIL_QUALITY.High:
					this.UpdateHigh(time, j, num4, num9, num2, (float)num8, lifeColor, ref num7);
					break;
				}
				num2 += num9;
			}
			this._TextureCount++;
			this._TextureXCount = this._TextureCount % this.TrailConfigInstance.TextureXSplit;
			if (this._TextureXCount == 0)
			{
				this._TextureYCount--;
			}
			for (int k = 0; k < num2 - 1; k++)
			{
				this._indices[k * 6] = k * 2;
				this._indices[k * 6 + 1] = k * 2 + 1;
				this._indices[k * 6 + 2] = k * 2 + 2;
				this._indices[k * 6 + 3] = k * 2 + 2;
				this._indices[k * 6 + 4] = k * 2 + 1;
				this._indices[k * 6 + 5] = k * 2 + 3;
			}
			for (int l = Mathf.Max(num2 - 1, 0); l < Mathf.Max(this._LastSegmentOffset - 1, 0); l++)
			{
				this._indices[l * 6] = 0;
				this._indices[l * 6 + 1] = 0;
				this._indices[l * 6 + 2] = 0;
				this._indices[l * 6 + 3] = 0;
				this._indices[l * 6 + 4] = 0;
				this._indices[l * 6 + 5] = 0;
			}
			this._LastSegmentOffset = num2;
			this._Mesh.vertices = this._vertices;
			this._Mesh.SetUVs(0, this._uvs);
			this._Mesh.colors = this._colors;
			this._Mesh.triangles = this._indices;
		}

		// Token: 0x06001158 RID: 4440 RVA: 0x000496C0 File Offset: 0x000478C0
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
			Vector3 t = this.TrailConfigInstance.CurveTension * (vector2 - b);
			Vector3 t2 = this.TrailConfigInstance.CurveTension * (a - vector);
			Vector3 t3 = this.TrailConfigInstance.CurveTension * (vector4 - b2);
			Vector3 t4 = this.TrailConfigInstance.CurveTension * (a2 - vector3);
			float a3 = (time - this._SegmentTimesBuffer[i]) / this.TrailTime;
			float b3 = (time - this._SegmentTimesBuffer[Mathf.Min(i + 1, positionMax)]) / this.TrailTime;
			float num = Vector3.Magnitude((vector + vector3) / 2f - (vector2 + vector4) / 2f);
			bool flag = this.TrailConfigInstance.AnimationType == TrailRenderer.eANIMATION_TYPE.FilmStrip && this.TrailConfigInstance.RepeatType == TrailRenderer.eREPEAT_TYPE.Tiling && this.TrailConfigInstance.TextureRepeat == 1f;
			for (int j = 0; j < segments; j++)
			{
				float num2 = (float)j / (float)segments;
				float time2 = Mathf.Lerp(a3, b3, num2);
				int num3 = (segmentOffset + j) * 2;
				float num4 = this.TrailConfigInstance.WidthCurve.Evaluate(time2);
				float d = num4 * 0.5f;
				Vector3 a4 = this.InterpolateHermite(vector, vector2, t, t2, num2);
				Vector3 b4 = this.InterpolateHermite(vector3, vector4, t3, t4, num2);
				Vector3 a5 = (a4 + b4) / 2f;
				Vector3 a6 = a4 - b4;
				this._vertices[num3] = a5 + a6 * d;
				this._vertices[num3 + 1] = a5 - a6 * d;
				Vector3 planeMidpoint = EBMeshUtils.GetPlaneMidpoint(vector, vector2, vector3, vector4);
				float num5 = Vector3.Distance(vector4, vector);
				float num6 = Vector3.Distance(vector4, planeMidpoint);
				float num7 = Vector3.Distance(vector2, vector3);
				float num8 = Vector3.Distance(vector2, planeMidpoint);
				float num9 = totalDistance + num2 * num;
				float y = 0f;
				float y2 = 1f;
				float num10;
				if (!flag)
				{
					if (this.TrailConfigInstance.RepeatType == TrailRenderer.eREPEAT_TYPE.Distance)
					{
						num10 = num9 / this.TrailConfigInstance.TextureRepeat + this._TextureMoveTimer;
					}
					else
					{
						num10 = (float)i / (float)positionMax * this.TrailConfigInstance.TextureRepeat + this._TextureMoveTimer;
					}
				}
				else
				{
					num10 = ((float)i / (float)positionMax + (float)this._TextureXCount) / (float)this.TrailConfigInstance.TextureXSplit;
					y = ((float)this._TextureYCount - 1f) / (float)this.TrailConfigInstance.TextureYSplit;
					y2 = (float)this._TextureYCount / (float)this.TrailConfigInstance.TextureYSplit;
				}
				float num11 = num5 / num6;
				float num12 = num7 / num8;
				this._uvs[num3] = new Vector3(num10 * num11, y, num11);
				this._uvs[num3 + 1] = new Vector3(num10 * num12, y2, num12);
				float time3 = ((float)j + (float)segmentOffset + 1f) / total;
				Color color;
				if (this.TrailConfigInstance.SpanOverTrail)
				{
					if ((float)j + (float)segmentOffset == 0f)
					{
						time3 = 0f;
					}
					color = this.TrailConfigInstance.ColorGradient.Evaluate(time3);
				}
				else
				{
					color = this.TrailConfigInstance.Color;
				}
				if (this.TrailConfigInstance.AddLifeColor)
				{
					color.r += lifeColor.r;
					color.g += lifeColor.g;
					color.b += lifeColor.b;
					color.a *= lifeColor.a;
				}
				this._colors[num3] = color;
				this._colors[num3 + 1] = color;
			}
			totalDistance += num;
		}

		// Token: 0x06001159 RID: 4441 RVA: 0x00049B8C File Offset: 0x00047D8C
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
			Vector3 t = this.TrailConfigInstance.CurveTension * (vector2 - b);
			Vector3 t2 = this.TrailConfigInstance.CurveTension * (a - vector);
			Vector3 t3 = this.TrailConfigInstance.CurveTension * (vector4 - b2);
			Vector3 t4 = this.TrailConfigInstance.CurveTension * (a2 - vector3);
			float a3 = (time - this._SegmentTimesBuffer[i]) / this.TrailTime;
			float b3 = (time - this._SegmentTimesBuffer[Mathf.Min(i + 1, positionMax)]) / this.TrailTime;
			float num = Vector3.Magnitude((vector + vector3) / 2f - (vector2 + vector4) / 2f);
			bool flag = this.TrailConfigInstance.AnimationType == TrailRenderer.eANIMATION_TYPE.FilmStrip && this.TrailConfigInstance.RepeatType == TrailRenderer.eREPEAT_TYPE.Tiling && this.TrailConfigInstance.TextureRepeat == 1f;
			for (int j = 0; j < segments; j++)
			{
				float num2 = (float)j / (float)segments;
				float time2 = Mathf.Lerp(a3, b3, num2);
				int num3 = (segmentOffset + j) * 2;
				float num4 = this.TrailConfigInstance.WidthCurve.Evaluate(time2);
				float d = num4 * 0.5f;
				Vector3 a4 = this.InterpolateHermite(vector, vector2, t, t2, num2);
				Vector3 b4 = this.InterpolateHermite(vector3, vector4, t3, t4, num2);
				Vector3 a5 = (a4 + b4) / 2f;
				Vector3 a6 = a4 - b4;
				this._vertices[num3] = a5 + a6 * d;
				this._vertices[num3 + 1] = a5 - a6 * d;
				float num5 = totalDistance * num;
				float y = 0f;
				float y2 = 1f;
				float x;
				if (!flag)
				{
					if (this.TrailConfigInstance.RepeatType == TrailRenderer.eREPEAT_TYPE.Distance)
					{
						x = num5 / this.TrailConfigInstance.TextureRepeat + this._TextureMoveTimer;
					}
					else
					{
						x = (float)i / (float)positionMax * this.TrailConfigInstance.TextureRepeat + this._TextureMoveTimer;
					}
				}
				else
				{
					x = ((float)i / (float)positionMax + (float)this._TextureXCount) / (float)this.TrailConfigInstance.TextureXSplit;
					y = ((float)this._TextureYCount - 1f) / (float)this.TrailConfigInstance.TextureYSplit;
					y2 = (float)this._TextureYCount / (float)this.TrailConfigInstance.TextureYSplit;
				}
				this._uvs[num3] = new Vector3(x, y, 1f);
				this._uvs[num3 + 1] = new Vector3(x, y2, 1f);
				float time3 = ((float)j + (float)segmentOffset + 1f) / total;
				Color color;
				if (this.TrailConfigInstance.SpanOverTrail)
				{
					if ((float)j + (float)segmentOffset == 0f)
					{
						time3 = 0f;
					}
					color = this.TrailConfigInstance.ColorGradient.Evaluate(time3);
				}
				else
				{
					color = this.TrailConfigInstance.Color;
				}
				if (this.TrailConfigInstance.AddLifeColor)
				{
					color.r += lifeColor.r;
					color.g += lifeColor.g;
					color.b += lifeColor.b;
					color.a *= lifeColor.a;
				}
				this._colors[num3] = color;
				this._colors[num3 + 1] = color;
			}
			totalDistance += num;
		}

		// Token: 0x0600115A RID: 4442 RVA: 0x0004A014 File Offset: 0x00048214
		private void UpdateLow(float time, int i, int positionMax, int segments, int segmentOffset, float total, Color lifeColor, ref float totalDistance)
		{
			Vector3 a = this._SegmentPositionTopBuffer[Mathf.Max(i, 0)];
			Vector3 a2 = this._SegmentPositionTopBuffer[Mathf.Min(i + 1, positionMax)];
			Vector3 b = this._SegmentPositionBottomBuffer[Mathf.Max(i, 0)];
			Vector3 b2 = this._SegmentPositionBottomBuffer[Mathf.Min(i + 1, positionMax)];
			float time2 = (time - this._SegmentTimesBuffer[i]) / this.TrailTime;
			float num = Vector3.Magnitude((a + b) / 2f - (a2 + b2) / 2f);
			int num2 = segmentOffset * 2;
			float num3 = this.TrailConfigInstance.WidthCurve.Evaluate(time2);
			float d = num3 * 0.5f;
			Vector3 a3 = (a + b) / 2f;
			Vector3 a4 = a - b;
			this._vertices[num2] = a3 + a4 * d;
			this._vertices[num2 + 1] = a3 - a4 * d;
			bool flag = this.TrailConfigInstance.AnimationType == TrailRenderer.eANIMATION_TYPE.FilmStrip && this.TrailConfigInstance.RepeatType == TrailRenderer.eREPEAT_TYPE.Tiling && this.TrailConfigInstance.TextureRepeat == 1f;
			float num4 = totalDistance * num;
			float y = 0f;
			float y2 = 1f;
			float x;
			if (!flag)
			{
				if (this.TrailConfigInstance.RepeatType == TrailRenderer.eREPEAT_TYPE.Distance)
				{
					x = num4 / this.TrailConfigInstance.TextureRepeat + this._TextureMoveTimer;
				}
				else
				{
					x = (float)i / (float)positionMax * this.TrailConfigInstance.TextureRepeat + this._TextureMoveTimer;
				}
			}
			else
			{
				x = ((float)i / (float)positionMax + (float)this._TextureXCount) / (float)this.TrailConfigInstance.TextureXSplit;
				y = ((float)this._TextureYCount - 1f) / (float)this.TrailConfigInstance.TextureYSplit;
				y2 = (float)this._TextureYCount / (float)this.TrailConfigInstance.TextureYSplit;
			}
			this._uvs[num2] = new Vector3(x, y, 1f);
			this._uvs[num2 + 1] = new Vector3(x, y2, 1f);
			float time3 = ((float)segmentOffset + 1f) / total;
			Color color;
			if (this.TrailConfigInstance.SpanOverTrail)
			{
				if ((float)segmentOffset == 0f)
				{
					time3 = 0f;
				}
				color = this.TrailConfigInstance.ColorGradient.Evaluate(time3);
			}
			else
			{
				color = this.TrailConfigInstance.Color;
			}
			if (this.TrailConfigInstance.AddLifeColor)
			{
				color.r += lifeColor.r;
				color.g += lifeColor.g;
				color.b += lifeColor.b;
				color.a *= lifeColor.a;
			}
			this._colors[num2] = color;
			this._colors[num2 + 1] = color;
			totalDistance += num;
		}

		// Token: 0x0600115B RID: 4443 RVA: 0x0004A35C File Offset: 0x0004855C
		private Vector3 InterpolateHermite(Vector3 p1, Vector3 p2, Vector3 t1, Vector3 t2, float step)
		{
			this._HermiteBasis = new Vector4[4];
			this._HermiteBasis[0] = new Vector4(2f, -3f, 0f, 1f);
			this._HermiteBasis[1] = new Vector4(-2f, 3f, 0f, 0f);
			this._HermiteBasis[2] = new Vector4(1f, -2f, 1f, 0f);
			this._HermiteBasis[3] = new Vector4(1f, -1f, 0f, 0f);
			Vector4 a = new Vector4(step * step * step, step * step, step, 1f);
			return p1 * Vector4.Dot(a, this._HermiteBasis[0]) + p2 * Vector4.Dot(a, this._HermiteBasis[1]) + t1 * Vector4.Dot(a, this._HermiteBasis[2]) + t2 * Vector4.Dot(a, this._HermiteBasis[3]);
		}

		// Token: 0x04000C3D RID: 3133
		public TrailRenderer.TrailConfig TrailConfigInstance;

		// Token: 0x04000C3E RID: 3134
		public float TrailTime = 4f;

		// Token: 0x04000C3F RID: 3135
		private GameObject _GameObject;

		// Token: 0x04000C40 RID: 3136
		private Renderer _Renderer;

		// Token: 0x04000C41 RID: 3137
		private Vector4[] _HermiteBasis;

		// Token: 0x04000C42 RID: 3138
		private float _AvgZ;

		// Token: 0x04000C43 RID: 3139
		private bool _isAlive;

		// Token: 0x04000C44 RID: 3140
		private int _TotalSubsections;

		// Token: 0x04000C45 RID: 3141
		private float _TimeToStartFade;

		// Token: 0x04000C46 RID: 3142
		private Vector3 _LastAddedTopPoint = Vector3.zero;

		// Token: 0x04000C47 RID: 3143
		private Vector3 _LastAddedBottomPoint = Vector3.zero;

		// Token: 0x04000C48 RID: 3144
		private int _TextureCount;

		// Token: 0x04000C49 RID: 3145
		private int _TextureYCount;

		// Token: 0x04000C4A RID: 3146
		private int _TextureXCount;

		// Token: 0x04000C4B RID: 3147
		private int _LastSegmentOffset;

		// Token: 0x04000C4C RID: 3148
		private float _TextureMoveTimer;

		// Token: 0x04000C4D RID: 3149
		private float _PrevTick;

		// Token: 0x04000C4E RID: 3150
		private float _InitialTrailTime;

		// Token: 0x04000C4F RID: 3151
		private float _TimeAtStart;

		// Token: 0x04000C50 RID: 3152
		private int _MaxVerts;

		// Token: 0x04000C51 RID: 3153
		private int _MaxIndices;

		// Token: 0x04000C52 RID: 3154
		private float _SegmentLength = 3f;

		// Token: 0x04000C53 RID: 3155
		private CircularBuffer<Vector3> _SegmentPositionTopBuffer;

		// Token: 0x04000C54 RID: 3156
		private CircularBuffer<Vector3> _SegmentPositionBottomBuffer;

		// Token: 0x04000C55 RID: 3157
		private CircularBuffer<int> _SegmentSubsectionsBuffer;

		// Token: 0x04000C56 RID: 3158
		private CircularBuffer<float> _SegmentTimesBuffer;

		// Token: 0x04000C57 RID: 3159
		private MeshFilter _MeshFilter;

		// Token: 0x04000C58 RID: 3160
		private TrailRenderer.eTRAIL_QUALITY _Quality = TrailRenderer.eTRAIL_QUALITY.High;

		// Token: 0x020002E1 RID: 737
		public enum eTRAIL_TYPE
		{
			// Token: 0x04000C5F RID: 3167
			OneShot,
			// Token: 0x04000C60 RID: 3168
			Infinite,
			// Token: 0x04000C61 RID: 3169
			CatchupOneShot
		}

		// Token: 0x020002E2 RID: 738
		public enum eTIME_UNITS
		{
			// Token: 0x04000C63 RID: 3171
			Seconds,
			// Token: 0x04000C64 RID: 3172
			Frames
		}

		// Token: 0x020002E3 RID: 739
		public enum eCATCHUP_TYPE
		{
			// Token: 0x04000C66 RID: 3174
			Linear,
			// Token: 0x04000C67 RID: 3175
			Exponent
		}

		// Token: 0x020002E4 RID: 740
		public enum eTRAIL_QUALITY
		{
			// Token: 0x04000C69 RID: 3177
			Off = -1,
			// Token: 0x04000C6A RID: 3178
			Low,
			// Token: 0x04000C6B RID: 3179
			Medium,
			// Token: 0x04000C6C RID: 3180
			High
		}

		// Token: 0x020002E5 RID: 741
		public enum eREPEAT_TYPE
		{
			// Token: 0x04000C6E RID: 3182
			Distance,
			// Token: 0x04000C6F RID: 3183
			Tiling
		}

		// Token: 0x020002E6 RID: 742
		public enum eANIMATION_TYPE
		{
			// Token: 0x04000C71 RID: 3185
			None,
			// Token: 0x04000C72 RID: 3186
			Sliding,
			// Token: 0x04000C73 RID: 3187
			FilmStrip
		}

		// Token: 0x020002E7 RID: 743
		[Serializable]
		public class TrailConfig
		{
			// Token: 0x04000C74 RID: 3188
			public TrailRenderer.eTRAIL_TYPE TrailType;

			// Token: 0x04000C75 RID: 3189
			public float DistanceThreshold = 0.05f;

			// Token: 0x04000C76 RID: 3190
			public float CurveTension = 0.75f;

			// Token: 0x04000C77 RID: 3191
			public float TextureRepeat = 1f;

			// Token: 0x04000C78 RID: 3192
			public float FadeStartTime = 0.5f;

			// Token: 0x04000C79 RID: 3193
			public float FadeDuration = 0.5f;

			// Token: 0x04000C7A RID: 3194
			public float Exponent = 1f;

			// Token: 0x04000C7B RID: 3195
			public float TextureMetersSecond;

			// Token: 0x04000C7C RID: 3196
			public int TextureYSplit = 1;

			// Token: 0x04000C7D RID: 3197
			public int TextureXSplit = 1;

			// Token: 0x04000C7E RID: 3198
			public AnimationCurve WidthCurve = new AnimationCurve(new Keyframe[]
			{
				new Keyframe(0f, 1f),
				new Keyframe(1f, 1f)
			});

			// Token: 0x04000C7F RID: 3199
			public bool SpanOverTrail;

			// Token: 0x04000C80 RID: 3200
			public bool AddLifeColor;

			// Token: 0x04000C81 RID: 3201
			public Gradient LifeGradient;

			// Token: 0x04000C82 RID: 3202
			public Gradient ColorGradient;

			// Token: 0x04000C83 RID: 3203
			public Color Color = Color.white;

			// Token: 0x04000C84 RID: 3204
			public Material Material;

			// Token: 0x04000C85 RID: 3205
			public GameObject Point1;

			// Token: 0x04000C86 RID: 3206
			public GameObject Point2;

			// Token: 0x04000C87 RID: 3207
			public Vector3 Offset1;

			// Token: 0x04000C88 RID: 3208
			public Vector3 Offset2;

			// Token: 0x04000C89 RID: 3209
			public bool UseLocalOffsets;

			// Token: 0x04000C8A RID: 3210
			public bool IgnoreZ;

			// Token: 0x04000C8B RID: 3211
			public TrailRenderer.eREPEAT_TYPE RepeatType;

			// Token: 0x04000C8C RID: 3212
			public TrailRenderer.eCATCHUP_TYPE CatchUpType;

			// Token: 0x04000C8D RID: 3213
			public TrailRenderer.eANIMATION_TYPE AnimationType;
		}
	}
}
