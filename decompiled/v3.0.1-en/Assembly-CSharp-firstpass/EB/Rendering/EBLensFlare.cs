using System;
using System.Collections.Generic;
using UnityEngine;

namespace EB.Rendering
{
	// Token: 0x02000631 RID: 1585
	[ExecuteInEditMode]
	public class EBLensFlare : MonoBehaviour
	{
		// Token: 0x06002CB2 RID: 11442 RVA: 0x000B658C File Offset: 0x000B478C
		public static void SetConfig(EBLensFlare.Config config)
		{
			EBLensFlare.sConfig = config;
		}

		// Token: 0x06002CB3 RID: 11443 RVA: 0x000B6594 File Offset: 0x000B4794
		public EBLensFlare.eQUALITY GetQuality()
		{
			if (!Application.isPlaying)
			{
				return this._FlareQuality;
			}
			if (EBLensFlare.sConfig == null)
			{
				return EBLensFlare.eQUALITY.High;
			}
			return EBLensFlare.sConfig.GetQualityHandler();
		}

		// Token: 0x06002CB4 RID: 11444 RVA: 0x000B65D0 File Offset: 0x000B47D0
		private void Start()
		{
			this._FlareMaterial = new Material(Shader.Find("EBG/Misc/LensFlare"));
			this._lensFlareAlphaProperty = Shader.PropertyToID(this._lensFlareAlphaName);
			this._lensFlarePos1Property = Shader.PropertyToID(this._lensFlarePos1Name);
			this._lensFlarePos2Property = Shader.PropertyToID(this._lensFlarePos2Name);
			this._FlareMaterial.SetFloat(this._lensFlareAlphaProperty, 0f);
			this.Init();
		}

		// Token: 0x06002CB5 RID: 11445 RVA: 0x000B6644 File Offset: 0x000B4844
		private void SetupTargetPoint()
		{
			if (this._Camera == null)
			{
				Debug.LogWarning("A Camera cannot be found, this is needed for lens flares", new object[0]);
				return;
			}
			this._TargetPoint = Util.GetObjectExactMatch(this._Camera.gameObject, "TargetPoint");
			if (!this._TargetPoint)
			{
				this._TargetPoint = new GameObject("TargetPoint");
				this._TargetPoint.transform.parent = this._Camera.transform;
			}
			this._TargetPoint.transform.localPosition = this.OffsetFromCamera;
		}

		// Token: 0x06002CB6 RID: 11446 RVA: 0x000B66E0 File Offset: 0x000B48E0
		private void Init()
		{
			this._Inited = false;
			this.CleanUpEditorFlares();
			this._FlareQuality = this.GetQuality();
			this._Camera = this.GetCamera();
			this.DestroyFlare();
			if (this._FlareQuality == EBLensFlare.eQUALITY.Off || this._Camera == null)
			{
				return;
			}
			this.SetupTargetPoint();
			if (this._TargetPoint == null)
			{
				return;
			}
			this._CurrentFade = 1f;
			this._LensFlare = new GameObject("LensFlare", new Type[]
			{
				typeof(MeshFilter),
				typeof(MeshRenderer)
			});
			this._LensFlare.transform.localPosition = new Vector3(0f, 0f, 1f);
			this._FlareMeshFilter = this._LensFlare.GetComponent<MeshFilter>();
			if (base.GetComponent<Collider>() == null)
			{
				base.gameObject.AddComponent<BoxCollider>();
			}
			if (this.TextureFlare)
			{
				this._FlareMaterial.SetTexture("_MainTex", this.TextureFlare);
			}
			this._FlareRenderer = this._FlareMeshFilter.GetComponent<Renderer>();
			this._FlareRenderer.material = this._FlareMaterial;
			this._FlareMeshFilter.sharedMesh = this.MakeMesh();
			if (EBLensFlare.sConfig.CameraDidCutNotificationHandler != null)
			{
				EBLensFlare.sConfig.CameraDidCutNotificationHandler(new Action<Camera>(this.CameraDidCut), true);
			}
			this._Inited = true;
		}

		// Token: 0x06002CB7 RID: 11447 RVA: 0x000B6868 File Offset: 0x000B4A68
		public void CameraDidCut(Camera cam)
		{
			if (this._Camera == cam)
			{
				this._CameraDidCutCount = 2;
			}
		}

		// Token: 0x06002CB8 RID: 11448 RVA: 0x000B6884 File Offset: 0x000B4A84
		private Vector4 GetUVData(int index)
		{
			float x = 0f;
			float y = 0f;
			float z = 0f;
			float w = 0f;
			EBLensFlare.eIMAGE_LAYOUT imageLayout = this.ImageLayout;
			if (imageLayout != EBLensFlare.eIMAGE_LAYOUT.TwoLargeEightSmall)
			{
				Debug.LogError("EBLensFlare: Unknown layout type " + this.ImageLayout.ToString(), new object[0]);
			}
			else
			{
				if (index == 0 || index == 1)
				{
					x = 0.5f;
					y = 0.5f;
					w = 0.5f;
				}
				else
				{
					x = 0.25f;
					y = 0.25f;
				}
				if (index == 2 || index == 3 || index == 4 || index == 5)
				{
					w = 0.25f;
				}
				else if (index == 6 || index == 7 || index == 8 || index == 9)
				{
					w = 0f;
				}
				switch (index)
				{
				case 0:
					z = 0f;
					w = 0.5f;
					break;
				case 1:
					z = 0.5f;
					w = 0.5f;
					break;
				case 2:
				case 6:
					z = 0f;
					break;
				case 3:
				case 7:
					z = 0.25f;
					break;
				case 4:
				case 8:
					z = 0.5f;
					break;
				case 5:
				case 9:
					z = 0.75f;
					break;
				}
			}
			return new Vector4(x, y, z, w);
		}

		// Token: 0x06002CB9 RID: 11449 RVA: 0x000B69FC File Offset: 0x000B4BFC
		private Mesh MakeMesh()
		{
			this._FlareMaterial.SetTexture("_MainTex", this.TextureFlare);
			Mesh mesh = new Mesh();
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			int num5 = Mathf.Min(this.flares.Count, (int)this._FlareQuality);
			for (int i = 0; i < num5; i++)
			{
				EBLensFlare.EB_Flare eb_Flare = this.flares[i];
				if (eb_Flare._Mesh)
				{
					num += eb_Flare._Mesh.vertexCount;
					for (int j = 0; j < eb_Flare._Mesh.subMeshCount; j++)
					{
						num2 += eb_Flare._Mesh.GetIndices(j).Length;
					}
				}
				else
				{
					num += 4;
					num2 += 6;
				}
			}
			Vector3[] array = new Vector3[num];
			Vector2[] array2 = new Vector2[num];
			int[] array3 = new int[num2];
			Color[] array4 = new Color[num];
			for (int k = 0; k < num5; k++)
			{
				EBLensFlare.EB_Flare eb_Flare2 = this.flares[k];
				float scale = this.flares[k]._Scale;
				Vector4 uvdata = this.GetUVData(eb_Flare2._ImageIndex);
				if (eb_Flare2._Mesh != null)
				{
					int vertexCount = eb_Flare2._Mesh.vertexCount;
					float num6 = 0f;
					float num7 = 0f;
					for (int l = 0; l < vertexCount; l++)
					{
						Vector3 vector = eb_Flare2._Mesh.vertices[l];
						num6 += vector.x;
						num7 += vector.y;
						Vector2 a = eb_Flare2._Mesh.uv[l];
						Vector2 b = new Vector2(uvdata.x, uvdata.y);
						Vector2 b2 = new Vector2(uvdata.z, uvdata.w);
						array2[num3 + l] = Vector2.Scale(a, b) + b2;
						array4[num3 + l] = eb_Flare2._Color;
					}
					num6 /= (float)vertexCount;
					num7 /= (float)vertexCount;
					for (int m = 0; m < vertexCount; m++)
					{
						Vector3 vector2 = eb_Flare2._Mesh.vertices[m];
						float num8 = vector2.x - num6;
						float num9 = vector2.y - num7;
						array[num3 + m] = new Vector3(num8 * scale, num9 * scale, (float)k);
					}
					for (int n = 0; n < eb_Flare2._Mesh.subMeshCount; n++)
					{
						int[] indices = eb_Flare2._Mesh.GetIndices(n);
						for (int num10 = 0; num10 < indices.Length; num10++)
						{
							array3[num4 + num10] = num3 + indices[num10];
						}
						num4 += indices.Length;
					}
					num3 += vertexCount;
				}
				else
				{
					array4[num3] = eb_Flare2._Color;
					array4[num3 + 1] = eb_Flare2._Color;
					array4[num3 + 2] = eb_Flare2._Color;
					array4[num3 + 3] = eb_Flare2._Color;
					array[num3] = new Vector3(-scale, -scale, (float)k);
					array[num3 + 1] = new Vector3(-scale, scale, (float)k);
					array[num3 + 2] = new Vector3(scale, -scale, (float)k);
					array[num3 + 3] = new Vector3(scale, scale, (float)k);
					array2[num3] = new Vector2(0f * uvdata.x + uvdata.z, 0f * uvdata.y + uvdata.w);
					array2[num3 + 1] = new Vector2(0f * uvdata.x + uvdata.z, 1f * uvdata.y + uvdata.w);
					array2[num3 + 2] = new Vector2(1f * uvdata.x + uvdata.z, 0f * uvdata.y + uvdata.w);
					array2[num3 + 3] = new Vector2(1f * uvdata.x + uvdata.z, 1f * uvdata.y + uvdata.w);
					array3[num4] = num3;
					array3[num4 + 1] = num3 + 1;
					array3[num4 + 2] = num3 + 2;
					array3[num4 + 3] = num3 + 2;
					array3[num4 + 4] = num3 + 1;
					array3[num4 + 5] = num3 + 3;
					num3 += 4;
					num4 += 6;
				}
			}
			mesh.vertices = array;
			mesh.uv = array2;
			mesh.colors = array4;
			mesh.triangles = array3;
			return mesh;
		}

		// Token: 0x06002CBA RID: 11450 RVA: 0x000B6F2C File Offset: 0x000B512C
		public void UpdateMesh()
		{
			if (this.TextureFlare && this._FlareMaterial && this._FlareQuality != EBLensFlare.eQUALITY.Off && this._FlareMeshFilter != null)
			{
				this._FlareMeshFilter.sharedMesh = this.MakeMesh();
			}
		}

		// Token: 0x06002CBB RID: 11451 RVA: 0x000B6F88 File Offset: 0x000B5188
		private void LateUpdate()
		{
			if (!this._Inited)
			{
				return;
			}
			if (this._Camera == null)
			{
				this._Camera = this.GetCamera();
				if (this._Camera == null)
				{
					return;
				}
			}
			if (this._LensFlare == null)
			{
				this.Init();
				if (!this._Inited)
				{
					return;
				}
			}
			this._LensFlare.transform.position = this._Camera.transform.position + this._Camera.transform.forward;
			Vector3 position = base.transform.position;
			Vector3 position2 = this._TargetPoint.transform.position;
			bool flag = false;
			RaycastHit raycastHit = default(RaycastHit);
			Vector3 screenSunPos = this._Camera.WorldToScreenPoint(position);
			if (this.OnScreen(screenSunPos))
			{
				Ray ray = new Ray(this._Camera.transform.position, position - this._Camera.transform.position);
				flag = Physics.Raycast(ray, out raycastHit);
			}
			if (!Application.isPlaying)
			{
				this._Timer = 1f;
			}
			if (!flag || raycastHit.collider == null || raycastHit.collider != base.GetComponent<Collider>())
			{
				if (this._CameraDidCutCount > 0)
				{
					this._Timer = 1f;
				}
				else if (this._HideFlare)
				{
					this._Timer = 1f - this._CurrentFade;
				}
				this._Timer += Time.deltaTime / this.FadeDuration;
				this._CurrentFade = Mathf.Lerp(1f, 0f, this._Timer);
				this._HideFlare = false;
			}
			else
			{
				if (this._CameraDidCutCount > 0)
				{
					this._Timer = 1f;
				}
				else if (!this._HideFlare)
				{
					this._Timer = this._CurrentFade;
				}
				this._Timer += Time.deltaTime / this.FadeDuration;
				this._CurrentFade = Mathf.Lerp(0f, 1f, this._Timer);
				this._HideFlare = true;
			}
			this._CameraDidCutCount = Mathf.Max(this._CameraDidCutCount - 1, 0);
			this._CurrentFade = Mathf.Clamp(this._CurrentFade, 0f, 1f);
			this._FlareMaterial.SetFloat(this._lensFlareAlphaProperty, this._CurrentFade);
			Vector3 a = position2 - position;
			Matrix4x4 matrix = default(Matrix4x4);
			Matrix4x4 matrix2 = default(Matrix4x4);
			Vector3 a2 = this._Camera.WorldToScreenPoint(position2);
			int num = Mathf.Min(this.flares.Count, (int)this._FlareQuality);
			for (int i = 0; i < num; i++)
			{
				Vector3 position3 = Vector3.zero;
				EBLensFlare.eDISTANCE_TYPE distanceType = this.DistanceType;
				if (distanceType != EBLensFlare.eDISTANCE_TYPE.Relative)
				{
					if (distanceType == EBLensFlare.eDISTANCE_TYPE.Fixed)
					{
						position3 = position2 - a.normalized * this.flares[i]._Distance;
					}
				}
				else
				{
					position3 = position + a * this.flares[i]._Distance;
				}
				Vector3 b = this._Camera.WorldToScreenPoint(position3);
				float num2 = Vector2.Angle(Vector2.up, a2 - b);
				if (a2.x > b.x)
				{
					num2 = 360f - num2;
				}
				float w;
				if (this.flares[i]._EnableRotation)
				{
					w = 0.017453292f * (num2 + this.flares[i]._RotationOffset);
				}
				else
				{
					w = 0.017453292f * this.flares[i]._RotationOffset;
				}
				if (i <= 3)
				{
					matrix.SetRow(i, new Vector4(position3.x, position3.y, position3.z, w));
				}
				else
				{
					matrix2.SetRow(i - 4, new Vector4(position3.x, position3.y, position3.z, w));
				}
			}
			this._FlareMaterial.SetMatrix(this._lensFlarePos1Property, matrix);
			this._FlareMaterial.SetMatrix(this._lensFlarePos2Property, matrix2);
		}

		// Token: 0x06002CBC RID: 11452 RVA: 0x000B73FC File Offset: 0x000B55FC
		private bool OnScreen(Vector3 screenSunPos)
		{
			return screenSunPos.x >= 0f && screenSunPos.x <= (float)Screen.width && screenSunPos.y >= 0f && screenSunPos.y <= (float)Screen.height && screenSunPos.z >= 0f;
		}

		// Token: 0x06002CBD RID: 11453 RVA: 0x000B7464 File Offset: 0x000B5664
		private Camera GetCamera()
		{
			Camera result = null;
			if (Application.isPlaying && EBLensFlare.sConfig != null)
			{
				result = EBLensFlare.sConfig.GetCameraHandler();
			}
			return result;
		}

		// Token: 0x06002CBE RID: 11454 RVA: 0x000B7498 File Offset: 0x000B5698
		public void DestroyFlare()
		{
			if (this._LensFlare != null)
			{
				if (Application.isPlaying)
				{
					UnityEngine.Object.Destroy(this._LensFlare);
				}
				else
				{
					UnityEngine.Object.DestroyImmediate(this._LensFlare);
				}
				this._LensFlare = null;
			}
		}

		// Token: 0x06002CBF RID: 11455 RVA: 0x000B74D8 File Offset: 0x000B56D8
		public void OnDestroy()
		{
			this.DestroyFlare();
			if (EBLensFlare.sConfig != null && EBLensFlare.sConfig.CameraDidCutNotificationHandler != null)
			{
				EBLensFlare.sConfig.CameraDidCutNotificationHandler(new Action<Camera>(this.CameraDidCut), false);
			}
		}

		// Token: 0x06002CC0 RID: 11456 RVA: 0x000B7518 File Offset: 0x000B5718
		private void CleanUpEditorFlares()
		{
			GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "LensFlare");
			if (Application.isPlaying)
			{
				UnityEngine.Object.Destroy(objectExactMatch);
			}
			else
			{
				UnityEngine.Object.DestroyImmediate(objectExactMatch);
			}
		}

		// Token: 0x04001B3C RID: 6972
		public bool ShowGizmos = true;

		// Token: 0x04001B3D RID: 6973
		public EBLensFlare.eIMAGE_LAYOUT ImageLayout = EBLensFlare.eIMAGE_LAYOUT.TwoLargeEightSmall;

		// Token: 0x04001B3E RID: 6974
		public Texture TextureFlare;

		// Token: 0x04001B3F RID: 6975
		public float FadeDuration = 1f;

		// Token: 0x04001B40 RID: 6976
		public EBLensFlare.eDISTANCE_TYPE DistanceType;

		// Token: 0x04001B41 RID: 6977
		public Vector3 OffsetFromCamera = Vector3.zero;

		// Token: 0x04001B42 RID: 6978
		public EBLensFlare.eQUALITY _FlareQuality = EBLensFlare.eQUALITY.High;

		// Token: 0x04001B43 RID: 6979
		private bool _Inited;

		// Token: 0x04001B44 RID: 6980
		private GameObject _TargetPoint;

		// Token: 0x04001B45 RID: 6981
		private Camera _Camera;

		// Token: 0x04001B46 RID: 6982
		private GameObject _LensFlare;

		// Token: 0x04001B47 RID: 6983
		private Material _FlareMaterial;

		// Token: 0x04001B48 RID: 6984
		private Renderer _FlareRenderer;

		// Token: 0x04001B49 RID: 6985
		private MeshFilter _FlareMeshFilter;

		// Token: 0x04001B4A RID: 6986
		private float _CurrentFade = 1f;

		// Token: 0x04001B4B RID: 6987
		private float _Timer;

		// Token: 0x04001B4C RID: 6988
		private bool _HideFlare = true;

		// Token: 0x04001B4D RID: 6989
		private int _CameraDidCutCount;

		// Token: 0x04001B4E RID: 6990
		private string _lensFlareAlphaName = "_Alpha";

		// Token: 0x04001B4F RID: 6991
		private string _lensFlarePos1Name = "_Positions1";

		// Token: 0x04001B50 RID: 6992
		private string _lensFlarePos2Name = "_Positions2";

		// Token: 0x04001B51 RID: 6993
		private int _lensFlareAlphaProperty = -1;

		// Token: 0x04001B52 RID: 6994
		private int _lensFlarePos1Property = -1;

		// Token: 0x04001B53 RID: 6995
		private int _lensFlarePos2Property = -1;

		// Token: 0x04001B54 RID: 6996
		[SerializeField]
		public List<EBLensFlare.EB_Flare> flares = new List<EBLensFlare.EB_Flare>();

		// Token: 0x04001B55 RID: 6997
		private static EBLensFlare.Config sConfig;

		// Token: 0x02000632 RID: 1586
		public class Config
		{
			// Token: 0x04001B56 RID: 6998
			public EBLensFlare.Config.GetQuality GetQualityHandler;

			// Token: 0x04001B57 RID: 6999
			public EBLensFlare.Config.GetCurrentCamera GetCameraHandler;

			// Token: 0x04001B58 RID: 7000
			public EBLensFlare.Config.CameraDidCutNotification CameraDidCutNotificationHandler;

			// Token: 0x02000939 RID: 2361
			// (Invoke) Token: 0x06003CB5 RID: 15541
			public delegate EBLensFlare.eQUALITY GetQuality();

			// Token: 0x0200093A RID: 2362
			// (Invoke) Token: 0x06003CB9 RID: 15545
			public delegate Camera GetCurrentCamera();

			// Token: 0x0200093B RID: 2363
			// (Invoke) Token: 0x06003CBD RID: 15549
			public delegate void CameraDidCutNotification(Action<Camera> cam, bool register);
		}

		// Token: 0x02000633 RID: 1587
		public enum eQUALITY
		{
			// Token: 0x04001B5A RID: 7002
			Off = -1,
			// Token: 0x04001B5B RID: 7003
			Low = 4,
			// Token: 0x04001B5C RID: 7004
			High = 8
		}

		// Token: 0x02000634 RID: 1588
		public enum eDISTANCE_TYPE
		{
			// Token: 0x04001B5E RID: 7006
			Relative,
			// Token: 0x04001B5F RID: 7007
			Fixed
		}

		// Token: 0x02000635 RID: 1589
		public enum eIMAGE_LAYOUT
		{
			// Token: 0x04001B61 RID: 7009
			TwoLargeEightSmall = 10
		}

		// Token: 0x02000636 RID: 1590
		[Serializable]
		public class EB_Flare
		{
			// Token: 0x06002CC2 RID: 11458 RVA: 0x000B755C File Offset: 0x000B575C
			public EB_Flare()
			{
				this._Distance = 1f;
				this._Scale = 1f;
				this._ImageIndex = 0;
				this._Mesh = null;
				this._Color = Color.white;
				this._RotationOffset = 0f;
				this._EnableRotation = true;
			}

			// Token: 0x04001B62 RID: 7010
			public float _Distance;

			// Token: 0x04001B63 RID: 7011
			public float _Scale;

			// Token: 0x04001B64 RID: 7012
			public int _ImageIndex;

			// Token: 0x04001B65 RID: 7013
			public Mesh _Mesh;

			// Token: 0x04001B66 RID: 7014
			public Color _Color;

			// Token: 0x04001B67 RID: 7015
			public float _RotationOffset;

			// Token: 0x04001B68 RID: 7016
			public bool _EnableRotation;
		}
	}
}
