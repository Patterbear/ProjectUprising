using System;
using System.Collections.Generic;
using UnityEngine;

namespace EB.Rendering
{
	// Token: 0x020002DC RID: 732
	[ExecuteInEditMode]
	public class MeshRendererManager : MonoBehaviour
	{
		// Token: 0x06001123 RID: 4387 RVA: 0x00047FAC File Offset: 0x000461AC
		public static void SetConfig(MeshRendererManager.Config config)
		{
			MeshRendererManager._config = config;
		}

		// Token: 0x170001D5 RID: 469
		// (get) Token: 0x06001124 RID: 4388 RVA: 0x00047FB4 File Offset: 0x000461B4
		public static MeshRendererManager Instance
		{
			get
			{
				if (MeshRendererManager._this == null)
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
					MeshRendererManager._this = new GameObject("TrailRendererManager")
					{
						hideFlags = HideFlags.DontSave
					}.AddComponent<MeshRendererManager>();
					MeshRendererManager._this.Init();
				}
				return MeshRendererManager._this;
			}
		}

		// Token: 0x06001125 RID: 4389 RVA: 0x00048030 File Offset: 0x00046230
		public TrailRenderer.eTRAIL_QUALITY GetQuality()
		{
			if (MeshRendererManager._config != null)
			{
				return MeshRendererManager._config.GetQualityHandler();
			}
			return TrailRenderer.eTRAIL_QUALITY.High;
		}

		// Token: 0x06001126 RID: 4390 RVA: 0x00048050 File Offset: 0x00046250
		public float GetMinimumDistanceThreshold()
		{
			if (MeshRendererManager._config != null)
			{
				return MeshRendererManager._config.GetMinimumDistanceThresholdHandler();
			}
			return 0.01f;
		}

		// Token: 0x06001127 RID: 4391 RVA: 0x00048074 File Offset: 0x00046274
		public float GetTrailSegmentLength()
		{
			if (MeshRendererManager._config != null)
			{
				return MeshRendererManager._config.GetSegmentLengthHandler();
			}
			return 0.02f;
		}

		// Token: 0x06001128 RID: 4392 RVA: 0x00048098 File Offset: 0x00046298
		public void Init()
		{
			this.TrailParent = new GameObject();
			this.TrailParent.name = "TrailManagerPool";
			UnityEngine.Object.DontDestroyOnLoad(this.TrailParent);
			this.BeamParent = new GameObject();
			this.BeamParent.name = "BeamManagerPool";
			UnityEngine.Object.DontDestroyOnLoad(this.BeamParent);
			this._TrailPool = new Dictionary<MeshRendererManager.eTRAIL_LENGTH, List<TrailRenderer>>();
			foreach (object obj in Enum.GetValues(typeof(MeshRendererManager.eTRAIL_LENGTH)))
			{
				MeshRendererManager.eTRAIL_LENGTH eTRAIL_LENGTH = (MeshRendererManager.eTRAIL_LENGTH)((int)obj);
				int num = this._TrailCapacity[(int)eTRAIL_LENGTH];
				int max_vert = this._TrailVertSizeMap[(int)eTRAIL_LENGTH];
				this._TrailPool[eTRAIL_LENGTH] = new List<TrailRenderer>(num);
				for (int i = 0; i < num; i++)
				{
					this._TrailPool[eTRAIL_LENGTH].Add(new TrailRenderer(max_vert, this.TrailParent));
				}
			}
			this._ActiveTrails = new Dictionary<TrailRenderer, MeshRendererManager.eTRAIL_LENGTH>();
		}

		// Token: 0x06001129 RID: 4393 RVA: 0x000481C8 File Offset: 0x000463C8
		public Camera GetPerformanceCamera()
		{
			if (!Application.isPlaying)
			{
				return null;
			}
			if (MeshRendererManager._config == null)
			{
				return null;
			}
			return MeshRendererManager._config.GetCameraHandler();
		}

		// Token: 0x0600112A RID: 4394 RVA: 0x000481F4 File Offset: 0x000463F4
		private void Update()
		{
			Camera performanceCamera = this.GetPerformanceCamera();
			if (this.TrailParent != null && performanceCamera != null)
			{
				this.TrailParent.transform.position = performanceCamera.transform.position + performanceCamera.transform.forward;
			}
		}

		// Token: 0x0600112B RID: 4395 RVA: 0x00048250 File Offset: 0x00046450
		public TrailRenderer GetTrailRenderer(MeshRendererManager.eTRAIL_LENGTH length)
		{
			int max_vert = this._TrailVertSizeMap[(int)length];
			TrailRenderer trailRenderer;
			if (this._TrailPool != null && this._TrailPool[length].Count > 0)
			{
				trailRenderer = this._TrailPool[length][0];
				this._TrailPool[length].RemoveAt(0);
			}
			else
			{
				trailRenderer = new TrailRenderer(max_vert, this.TrailParent);
			}
			this._ActiveTrails.Add(trailRenderer, length);
			return trailRenderer;
		}

		// Token: 0x0600112C RID: 4396 RVA: 0x000482D0 File Offset: 0x000464D0
		public void ReturnTrailRenderer(TrailRenderer renderer)
		{
			if (renderer != null && this._ActiveTrails != null && this._ActiveTrails.ContainsKey(renderer))
			{
				MeshRendererManager.eTRAIL_LENGTH eTRAIL_LENGTH = this._ActiveTrails[renderer];
				if (this._TrailPool[eTRAIL_LENGTH].Count < this._TrailCapacity[(int)eTRAIL_LENGTH])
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

		// Token: 0x04000C1E RID: 3102
		private static MeshRendererManager.Config _config;

		// Token: 0x04000C1F RID: 3103
		private static MeshRendererManager _this;

		// Token: 0x04000C20 RID: 3104
		private int[] _TrailVertSizeMap = new int[]
		{
			500,
			750,
			1000
		};

		// Token: 0x04000C21 RID: 3105
		private int[] _TrailCapacity = new int[]
		{
			2,
			2,
			2
		};

		// Token: 0x04000C22 RID: 3106
		private Dictionary<MeshRendererManager.eTRAIL_LENGTH, List<TrailRenderer>> _TrailPool;

		// Token: 0x04000C23 RID: 3107
		private Dictionary<TrailRenderer, MeshRendererManager.eTRAIL_LENGTH> _ActiveTrails;

		// Token: 0x04000C24 RID: 3108
		private GameObject TrailParent;

		// Token: 0x04000C25 RID: 3109
		private GameObject BeamParent;

		// Token: 0x020002DD RID: 733
		public class Config
		{
			// Token: 0x04000C26 RID: 3110
			public MeshRendererManager.Config.GetQuality GetQualityHandler;

			// Token: 0x04000C27 RID: 3111
			public MeshRendererManager.Config.GetMinimumDistanceThreshold GetMinimumDistanceThresholdHandler;

			// Token: 0x04000C28 RID: 3112
			public MeshRendererManager.Config.GetSegmentLength GetSegmentLengthHandler;

			// Token: 0x04000C29 RID: 3113
			public MeshRendererManager.Config.GetCurrentCamera GetCameraHandler;

			// Token: 0x02000915 RID: 2325
			// (Invoke) Token: 0x06003C25 RID: 15397
			public delegate TrailRenderer.eTRAIL_QUALITY GetQuality();

			// Token: 0x02000916 RID: 2326
			// (Invoke) Token: 0x06003C29 RID: 15401
			public delegate float GetMinimumDistanceThreshold();

			// Token: 0x02000917 RID: 2327
			// (Invoke) Token: 0x06003C2D RID: 15405
			public delegate float GetSegmentLength();

			// Token: 0x02000918 RID: 2328
			// (Invoke) Token: 0x06003C31 RID: 15409
			public delegate Camera GetCurrentCamera();
		}

		// Token: 0x020002DE RID: 734
		public enum eTRAIL_LENGTH
		{
			// Token: 0x04000C2B RID: 3115
			Short,
			// Token: 0x04000C2C RID: 3116
			Medium,
			// Token: 0x04000C2D RID: 3117
			Long
		}
	}
}
