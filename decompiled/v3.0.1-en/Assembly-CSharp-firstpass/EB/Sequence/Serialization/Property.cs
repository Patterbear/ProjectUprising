using System;
using UnityEngine;

namespace EB.Sequence.Serialization
{
	// Token: 0x02000461 RID: 1121
	[Serializable]
	public class Property : ICloneable
	{
		// Token: 0x170002FD RID: 765
		// (get) Token: 0x06001B10 RID: 6928 RVA: 0x000739F0 File Offset: 0x00071BF0
		// (set) Token: 0x06001B11 RID: 6929 RVA: 0x00073A10 File Offset: 0x00071C10
		public Vector2 vector2Value
		{
			get
			{
				return new Vector2(this.vector4Value.x, this.vector4Value.y);
			}
			set
			{
				this.vector4Value = new Vector4(value.x, value.y, 0f, 0f);
			}
		}

		// Token: 0x170002FE RID: 766
		// (get) Token: 0x06001B12 RID: 6930 RVA: 0x00073A38 File Offset: 0x00071C38
		// (set) Token: 0x06001B13 RID: 6931 RVA: 0x00073A6C File Offset: 0x00071C6C
		public Vector3 vector3Value
		{
			get
			{
				return new Vector3(this.vector4Value.x, this.vector4Value.y, this.vector4Value.z);
			}
			set
			{
				this.vector4Value = new Vector4(value.x, value.y, value.z, 0f);
			}
		}

		// Token: 0x170002FF RID: 767
		// (get) Token: 0x06001B14 RID: 6932 RVA: 0x00073A94 File Offset: 0x00071C94
		// (set) Token: 0x06001B15 RID: 6933 RVA: 0x00073B44 File Offset: 0x00071D44
		public object Value
		{
			get
			{
				switch (this.type)
				{
				case PropertyType.Int:
					return this.intValue;
				case PropertyType.Float:
					return this.floatValue;
				case PropertyType.String:
					return this.stringValue;
				case PropertyType.GameObject:
					return this.gameObjectValue;
				case PropertyType.Boolean:
					return this.intValue != 0;
				case PropertyType.Color:
					return this.colorValue;
				case PropertyType.Vector2:
					return this.vector2Value;
				case PropertyType.Vector3:
					return this.vector3Value;
				case PropertyType.Vector4:
					return this.vector4Value;
				default:
					return null;
				}
			}
			set
			{
				switch (this.type)
				{
				case PropertyType.Int:
					this.intValue = (int)value;
					break;
				case PropertyType.Float:
					this.floatValue = (float)value;
					break;
				case PropertyType.String:
					this.stringValue = (string)value;
					break;
				case PropertyType.GameObject:
					this.gameObjectValue = (GameObject)value;
					break;
				case PropertyType.Boolean:
				{
					bool flag = (bool)value;
					this.intValue = ((!flag) ? 0 : 1);
					break;
				}
				case PropertyType.Color:
				{
					Color color = (Color)value;
					this.vector4Value = new Vector4(color.r, color.g, color.b, color.a);
					this.colorValue = color;
					break;
				}
				case PropertyType.Vector2:
					this.vector2Value = (Vector2)value;
					break;
				case PropertyType.Vector3:
					this.vector3Value = (Vector3)value;
					break;
				case PropertyType.Vector4:
					this.vector4Value = (Vector4)value;
					break;
				}
			}
		}

		// Token: 0x06001B16 RID: 6934 RVA: 0x00073C5C File Offset: 0x00071E5C
		public object Clone()
		{
			return base.MemberwiseClone();
		}

		// Token: 0x04001268 RID: 4712
		public PropertyType type;

		// Token: 0x04001269 RID: 4713
		public string name;

		// Token: 0x0400126A RID: 4714
		public int intValue;

		// Token: 0x0400126B RID: 4715
		public float floatValue;

		// Token: 0x0400126C RID: 4716
		public string stringValue = string.Empty;

		// Token: 0x0400126D RID: 4717
		public GameObject gameObjectValue;

		// Token: 0x0400126E RID: 4718
		public Color colorValue = default(Color);

		// Token: 0x0400126F RID: 4719
		public Vector4 vector4Value = Vector4.zero;
	}
}
