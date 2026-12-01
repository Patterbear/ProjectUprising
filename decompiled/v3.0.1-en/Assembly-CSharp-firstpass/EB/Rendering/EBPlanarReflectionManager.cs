using System;
using UnityEngine;

namespace EB.Rendering
{
	// Token: 0x02000643 RID: 1603
	public class EBPlanarReflectionManager : MonoBehaviour
	{
		// Token: 0x06002CE0 RID: 11488 RVA: 0x000B83B0 File Offset: 0x000B65B0
		public EBPlanarReflectionManager()
		{
			int[][][] array = new int[2][][];
			int num = 0;
			int[][] array2 = new int[3][];
			array2[0] = new int[]
			{
				256,
				128,
				2
			};
			int num2 = 1;
			int[] array3 = new int[3];
			array3[0] = 128;
			array3[1] = 64;
			array2[num2] = array3;
			array2[2] = new int[]
			{
				128,
				64,
				1
			};
			array[num] = array2;
			int num3 = 1;
			int[][] array4 = new int[3][];
			array4[0] = new int[]
			{
				512,
				256,
				4
			};
			int num4 = 1;
			int[] array5 = new int[3];
			array5[0] = 256;
			array5[1] = 128;
			array4[num4] = array5;
			array4[2] = new int[]
			{
				256,
				128,
				1
			};
			array[num3] = array4;
			this.m_textureSizes = array;
			this._Quality = EBPlanarReflectionManager.eQUALITY.Off;
			this._Normal = Vector3.up;
			base..ctor();
		}

		// Token: 0x1700076F RID: 1903
		// (get) Token: 0x06002CE1 RID: 11489 RVA: 0x000B84CC File Offset: 0x000B66CC
		// (set) Token: 0x06002CE2 RID: 11490 RVA: 0x000B84D4 File Offset: 0x000B66D4
		public EBPlanarReflectionManager.eQUALITY Quality
		{
			get
			{
				return this._Quality;
			}
			private set
			{
				this._Quality = value;
			}
		}

		// Token: 0x17000770 RID: 1904
		// (get) Token: 0x06002CE3 RID: 11491 RVA: 0x000B84E0 File Offset: 0x000B66E0
		public static EBPlanarReflectionManager Instance
		{
			get
			{
				if (EBPlanarReflectionManager.sThis == null)
				{
					GameObject gameObject = new GameObject("PlanarReflectionManager");
					EBPlanarReflectionManager.sThis = gameObject.AddComponent<EBPlanarReflectionManager>();
					UnityEngine.Object.DontDestroyOnLoad(gameObject);
				}
				return EBPlanarReflectionManager.sThis;
			}
		}

		// Token: 0x06002CE4 RID: 11492 RVA: 0x000B8520 File Offset: 0x000B6720
		private void Setup()
		{
			if (this._Setup)
			{
				return;
			}
			this._Quality = EBPlanarReflectionManager.eQUALITY.Off;
			GameObject gameObject = new GameObject("Mirror Refl Camera", new Type[]
			{
				typeof(Camera),
				typeof(Skybox)
			});
			UnityEngine.Object.DontDestroyOnLoad(gameObject);
			this._ReflectionCamera = gameObject.GetComponent<Camera>();
			this._ReflectionCamera.enabled = false;
			this._ReflectionCamera.transform.position = Vector3.zero;
			this._ReflectionCamera.transform.rotation = Quaternion.identity;
			this._ReflectionCamera.backgroundColor = Color.black;
			this._ReflectionCamera.clearFlags = CameraClearFlags.Color;
			this._BlurShader = Shader.Find("EBG/Effects/ReflectionBlur");
			this._BlurMaterial = new Material(this._BlurShader);
			this._BlurMaterial.hideFlags = HideFlags.NotEditable;
			this._Setup = true;
		}

		// Token: 0x06002CE5 RID: 11493 RVA: 0x000B8604 File Offset: 0x000B6804
		public void Init(EBPlanarReflectionManager.Config config)
		{
			this.Setup();
			this._Config = config;
			this._Normal = Vector3.up;
			if (this._Config.RenderMode == EBPlanarReflectionManager.eRENDER_MODE.WithReplacementShaders || this._Config.RenderMode == EBPlanarReflectionManager.eRENDER_MODE.WithAndWithoutReplacementShaders)
			{
				this._ReplacementShader = Shader.Find(this._Config.ReplacementShaderName);
			}
			if (this._Config.Quality == this._Quality)
			{
				return;
			}
			if (this._Quality != EBPlanarReflectionManager.eQUALITY.Off)
			{
				Debug.Log("PlanarReflectionManager: DeInit " + this._Quality, new object[0]);
				this.DeInit();
			}
			if (this._Config.Quality != EBPlanarReflectionManager.eQUALITY.Off && this._Config.ReflectionLayerMask != 0)
			{
				Debug.Log("PlanarReflectionManager: Init " + this._Config.Quality, new object[0]);
				this.InitQuality(this._Config.Quality);
				this._Quality = this._Config.Quality;
			}
			else
			{
				Debug.Log("PlanarReflectionManager: Off", new object[0]);
				this._Quality = EBPlanarReflectionManager.eQUALITY.Off;
			}
		}

		// Token: 0x06002CE6 RID: 11494 RVA: 0x000B8730 File Offset: 0x000B6930
		private void InitQuality(EBPlanarReflectionManager.eQUALITY quality)
		{
			int[][] array = this.m_textureSizes[(int)quality];
			this._RenderTextures = new RenderTexture[array.Length];
			int[] array2 = array[0];
			int width = array2[0];
			int height = array2[1];
			this._RenderTextures[0] = new RenderTexture(width, height, 24);
			this._RenderTextures[0].isPowerOfTwo = true;
			this._RenderTextures[0].hideFlags = HideFlags.DontSave;
			this._RenderTextures[0].name = "PlanarReflectionTexture";
			this._RenderTextures[0].Create();
			this._ReflectionCamera.targetTexture = this._RenderTextures[0];
			for (int i = 1; i < array.Length; i++)
			{
				int[] array3 = array[i];
				int width2 = array3[0];
				int height2 = array3[1];
				this._RenderTextures[i] = new RenderTexture(width2, height2, 0);
				UnityEngine.Object.DontDestroyOnLoad(this._RenderTextures[i]);
				this._RenderTextures[i].Create();
			}
		}

		// Token: 0x06002CE7 RID: 11495 RVA: 0x000B881C File Offset: 0x000B6A1C
		private void DeInit()
		{
			this._ReflectionCamera.targetTexture = null;
			Coroutines.EndOfFrame(SafeAction.Wrap(this, delegate()
			{
				for (int i = 0; i < this._RenderTextures.Length; i++)
				{
					this._RenderTextures[i].Release();
				}
			}));
		}

		// Token: 0x06002CE8 RID: 11496 RVA: 0x000B8850 File Offset: 0x000B6A50
		public void Render(Camera srcCamera)
		{
			if (this._Quality == EBPlanarReflectionManager.eQUALITY.Off || this._Paused || this._Config.ReflectionLayerMask == 0 || !this._Setup)
			{
				return;
			}
			if (!srcCamera)
			{
				return;
			}
			Vector3 vector = Vector3.zero;
			Vector3 a = Vector3.up;
			if (this._Config.GetReflectionPlaneModeHandler != null)
			{
				EBPlanarReflectionManager.ePLANE_MODE ePLANE_MODE = this._Config.GetReflectionPlaneModeHandler();
				if (ePLANE_MODE == EBPlanarReflectionManager.ePLANE_MODE.Callback)
				{
					if (this._Config.GetReflectionPlanePositionHandler != null)
					{
						vector = this._Config.GetReflectionPlanePositionHandler();
					}
					if (this._Config.GetReflectionPlaneNormalHandler != null)
					{
						a = this._Config.GetReflectionPlaneNormalHandler();
					}
				}
				else
				{
					RaycastHit raycastHit = default(RaycastHit);
					int layerMask = (this._Config.RaycastLayerMask == -1) ? -1 : this._Config.RaycastLayerMask;
					if (Physics.Raycast(srcCamera.transform.position, srcCamera.transform.forward.normalized * 2f + Vector3.down, out raycastHit, float.PositiveInfinity, layerMask))
					{
						vector = raycastHit.point;
						if (ePLANE_MODE == EBPlanarReflectionManager.ePLANE_MODE.RaycastHitPositionAndNormal)
						{
							a = raycastHit.normal.normalized;
							a.x = Mathf.Min(this._ClampedXZNormal, a.x);
							a.y = Mathf.Max(this._ClampedYNormal, a.y);
							a.z = Mathf.Min(this._ClampedXZNormal, a.z);
						}
					}
				}
			}
			this._Normal = this._Normal * 0.9f + a * 0.1f;
			this._ReflectionCamera.clearFlags = srcCamera.clearFlags;
			if (this._ClearMode == EBPlanarReflectionManager.eCLEAR_MODE.Color)
			{
				this._ReflectionCamera.clearFlags = CameraClearFlags.Color;
				this._ReflectionCamera.backgroundColor = this._BackgroundColor;
			}
			else
			{
				Skybox skybox = this._ReflectionCamera.GetComponent<Skybox>();
				if (skybox == null)
				{
					skybox = this._ReflectionCamera.gameObject.AddComponent<Skybox>();
				}
				Skybox skybox2 = srcCamera.GetComponent<Skybox>();
				if (skybox2 == null)
				{
					skybox2 = srcCamera.gameObject.AddComponent<Skybox>();
				}
				skybox.material = skybox2.material;
				this._ReflectionCamera.clearFlags = CameraClearFlags.Skybox;
			}
			this._ReflectionCamera.farClipPlane = ((!this._Config.OverrideFarPlane) ? srcCamera.farClipPlane : this._Config.FarPlane);
			this._ReflectionCamera.nearClipPlane = srcCamera.nearClipPlane;
			this._ReflectionCamera.orthographic = srcCamera.orthographic;
			this._ReflectionCamera.fieldOfView = srcCamera.fieldOfView;
			this._ReflectionCamera.aspect = srcCamera.aspect;
			this._ReflectionCamera.orthographicSize = srcCamera.orthographicSize;
			float w = -Vector3.Dot(this._Normal, vector) - this._ClipPlaneOffset;
			Vector4 plane = new Vector4(this._Normal.x, this._Normal.y, this._Normal.z, w);
			Matrix4x4 rhs = EBPlanarReflectionManager.CalculateReflectionMatrix(plane);
			Vector3 position = rhs.MultiplyPoint(srcCamera.transform.position);
			this._ReflectionCamera.worldToCameraMatrix = srcCamera.worldToCameraMatrix * rhs;
			if (this._Config.UseObliqueCamera)
			{
				Vector4 clipPlane = this.CameraSpacePlane(this._ReflectionCamera, vector, this._Normal, 1f);
				Matrix4x4 projectionMatrix = this._ReflectionCamera.projectionMatrix;
				EBPlanarReflectionManager.CalculateObliqueMatrix(ref projectionMatrix, clipPlane);
				this._ReflectionCamera.projectionMatrix = projectionMatrix;
			}
			GL.invertCulling = true;
			this._ReflectionCamera.transform.position = position;
			Vector3 eulerAngles = srcCamera.transform.eulerAngles;
			this._ReflectionCamera.transform.eulerAngles = new Vector3(0f, eulerAngles.y, eulerAngles.z);
			this._ReflectionCamera.cullingMask = this._Config.ReflectionLayerMask;
			if (this._Config.RenderMode == EBPlanarReflectionManager.eRENDER_MODE.WithoutReplacementShaders || this._Config.RenderMode == EBPlanarReflectionManager.eRENDER_MODE.WithAndWithoutReplacementShaders)
			{
				this._ReflectionCamera.Render();
			}
			if (this._Config.RenderMode == EBPlanarReflectionManager.eRENDER_MODE.WithAndWithoutReplacementShaders)
			{
				this._ReflectionCamera.targetTexture.MarkRestoreExpected();
				this._ReflectionCamera.clearFlags = CameraClearFlags.Nothing;
			}
			if (this._Config.RenderMode == EBPlanarReflectionManager.eRENDER_MODE.WithReplacementShaders || this._Config.RenderMode == EBPlanarReflectionManager.eRENDER_MODE.WithAndWithoutReplacementShaders)
			{
				this._ReflectionCamera.cullingMask = this._Config.ReplacementReflectionLayerMask;
				this._ReflectionCamera.RenderWithShader(this._ReplacementShader, this._Config.ReplacementShaderTag);
			}
			GL.invertCulling = false;
			this._RenderTextures[this._RenderTextures.Length - 1].DiscardContents();
			for (int i = 1; i < this._RenderTextures.Length; i++)
			{
				int pass = this.m_textureSizes[(int)this._Quality][i][2];
				this._BlurMaterial.SetVector("_TexelOffset", new Vector2(1f / (float)this._RenderTextures[i - 1].width, 1f / (float)this._RenderTextures[i - 1].height));
				Graphics.Blit(this._RenderTextures[i - 1], this._RenderTextures[i], this._BlurMaterial, pass);
				this._RenderTextures[i - 1].DiscardContents();
			}
			Shader.SetGlobalTexture(this._TextureName, this._RenderTextures[this._RenderTextures.Length - 1]);
		}

		// Token: 0x06002CE9 RID: 11497 RVA: 0x000B8DFC File Offset: 0x000B6FFC
		public void Pause()
		{
			this._Paused = true;
		}

		// Token: 0x06002CEA RID: 11498 RVA: 0x000B8E08 File Offset: 0x000B7008
		public void Resume()
		{
			this._Paused = false;
		}

		// Token: 0x06002CEB RID: 11499 RVA: 0x000B8E14 File Offset: 0x000B7014
		public void SetPlanarReflectionRamp(float ramp)
		{
			if (this._BlurMaterial != null)
			{
				this._BlurMaterial.SetFloat("_Ramp", ramp);
			}
		}

		// Token: 0x06002CEC RID: 11500 RVA: 0x000B8E44 File Offset: 0x000B7044
		public void SetBackgroundColor(Color color)
		{
			this._BackgroundColor = color;
		}

		// Token: 0x06002CED RID: 11501 RVA: 0x000B8E50 File Offset: 0x000B7050
		public void SetClearMode(EBPlanarReflectionManager.eCLEAR_MODE clearMode)
		{
			this._ClearMode = clearMode;
		}

		// Token: 0x06002CEE RID: 11502 RVA: 0x000B8E5C File Offset: 0x000B705C
		private static float sgn(float a)
		{
			if (a > 0f)
			{
				return 1f;
			}
			if (a < 0f)
			{
				return -1f;
			}
			return 0f;
		}

		// Token: 0x06002CEF RID: 11503 RVA: 0x000B8E88 File Offset: 0x000B7088
		private Vector4 CameraSpacePlane(Camera cam, Vector3 pos, Vector3 normal, float sideSign)
		{
			Vector3 v = pos + normal * this._ClipPlaneOffset;
			Matrix4x4 worldToCameraMatrix = cam.worldToCameraMatrix;
			Vector3 lhs = worldToCameraMatrix.MultiplyPoint(v);
			Vector3 rhs = worldToCameraMatrix.MultiplyVector(normal).normalized * sideSign;
			return new Vector4(rhs.x, rhs.y, rhs.z, -Vector3.Dot(lhs, rhs));
		}

		// Token: 0x06002CF0 RID: 11504 RVA: 0x000B8EF4 File Offset: 0x000B70F4
		private static void CalculateObliqueMatrix(ref Matrix4x4 projection, Vector4 clipPlane)
		{
			Vector4 b = projection.inverse * new Vector4(EBPlanarReflectionManager.sgn(clipPlane.x), EBPlanarReflectionManager.sgn(clipPlane.y), 1f, 1f);
			Vector4 vector = clipPlane * (2f / Vector4.Dot(clipPlane, b));
			projection[2] = vector.x - projection[3];
			projection[6] = vector.y - projection[7];
			projection[10] = vector.z - projection[11];
			projection[14] = vector.w - projection[15];
		}

		// Token: 0x06002CF1 RID: 11505 RVA: 0x000B8FA4 File Offset: 0x000B71A4
		private static Matrix4x4 CalculateReflectionMatrix(Vector4 plane)
		{
			Matrix4x4 result;
			result.m00 = 1f - 2f * plane[0] * plane[0];
			result.m01 = -2f * plane[0] * plane[1];
			result.m02 = -2f * plane[0] * plane[2];
			result.m03 = -2f * plane[3] * plane[0];
			result.m10 = -2f * plane[1] * plane[0];
			result.m11 = 1f - 2f * plane[1] * plane[1];
			result.m12 = -2f * plane[1] * plane[2];
			result.m13 = -2f * plane[3] * plane[1];
			result.m20 = -2f * plane[2] * plane[0];
			result.m21 = -2f * plane[2] * plane[1];
			result.m22 = 1f - 2f * plane[2] * plane[2];
			result.m23 = -2f * plane[3] * plane[2];
			result.m30 = 0f;
			result.m31 = 0f;
			result.m32 = 0f;
			result.m33 = 1f;
			return result;
		}

		// Token: 0x04001BA3 RID: 7075
		private Color _BackgroundColor = Color.black;

		// Token: 0x04001BA4 RID: 7076
		private EBPlanarReflectionManager.eCLEAR_MODE _ClearMode;

		// Token: 0x04001BA5 RID: 7077
		private string _TextureName = "_PlanarReflectionTex";

		// Token: 0x04001BA6 RID: 7078
		private float _ClipPlaneOffset = 0.07f;

		// Token: 0x04001BA7 RID: 7079
		private Camera _ReflectionCamera;

		// Token: 0x04001BA8 RID: 7080
		private float _ClampedXZNormal = 0.25f;

		// Token: 0x04001BA9 RID: 7081
		private float _ClampedYNormal = 0.75f;

		// Token: 0x04001BAA RID: 7082
		private int[][][] m_textureSizes;

		// Token: 0x04001BAB RID: 7083
		private RenderTexture[] _RenderTextures;

		// Token: 0x04001BAC RID: 7084
		private Shader _BlurShader;

		// Token: 0x04001BAD RID: 7085
		private Material _BlurMaterial;

		// Token: 0x04001BAE RID: 7086
		private bool _Paused;

		// Token: 0x04001BAF RID: 7087
		private bool _Setup;

		// Token: 0x04001BB0 RID: 7088
		private EBPlanarReflectionManager.eQUALITY _Quality;

		// Token: 0x04001BB1 RID: 7089
		private EBPlanarReflectionManager.Config _Config;

		// Token: 0x04001BB2 RID: 7090
		private Shader _ReplacementShader;

		// Token: 0x04001BB3 RID: 7091
		private Vector3 _Normal;

		// Token: 0x04001BB4 RID: 7092
		private static EBPlanarReflectionManager sThis;

		// Token: 0x02000644 RID: 1604
		public class Config
		{
			// Token: 0x04001BB5 RID: 7093
			public EBPlanarReflectionManager.eQUALITY Quality = EBPlanarReflectionManager.eQUALITY.High;

			// Token: 0x04001BB6 RID: 7094
			public int ReflectionLayerMask;

			// Token: 0x04001BB7 RID: 7095
			public EBPlanarReflectionManager.eRENDER_MODE RenderMode;

			// Token: 0x04001BB8 RID: 7096
			public int ReplacementReflectionLayerMask;

			// Token: 0x04001BB9 RID: 7097
			public string ReplacementShaderName = string.Empty;

			// Token: 0x04001BBA RID: 7098
			public string ReplacementShaderTag = "RenderType";

			// Token: 0x04001BBB RID: 7099
			public EBPlanarReflectionManager.Config.GetReflectionPlaneMode GetReflectionPlaneModeHandler;

			// Token: 0x04001BBC RID: 7100
			public int RaycastLayerMask = -1;

			// Token: 0x04001BBD RID: 7101
			public EBPlanarReflectionManager.Config.GetReflectionPlanePosition GetReflectionPlanePositionHandler;

			// Token: 0x04001BBE RID: 7102
			public EBPlanarReflectionManager.Config.GetReflectionPlaneNormal GetReflectionPlaneNormalHandler;

			// Token: 0x04001BBF RID: 7103
			public bool UseObliqueCamera;

			// Token: 0x04001BC0 RID: 7104
			public bool OverrideFarPlane;

			// Token: 0x04001BC1 RID: 7105
			public float FarPlane = 200f;

			// Token: 0x0200093D RID: 2365
			// (Invoke) Token: 0x06003CC5 RID: 15557
			public delegate EBPlanarReflectionManager.ePLANE_MODE GetReflectionPlaneMode();

			// Token: 0x0200093E RID: 2366
			// (Invoke) Token: 0x06003CC9 RID: 15561
			public delegate Vector3 GetReflectionPlanePosition();

			// Token: 0x0200093F RID: 2367
			// (Invoke) Token: 0x06003CCD RID: 15565
			public delegate Vector3 GetReflectionPlaneNormal();
		}

		// Token: 0x02000645 RID: 1605
		public enum eCLEAR_MODE
		{
			// Token: 0x04001BC3 RID: 7107
			Color,
			// Token: 0x04001BC4 RID: 7108
			Skybox
		}

		// Token: 0x02000646 RID: 1606
		public enum eQUALITY
		{
			// Token: 0x04001BC6 RID: 7110
			Off = -1,
			// Token: 0x04001BC7 RID: 7111
			Low,
			// Token: 0x04001BC8 RID: 7112
			High
		}

		// Token: 0x02000647 RID: 1607
		public enum eRENDER_MODE
		{
			// Token: 0x04001BCA RID: 7114
			WithoutReplacementShaders,
			// Token: 0x04001BCB RID: 7115
			WithReplacementShaders,
			// Token: 0x04001BCC RID: 7116
			WithAndWithoutReplacementShaders
		}

		// Token: 0x02000648 RID: 1608
		public enum ePLANE_MODE
		{
			// Token: 0x04001BCE RID: 7118
			RaycastHitPosition,
			// Token: 0x04001BCF RID: 7119
			RaycastHitPositionAndNormal,
			// Token: 0x04001BD0 RID: 7120
			Callback
		}
	}
}
