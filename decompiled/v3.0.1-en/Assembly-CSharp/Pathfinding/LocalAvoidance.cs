using System;
using System.Collections.Generic;
using UnityEngine;

namespace Pathfinding
{
	// Token: 0x02000092 RID: 146
	[RequireComponent(typeof(CharacterController))]
	public class LocalAvoidance : MonoBehaviour
	{
		// Token: 0x060005CE RID: 1486 RVA: 0x00037A14 File Offset: 0x00035C14
		private void Start()
		{
			this.controller = base.GetComponent<CharacterController>();
			this.agents = (UnityEngine.Object.FindObjectsOfType(typeof(LocalAvoidance)) as LocalAvoidance[]);
		}

		// Token: 0x060005CF RID: 1487 RVA: 0x00037A48 File Offset: 0x00035C48
		public void Update()
		{
			this.SimpleMove(base.transform.forward * this.speed);
		}

		// Token: 0x060005D0 RID: 1488 RVA: 0x00037A68 File Offset: 0x00035C68
		public Vector3 GetVelocity()
		{
			return this.preVelocity;
		}

		// Token: 0x060005D1 RID: 1489 RVA: 0x00037A70 File Offset: 0x00035C70
		public void LateUpdate()
		{
			this.preVelocity = this.velocity;
		}

		// Token: 0x060005D2 RID: 1490 RVA: 0x00037A80 File Offset: 0x00035C80
		public void SimpleMove(Vector3 desiredMovement)
		{
			Vector3 b = UnityEngine.Random.insideUnitSphere * 0.1f;
			b.y = 0f;
			Vector3 vector = this.ClampMovement(desiredMovement + b);
			if (vector != Vector3.zero)
			{
				vector /= this.delta;
			}
			if (this.drawGizmos)
			{
				Debug.DrawRay(base.transform.position, desiredMovement, Color.magenta);
				Debug.DrawRay(base.transform.position, vector, Color.yellow);
				Debug.DrawRay(base.transform.position + vector, Vector3.up, Color.yellow);
			}
			this.controller.SimpleMove(vector);
			this.velocity = this.controller.velocity;
			Debug.DrawRay(base.transform.position, this.velocity, Color.blue);
		}

		// Token: 0x060005D3 RID: 1491 RVA: 0x00037B64 File Offset: 0x00035D64
		public Vector3 ClampMovement(Vector3 direction)
		{
			Vector3 vector = direction * this.delta;
			Vector3 vector2 = base.transform.position + direction;
			Vector3 vector3 = vector2;
			float num = 0f;
			int num2 = 0;
			this.vos.Clear();
			float magnitude = this.velocity.magnitude;
			foreach (LocalAvoidance localAvoidance in this.agents)
			{
				if (!(localAvoidance == this) && !(localAvoidance == null))
				{
					Vector3 vector4 = localAvoidance.transform.position - base.transform.position;
					float magnitude2 = vector4.magnitude;
					float num3 = this.radius + localAvoidance.radius;
					if (magnitude2 <= vector.magnitude * this.delta + num3 + magnitude + localAvoidance.GetVelocity().magnitude)
					{
						if (num2 <= 50)
						{
							num2++;
							LocalAvoidance.VO vo = new LocalAvoidance.VO();
							vo.origin = base.transform.position + Vector3.Lerp(this.velocity * this.delta, localAvoidance.GetVelocity() * this.delta, this.responability);
							vo.direction = vector4.normalized;
							if (num3 > vector4.magnitude)
							{
								vo.angle = 1.5707964f;
							}
							else
							{
								vo.angle = (float)Math.Asin((double)(num3 / magnitude2));
							}
							vo.limit = magnitude2 - num3;
							if (vo.limit < 0f)
							{
								vo.origin += vo.direction * vo.limit;
								vo.limit = 0f;
							}
							float num4 = Mathf.Atan2(vo.direction.z, vo.direction.x);
							vo.pRight = new Vector3(Mathf.Cos(num4 + vo.angle), 0f, Mathf.Sin(num4 + vo.angle));
							vo.pLeft = new Vector3(Mathf.Cos(num4 - vo.angle), 0f, Mathf.Sin(num4 - vo.angle));
							vo.nLeft = new Vector3(Mathf.Cos(num4 + vo.angle - 1.5707964f), 0f, Mathf.Sin(num4 + vo.angle - 1.5707964f));
							vo.nRight = new Vector3(Mathf.Cos(num4 - vo.angle + 1.5707964f), 0f, Mathf.Sin(num4 - vo.angle + 1.5707964f));
							this.vos.Add(vo);
						}
					}
				}
			}
			if (this.resType == LocalAvoidance.ResolutionType.Geometric)
			{
				for (int j = 0; j < this.vos.Count; j++)
				{
					if (this.vos[j].Contains(vector3))
					{
						num = float.PositiveInfinity;
						if (this.drawGizmos)
						{
							Debug.DrawRay(vector3, Vector3.down, Color.red);
						}
						vector3 = base.transform.position;
						break;
					}
				}
				if (this.drawGizmos)
				{
					for (int k = 0; k < this.vos.Count; k++)
					{
						this.vos[k].Draw(Color.black);
					}
				}
				if (num == 0f)
				{
					return vector;
				}
				List<LocalAvoidance.VOLine> list = new List<LocalAvoidance.VOLine>();
				for (int l = 0; l < this.vos.Count; l++)
				{
					LocalAvoidance.VO vo2 = this.vos[l];
					float num5 = (float)Math.Atan2((double)vo2.direction.z, (double)vo2.direction.x);
					Vector3 vector5 = vo2.origin + new Vector3((float)Math.Cos((double)(num5 + vo2.angle)), 0f, (float)Math.Sin((double)(num5 + vo2.angle))) * vo2.limit;
					Vector3 vector6 = vo2.origin + new Vector3((float)Math.Cos((double)(num5 - vo2.angle)), 0f, (float)Math.Sin((double)(num5 - vo2.angle))) * vo2.limit;
					Vector3 end = vector5 + new Vector3((float)Math.Cos((double)(num5 + vo2.angle)), 0f, (float)Math.Sin((double)(num5 + vo2.angle))) * 100f;
					Vector3 end2 = vector6 + new Vector3((float)Math.Cos((double)(num5 - vo2.angle)), 0f, (float)Math.Sin((double)(num5 - vo2.angle))) * 100f;
					int num6 = (!Polygon.Left(vo2.origin, vo2.origin + vo2.direction, base.transform.position + this.velocity)) ? 2 : 1;
					list.Add(new LocalAvoidance.VOLine(vo2, vector5, end, true, 1, num6 == 1));
					list.Add(new LocalAvoidance.VOLine(vo2, vector6, end2, true, 2, num6 == 2));
					list.Add(new LocalAvoidance.VOLine(vo2, vector5, vector6, false, 3, false));
					bool flag = false;
					bool flag2 = false;
					if (!flag)
					{
						for (int m = 0; m < this.vos.Count; m++)
						{
							if (m != l && this.vos[m].Contains(vector5))
							{
								flag = true;
								break;
							}
						}
					}
					if (!flag2)
					{
						for (int n = 0; n < this.vos.Count; n++)
						{
							if (n != l && this.vos[n].Contains(vector6))
							{
								flag2 = true;
								break;
							}
						}
					}
					vo2.AddInt(0f, flag, 1);
					vo2.AddInt(0f, flag2, 2);
					vo2.AddInt(0f, flag, 3);
					vo2.AddInt(1f, flag2, 3);
				}
				for (int num7 = 0; num7 < list.Count; num7++)
				{
					for (int num8 = num7 + 1; num8 < list.Count; num8++)
					{
						LocalAvoidance.VOLine voline = list[num7];
						LocalAvoidance.VOLine voline2 = list[num8];
						if (voline.vo != voline2.vo)
						{
							float num9;
							float num10;
							if (Polygon.IntersectionFactor(voline.start, voline.end, voline2.start, voline2.end, out num9, out num10))
							{
								if (num9 >= 0f && num10 >= 0f && (voline.inf || num9 <= 1f) && (voline2.inf || num10 <= 1f))
								{
									Vector3 p = voline.start + (voline.end - voline.start) * num9;
									bool flag3 = voline.wrongSide || voline2.wrongSide;
									if (!flag3)
									{
										for (int num11 = 0; num11 < this.vos.Count; num11++)
										{
											if (this.vos[num11] != voline.vo && this.vos[num11] != voline2.vo && this.vos[num11].Contains(p))
											{
												flag3 = true;
												break;
											}
										}
									}
									voline.vo.AddInt(num9, flag3, voline.id);
									voline2.vo.AddInt(num10, flag3, voline2.id);
									if (this.drawGizmos)
									{
										Debug.DrawRay(voline.start + (voline.end - voline.start) * num9, Vector3.up, (!flag3) ? Color.green : Color.magenta);
									}
								}
							}
						}
					}
				}
				for (int num12 = 0; num12 < this.vos.Count; num12++)
				{
					Vector3 vector7;
					if (this.vos[num12].FinalInts(vector2, base.transform.position + this.velocity, this.drawGizmos, out vector7))
					{
						float sqrMagnitude = (vector7 - vector2).sqrMagnitude;
						if (sqrMagnitude < num)
						{
							vector3 = vector7;
							num = sqrMagnitude;
							if (this.drawGizmos)
							{
								Debug.DrawLine(vector2 + Vector3.up, vector3 + Vector3.up, Color.red);
							}
						}
					}
				}
				if (this.drawGizmos)
				{
					Debug.DrawLine(vector2 + Vector3.up, vector3 + Vector3.up, Color.red);
				}
				return Vector3.ClampMagnitude(vector3 - base.transform.position, vector.magnitude * this.maxSpeedScale);
			}
			else
			{
				if (this.resType == LocalAvoidance.ResolutionType.Sampled)
				{
					Vector3 a = vector;
					Vector3 normalized = a.normalized;
					Vector3 a2 = Vector3.Cross(normalized, Vector3.up);
					int num13 = 10;
					int num14 = 0;
					while (num14 < 10)
					{
						float num15 = (float)(3.141592653589793 * (double)this.circlePoint / (double)num13);
						float num16 = (float)(3.141592653589793 - (double)this.circlePoint * 3.141592653589793) * 0.5f;
						for (int num17 = 0; num17 < num13; num17++)
						{
							float num18 = num15 * (float)num17;
							Vector3 vector8 = base.transform.position + vector - (a * (float)Math.Sin((double)(num18 + num16)) * (float)num14 * this.circleScale + a2 * (float)Math.Cos((double)(num18 + num16)) * (float)num14 * this.circleScale);
							if (this.CheckSample(vector8, this.vos))
							{
								return vector8 - base.transform.position;
							}
						}
						num14++;
						num13 += 2;
					}
					for (int num19 = 0; num19 < this.samples.Length; num19++)
					{
						Vector3 vector9 = base.transform.position + this.samples[num19].x * a2 + this.samples[num19].z * normalized + this.samples[num19].y * a;
						if (this.CheckSample(vector9, this.vos))
						{
							return vector9 - base.transform.position;
						}
					}
					return Vector3.zero;
				}
				return Vector3.zero;
			}
		}

		// Token: 0x060005D4 RID: 1492 RVA: 0x000386D8 File Offset: 0x000368D8
		public bool CheckSample(Vector3 sample, List<LocalAvoidance.VO> vos)
		{
			bool flag = false;
			for (int i = 0; i < vos.Count; i++)
			{
				if (vos[i].Contains(sample))
				{
					if (this.drawGizmos)
					{
						Debug.DrawRay(sample, Vector3.up, Color.red);
					}
					flag = true;
					break;
				}
			}
			if (this.drawGizmos && !flag)
			{
				Debug.DrawRay(sample, Vector3.up, Color.yellow);
			}
			return !flag;
		}

		// Token: 0x04000451 RID: 1105
		public const float Rad2Deg = 57.29578f;

		// Token: 0x04000452 RID: 1106
		private const int maxVOCounter = 50;

		// Token: 0x04000453 RID: 1107
		public float speed = 2f;

		// Token: 0x04000454 RID: 1108
		public float delta = 1f;

		// Token: 0x04000455 RID: 1109
		public float responability = 0.5f;

		// Token: 0x04000456 RID: 1110
		public LocalAvoidance.ResolutionType resType = LocalAvoidance.ResolutionType.Geometric;

		// Token: 0x04000457 RID: 1111
		private Vector3 velocity;

		// Token: 0x04000458 RID: 1112
		public float radius = 0.5f;

		// Token: 0x04000459 RID: 1113
		public float maxSpeedScale = 1.5f;

		// Token: 0x0400045A RID: 1114
		public Vector3[] samples;

		// Token: 0x0400045B RID: 1115
		public float sampleScale = 1f;

		// Token: 0x0400045C RID: 1116
		public float circleScale = 0.5f;

		// Token: 0x0400045D RID: 1117
		public float circlePoint = 0.5f;

		// Token: 0x0400045E RID: 1118
		public bool drawGizmos;

		// Token: 0x0400045F RID: 1119
		protected CharacterController controller;

		// Token: 0x04000460 RID: 1120
		protected LocalAvoidance[] agents;

		// Token: 0x04000461 RID: 1121
		private Vector3 preVelocity;

		// Token: 0x04000462 RID: 1122
		private List<LocalAvoidance.VO> vos = new List<LocalAvoidance.VO>();

		// Token: 0x02000093 RID: 147
		public enum ResolutionType
		{
			// Token: 0x04000464 RID: 1124
			Sampled,
			// Token: 0x04000465 RID: 1125
			Geometric
		}

		// Token: 0x02000094 RID: 148
		public struct VOLine
		{
			// Token: 0x060005D5 RID: 1493 RVA: 0x00038758 File Offset: 0x00036958
			public VOLine(LocalAvoidance.VO vo, Vector3 start, Vector3 end, bool inf, int id, bool wrongSide)
			{
				this.vo = vo;
				this.start = start;
				this.end = end;
				this.inf = inf;
				this.id = id;
				this.wrongSide = wrongSide;
			}

			// Token: 0x04000466 RID: 1126
			public LocalAvoidance.VO vo;

			// Token: 0x04000467 RID: 1127
			public Vector3 start;

			// Token: 0x04000468 RID: 1128
			public Vector3 end;

			// Token: 0x04000469 RID: 1129
			public bool inf;

			// Token: 0x0400046A RID: 1130
			public int id;

			// Token: 0x0400046B RID: 1131
			public bool wrongSide;
		}

		// Token: 0x02000095 RID: 149
		public struct VOIntersection
		{
			// Token: 0x060005D6 RID: 1494 RVA: 0x00038788 File Offset: 0x00036988
			public VOIntersection(LocalAvoidance.VO vo1, LocalAvoidance.VO vo2, float factor1, float factor2, bool inside = false)
			{
				this.vo1 = vo1;
				this.vo2 = vo2;
				this.factor1 = factor1;
				this.factor2 = factor2;
				this.inside = inside;
			}

			// Token: 0x0400046C RID: 1132
			public LocalAvoidance.VO vo1;

			// Token: 0x0400046D RID: 1133
			public LocalAvoidance.VO vo2;

			// Token: 0x0400046E RID: 1134
			public float factor1;

			// Token: 0x0400046F RID: 1135
			public float factor2;

			// Token: 0x04000470 RID: 1136
			public bool inside;
		}

		// Token: 0x02000096 RID: 150
		public class HalfPlane
		{
			// Token: 0x060005D8 RID: 1496 RVA: 0x000387B8 File Offset: 0x000369B8
			public bool Contains(Vector3 p)
			{
				p -= this.point;
				return Vector3.Dot(this.normal, p) >= 0f;
			}

			// Token: 0x060005D9 RID: 1497 RVA: 0x000387EC File Offset: 0x000369EC
			public Vector3 ClosestPoint(Vector3 p)
			{
				p -= this.point;
				Vector3 vector = Vector3.Cross(this.normal, Vector3.up);
				float d = Vector3.Dot(vector, p);
				return this.point + vector * d;
			}

			// Token: 0x060005DA RID: 1498 RVA: 0x00038834 File Offset: 0x00036A34
			public Vector3 ClosestPoint(Vector3 p, float minX, float maxX)
			{
				p -= this.point;
				Vector3 vector = Vector3.Cross(this.normal, Vector3.up);
				if (vector.x < 0f)
				{
					vector = -vector;
				}
				float num = Vector3.Dot(vector, p);
				float min = (minX - this.point.x) / vector.x;
				float max = (maxX - this.point.x) / vector.x;
				num = Mathf.Clamp(num, min, max);
				return this.point + vector * num;
			}

			// Token: 0x060005DB RID: 1499 RVA: 0x000388C8 File Offset: 0x00036AC8
			public Vector3 Intersection(LocalAvoidance.HalfPlane hp)
			{
				Vector3 dir = Vector3.Cross(this.normal, Vector3.up);
				Vector3 dir2 = Vector3.Cross(hp.normal, Vector3.up);
				return Polygon.IntersectionPointOptimized(this.point, dir, hp.point, dir2);
			}

			// Token: 0x060005DC RID: 1500 RVA: 0x0003890C File Offset: 0x00036B0C
			public void DrawBounds(float left, float right)
			{
				Vector3 a = Vector3.Cross(this.normal, Vector3.up);
				if (a.x < 0f)
				{
					a = -a;
				}
				float d = (left - this.point.x) / a.x;
				float d2 = (right - this.point.x) / a.x;
				Debug.DrawLine(this.point + a * d + Vector3.up * 0.1f, this.point + a * d2 + Vector3.up * 0.1f, Color.yellow);
			}

			// Token: 0x060005DD RID: 1501 RVA: 0x000389C4 File Offset: 0x00036BC4
			public void Draw()
			{
				Vector3 a = Vector3.Cross(this.normal, Vector3.up);
				Debug.DrawLine(this.point - a * 10f, this.point + a * 10f, Color.blue);
				Debug.DrawRay(this.point, this.normal, new Color(0.8f, 0.1f, 0.2f));
			}

			// Token: 0x04000471 RID: 1137
			public Vector3 point;

			// Token: 0x04000472 RID: 1138
			public Vector3 normal;
		}

		// Token: 0x02000097 RID: 151
		public enum IntersectionState
		{
			// Token: 0x04000474 RID: 1140
			Inside,
			// Token: 0x04000475 RID: 1141
			Outside,
			// Token: 0x04000476 RID: 1142
			Enter,
			// Token: 0x04000477 RID: 1143
			Exit
		}

		// Token: 0x02000098 RID: 152
		public struct IntersectionPair : IComparable<LocalAvoidance.IntersectionPair>
		{
			// Token: 0x060005DE RID: 1502 RVA: 0x00038A40 File Offset: 0x00036C40
			public IntersectionPair(float factor, bool inside)
			{
				this.factor = factor;
				this.state = ((!inside) ? LocalAvoidance.IntersectionState.Outside : LocalAvoidance.IntersectionState.Inside);
			}

			// Token: 0x060005DF RID: 1503 RVA: 0x00038A5C File Offset: 0x00036C5C
			public void SetState(LocalAvoidance.IntersectionState s)
			{
				this.state = s;
			}

			// Token: 0x060005E0 RID: 1504 RVA: 0x00038A68 File Offset: 0x00036C68
			public int CompareTo(LocalAvoidance.IntersectionPair o)
			{
				if (o.factor < this.factor)
				{
					return 1;
				}
				if (o.factor > this.factor)
				{
					return -1;
				}
				return 0;
			}

			// Token: 0x04000478 RID: 1144
			public float factor;

			// Token: 0x04000479 RID: 1145
			public LocalAvoidance.IntersectionState state;
		}

		// Token: 0x02000099 RID: 153
		public class VO
		{
			// Token: 0x060005E2 RID: 1506 RVA: 0x00038AC0 File Offset: 0x00036CC0
			public void AddInt(float factor, bool inside, int id)
			{
				switch (id)
				{
				case 1:
					this.ints1.Add(new LocalAvoidance.IntersectionPair(factor, inside));
					break;
				case 2:
					this.ints2.Add(new LocalAvoidance.IntersectionPair(factor, inside));
					break;
				case 3:
					this.ints3.Add(new LocalAvoidance.IntersectionPair(factor, inside));
					break;
				}
			}

			// Token: 0x060005E3 RID: 1507 RVA: 0x00038B30 File Offset: 0x00036D30
			public bool FinalInts(Vector3 target, Vector3 closeEdgeConstraint, bool drawGizmos, out Vector3 closest)
			{
				this.ints1.Sort();
				this.ints2.Sort();
				this.ints3.Sort();
				float num = (float)Math.Atan2((double)this.direction.z, (double)this.direction.x);
				Vector3 vector = Vector3.Cross(this.direction, Vector3.up);
				Vector3 b = vector * (float)Math.Tan((double)this.angle) * this.limit;
				Vector3 vector2 = this.origin + this.direction * this.limit + b;
				Vector3 vector3 = this.origin + this.direction * this.limit - b;
				Vector3 vector4 = vector2 + new Vector3((float)Math.Cos((double)(num + this.angle)), 0f, (float)Math.Sin((double)(num + this.angle))) * 100f;
				Vector3 vector5 = vector3 + new Vector3((float)Math.Cos((double)(num - this.angle)), 0f, (float)Math.Sin((double)(num - this.angle))) * 100f;
				bool flag = false;
				closest = Vector3.zero;
				int num2 = (Vector3.Dot(closeEdgeConstraint - this.origin, vector) <= 0f) ? 1 : 2;
				for (int i = 1; i <= 3; i++)
				{
					if (i != num2)
					{
						List<LocalAvoidance.IntersectionPair> list = (i != 1) ? ((i != 2) ? this.ints3 : this.ints2) : this.ints1;
						Vector3 vector6 = (i != 1 && i != 3) ? vector3 : vector2;
						Vector3 vector7 = (i != 1) ? ((i != 2) ? vector3 : vector5) : vector4;
						float num3 = AstarMath.NearestPointFactor(vector6, vector7, target);
						float num4 = float.PositiveInfinity;
						float num5 = float.NegativeInfinity;
						bool flag2 = false;
						for (int j = 0; j < list.Count - ((i != 3) ? 0 : 1); j++)
						{
							if (drawGizmos)
							{
								Debug.DrawRay(vector6 + (vector7 - vector6) * list[j].factor, Vector3.down, (list[j].state != LocalAvoidance.IntersectionState.Outside) ? Color.red : Color.green);
							}
							if (list[j].state == LocalAvoidance.IntersectionState.Outside && ((j == list.Count - 1 && (j == 0 || list[j - 1].state != LocalAvoidance.IntersectionState.Outside)) || (j < list.Count - 1 && list[j + 1].state == LocalAvoidance.IntersectionState.Outside)))
							{
								flag2 = true;
								float factor = list[j].factor;
								float num6 = (j != list.Count - 1) ? list[j + 1].factor : ((i != 3) ? float.PositiveInfinity : 1f);
								if (drawGizmos)
								{
									Debug.DrawLine(vector6 + (vector7 - vector6) * factor + Vector3.up, vector6 + (vector7 - vector6) * Mathf.Clamp01(num6) + Vector3.up, Color.green);
								}
								if (factor <= num3 && num6 >= num3)
								{
									num4 = num3;
									num5 = num3;
									break;
								}
								if (num6 < num3 && num6 > num5)
								{
									num5 = num6;
								}
								else if (factor > num3 && factor < num4)
								{
									num4 = factor;
								}
							}
						}
						if (flag2)
						{
							float d = (num4 != float.NegativeInfinity) ? ((num5 != float.PositiveInfinity) ? ((Mathf.Abs(num3 - num4) >= Mathf.Abs(num3 - num5)) ? num5 : num4) : num4) : num5;
							Vector3 vector8 = vector6 + (vector7 - vector6) * d;
							if (!flag || (vector8 - target).sqrMagnitude < (closest - target).sqrMagnitude)
							{
								closest = vector8;
							}
							if (drawGizmos)
							{
								Debug.DrawLine(target, closest, Color.yellow);
							}
							flag = true;
						}
					}
				}
				return flag;
			}

			// Token: 0x060005E4 RID: 1508 RVA: 0x00039008 File Offset: 0x00037208
			public bool Contains(Vector3 p)
			{
				return Vector3.Dot(this.nLeft, p - this.origin) > 0f && Vector3.Dot(this.nRight, p - this.origin) > 0f && Vector3.Dot(this.direction, p - this.origin) > this.limit;
			}

			// Token: 0x060005E5 RID: 1509 RVA: 0x0003907C File Offset: 0x0003727C
			public float ScoreContains(Vector3 p)
			{
				return 0f;
			}

			// Token: 0x060005E6 RID: 1510 RVA: 0x00039084 File Offset: 0x00037284
			public void Draw(Color c)
			{
				float num = (float)Math.Atan2((double)this.direction.z, (double)this.direction.x);
				Vector3 b = Vector3.Cross(this.direction, Vector3.up) * (float)Math.Tan((double)this.angle) * this.limit;
				Debug.DrawLine(this.origin + this.direction * this.limit + b, this.origin + this.direction * this.limit - b, c);
				Debug.DrawRay(this.origin + this.direction * this.limit + b, new Vector3((float)Math.Cos((double)(num + this.angle)), 0f, (float)Math.Sin((double)(num + this.angle))) * 10f, c);
				Debug.DrawRay(this.origin + this.direction * this.limit - b, new Vector3((float)Math.Cos((double)(num - this.angle)), 0f, (float)Math.Sin((double)(num - this.angle))) * 10f, c);
			}

			// Token: 0x060005E7 RID: 1511 RVA: 0x000391DC File Offset: 0x000373DC
			public static explicit operator LocalAvoidance.HalfPlane(LocalAvoidance.VO vo)
			{
				return new LocalAvoidance.HalfPlane
				{
					point = vo.origin + vo.direction * vo.limit,
					normal = -vo.direction
				};
			}

			// Token: 0x0400047A RID: 1146
			public Vector3 origin;

			// Token: 0x0400047B RID: 1147
			public Vector3 direction;

			// Token: 0x0400047C RID: 1148
			public float angle;

			// Token: 0x0400047D RID: 1149
			public float limit;

			// Token: 0x0400047E RID: 1150
			public Vector3 pLeft;

			// Token: 0x0400047F RID: 1151
			public Vector3 pRight;

			// Token: 0x04000480 RID: 1152
			public Vector3 nLeft;

			// Token: 0x04000481 RID: 1153
			public Vector3 nRight;

			// Token: 0x04000482 RID: 1154
			public List<LocalAvoidance.IntersectionPair> ints1 = new List<LocalAvoidance.IntersectionPair>();

			// Token: 0x04000483 RID: 1155
			public List<LocalAvoidance.IntersectionPair> ints2 = new List<LocalAvoidance.IntersectionPair>();

			// Token: 0x04000484 RID: 1156
			public List<LocalAvoidance.IntersectionPair> ints3 = new List<LocalAvoidance.IntersectionPair>();
		}
	}
}
