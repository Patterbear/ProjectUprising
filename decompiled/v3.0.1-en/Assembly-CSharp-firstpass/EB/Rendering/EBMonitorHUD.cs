using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using UnityEngine;

namespace EB.Rendering
{
	// Token: 0x02000627 RID: 1575
	public class EBMonitorHUD : MonoBehaviour
	{
		// Token: 0x06002C66 RID: 11366 RVA: 0x000B41B8 File Offset: 0x000B23B8
		public static EBMonitorHUD CreateComponent(GameObject where, Dictionary<string, Type> commonGameObjects, Dictionary<string, Type> gametypes)
		{
			EBMonitorHUD ebmonitorHUD = where.AddComponent<EBMonitorHUD>();
			ebmonitorHUD._CommonGameObjects = commonGameObjects;
			ebmonitorHUD._GameTypes = gametypes;
			ebmonitorHUD._ReflectGameTypes = new Dictionary<string, bool>(gametypes.Count);
			foreach (KeyValuePair<string, Type> keyValuePair in gametypes)
			{
				ebmonitorHUD._ReflectGameTypes.Add(keyValuePair.Key, false);
			}
			ebmonitorHUD._ReflectGameKeys = new List<string>(ebmonitorHUD._ReflectGameTypes.Keys);
			return ebmonitorHUD;
		}

		// Token: 0x1700076A RID: 1898
		// (get) Token: 0x06002C68 RID: 11368 RVA: 0x000B4270 File Offset: 0x000B2470
		// (set) Token: 0x06002C67 RID: 11367 RVA: 0x000B4264 File Offset: 0x000B2464
		public bool Show { get; set; }

		// Token: 0x06002C69 RID: 11369 RVA: 0x000B4278 File Offset: 0x000B2478
		private void Awake()
		{
			this.Show = false;
			this._TextureStyle = new GUIStyle(GUI.skin.label);
			this._TextureStyle.alignment = TextAnchor.UpperLeft;
			this._TextureStyle.fontSize = 14;
			this._TextStyle = new GUIStyle(GUI.skin.label);
			this._TextStyle.alignment = TextAnchor.UpperLeft;
			this._TextStyle.normal.textColor = Color.green;
			this._TextStyle.fontSize = 16;
			this._TextStyle.padding = new RectOffset(0, 0, 0, 1);
			this._LabelStyle = new GUIStyle(GUI.skin.label);
			this._LabelStyle.alignment = TextAnchor.UpperLeft;
			this._LabelStyle.normal.textColor = Color.white;
			this._LabelStyle.fontSize = 14;
			this._LabelStyle.padding = new RectOffset(0, 0, 0, 1);
			this._ButtonStyle = new GUIStyle(GUI.skin.button);
			this._ButtonStyle.alignment = TextAnchor.MiddleCenter;
			this._ButtonStyle.normal.textColor = Color.white;
			this._ButtonStyle.fontSize = 14;
			this._ButtonStyle.padding = new RectOffset(0, 0, 0, 1);
			this._ScrollbarStyle = new GUIStyle(GUI.skin.verticalScrollbar);
			this._Assemblies = AppDomain.CurrentDomain.GetAssemblies();
		}

		// Token: 0x06002C6A RID: 11370 RVA: 0x000B43E4 File Offset: 0x000B25E4
		private int IntField(int value, params GUILayoutOption[] options)
		{
			string s = GUILayout.TextField(value.ToString(), options);
			int result;
			if (int.TryParse(s, out result))
			{
				return result;
			}
			return value;
		}

		// Token: 0x06002C6B RID: 11371 RVA: 0x000B4410 File Offset: 0x000B2610
		public void OnGUISelector(float parentWidth, float parentButtonSize)
		{
			if (!this.Show)
			{
				return;
			}
			GUILayout.BeginVertical(new GUILayoutOption[0]);
			GUILayout.Label("Common runtime intances", this._LabelStyle, new GUILayoutOption[0]);
			GUILayout.BeginHorizontal(new GUILayoutOption[0]);
			foreach (KeyValuePair<string, Type> keyValuePair in this._CommonGameObjects)
			{
				if (GUILayout.Button(keyValuePair.Key, this._ButtonStyle, new GUILayoutOption[0]))
				{
					this._ClassString = keyValuePair.Value.FullName;
				}
			}
			GUILayout.EndHorizontal();
			GUILayout.Label("Instance(s) & Options", this._LabelStyle, new GUILayoutOption[0]);
			GUILayout.BeginHorizontal(new GUILayoutOption[0]);
			GUILayoutOption[] options = null;
			this._ClassString = GUILayout.TextField(this._ClassString, options);
			if (GUILayout.Button("Preview", this._ButtonStyle, new GUILayoutOption[0]))
			{
				this._SetupMonitor.Info[0].Instance = null;
				this._Instances = null;
				foreach (Assembly assembly in this._Assemblies)
				{
					this._Type = assembly.GetType(this._ClassString);
					if (this._Type != null)
					{
						this._Instances = UnityEngine.Object.FindObjectsOfType(this._Type);
						if (this._Instances.Length > 0)
						{
							Array.Sort<UnityEngine.Object>(this._Instances, delegate(UnityEngine.Object a, UnityEngine.Object b)
							{
								int num = string.Compare(a.name, b.name);
								return ((float)num >= 0f) ? (((float)num != 0f) ? 1 : 0) : -1;
							});
							this._SetupMonitor.Info[0].Instance = this._Instances[0];
							this._Members = this._Type.GetMembers(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
							Array.Sort<MemberInfo>(this._Members, delegate(MemberInfo a, MemberInfo b)
							{
								int num = string.Compare(a.Name, b.Name);
								return ((float)num >= 0f) ? (((float)num != 0f) ? 1 : 0) : -1;
							});
							this._InstanceLabels = new string[this._Instances.Length];
							this._LastInstanceIdx = 0;
							for (int j = 0; j < this._Instances.Length; j++)
							{
								string text = this._Instances[j].name;
								if (text.Length > EBMonitorHUD.MAX_DISPLAY_LEN)
								{
									text = Path.GetFileName(text);
									if (text.Length > EBMonitorHUD.MAX_DISPLAY_LEN)
									{
										text = text.Substring(0, EBMonitorHUD.MAX_DISPLAY_LEN);
									}
								}
								this._InstanceLabels[j] = ((!string.IsNullOrEmpty(text)) ? text : "?");
							}
							break;
						}
					}
				}
			}
			if (this._SetupMonitor.Info[0].Members != null && this._SetupMonitor.Info[0].Members.Length > 0 && GUILayout.Button("Monitor", this._ButtonStyle, new GUILayoutOption[0]))
			{
				EBMonitor item = new EBMonitor(this._SetupMonitor);
				this._Monitors.Add(item);
			}
			GUILayout.EndHorizontal();
			GUILayout.Label("System Types to monitor", this._LabelStyle, new GUILayoutOption[0]);
			GUILayout.BeginHorizontal(new GUILayoutOption[0]);
			this._ReflectBool = GUILayout.Toggle(this._ReflectBool, "Bool", this._ButtonStyle, new GUILayoutOption[0]);
			this._ReflectNumber = GUILayout.Toggle(this._ReflectNumber, "Number", this._ButtonStyle, new GUILayoutOption[0]);
			this._ReflectEnum = GUILayout.Toggle(this._ReflectEnum, "Enum", this._ButtonStyle, new GUILayoutOption[0]);
			this._ReflectVector = GUILayout.Toggle(this._ReflectVector, "Vector", this._ButtonStyle, new GUILayoutOption[0]);
			this._ReflectMatrix = GUILayout.Toggle(this._ReflectMatrix, "Matrix", this._ButtonStyle, new GUILayoutOption[0]);
			this._ReflectCamera = GUILayout.Toggle(this._ReflectCamera, "Camera", this._ButtonStyle, new GUILayoutOption[0]);
			this._ReflectTexture = GUILayout.Toggle(this._ReflectTexture, "Texture", this._ButtonStyle, new GUILayoutOption[0]);
			this._ReflectTextureArray = GUILayout.Toggle(this._ReflectTextureArray, "Texture[]", this._ButtonStyle, new GUILayoutOption[0]);
			GUILayout.EndHorizontal();
			GUILayout.Label("Game types to monitor", this._LabelStyle, new GUILayoutOption[0]);
			GUILayout.BeginHorizontal(new GUILayoutOption[0]);
			foreach (string text2 in this._ReflectGameKeys)
			{
				this._ReflectGameTypes[text2] = GUILayout.Toggle(this._ReflectGameTypes[text2], text2, this._ButtonStyle, new GUILayoutOption[0]);
			}
			GUILayout.EndHorizontal();
			if (!Application.isEditor)
			{
				this._ScrollbarStyle.padding = new RectOffset((int)parentButtonSize / 3, 0, 0, 0);
				this._ScrollbarStyle.fixedWidth = parentButtonSize;
				this._ScrollbarStyle.stretchWidth = true;
			}
			if (this._Instances != null)
			{
				GUILayout.Label("Instances Found (" + this._Instances.Length + ")", this._LabelStyle, new GUILayoutOption[0]);
				if (this._Instances.Length > 1)
				{
					this._InstanceIDX = GUILayout.SelectionGrid(this._LastInstanceIdx, this._InstanceLabels, 3, this._ButtonStyle, new GUILayoutOption[0]);
					if (this._InstanceIDX != this._LastInstanceIdx)
					{
						this._SetupMonitor.Info[0].Instance = this._Instances[this._InstanceIDX];
						this._Members = this._Type.GetMembers(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
						Array.Sort<MemberInfo>(this._Members, delegate(MemberInfo a, MemberInfo b)
						{
							int num = string.Compare(a.Name, b.Name);
							return ((float)num >= 0f) ? (((float)num != 0f) ? 1 : 0) : -1;
						});
						this._LastInstanceIdx = this._InstanceIDX;
					}
				}
			}
			GUILayout.EndVertical();
			GUILayout.BeginVertical(new GUILayoutOption[0]);
			if (this._SetupMonitor.Info[0].Instance != null)
			{
				this._SetupMonitor.Info.RemoveRange(1, this._SetupMonitor.Info.Count - 1);
				this._SetupMonitor.Info[0].Members = this.GetFilteredMembers(this._SetupMonitor, this._Members, this._SetupMonitor.Info[0].Instance);
				this.DisplayMonitor(this._SetupMonitor, 1, parentWidth);
			}
			GUILayout.EndVertical();
		}

		// Token: 0x06002C6C RID: 11372 RVA: 0x000B4AE0 File Offset: 0x000B2CE0
		private MemberInfo[] GetFilteredMembers(EBMonitor monitor, MemberInfo[] members, object instance)
		{
			List<MemberInfo> list = new List<MemberInfo>();
			for (int i = 0; i < members.Length; i++)
			{
				try
				{
					object memberValue = EBMonitorHUD.GetMemberValue(members[i], instance);
					if (memberValue != null)
					{
						if ((memberValue is RenderTexture[] || memberValue is Texture2D[]) && this._ReflectTextureArray)
						{
							list.Add(members[i]);
						}
						else if ((memberValue is Texture2D || memberValue is RenderTexture) && this._ReflectTexture)
						{
							list.Add(members[i]);
						}
						else if (memberValue is bool && this._ReflectBool)
						{
							list.Add(members[i]);
						}
						else if (memberValue is Camera && this._ReflectCamera)
						{
							list.Add(members[i]);
						}
						else if (memberValue is Enum && this._ReflectEnum)
						{
							list.Add(members[i]);
						}
						else if ((memberValue is Vector2 || memberValue is Vector3 || memberValue is Vector4) && this._ReflectVector)
						{
							list.Add(members[i]);
						}
						else if (memberValue is Matrix4x4 && this._ReflectMatrix)
						{
							list.Add(members[i]);
						}
						else if (EBMonitorHUD.IsNumber(memberValue) && this._ReflectNumber)
						{
							list.Add(members[i]);
						}
						else if (EBMonitorHUD.IsNumberArray(memberValue) && this._ReflectNumberArray)
						{
							list.Add(members[i]);
						}
						else
						{
							foreach (KeyValuePair<string, Type> keyValuePair in this._GameTypes)
							{
								bool flag = false;
								if (memberValue.GetType() == keyValuePair.Value && this._ReflectGameTypes.TryGetValue(keyValuePair.Key, out flag) && flag)
								{
									if (memberValue is Array)
									{
										foreach (object obj in ((Array)memberValue))
										{
											if (obj != null)
											{
												MemberInfo[] members2 = obj.GetType().GetMembers(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
												EBMonitor.EBMonitorInfo ebmonitorInfo = new EBMonitor.EBMonitorInfo(obj, null);
												monitor.Info.Add(ebmonitorInfo);
												ebmonitorInfo.Members = this.GetFilteredMembers(monitor, members2, obj);
											}
										}
									}
									else if (!(memberValue is IEnumerable))
									{
										MemberInfo[] members3 = memberValue.GetType().GetMembers(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
										EBMonitor.EBMonitorInfo ebmonitorInfo2 = new EBMonitor.EBMonitorInfo(memberValue, null);
										monitor.Info.Add(ebmonitorInfo2);
										ebmonitorInfo2.Members = this.GetFilteredMembers(monitor, members3, memberValue);
									}
									break;
								}
							}
						}
					}
				}
				catch (Exception ex)
				{
					Debug.Log("Exception : " + ex.Message, new object[0]);
				}
			}
			return list.ToArray();
		}

		// Token: 0x06002C6D RID: 11373 RVA: 0x000B4E50 File Offset: 0x000B3050
		private void OnGUI()
		{
			if (!this.Show)
			{
				return;
			}
			GUI.BringWindowToBack(this._GUIWindowID);
			this._GUIWindowRect = GUI.Window(this._GUIWindowID, new Rect(10f, 80f, (float)Screen.width - 20f, (float)Screen.height - 160f), new GUI.WindowFunction(this.Display), "EBMonitor");
		}

		// Token: 0x06002C6E RID: 11374 RVA: 0x000B4EC0 File Offset: 0x000B30C0
		private void Display(int id)
		{
			GUILayout.BeginVertical(new GUILayoutOption[0]);
			GUILayout.BeginHorizontal(new GUILayoutOption[0]);
			foreach (EBMonitor monitor in this._Monitors)
			{
				this.DisplayMonitor(monitor, this._Monitors.Count, 1f);
			}
			GUILayout.EndHorizontal();
			GUILayout.EndVertical();
			GUILayout.BeginVertical(new GUILayoutOption[0]);
			GUILayout.BeginHorizontal(new GUILayoutOption[0]);
			if (GUILayout.Button("Reset", this._ButtonStyle, new GUILayoutOption[0]))
			{
				this._Monitors.Clear();
			}
			else if (GUILayout.Button("Disable", this._ButtonStyle, new GUILayoutOption[0]))
			{
				this.Show = false;
			}
			GUILayout.EndVertical();
			GUILayout.EndVertical();
		}

		// Token: 0x06002C6F RID: 11375 RVA: 0x000B4FC4 File Offset: 0x000B31C4
		private void DisplayTexture(object instance, string name, float dim, float screenWidth, ref float space, ref float x, ref float y)
		{
			if (instance is Texture2D || instance is RenderTexture)
			{
				Texture texture = (Texture)instance;
				if (texture != null)
				{
					space = y + dim;
					Rect position = new Rect(x, y, dim, dim);
					x += dim;
					if (x >= screenWidth)
					{
						x = 0f;
						y += dim;
					}
					GUI.DrawTexture(position, texture, ScaleMode.StretchToFill, false);
					GUI.Label(position, name, this._TextureStyle);
				}
			}
		}

		// Token: 0x06002C70 RID: 11376 RVA: 0x000B504C File Offset: 0x000B324C
		private void DisplayMonitor(EBMonitor monitor, int splitCount, float parentWidth = 1f)
		{
			int left = this._TextStyle.padding.left;
			monitor.Scrollview = GUILayout.BeginScrollView(monitor.Scrollview, GUI.skin.horizontalScrollbar, this._ScrollbarStyle, null);
			if (monitor.Info[0].Instance != null)
			{
				try
				{
					float num = 0f;
					float num2 = 0f;
					float pixels = 0f;
					float num3 = 1f / (float)splitCount;
					float num4 = this._GUIWindowRect.width * parentWidth * num3 - 40f;
					float dim = num4 / 8f;
					GUILayout.BeginVertical(new GUILayoutOption[0]);
					foreach (EBMonitor.EBMonitorInfo ebmonitorInfo in monitor.Info)
					{
						object instance = ebmonitorInfo.Instance;
						MemberInfo[] members = ebmonitorInfo.Members;
						this.DisplayTexture(instance, string.Empty, dim, num4, ref pixels, ref num, ref num2);
						for (int i = 0; i < members.Length; i++)
						{
							object memberValue = EBMonitorHUD.GetMemberValue(members[i], instance);
							if (memberValue != null)
							{
								if (memberValue is Texture2D || memberValue is RenderTexture || memberValue is Texture2D[] || memberValue is RenderTexture[])
								{
									if (memberValue is RenderTexture[] || memberValue is Texture2D[])
									{
										Texture[] array = (Texture[])memberValue;
										for (int j = 0; j < array.Length; j++)
										{
											this.DisplayTexture(array[j], members[i].Name + j, dim, num4, ref pixels, ref num, ref num2);
										}
									}
									else if (memberValue is Texture2D || memberValue is RenderTexture)
									{
										this.DisplayTexture(memberValue, members[i].Name, dim, num4, ref pixels, ref num, ref num2);
									}
								}
							}
						}
					}
					GUILayout.EndVertical();
					GUILayout.Space(pixels);
					int num5 = left;
					foreach (EBMonitor.EBMonitorInfo ebmonitorInfo2 in monitor.Info)
					{
						object instance2 = ebmonitorInfo2.Instance;
						MemberInfo[] members2 = ebmonitorInfo2.Members;
						GUILayout.Label(instance2.ToString(), this._TextStyle, new GUILayoutOption[0]);
						this._TextStyle.padding.left = num5 + EBMonitorHUD.MONITOR_OFFSET_X;
						for (int k = 0; k < members2.Length; k++)
						{
							object memberValue2 = EBMonitorHUD.GetMemberValue(members2[k], instance2);
							if (memberValue2 != null)
							{
								GUILayout.BeginVertical(new GUILayoutOption[0]);
								if (memberValue2 is bool)
								{
									GUILayout.Label(members2[k].Name + ": " + memberValue2, this._TextStyle, new GUILayoutOption[0]);
								}
								else if (memberValue2 is Camera)
								{
									Camera camera = (Camera)memberValue2;
									if (camera != null)
									{
										string text = members2[k].Name + ":";
										string text2 = text;
										text = string.Concat(new object[]
										{
											text2,
											" zn: ",
											camera.nearClipPlane,
											" zf: ",
											camera.farClipPlane
										});
										text2 = text;
										text = string.Concat(new object[]
										{
											text2,
											" depth: ",
											camera.depth,
											" aspect: ",
											camera.aspect,
											" fov: ",
											camera.fieldOfView
										});
										GUILayout.Label(text, this._TextStyle, new GUILayoutOption[0]);
									}
								}
								else if (memberValue2 is Enum)
								{
									GUILayout.Label(members2[k].Name + ": " + memberValue2.ToString(), this._TextStyle, new GUILayoutOption[0]);
								}
								else if (memberValue2 is Vector2 || memberValue2 is Vector3 || memberValue2 is Vector4)
								{
									GUILayout.Label(members2[k].Name + ": " + memberValue2.ToString(), this._TextStyle, new GUILayoutOption[0]);
								}
								else if (memberValue2 is Matrix4x4)
								{
									GUILayout.Label(members2[k].Name + ":\n " + memberValue2.ToString(), this._TextStyle, new GUILayoutOption[0]);
								}
								else if (EBMonitorHUD.IsNumber(memberValue2))
								{
									GUILayout.Label(members2[k].Name + ": " + memberValue2, this._TextStyle, new GUILayoutOption[0]);
								}
								else if (EBMonitorHUD.IsNumberArray(memberValue2))
								{
									GUILayout.Label(members2[k].Name + ": " + memberValue2.ToString(), this._TextStyle, new GUILayoutOption[0]);
								}
								GUILayout.EndVertical();
							}
						}
						num5 = left + EBMonitorHUD.MONITOR_OFFSET_X;
						this._TextStyle.padding.left = left + EBMonitorHUD.MONITOR_OFFSET_X;
						GUILayout.Space(5f);
					}
				}
				catch
				{
					this._TextStyle.padding.left = left;
				}
			}
			GUILayout.EndScrollView();
			this._TextStyle.padding.left = left;
		}

		// Token: 0x06002C71 RID: 11377 RVA: 0x000B5628 File Offset: 0x000B3828
		public static bool IsNumber(object value)
		{
			return value is sbyte || value is byte || value is short || value is ushort || value is int || value is uint || value is long || value is ulong || value is float || value is double || value is decimal;
		}

		// Token: 0x06002C72 RID: 11378 RVA: 0x000B56B0 File Offset: 0x000B38B0
		public static bool IsNumberArray(object value)
		{
			return value is sbyte[] || value is byte[] || value is short[] || value is ushort[] || value is int[] || value is uint[] || value is long[] || value is ulong[] || value is float[] || value is double[] || value is decimal[];
		}

		// Token: 0x06002C73 RID: 11379 RVA: 0x000B5738 File Offset: 0x000B3938
		public static object GetMemberValue(MemberInfo member, object target)
		{
			MemberTypes memberType = member.MemberType;
			if (memberType != MemberTypes.Field)
			{
				if (memberType == MemberTypes.Property)
				{
					try
					{
						return ((PropertyInfo)member).GetValue(target, null);
					}
					catch (TargetParameterCountException ex)
					{
						Debug.LogError(ex.ToString(), new object[0]);
						return null;
					}
				}
				return null;
			}
			return ((FieldInfo)member).GetValue(target);
		}

		// Token: 0x04001AF7 RID: 6903
		private Dictionary<string, Type> _CommonGameObjects;

		// Token: 0x04001AF8 RID: 6904
		private Dictionary<string, Type> _GameTypes;

		// Token: 0x04001AF9 RID: 6905
		private Dictionary<string, bool> _ReflectGameTypes;

		// Token: 0x04001AFA RID: 6906
		private List<string> _ReflectGameKeys;

		// Token: 0x04001AFB RID: 6907
		private string _ClassString = string.Empty;

		// Token: 0x04001AFC RID: 6908
		private Type _Type;

		// Token: 0x04001AFD RID: 6909
		private MemberInfo[] _Members;

		// Token: 0x04001AFE RID: 6910
		private UnityEngine.Object[] _Instances;

		// Token: 0x04001AFF RID: 6911
		private string[] _InstanceLabels;

		// Token: 0x04001B00 RID: 6912
		private Assembly[] _Assemblies;

		// Token: 0x04001B01 RID: 6913
		private bool _ReflectBool = true;

		// Token: 0x04001B02 RID: 6914
		private bool _ReflectVector;

		// Token: 0x04001B03 RID: 6915
		private bool _ReflectMatrix;

		// Token: 0x04001B04 RID: 6916
		private bool _ReflectNumber = true;

		// Token: 0x04001B05 RID: 6917
		private bool _ReflectEnum = true;

		// Token: 0x04001B06 RID: 6918
		private bool _ReflectCamera;

		// Token: 0x04001B07 RID: 6919
		private bool _ReflectTexture;

		// Token: 0x04001B08 RID: 6920
		private bool _ReflectNumberArray;

		// Token: 0x04001B09 RID: 6921
		private bool _ReflectTextureArray;

		// Token: 0x04001B0A RID: 6922
		private EBMonitor _SetupMonitor = new EBMonitor();

		// Token: 0x04001B0B RID: 6923
		private List<EBMonitor> _Monitors = new List<EBMonitor>();

		// Token: 0x04001B0C RID: 6924
		private GUIStyle _ScrollbarStyle;

		// Token: 0x04001B0D RID: 6925
		private GUIStyle _TextureStyle;

		// Token: 0x04001B0E RID: 6926
		private GUIStyle _TextStyle;

		// Token: 0x04001B0F RID: 6927
		private GUIStyle _LabelStyle;

		// Token: 0x04001B10 RID: 6928
		private GUIStyle _ButtonStyle;

		// Token: 0x04001B11 RID: 6929
		private int _GUIWindowID = 1000;

		// Token: 0x04001B12 RID: 6930
		private Rect _GUIWindowRect = new Rect(0f, 0f, 0f, 0f);

		// Token: 0x04001B13 RID: 6931
		private static int MONITOR_OFFSET_X = 10;

		// Token: 0x04001B14 RID: 6932
		private static int MAX_DISPLAY_LEN = 26;

		// Token: 0x04001B15 RID: 6933
		private int _InstanceIDX = -1;

		// Token: 0x04001B16 RID: 6934
		private int _LastInstanceIdx = -1;

		// Token: 0x04001B17 RID: 6935
		public UnityEngine.Object Instance;

		// Token: 0x04001B18 RID: 6936
		public MemberInfo[] Members;
	}
}
