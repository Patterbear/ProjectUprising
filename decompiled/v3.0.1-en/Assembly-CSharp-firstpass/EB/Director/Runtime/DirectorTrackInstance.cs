using System;
using System.Collections.Generic;
using EB.Director.Serialization;
using UnityEngine;

namespace EB.Director.Runtime
{
	// Token: 0x020003C8 RID: 968
	public class DirectorTrackInstance : BlendableTrackInstance
	{
		// Token: 0x060017D0 RID: 6096 RVA: 0x000651B4 File Offset: 0x000633B4
		private CameraData GetCamera(int id)
		{
			Camera cam;
			if (this._cameraMap.TryGetValue(id, out cam))
			{
				return new CameraData(cam);
			}
			return new CameraData(this._camera);
		}

		// Token: 0x060017D1 RID: 6097 RVA: 0x000651E8 File Offset: 0x000633E8
		public override void Apply(float blend, KeyFrame from, KeyFrame to)
		{
			CameraData camera = this.GetCamera((int)from.ByteValue);
			CameraData camera2 = this.GetCamera((int)to.ByteValue);
			CameraData.Lerp(camera, camera2, blend).Apply(this._camera);
		}

		// Token: 0x060017D2 RID: 6098 RVA: 0x00065228 File Offset: 0x00063428
		public override void SaveState()
		{
			this._camera = new GameObject("director_camera for " + this._parent.name, new Type[]
			{
				typeof(Camera)
			}).GetComponent<Camera>();
			UnityEngine.Object.DontDestroyOnLoad(this._camera.gameObject);
			this._main = Camera.main;
			float aspect = (float)Screen.width / (float)Screen.height;
			if (!Application.isPlaying)
			{
				aspect = 1.3333334f;
			}
			if (this._main != null)
			{
				if (this._main.cullingMask != 0)
				{
					DirectorTrackInstance._mainCullingMask = this._main.cullingMask;
				}
				this._camera.cullingMask = DirectorTrackInstance._mainCullingMask;
				this._camera.depth = 0f;
				this._camera.clearFlags = this._main.clearFlags;
				this._camera.backgroundColor = this._main.backgroundColor;
				this._camera.layerCullDistances = this._main.layerCullDistances;
				this._camera.depthTextureMode = this._main.depthTextureMode;
				this._camera.renderingPath = this._main.renderingPath;
				this._main.enabled = false;
				this._main.tag = string.Empty;
				this._cameraMap[0] = this._main;
				Debug.Log("MainCamera:" + this._main.name, new object[0]);
			}
			else
			{
				Debug.LogWarning("NO MAIN CAMERA!", new object[0]);
			}
			this._camera.aspect = aspect;
			this._camera.tag = "MainCamera";
			foreach (GroupInstance groupInstance in this._parent.Instances)
			{
				if (groupInstance._group.type == GroupType.Camera)
				{
					GameObject target = groupInstance._target;
					if (target != null)
					{
						Camera component = target.GetComponent<Camera>();
						if (component != null)
						{
							this._cameraMap[groupInstance._group.id] = component;
							component.ResetProjectionMatrix();
							component.ResetWorldToCameraMatrix();
							component.ResetAspect();
							component.aspect = aspect;
						}
					}
				}
			}
			this._parent.DirectorCamera = this._camera.gameObject;
		}

		// Token: 0x060017D3 RID: 6099 RVA: 0x000654C0 File Offset: 0x000636C0
		public override void RestoreState()
		{
			if (this._camera != null)
			{
				UnityEngine.Object.DestroyImmediate(this._camera.gameObject);
			}
			if (this._main != null)
			{
				this._main.enabled = true;
				this._main.tag = "MainCamera";
				this._main.ResetAspect();
				this._main.ResetProjectionMatrix();
				this._main.ResetWorldToCameraMatrix();
			}
			this._parent.DirectorCamera = null;
		}

		// Token: 0x04000F6C RID: 3948
		private Camera _camera;

		// Token: 0x04000F6D RID: 3949
		private Camera _main;

		// Token: 0x04000F6E RID: 3950
		private Dictionary<int, Camera> _cameraMap = new Dictionary<int, Camera>();

		// Token: 0x04000F6F RID: 3951
		private static int _mainCullingMask;
	}
}
