using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;

// Token: 0x020004DE RID: 1246
public static class ShaderUtilInterface
{
	// Token: 0x060028D9 RID: 10457 RVA: 0x000F107C File Offset: 0x000EF27C
	static ShaderUtilInterface()
	{
		Assembly assembly = AppDomain.CurrentDomain.GetAssemblies().FirstOrDefault((Assembly a) => a.GetTypes().Any((Type t) => t.Name == "ShaderUtil"));
		if (assembly != null)
		{
			Type type = assembly.GetTypes().FirstOrDefault((Type t) => t.Name == "ShaderUtil");
			foreach (MethodInfo methodInfo in type.GetMethods(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic))
			{
				ShaderUtilInterface.methods[methodInfo.Name] = methodInfo;
			}
		}
	}

	// Token: 0x060028DA RID: 10458 RVA: 0x000F1128 File Offset: 0x000EF328
	public static List<Texture> GetTextures(this Material shader)
	{
		List<Texture> list = new List<Texture>();
		int propertyCount = shader.GetPropertyCount();
		for (int i = 0; i < propertyCount; i++)
		{
			if (shader.GetPropertyType(i) == 4)
			{
				list.Add((Texture)shader.GetProperty(i));
			}
		}
		return list;
	}

	// Token: 0x060028DB RID: 10459 RVA: 0x000F1174 File Offset: 0x000EF374
	public static int GetPropertyCount(this Material shader)
	{
		return ShaderUtilInterface.Call<int>("GetPropertyCount", new object[]
		{
			shader.shader
		});
	}

	// Token: 0x060028DC RID: 10460 RVA: 0x000F1190 File Offset: 0x000EF390
	public static int GetPropertyType(this Material shader, int index)
	{
		return ShaderUtilInterface.Call<int>("GetPropertyType", new object[]
		{
			shader.shader,
			index
		});
	}

	// Token: 0x060028DD RID: 10461 RVA: 0x000F11C0 File Offset: 0x000EF3C0
	public static string GetPropertyName(this Material shader, int index)
	{
		return ShaderUtilInterface.Call<string>("GetPropertyName", new object[]
		{
			shader.shader,
			index
		});
	}

	// Token: 0x060028DE RID: 10462 RVA: 0x000F11F0 File Offset: 0x000EF3F0
	public static void SetProperty(this Material material, int index, object value)
	{
		string propertyName = material.GetPropertyName(index);
		switch (material.GetPropertyType(index))
		{
		case 0:
			material.SetColor(propertyName, (Color)value);
			break;
		case 1:
			material.SetVector(propertyName, (Vector4)value);
			break;
		case 2:
			material.SetFloat(propertyName, (float)value);
			break;
		case 3:
			material.SetFloat(propertyName, (float)value);
			break;
		case 4:
			material.SetTexture(propertyName, (Texture)value);
			break;
		}
	}

	// Token: 0x060028DF RID: 10463 RVA: 0x000F1288 File Offset: 0x000EF488
	public static object GetProperty(this Material material, int index)
	{
		string propertyName = material.GetPropertyName(index);
		switch (material.GetPropertyType(index))
		{
		case 0:
			return material.GetColor(propertyName);
		case 1:
			return material.GetVector(propertyName);
		case 2:
		case 3:
			return material.GetFloat(propertyName);
		case 4:
			return material.GetTexture(propertyName);
		default:
			return null;
		}
	}

	// Token: 0x060028E0 RID: 10464 RVA: 0x000F12F8 File Offset: 0x000EF4F8
	public static T Call<T>(string name, params object[] parameters)
	{
		return (T)((object)ShaderUtilInterface.methods[name].Invoke(null, parameters));
	}

	// Token: 0x040032A9 RID: 12969
	public static Dictionary<string, MethodInfo> methods = new Dictionary<string, MethodInfo>();
}
