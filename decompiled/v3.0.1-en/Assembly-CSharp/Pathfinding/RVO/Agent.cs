using System;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

namespace Pathfinding.RVO
{
	// Token: 0x02000034 RID: 52
	public class Agent : IAgent
	{
		// Token: 0x0600028F RID: 655 RVA: 0x0001283C File Offset: 0x00010A3C
		public Agent(Vector3 pos)
		{
			this.MaxSpeed = 2f;
			this.NeighbourDist = 15f;
			this.AgentTimeHorizon = 2f;
			this.ObstacleTimeHorizon = 2f;
			this.Height = 5f;
			LayerMask layerMask = -1;
			this.AgentsToCollideWith = layerMask;
			this.AgentCollisionType = layerMask;
			float num = 5f;
			this.Radius = num;
			this.RadiusAgainstObstacles = num;
			this.MaxNeighbours = 10;
			this.Locked = false;
			this.position = pos;
			this.Position = this.position;
			this.prevSmoothPos = this.position;
			this.smoothPos = this.position;
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x06000291 RID: 657 RVA: 0x00012950 File Offset: 0x00010B50
		// (set) Token: 0x06000292 RID: 658 RVA: 0x00012958 File Offset: 0x00010B58
		public Vector3 Position { get; set; }

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x06000293 RID: 659 RVA: 0x00012964 File Offset: 0x00010B64
		public Vector3 InterpolatedPosition
		{
			get
			{
				return this.smoothPos;
			}
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x06000294 RID: 660 RVA: 0x0001296C File Offset: 0x00010B6C
		// (set) Token: 0x06000295 RID: 661 RVA: 0x00012974 File Offset: 0x00010B74
		public Vector3 DesiredVelocity { get; set; }

		// Token: 0x06000296 RID: 662 RVA: 0x00012980 File Offset: 0x00010B80
		public void Teleport(Vector3 pos, bool doResetVelocity = true)
		{
			this.Position = pos;
			this.smoothPos = pos;
			this.prevSmoothPos = pos;
			this.position = pos;
			if (doResetVelocity)
			{
				this.DesiredVelocity = (this.desiredVelocity = (this.newVelocity = new Vector3(0f, 0f, 0f)));
			}
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x06000297 RID: 663 RVA: 0x000129DC File Offset: 0x00010BDC
		// (set) Token: 0x06000298 RID: 664 RVA: 0x000129E4 File Offset: 0x00010BE4
		public bool Locked { get; set; }

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x06000299 RID: 665 RVA: 0x000129F0 File Offset: 0x00010BF0
		// (set) Token: 0x0600029A RID: 666 RVA: 0x000129F8 File Offset: 0x00010BF8
		public float Radius { get; set; }

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x0600029B RID: 667 RVA: 0x00012A04 File Offset: 0x00010C04
		// (set) Token: 0x0600029C RID: 668 RVA: 0x00012A0C File Offset: 0x00010C0C
		public float Height { get; set; }

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x0600029D RID: 669 RVA: 0x00012A18 File Offset: 0x00010C18
		// (set) Token: 0x0600029E RID: 670 RVA: 0x00012A20 File Offset: 0x00010C20
		public float MaxSpeed { get; set; }

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x0600029F RID: 671 RVA: 0x00012A2C File Offset: 0x00010C2C
		// (set) Token: 0x060002A0 RID: 672 RVA: 0x00012A34 File Offset: 0x00010C34
		public float NeighbourDist { get; set; }

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x060002A1 RID: 673 RVA: 0x00012A40 File Offset: 0x00010C40
		// (set) Token: 0x060002A2 RID: 674 RVA: 0x00012A48 File Offset: 0x00010C48
		public float AgentTimeHorizon { get; set; }

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x060002A3 RID: 675 RVA: 0x00012A54 File Offset: 0x00010C54
		// (set) Token: 0x060002A4 RID: 676 RVA: 0x00012A5C File Offset: 0x00010C5C
		public float ObstacleTimeHorizon { get; set; }

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x060002A5 RID: 677 RVA: 0x00012A68 File Offset: 0x00010C68
		// (set) Token: 0x060002A6 RID: 678 RVA: 0x00012A70 File Offset: 0x00010C70
		public LayerMask AgentsToCollideWith { get; set; }

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x060002A7 RID: 679 RVA: 0x00012A7C File Offset: 0x00010C7C
		// (set) Token: 0x060002A8 RID: 680 RVA: 0x00012A84 File Offset: 0x00010C84
		public LayerMask AgentCollisionType { get; set; }

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x060002A9 RID: 681 RVA: 0x00012A90 File Offset: 0x00010C90
		// (set) Token: 0x060002AA RID: 682 RVA: 0x00012A98 File Offset: 0x00010C98
		public float RadiusAgainstObstacles { get; set; }

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x060002AB RID: 683 RVA: 0x00012AA4 File Offset: 0x00010CA4
		// (set) Token: 0x060002AC RID: 684 RVA: 0x00012AAC File Offset: 0x00010CAC
		public Vector3 Velocity { get; set; }

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x060002AD RID: 685 RVA: 0x00012AB8 File Offset: 0x00010CB8
		public Vector3 NewVelocity
		{
			get
			{
				return this.newVelocity;
			}
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x060002AE RID: 686 RVA: 0x00012AC0 File Offset: 0x00010CC0
		// (set) Token: 0x060002AF RID: 687 RVA: 0x00012AC8 File Offset: 0x00010CC8
		public bool DebugDraw { get; set; }

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x060002B0 RID: 688 RVA: 0x00012AD4 File Offset: 0x00010CD4
		// (set) Token: 0x060002B1 RID: 689 RVA: 0x00012ADC File Offset: 0x00010CDC
		public int MaxNeighbours { get; set; }

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x060002B2 RID: 690 RVA: 0x00012AE8 File Offset: 0x00010CE8
		public List<ObstacleVertex> NeighbourObstacles
		{
			get
			{
				return this.obstaclesBuffered;
			}
		}

		// Token: 0x060002B3 RID: 691 RVA: 0x00012AF0 File Offset: 0x00010CF0
		public void BufferSwitch()
		{
			this.radius = this.Radius;
			this.height = this.Height;
			this.maxSpeed = this.MaxSpeed;
			this.neighbourDist = this.NeighbourDist;
			this.agentTimeHorizon = this.AgentTimeHorizon;
			this.obstacleTimeHorizon = this.ObstacleTimeHorizon;
			this.agentsToCollideWith = this.AgentsToCollideWith;
			this.agentCollisionType = this.AgentCollisionType;
			this.radiusAgainstObstacles = this.RadiusAgainstObstacles;
			this.maxNeighbours = this.MaxNeighbours;
			this.desiredVelocity = this.DesiredVelocity;
			this.locked = this.Locked;
			this.Velocity = this.velocity;
			List<ObstacleVertex> list = this.obstaclesBuffered;
			this.obstaclesBuffered = this.obstacles;
			this.obstacles = list;
		}

		// Token: 0x060002B4 RID: 692 RVA: 0x00012BB4 File Offset: 0x00010DB4
		public void Update()
		{
			this.velocity = this.newVelocity;
			this.prevSmoothPos = this.smoothPos;
			this.position = this.Position;
			this.position += Agent.SlideAlongEdges(this, this.velocity * this.simulator.DeltaTime);
			this.Position = this.position;
		}

		// Token: 0x060002B5 RID: 693 RVA: 0x00012C20 File Offset: 0x00010E20
		public void Interpolate(float t)
		{
			if (t == 1f)
			{
				this.smoothPos = this.position;
			}
			else
			{
				this.smoothPos = this.prevSmoothPos + (this.position - this.prevSmoothPos) * t;
			}
		}

		// Token: 0x060002B6 RID: 694 RVA: 0x00012C74 File Offset: 0x00010E74
		public void CalculateNeighbours()
		{
			this.neighbours.Clear();
			this.neighbourDists.Clear();
			float num;
			if (this.MaxNeighbours > 0)
			{
				num = this.neighbourDist * this.neighbourDist;
				this.simulator.KDTree.GetAgentNeighbours(this, num);
				int i = 0;
				while (i < this.neighbours.Count)
				{
					if ((this.agentsToCollideWith & this.neighbours[i].agentCollisionType) == 0)
					{
						this.neighbours.RemoveAt(i);
						this.neighbourDists.RemoveAt(i);
					}
					else
					{
						i++;
					}
				}
			}
			this.obstacles.Clear();
			this.obstacleDists.Clear();
			num = this.obstacleTimeHorizon * this.maxSpeed + this.radiusAgainstObstacles;
			num *= num;
			this.simulator.GetStaticAndDynamicObstacleNeighbours(this, num);
		}

		// Token: 0x060002B7 RID: 695 RVA: 0x00012D60 File Offset: 0x00010F60
		public float det(Vector3 a, Vector3 b)
		{
			return a.x * b.z - a.z * b.x;
		}

		// Token: 0x060002B8 RID: 696 RVA: 0x00012D84 File Offset: 0x00010F84
		public float det(Vector2 a, Vector2 b)
		{
			return a.x * b.y - a.y * b.x;
		}

		// Token: 0x060002B9 RID: 697 RVA: 0x00012DA8 File Offset: 0x00010FA8
		public void CalculateVelocity()
		{
			this.orcaLines.Clear();
			if (this.locked)
			{
				this.newVelocity = new Vector3(0f, 0f, 0f);
				return;
			}
			Vector2 a = new Vector2(this.Velocity.x, this.Velocity.z);
			for (int i = 0; i < this.obstacles.Count; i++)
			{
				float num = 1f / this.obstacleTimeHorizon;
				ObstacleVertex obstacleVertex = this.obstacles[i];
				ObstacleVertex obstacleVertex2 = obstacleVertex.next;
				float num2 = this.radiusAgainstObstacles;
				float val = Math.Min(obstacleVertex.position.y, obstacleVertex2.position.y);
				float val2 = Math.Max(obstacleVertex.position.y + obstacleVertex.height, obstacleVertex2.position.y + obstacleVertex2.height);
				float num3 = Math.Max(val, this.position.y);
				float num4 = Math.Min(val2, this.position.y + this.height);
				if (num4 - num3 >= 0f)
				{
					Vector3 v = this.position - obstacleVertex.position;
					if (GameUtils.DotXZ(v, obstacleVertex.pushAwayDir) >= 0f)
					{
						Vector2 a2 = new Vector2(obstacleVertex.position.x - this.position.x, obstacleVertex.position.z - this.position.z);
						Vector2 a3 = new Vector2(obstacleVertex2.position.x - this.position.x, obstacleVertex2.position.z - this.position.z);
						Vector2 vector = new Vector2(obstacleVertex2.position.x - obstacleVertex.position.x, obstacleVertex2.position.z - obstacleVertex.position.z);
						bool flag = false;
						for (int j = 0; j < this.orcaLines.Count; j++)
						{
							if (this.det(num * a2 - this.orcaLines[j].point, this.orcaLines[j].dir) - num * num2 >= -1E-45f && this.det(num * a3 - this.orcaLines[j].point, this.orcaLines[j].dir) - num * num2 >= -1E-45f)
							{
								flag = true;
								break;
							}
						}
						if (!flag)
						{
							float sqrMagnitude = a2.sqrMagnitude;
							float sqrMagnitude2 = a3.sqrMagnitude;
							float num5 = num2 * num2;
							float num6 = Vector2.Dot(-a2, vector) / vector.sqrMagnitude;
							float sqrMagnitude3 = (-a2 - num6 * vector).sqrMagnitude;
							if (num6 < 0f && sqrMagnitude <= num5)
							{
								if (obstacleVertex.convex)
								{
									Line item;
									item.point = new Vector2(0f, 0f);
									Vector2 vector2 = new Vector2(-a2.y, a2.x);
									item.dir = vector2.normalized;
									this.orcaLines.Add(item);
								}
							}
							else if (num6 > 1f && sqrMagnitude2 <= num5)
							{
								if (obstacleVertex2.convex && this.det(a3, obstacleVertex2.dir) >= 0f)
								{
									Line item;
									item.point = new Vector2(0f, 0f);
									Vector2 vector3 = new Vector2(-a3.y, a3.x);
									item.dir = vector3.normalized;
									this.orcaLines.Add(item);
								}
							}
							else if (num6 >= 0f && num6 < 1f && sqrMagnitude3 <= num5)
							{
								Line item;
								item.point = new Vector2(0f, 0f);
								item.dir = -obstacleVertex.dir;
								this.orcaLines.Add(item);
							}
							else
							{
								Vector2 vector4;
								Vector2 vector5;
								if (num6 < 0f && sqrMagnitude3 <= num5)
								{
									if (!obstacleVertex.convex)
									{
										goto IL_AA8;
									}
									obstacleVertex2 = obstacleVertex;
									float num7 = (float)Math.Sqrt((double)(sqrMagnitude - num5));
									vector4 = new Vector2(a2.x * num7 - a2.y * num2, a2.x * num2 + a2.y * num7) / sqrMagnitude;
									vector5 = new Vector2(a2.x * num7 + a2.y * num2, -a2.x * num2 + a2.y * num7) / sqrMagnitude;
								}
								else if (num6 > 1f && sqrMagnitude3 <= num5)
								{
									if (!obstacleVertex.convex)
									{
										goto IL_AA8;
									}
									obstacleVertex = obstacleVertex2;
									float num8 = (float)Math.Sqrt((double)(sqrMagnitude2 - num5));
									vector4 = new Vector2(a3.x * num8 - a3.y * num2, a3.x * num2 + a3.y * num8) / sqrMagnitude2;
									vector5 = new Vector2(a3.x * num8 + a3.y * num2, -a3.x * num2 + a3.y * num8) / sqrMagnitude2;
								}
								else
								{
									if (obstacleVertex.convex)
									{
										float num9 = (float)Math.Sqrt((double)(sqrMagnitude - num5));
										vector4 = new Vector2(a2.x * num9 - a2.y * num2, a2.x * num2 + a2.y * num9) / sqrMagnitude;
									}
									else
									{
										vector4 = -obstacleVertex.dir;
									}
									if (obstacleVertex2.convex)
									{
										float num10 = (float)Math.Sqrt((double)(sqrMagnitude2 - num5));
										vector5 = new Vector2(a3.x * num10 + a3.y * num2, -a3.x * num2 + a3.y * num10) / sqrMagnitude2;
									}
									else
									{
										vector5 = obstacleVertex.dir;
									}
								}
								ObstacleVertex prev = obstacleVertex.prev;
								bool flag2 = false;
								bool flag3 = false;
								if (obstacleVertex.convex && this.det(vector4, -prev.dir) >= 0f)
								{
									vector4 = -prev.dir;
									flag2 = true;
								}
								if (obstacleVertex2.convex && this.det(vector5, obstacleVertex2.dir) <= 0f)
								{
									vector5 = obstacleVertex2.dir;
									flag3 = true;
								}
								Vector2 vector6 = num * new Vector2(obstacleVertex.position.x - this.position.x, obstacleVertex.position.z - this.position.z);
								Vector2 vector7 = num * new Vector2(obstacleVertex2.position.x - this.position.x, obstacleVertex2.position.z - this.position.z);
								Vector2 vector8 = vector7 - vector6;
								float num11 = ((obstacleVertex != obstacleVertex2) ? Vector2.Dot(a - vector6, vector8) : 0.5f) / vector8.sqrMagnitude;
								float num12 = Vector2.Dot(a - vector6, vector4);
								float num13 = Vector2.Dot(a - vector7, vector5);
								if ((num11 < 0f && num12 < 0f) || (obstacleVertex == obstacleVertex2 && num12 < 0f && num13 < 0f))
								{
									Vector2 normalized = (a - vector6).normalized;
									Line item;
									item.dir = new Vector2(normalized.y, -normalized.x);
									item.point = vector6 + num2 * num * normalized;
									this.orcaLines.Add(item);
								}
								else if (num11 > 1f && num13 < 0f)
								{
									Vector2 normalized2 = (a - vector7).normalized;
									Line item;
									item.dir = new Vector2(normalized2.y, -normalized2.x);
									item.point = vector7 + num2 * num * normalized2;
									this.orcaLines.Add(item);
								}
								else
								{
									float num14 = (num11 >= 0f && num11 <= 1f && obstacleVertex != obstacleVertex2) ? (a - (vector6 + num11 * vector8)).sqrMagnitude : float.PositiveInfinity;
									float num15 = (num12 >= 0f) ? (a - (vector6 + num12 * vector4)).sqrMagnitude : float.PositiveInfinity;
									float num16 = (num13 >= 0f) ? (a - (vector7 + num13 * vector5)).sqrMagnitude : float.PositiveInfinity;
									if (num14 <= num15 && num14 <= num16)
									{
										Line item;
										item.dir = -obstacleVertex.dir;
										item.point = vector6 + num2 * num * new Vector2(-item.dir.y, item.dir.x);
										this.orcaLines.Add(item);
									}
									else if (num15 <= num16)
									{
										if (!flag2)
										{
											Line item;
											item.dir = vector4;
											item.point = vector6 + num2 * num * new Vector2(-item.dir.y, item.dir.x);
											this.orcaLines.Add(item);
										}
									}
									else if (!flag3)
									{
										Line item;
										item.dir = -vector5;
										item.point = vector7 + num2 * num * new Vector2(-item.dir.y, item.dir.x);
										this.orcaLines.Add(item);
									}
								}
							}
						}
					}
				}
				IL_AA8:;
			}
			float num17 = 1f / this.agentTimeHorizon;
			int count = this.orcaLines.Count;
			for (int k = 0; k < this.neighbours.Count; k++)
			{
				Agent agent = this.neighbours[k];
				float num18 = Math.Min(this.position.y + this.height, agent.position.y + agent.height);
				float num19 = Math.Max(this.position.y, agent.position.y);
				if (num18 - num19 >= 0f)
				{
					Vector3 vector9 = agent.position - this.position;
					Vector3 vector10 = this.Velocity - agent.Velocity;
					Vector2 vector11 = new Vector2(vector9.x, vector9.z);
					Vector2 vector12 = new Vector2(vector10.x, vector10.z);
					float sqrMagnitude4 = vector11.sqrMagnitude;
					float num20 = this.radius + agent.radius;
					float num21 = num20 * num20;
					Line item2;
					Vector2 a5;
					if (sqrMagnitude4 > num21)
					{
						Vector2 vector13 = vector12 - num17 * vector11;
						float sqrMagnitude5 = vector13.sqrMagnitude;
						float num22 = Vector2.Dot(vector13, vector11);
						if (num22 < 0f && num22 * num22 > num21 * sqrMagnitude5)
						{
							float num23 = (float)Math.Sqrt((double)sqrMagnitude5);
							Vector2 a4 = vector13 / num23;
							item2.dir = new Vector2(a4.y, -a4.x);
							a5 = (num20 * num17 - num23) * a4;
						}
						else
						{
							float num24 = (float)Math.Sqrt((double)(sqrMagnitude4 - num21));
							if (this.det(vector11, vector13) > 0f)
							{
								item2.dir = new Vector2(vector11.x * num24 - vector11.y * num20, vector11.x * num20 + vector11.y * num24) / sqrMagnitude4;
							}
							else
							{
								item2.dir = -new Vector2(vector11.x * num24 + vector11.y * num20, -vector11.x * num20 + vector11.y * num24) / sqrMagnitude4;
							}
							float d = Vector2.Dot(vector12, item2.dir);
							a5 = d * item2.dir - vector12;
						}
					}
					else
					{
						float num25 = 1f / this.simulator.DeltaTime;
						Vector2 a6 = vector12 - num25 * vector11;
						float magnitude = a6.magnitude;
						Vector2 a7 = a6 / magnitude;
						item2.dir = new Vector2(a7.y, -a7.x);
						a5 = (num20 * num25 - magnitude) * a7;
					}
					if (agent.locked)
					{
						item2.point = a + 1f * a5;
					}
					item2.point = a + 0.5f * a5;
					this.orcaLines.Add(item2);
				}
			}
			Vector2 zero = Vector2.zero;
			int num26 = this.LinearProgram2(this.orcaLines, this.maxSpeed, new Vector2(this.desiredVelocity.x, this.desiredVelocity.z), false, ref zero);
			if (num26 < this.orcaLines.Count)
			{
				this.LinearProgram3(this.orcaLines, count, num26, this.maxSpeed, ref zero);
			}
			this.newVelocity = new Vector3(zero.x, 0f, zero.y);
			this.newVelocity = Vector3.ClampMagnitude(this.newVelocity, this.maxSpeed);
		}

		// Token: 0x060002BA RID: 698 RVA: 0x00013C3C File Offset: 0x00011E3C
		private float Sqr(float v)
		{
			return v * v;
		}

		// Token: 0x060002BB RID: 699 RVA: 0x00013C44 File Offset: 0x00011E44
		public float InsertAgentNeighbour(Agent agent, float rangeSq)
		{
			if (this == agent)
			{
				return rangeSq;
			}
			float num = this.Sqr(agent.position.x - this.position.x) + this.Sqr(agent.position.z - this.position.z);
			if (num < rangeSq)
			{
				if (this.neighbours.Count < this.maxNeighbours)
				{
					this.neighbours.Add(agent);
					this.neighbourDists.Add(num);
				}
				int num2 = this.neighbours.Count - 1;
				while (num2 != 0 && num < this.neighbourDists[num2 - 1])
				{
					this.neighbours[num2] = this.neighbours[num2 - 1];
					this.neighbourDists[num2] = this.neighbourDists[num2 - 1];
					num2--;
				}
				this.neighbours[num2] = agent;
				this.neighbourDists[num2] = num;
				if (this.neighbours.Count == this.maxNeighbours)
				{
					rangeSq = this.neighbourDists[this.neighbourDists.Count - 1];
				}
			}
			return rangeSq;
		}

		// Token: 0x060002BC RID: 700 RVA: 0x00013D7C File Offset: 0x00011F7C
		private static float DistSqPointLineSegment(Vector3 a, Vector3 b, Vector3 c)
		{
			return Agent.DistSqPointLineSegment(new Vector2(a.x, a.z), new Vector2(b.x, b.z), new Vector2(c.x, c.z));
		}

		// Token: 0x060002BD RID: 701 RVA: 0x00013DC8 File Offset: 0x00011FC8
		private static float DistSqPointLineSegment(Vector2 a, Vector2 b, Vector2 c)
		{
			float num = Vector2.Dot(c - a, b - a) / (b - a).sqrMagnitude;
			if (num < 0f)
			{
				return (c - a).sqrMagnitude;
			}
			if (num > 1f)
			{
				return (c - b).sqrMagnitude;
			}
			return (c - (a + num * (b - a))).sqrMagnitude;
		}

		// Token: 0x060002BE RID: 702 RVA: 0x00013E54 File Offset: 0x00012054
		public void InsertObstacleNeighbour(ObstacleVertex ob1, float rangeSq)
		{
			ObstacleVertex next = ob1.next;
			float num = AstarMath.DistancePointSegmentStrict(ob1.position, next.position, this.Position);
			if (num < rangeSq)
			{
				this.obstacles.Add(ob1);
				this.obstacleDists.Add(num);
				int num2 = this.obstacles.Count - 1;
				while (num2 != 0 && num < this.obstacleDists[num2 - 1])
				{
					this.obstacles[num2] = this.obstacles[num2 - 1];
					this.obstacleDists[num2] = this.obstacleDists[num2 - 1];
					num2--;
				}
				this.obstacles[num2] = ob1;
				this.obstacleDists[num2] = num;
			}
		}

		// Token: 0x060002BF RID: 703 RVA: 0x00013F20 File Offset: 0x00012120
		private bool LinearProgram1(List<Line> lines, int lineNo, float radius, Vector2 optVelocity, bool directionOpt, ref Vector2 result)
		{
			float num = Vector2.Dot(lines[lineNo].point, lines[lineNo].dir);
			float num2 = num * num + radius * radius - lines[lineNo].point.sqrMagnitude;
			if (num2 < 0f)
			{
				return false;
			}
			float num3 = (float)Math.Sqrt((double)num2);
			float num4 = -num - num3;
			float num5 = -num + num3;
			for (int i = 0; i < lineNo; i++)
			{
				float num6 = this.det(lines[lineNo].dir, lines[i].dir);
				float num7 = this.det(lines[i].dir, lines[lineNo].point - lines[i].point);
				if (Math.Abs(num6) <= 1E-45f)
				{
					if (num7 < 0f)
					{
						return false;
					}
				}
				else
				{
					float val = num7 / num6;
					if (num6 >= 0f)
					{
						num5 = Math.Min(num5, val);
					}
					else
					{
						num4 = Math.Max(num4, val);
					}
					if (num4 > num5)
					{
						return false;
					}
				}
			}
			if (directionOpt)
			{
				if (Vector2.Dot(optVelocity, lines[lineNo].dir) > 0f)
				{
					result = lines[lineNo].point + num5 * lines[lineNo].dir;
				}
				else
				{
					result = lines[lineNo].point + num4 * lines[lineNo].dir;
				}
			}
			else
			{
				float num8 = Vector2.Dot(lines[lineNo].dir, optVelocity - lines[lineNo].point);
				if (num8 < num4)
				{
					result = lines[lineNo].point + num4 * lines[lineNo].dir;
				}
				else if (num8 > num5)
				{
					result = lines[lineNo].point + num5 * lines[lineNo].dir;
				}
				else
				{
					result = lines[lineNo].point + num8 * lines[lineNo].dir;
				}
			}
			return true;
		}

		// Token: 0x060002C0 RID: 704 RVA: 0x000141E4 File Offset: 0x000123E4
		private int LinearProgram2(List<Line> lines, float radius, Vector2 optVelocity, bool directionOpt, ref Vector2 result)
		{
			if (directionOpt)
			{
				result = optVelocity * radius;
			}
			else if (optVelocity.sqrMagnitude > radius * radius)
			{
				result = optVelocity.normalized * radius;
			}
			else
			{
				result = optVelocity;
			}
			for (int i = 0; i < lines.Count; i++)
			{
				if (this.det(lines[i].dir, lines[i].point - result) > 0f)
				{
					Vector2 vector = result;
					if (!this.LinearProgram1(lines, i, radius, optVelocity, directionOpt, ref result))
					{
						result = vector;
						return i;
					}
				}
			}
			return lines.Count;
		}

		// Token: 0x060002C1 RID: 705 RVA: 0x000142B8 File Offset: 0x000124B8
		private void LinearProgram3(List<Line> lines, int numObstLines, int beginLine, float radius, ref Vector2 result)
		{
			float num = 0f;
			for (int i = beginLine; i < lines.Count; i++)
			{
				if (this.det(lines[i].dir, lines[i].point - result) > num)
				{
					this.projLines.Clear();
					for (int j = 0; j < numObstLines; j++)
					{
						this.projLines.Add(lines[j]);
					}
					int k = numObstLines;
					while (k < i)
					{
						float num2 = this.det(lines[i].dir, lines[k].dir);
						Line item;
						if (Math.Abs(num2) > 1E-45f)
						{
							item.point = lines[i].point + this.det(lines[k].dir, lines[i].point - lines[k].point) / num2 * lines[i].dir;
							goto IL_192;
						}
						if (Vector2.Dot(lines[i].dir, lines[k].dir) <= 0f)
						{
							item.point = 0.5f * (lines[i].point + lines[k].point);
							goto IL_192;
						}
						IL_1D4:
						k++;
						continue;
						IL_192:
						item.dir = (lines[k].dir - lines[i].dir).normalized;
						this.projLines.Add(item);
						goto IL_1D4;
					}
					Vector2 vector = result;
					if (this.LinearProgram2(this.projLines, radius, new Vector2(-lines[i].dir.y, lines[i].dir.x), true, ref result) < this.projLines.Count)
					{
						result = vector;
					}
					num = this.det(lines[i].dir, lines[i].point - result);
				}
			}
		}

		// Token: 0x060002C2 RID: 706 RVA: 0x0001454C File Offset: 0x0001274C
		private static Vector3 SlideAlongEdges(Agent agent, Vector3 velocityToSlide)
		{
			Vector3 vector = agent.position;
			Vector3 zero = Vector3.zero;
			Vector3 zero2 = Vector3.zero;
			int num = 0;
			while (num < 5 && Agent.FindNearestEdgeCollision(vector, vector + velocityToSlide, agent, ref zero, ref zero2))
			{
				velocityToSlide = vector + velocityToSlide - zero;
				vector = zero;
				zero2.Normalize();
				float num2 = Vector3.Dot(velocityToSlide, zero2);
				float d = (num2 <= 0f) ? (num2 - 0.02f) : (num2 + 0.02f);
				velocityToSlide -= zero2 * d;
				num++;
			}
			return vector + velocityToSlide - agent.position;
		}

		// Token: 0x060002C3 RID: 707 RVA: 0x00014600 File Offset: 0x00012800
		private static bool FindNearestEdgeCollision(Vector3 from, Vector3 to, Agent agent, ref Vector3 nearestCollisionPoint, ref Vector3 nearestCollisionNormal)
		{
			float num = float.MaxValue;
			bool result = false;
			for (int i = 0; i < agent.obstacles.Count; i++)
			{
				ObstacleVertex obstacleVertex = agent.obstacles[i];
				ObstacleVertex next = obstacleVertex.next;
				float val = Math.Min(obstacleVertex.position.y, next.position.y);
				float val2 = Math.Max(obstacleVertex.position.y + obstacleVertex.height, next.position.y + next.height);
				float num2 = Math.Max(val, from.y);
				float num3 = Math.Min(val2, from.y + agent.height);
				if (num3 - num2 >= 0f)
				{
					if (GameUtils.DotXZ(from - obstacleVertex.position, obstacleVertex.pushAwayDir) >= 0f && GameUtils.DotXZ(to - from, obstacleVertex.pushAwayDir) < 0f)
					{
						bool flag = false;
						Vector3 vector = Polygon.SegmentIntersectionPoint(from, to, obstacleVertex.position, next.position, out flag);
						float distSqXZ = GameUtils.GetDistSqXZ(from, vector);
						if (flag && distSqXZ < num)
						{
							nearestCollisionPoint = vector;
							num = distSqXZ;
							nearestCollisionNormal = obstacleVertex.pushAwayDir;
							result = true;
						}
					}
				}
			}
			return result;
		}

		// Token: 0x040001BA RID: 442
		private Vector3 smoothPos;

		// Token: 0x040001BB RID: 443
		public float radius;

		// Token: 0x040001BC RID: 444
		public float height;

		// Token: 0x040001BD RID: 445
		public float maxSpeed;

		// Token: 0x040001BE RID: 446
		public float neighbourDist;

		// Token: 0x040001BF RID: 447
		public float agentTimeHorizon;

		// Token: 0x040001C0 RID: 448
		public float obstacleTimeHorizon;

		// Token: 0x040001C1 RID: 449
		public float radiusAgainstObstacles;

		// Token: 0x040001C2 RID: 450
		public float weight;

		// Token: 0x040001C3 RID: 451
		public LayerMask agentsToCollideWith;

		// Token: 0x040001C4 RID: 452
		public LayerMask agentCollisionType;

		// Token: 0x040001C5 RID: 453
		public bool locked;

		// Token: 0x040001C6 RID: 454
		public int maxNeighbours;

		// Token: 0x040001C7 RID: 455
		public Vector3 position;

		// Token: 0x040001C8 RID: 456
		public Vector3 desiredVelocity;

		// Token: 0x040001C9 RID: 457
		public Vector3 prevSmoothPos;

		// Token: 0x040001CA RID: 458
		private Vector3 velocity;

		// Token: 0x040001CB RID: 459
		private Vector3 newVelocity;

		// Token: 0x040001CC RID: 460
		public Simulator simulator;

		// Token: 0x040001CD RID: 461
		private List<Agent> neighbours = new List<Agent>();

		// Token: 0x040001CE RID: 462
		private List<float> neighbourDists = new List<float>();

		// Token: 0x040001CF RID: 463
		private List<ObstacleVertex> obstaclesBuffered = new List<ObstacleVertex>();

		// Token: 0x040001D0 RID: 464
		private List<ObstacleVertex> obstacles = new List<ObstacleVertex>();

		// Token: 0x040001D1 RID: 465
		private List<float> obstacleDists = new List<float>();

		// Token: 0x040001D2 RID: 466
		private List<Line> orcaLines = new List<Line>();

		// Token: 0x040001D3 RID: 467
		private List<Line> projLines = new List<Line>();

		// Token: 0x040001D4 RID: 468
		public static Stopwatch watch1 = new Stopwatch();

		// Token: 0x040001D5 RID: 469
		public static Stopwatch watch2 = new Stopwatch();
	}
}
