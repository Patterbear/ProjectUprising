using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using EB;
using UnityEngine;

// Token: 0x02000464 RID: 1124
public abstract class ModelCatalog<T> where T : BaseDataModel
{
	// Token: 0x06002453 RID: 9299 RVA: 0x000DCDB0 File Offset: 0x000DAFB0
	public ModelCatalog()
	{
		ModelCatalog<T>._modelCatalogs[typeof(T)] = this;
	}

	// Token: 0x06002455 RID: 9301 RVA: 0x000DCDE4 File Offset: 0x000DAFE4
	public static ModelCatalog<T> GetCatalog()
	{
		if (!ModelCatalog<T>._modelCatalogs.ContainsKey(typeof(T)))
		{
			foreach (Type type in Assembly.GetAssembly(typeof(T)).GetTypes())
			{
				if (!type.IsAbstract && type.IsSubclassOf(typeof(ModelCatalog<T>)))
				{
					ModelCatalog<T>._modelCatalogs[typeof(T)] = type.GetConstructor(Type.EmptyTypes).Invoke(null);
				}
			}
		}
		return (ModelCatalog<T>)ModelCatalog<T>._modelCatalogs[typeof(T)];
	}

	// Token: 0x06002456 RID: 9302 RVA: 0x000DCE98 File Offset: 0x000DB098
	public T GetModel(string name)
	{
		return ModelLoader.Instance.GetDataModel<T>(name);
	}

	// Token: 0x06002457 RID: 9303 RVA: 0x000DCEA8 File Offset: 0x000DB0A8
	public T GetModel(int id)
	{
		return ModelLoader.Instance.GetDataModel<T>(id);
	}

	// Token: 0x06002458 RID: 9304 RVA: 0x000DCEB8 File Offset: 0x000DB0B8
	public virtual List<T> LoadAndGetAllModels()
	{
		List<T> list = new List<T>();
		try
		{
			UnityEngine.Object[] array = FusionLoader.LoadAll<T>(this.GetAssetPath(), eFileExtension.ASSET);
			for (int i = 0; i < array.Length; i++)
			{
				list.Add((T)((object)array[i]));
			}
		}
		catch (Exception ex)
		{
			UnityEngine.Debug.LogWarning(ex.Message);
		}
		return list;
	}

	// Token: 0x06002459 RID: 9305 RVA: 0x000DCF30 File Offset: 0x000DB130
	public void CallbackAllModels(Assets.AssetCallback assetCallback)
	{
		FusionLoader.CallbackAll(this.GetAssetPath(), typeof(T), assetCallback, eFileExtension.ASSET, true);
	}

	// Token: 0x0600245A RID: 9306 RVA: 0x000DCF58 File Offset: 0x000DB158
	public static string GetDefaultAssetPath()
	{
		return "Bundles/DataModels/";
	}

	// Token: 0x0600245B RID: 9307 RVA: 0x000DCF60 File Offset: 0x000DB160
	public virtual string GetAssetPath()
	{
		return ModelCatalog<T>.GetDefaultAssetPath();
	}

	// Token: 0x0600245C RID: 9308 RVA: 0x000DCF68 File Offset: 0x000DB168
	public OrderedHashtable GetAllServerData()
	{
		return this.GetAllServerData(new ModelCatalog<T>.GetServerDataDelegate(this.GetServerDataFromModel));
	}

	// Token: 0x0600245D RID: 9309 RVA: 0x000DCF7C File Offset: 0x000DB17C
	protected OrderedHashtable GetAllServerData(ModelCatalog<T>.GetServerDataDelegate getFunction)
	{
		OrderedHashtable orderedHashtable = new OrderedHashtable();
		List<T> list = this.LoadAndGetAllModels();
		for (int i = 0; i < list.Count; i++)
		{
			BaseDataModel baseDataModel = list[i];
			try
			{
				if (baseDataModel.ShouldBeExported)
				{
					orderedHashtable[baseDataModel.GetId()] = getFunction(baseDataModel);
				}
			}
			catch (Exception ex)
			{
				string message = string.Concat(new object[]
				{
					"[ModelCatalog] There is a problem with a data model (",
					baseDataModel.GetType(),
					"): ",
					baseDataModel.GetName(),
					" : ",
					baseDataModel.GetId()
				});
				UnityEngine.Debug.LogError(message);
				throw ex;
			}
		}
		return orderedHashtable;
	}

	// Token: 0x0600245E RID: 9310 RVA: 0x000DD058 File Offset: 0x000DB258
	private OrderedHashtable GetServerDataFromModel(BaseDataModel model)
	{
		return model.GetServerData();
	}

	// Token: 0x0600245F RID: 9311 RVA: 0x000DD060 File Offset: 0x000DB260
	public string GetJSONData()
	{
		OrderedHashtable allServerData = this.GetAllServerData();
		return JSON.Stringify(allServerData);
	}

	// Token: 0x06002460 RID: 9312 RVA: 0x000DD07C File Offset: 0x000DB27C
	public string GetModelDataDump()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("Name,Id");
		List<T> list = this.LoadAndGetAllModels();
		for (int i = 0; i < list.Count; i++)
		{
			T t = list[i];
			stringBuilder.AppendLine(t.GetName() + "," + t.GetId());
		}
		return stringBuilder.ToString();
	}

	// Token: 0x04003016 RID: 12310
	public const int InvalidModelID = 0;

	// Token: 0x04003017 RID: 12311
	protected readonly int UNLOAD_COUNT = 50;

	// Token: 0x04003018 RID: 12312
	public static Dictionary<Type, object> _modelCatalogs = new Dictionary<Type, object>();

	// Token: 0x02000B4F RID: 2895
	// (Invoke) Token: 0x06005878 RID: 22648
	protected delegate OrderedHashtable GetServerDataDelegate(BaseDataModel model);
}
