using System;
using UnityEngine;

// Token: 0x02000610 RID: 1552
public interface IGUIHelper
{
	// Token: 0x06002B69 RID: 11113
	Enum EnumField(string label, Enum selected);

	// Token: 0x06002B6A RID: 11114
	Color ColorField(string label, Color color);

	// Token: 0x06002B6B RID: 11115
	Vector3 Vector3Field(string label, Vector3 val);

	// Token: 0x06002B6C RID: 11116
	float FloatField(string label, float val);

	// Token: 0x06002B6D RID: 11117
	string TextField(string label, string val);

	// Token: 0x06002B6E RID: 11118
	UnityEngine.Object ObjectField(string label, Type type, UnityEngine.Object obj);
}
