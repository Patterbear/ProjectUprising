using System;
using System.Collections.Generic;
using UnityEngine;

namespace EB.Rendering
{
	// Token: 0x02000667 RID: 1639
	public class EBTrailRendererManager : MonoBehaviour
	{
		// Token: 0x06002DA7 RID: 11687 RVA: 0x000BF6A8 File Offset: 0x000BD8A8
		public static void SetConfig(EBTrailRendererManager.Config config)
		{
			EBTrailRendererManager._config = config;
		}

		// Token: 0x1700077A RID: 1914
		// (get) Token: 0x06002DA8 RID: 11688 RVA: 0x000BF6B0 File Offset: 0x000BD8B0
		public static EBTrailRendererManager Instance
		{
			get
			{
				if (EBTrailRendererManager._this == null)
				{
					GameObject gameObject = GameObject.Find("TrailRendererManager");
					if (gameObject != null)
					{
						if (Application.isPlaying)
						{
							UnityEngine.Object.Destroy(gameObject);
						}
						else
						{
							UnityEngine.Object.DestroyImmediate(gameObject);
						}
					}
					EBTrailRendererManager._this = new GameObject("TrailRendererManager")
					{
						hideFlags = HideFlags.HideAndDontSave
					}.AddComponent<EBTrailRendererManager>();
					EBTrailRendererManager._this.Init();
				}
				return EBTrailRendererManager._this;
			}
		}

		// Token: 0x06002DA9 RID: 11689 RVA: 0x000BF72C File Offset: 0x000BD92C
		public EBTrailRenderer.eQUALITY GetQuality()
		{
			if (EBTrailRendererManager._config != null)
			{
				return EBTrailRendererManager._config.GetQualityHandler();
			}
			return EBTrailRenderer.eQUALITY.High;
		}

		// Token: 0x06002DAA RID: 11690 RVA: 0x000BF74C File Offset: 0x000BD94C
		public float GetMinimumDistanceThreshold()
		{
			if (EBTrailRendererManager._config != null)
			{
				return EBTrailRendererManager._config.GetMinimumDistanceThresholdHandler();
			}
			return 0.05f;
		}

		// Token: 0x06002DAB RID: 11691 RVA: 0x000BF770 File Offset: 0x000BD970
		public float GetSegmentLength()
		{
			if (EBTrailRendererManager._config != null)
			{
				return EBTrailRendererManager._config.GetSegmentLengthHandler();
			}
			return 0.1f;
		}

		// Token: 0x06002DAC RID: 11692 RVA: 0x000BF794 File Offset: 0x000BD994
		public void Init()
		{
			this.parent = new GameObject();
			this.parent.name = "TrailManagerPool";
			UnityEngine.Object.DontDestroyOnLoad(this.parent);
			this._TrailPool = new Dictionary<EBTrailRendererManager.eTRAIL_LENGTH, List<EBTrailRenderer>>();
			foreach (object obj in Enum.GetValues(typeof(EBTrailRendererManager.eTRAIL_LENGTH)))
			{
				EBTrailRendererManager.eTRAIL_LENGTH eTRAIL_LENGTH = (EBTrailRendererManager.eTRAIL_LENGTH)((int)obj);
				int num = this._Capacity[(int)eTRAIL_LENGTH];
				int maxVerts = this._VertSizeMap[(int)eTRAIL_LENGTH];
				this._TrailPool[eTRAIL_LENGTH] = new List<EBTrailRenderer>(num);
				for (int i = 0; i < num; i++)
				{
					this._TrailPool[eTRAIL_LENGTH].Add(new EBTrailRenderer(maxVerts, this.parent));
				}
			}
			this._ActiveTrails = new Dictionary<EBTrailRenderer, EBTrailRendererManager.eTRAIL_LENGTH>();
		}

		// Token: 0x06002DAD RID: 11693 RVA: 0x000BF89C File Offset: 0x000BDA9C
		public EBTrailRenderer GetTrailRenderer(EBTrailRendererManager.eTRAIL_LENGTH length)
		{
			int maxVerts = this._VertSizeMap[(int)length];
			EBTrailRenderer ebtrailRenderer;
			if (this._TrailPool != null && this._TrailPool[length].Count > 0)
			{
				ebtrailRenderer = this._TrailPool[length][0];
				this._TrailPool[length].RemoveAt(0);
			}
			else
			{
				ebtrailRenderer = new EBTrailRenderer(maxVerts, this.parent);
			}
			this._ActiveTrails.Add(ebtrailRenderer, length);
			return ebtrailRenderer;
		}

		// Token: 0x06002DAE RID: 11694 RVA: 0x000BF91C File Offset: 0x000BDB1C
		public void ReturnTrailRenderer(EBTrailRenderer renderer)
		{
			if (renderer != null && this._ActiveTrails != null && this._ActiveTrails.ContainsKey(renderer))
			{
				EBTrailRendererManager.eTRAIL_LENGTH eTRAIL_LENGTH = this._ActiveTrails[renderer];
				if (this._TrailPool[eTRAIL_LENGTH].Count < this._Capacity[(int)eTRAIL_LENGTH])
				{
					this._TrailPool[eTRAIL_LENGTH].Add(renderer);
				}
				else
				{
					renderer.DestroyTrail();
				}
				this._ActiveTrails.Remove(renderer);
			}
		}

		// Token: 0x04001D16 RID: 7446
		private static EBTrailRendererManager.Config _config;

		// Token: 0x04001D17 RID: 7447
		private static EBTrailRendererManager _this;

		// Token: 0x04001D18 RID: 7448
		private int[] _VertSizeMap = new int[]
		{
			500,
			750,
			1000
		};

		// Token: 0x04001D19 RID: 7449
		private int[] _Capacity = new int[]
		{
			1,
			2,
			1
		};

		// Token: 0x04001D1A RID: 7450
		private Dictionary<EBTrailRendererManager.eTRAIL_LENGTH, List<EBTrailRenderer>> _TrailPool;

		// Token: 0x04001D1B RID: 7451
		private Dictionary<EBTrailRenderer, EBTrailRendererManager.eTRAIL_LENGTH> _ActiveTrails;

		// Token: 0x04001D1C RID: 7452
		private GameObject parent;

		// Token: 0x02000668 RID: 1640
		public class Config
		{
			// Token: 0x04001D1D RID: 7453
			public EBTrailRendererManager.Config.GetQuality GetQualityHandler;

			// Token: 0x04001D1E RID: 7454
			public EBTrailRendererManager.Config.GetMinimumDistanceThreshold GetMinimumDistanceThresholdHandler;

			// Token: 0x04001D1F RID: 7455
			public EBTrailRendererManager.Config.GetSegmentLength GetSegmentLengthHandler;

			// Token: 0x02000943 RID: 2371
			// (Invoke) Token: 0x06003CDD RID: 15581
			public delegate EBTrailRenderer.eQUALITY GetQuality();

			// Token: 0x02000944 RID: 2372
			// (Invoke) Token: 0x06003CE1 RID: 15585
			public delegate float GetMinimumDistanceThreshold();

			// Token: 0x02000945 RID: 2373
			// (Invoke) Token: 0x06003CE5 RID: 15589
			public delegate float GetSegmentLength();
		}

		// Token: 0x02000669 RID: 1641
		public enum eTRAIL_LENGTH
		{
			// Token: 0x04001D21 RID: 7457
			Short,
			// Token: 0x04001D22 RID: 7458
			Medium,
			// Token: 0x04001D23 RID: 7459
			Long
		}
	}
}
