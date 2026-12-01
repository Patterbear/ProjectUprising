using System;
using System.Collections.Generic;
using UnityEngine;

namespace EB.Rendering
{
	// Token: 0x02000674 RID: 1652
	[AddComponentMenu("EBG/Light Probes/Light Probe Generator")]
	public class EBLightProbeGenerator : MonoBehaviour
	{
		// Token: 0x06002DD1 RID: 11729 RVA: 0x000C17F8 File Offset: 0x000BF9F8
		public void ClearProbes()
		{
			LightProbeGroup component = base.GetComponent<LightProbeGroup>();
			if (component == null)
			{
				Debug.LogError("LightProbeGenerator: Must have LightProbeGroup attached!", new object[0]);
				return;
			}
			component.probePositions = null;
		}

		// Token: 0x06002DD2 RID: 11730 RVA: 0x000C1830 File Offset: 0x000BFA30
		public void GenProbes()
		{
			this.ClearProbes();
			LightProbeGroup component = base.GetComponent<LightProbeGroup>();
			if (component == null)
			{
				Debug.LogError("LightProbeGenerator: Must have LightProbeGroup attached!", new object[0]);
				return;
			}
			List<Vector3> list = new List<Vector3>();
			foreach (EBLightProbeGenerator.LightProbeArea lightProbeArea in this.LightProbeVolumes)
			{
				if (this.PlacementAlgorithm == EBLightProbeGenerator.LightProbePlacementType.Grid)
				{
					list.AddRange(this.GetProbesForVolume_Grid(lightProbeArea.ProbeVolume, lightProbeArea.Subdivisions));
				}
				else
				{
					list.AddRange(this.GetProbesForVolume_Random(lightProbeArea.ProbeVolume, lightProbeArea.RandomCount));
				}
			}
			EBLightProbeGenerator.LightProbeCustomVolume[] array = UnityEngine.Object.FindObjectsOfType<EBLightProbeGenerator.LightProbeCustomVolume>();
			foreach (EBLightProbeGenerator.LightProbeCustomVolume lightProbeCustomVolume in array)
			{
				BoxCollider component2 = lightProbeCustomVolume.GetComponent<BoxCollider>();
				if (component2 != null)
				{
					float unitsPerLightProbe = lightProbeCustomVolume.UnitsPerLightProbe;
					float num = component2.size.x * lightProbeCustomVolume.transform.localScale.x;
					float num2 = component2.size.y * lightProbeCustomVolume.transform.localScale.y;
					float num3 = component2.size.z * lightProbeCustomVolume.transform.localScale.z;
					int num4 = (int)(num / unitsPerLightProbe);
					int num5 = (int)(num2 / unitsPerLightProbe);
					int num6 = (int)(num3 / unitsPerLightProbe);
					for (int k = 0; k <= num4; k++)
					{
						for (int l = 0; l <= num5; l++)
						{
							for (int m = 0; m <= num6; m++)
							{
								float x = ((float)k * num / (float)num4 - num * 0.5f) / lightProbeCustomVolume.transform.localScale.x;
								float y = ((float)l * num2 / (float)num5 - num2 * 0.5f) / lightProbeCustomVolume.transform.localScale.y;
								float z = ((float)m * num3 / (float)num6 - num3 * 0.5f) / lightProbeCustomVolume.transform.localScale.z;
								list.Add(lightProbeCustomVolume.transform.TransformPoint(new Vector3(x, y, z)));
							}
						}
					}
				}
			}
			component.probePositions = list.ToArray();
		}

		// Token: 0x06002DD3 RID: 11731 RVA: 0x000C1A9C File Offset: 0x000BFC9C
		public void SetVolumeAuto(float factor = 0.15f)
		{
			Bounds bounds = new Bounds(Vector3.zero, Vector3.zero);
			foreach (Renderer renderer in UnityEngine.Object.FindObjectsOfType(typeof(Renderer)))
			{
				bounds.Encapsulate(renderer.bounds);
			}
			foreach (MeshRenderer meshRenderer in UnityEngine.Object.FindObjectsOfType(typeof(MeshRenderer)))
			{
				bounds.Encapsulate(meshRenderer.bounds);
			}
			if (this.LightProbeVolumes.Length > 0)
			{
				this.LightProbeVolumes[0].ProbeVolume.extents = bounds.extents * 2f;
				this.LightProbeVolumes[0].ProbeVolume.center = bounds.center;
				this.LightProbeVolumes[0].Subdivisions = new Vector3((float)((int)(this.LightProbeVolumes[0].ProbeVolume.extents.x * factor)), 1f, (float)((int)(this.LightProbeVolumes[0].ProbeVolume.extents.z * factor)));
			}
		}

		// Token: 0x06002DD4 RID: 11732 RVA: 0x000C1BD8 File Offset: 0x000BFDD8
		private List<Vector3> GetProbesForVolume_Grid(Bounds ProbeVolume, Vector3 Subdivisions)
		{
			List<Vector3> list = new List<Vector3>();
			Vector3 vector = new Vector3(ProbeVolume.extents.x / Subdivisions.x, ProbeVolume.extents.y / Subdivisions.y, ProbeVolume.extents.z / Subdivisions.z);
			Debug.Log("ADDING PROBES", new object[0]);
			bool flag = true;
			int num = 0;
			while ((float)num <= Subdivisions.x)
			{
				this.low = flag;
				int num2 = 0;
				while ((float)num2 <= Subdivisions.y)
				{
					int num3 = 0;
					while ((float)num3 <= Subdivisions.z)
					{
						Vector3 position = ProbeVolume.center - ProbeVolume.extents / 2f + new Vector3(vector.x * (float)num, vector.y * (float)num2, vector.z * (float)num3);
						this.AddProbesIfAboveGround(position, list);
						num3++;
					}
					num2++;
				}
				flag = !flag;
				num++;
			}
			return list;
		}

		// Token: 0x06002DD5 RID: 11733 RVA: 0x000C1D00 File Offset: 0x000BFF00
		private void AddProbesIfAboveGround(Vector3 position, List<Vector3> probePositions)
		{
			RaycastHit raycastHit;
			if (Physics.Raycast(position, -Vector3.up, out raycastHit, 1000f))
			{
				if (raycastHit.collider.gameObject.layer == LayerMask.NameToLayer("ground"))
				{
					if (this.low)
					{
						probePositions.Add(raycastHit.point + new Vector3(0f, 0.5f, 0f));
					}
					else
					{
						probePositions.Add(raycastHit.point + new Vector3(0f, 2.5f, 0f));
					}
					this.low = !this.low;
					this.AddProbesIfAboveGround(raycastHit.point - new Vector3(0f, 0.1f, 0f), probePositions);
				}
				else
				{
					this.AddProbesIfAboveGround(raycastHit.point - new Vector3(0f, 0.1f, 0f), probePositions);
				}
			}
		}

		// Token: 0x06002DD6 RID: 11734 RVA: 0x000C1E08 File Offset: 0x000C0008
		private List<Vector3> GetProbesForVolume_Random(Bounds ProbeVolume, int Count)
		{
			List<Vector3> list = new List<Vector3>();
			for (int i = 0; i <= Count; i++)
			{
				Vector3 a = ProbeVolume.center + new Vector3(UnityEngine.Random.Range(-0.5f, 0.5f) * ProbeVolume.extents.x, UnityEngine.Random.Range(-0.5f, 0.5f) * ProbeVolume.extents.y, UnityEngine.Random.Range(-0.5f, 0.5f) * ProbeVolume.extents.z);
				list.Add(a - base.transform.position);
			}
			return list;
		}

		// Token: 0x06002DD7 RID: 11735 RVA: 0x000C1EB8 File Offset: 0x000C00B8
		private void OnDrawGizmosSelected()
		{
			if (this.LightProbeVolumes != null)
			{
				Gizmos.color = Color.red;
				foreach (EBLightProbeGenerator.LightProbeArea lightProbeArea in this.LightProbeVolumes)
				{
					Gizmos.DrawWireCube(lightProbeArea.ProbeVolume.center, lightProbeArea.ProbeVolume.extents);
				}
			}
		}

		// Token: 0x04001D5F RID: 7519
		public EBLightProbeGenerator.LightProbeArea[] LightProbeVolumes;

		// Token: 0x04001D60 RID: 7520
		public EBLightProbeGenerator.LightProbePlacementType PlacementAlgorithm;

		// Token: 0x04001D61 RID: 7521
		private bool low = true;

		// Token: 0x02000675 RID: 1653
		public class LightProbeCustomVolume : MonoBehaviour
		{
			// Token: 0x04001D62 RID: 7522
			public float UnitsPerLightProbe = 4f;
		}

		// Token: 0x02000676 RID: 1654
		[Serializable]
		public class LightProbeArea
		{
			// Token: 0x04001D63 RID: 7523
			public Bounds ProbeVolume;

			// Token: 0x04001D64 RID: 7524
			public Vector3 Subdivisions = Vector3.one * 5f;

			// Token: 0x04001D65 RID: 7525
			public int RandomCount;
		}

		// Token: 0x02000677 RID: 1655
		public enum LightProbePlacementType
		{
			// Token: 0x04001D67 RID: 7527
			Grid,
			// Token: 0x04001D68 RID: 7528
			Random
		}
	}
}
