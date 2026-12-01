using System;
using System.Collections.Generic;
using com.amazon.device.iap.cpt.json;

namespace com.amazon.device.iap.cpt
{
	// Token: 0x02000032 RID: 50
	public sealed class ProductData : Jsonable
	{
		// Token: 0x17000045 RID: 69
		// (get) Token: 0x060001B5 RID: 437 RVA: 0x00007214 File Offset: 0x00005414
		// (set) Token: 0x060001B6 RID: 438 RVA: 0x0000721C File Offset: 0x0000541C
		public string Sku { get; set; }

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x060001B7 RID: 439 RVA: 0x00007228 File Offset: 0x00005428
		// (set) Token: 0x060001B8 RID: 440 RVA: 0x00007230 File Offset: 0x00005430
		public string ProductType { get; set; }

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x060001B9 RID: 441 RVA: 0x0000723C File Offset: 0x0000543C
		// (set) Token: 0x060001BA RID: 442 RVA: 0x00007244 File Offset: 0x00005444
		public string Price { get; set; }

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x060001BB RID: 443 RVA: 0x00007250 File Offset: 0x00005450
		// (set) Token: 0x060001BC RID: 444 RVA: 0x00007258 File Offset: 0x00005458
		public string Title { get; set; }

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x060001BD RID: 445 RVA: 0x00007264 File Offset: 0x00005464
		// (set) Token: 0x060001BE RID: 446 RVA: 0x0000726C File Offset: 0x0000546C
		public string Description { get; set; }

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x060001BF RID: 447 RVA: 0x00007278 File Offset: 0x00005478
		// (set) Token: 0x060001C0 RID: 448 RVA: 0x00007280 File Offset: 0x00005480
		public string SmallIconUrl { get; set; }

		// Token: 0x060001C1 RID: 449 RVA: 0x0000728C File Offset: 0x0000548C
		public string ToJson()
		{
			string result;
			try
			{
				Dictionary<string, object> objectDictionary = this.GetObjectDictionary();
				result = Json.Serialize(objectDictionary);
			}
			catch (ApplicationException inner)
			{
				throw new AmazonException("Error encountered while Jsoning", inner);
			}
			return result;
		}

		// Token: 0x060001C2 RID: 450 RVA: 0x000072E0 File Offset: 0x000054E0
		public override Dictionary<string, object> GetObjectDictionary()
		{
			Dictionary<string, object> result;
			try
			{
				result = new Dictionary<string, object>
				{
					{
						"sku",
						this.Sku
					},
					{
						"productType",
						this.ProductType
					},
					{
						"price",
						this.Price
					},
					{
						"title",
						this.Title
					},
					{
						"description",
						this.Description
					},
					{
						"smallIconUrl",
						this.SmallIconUrl
					}
				};
			}
			catch (ApplicationException inner)
			{
				throw new AmazonException("Error encountered while getting object dictionary", inner);
			}
			return result;
		}

		// Token: 0x060001C3 RID: 451 RVA: 0x00007394 File Offset: 0x00005594
		public static ProductData CreateFromDictionary(Dictionary<string, object> jsonMap)
		{
			ProductData result;
			try
			{
				if (jsonMap == null)
				{
					result = null;
				}
				else
				{
					ProductData productData = new ProductData();
					if (jsonMap.ContainsKey("sku"))
					{
						productData.Sku = (string)jsonMap["sku"];
					}
					if (jsonMap.ContainsKey("productType"))
					{
						productData.ProductType = (string)jsonMap["productType"];
					}
					if (jsonMap.ContainsKey("price"))
					{
						productData.Price = (string)jsonMap["price"];
					}
					if (jsonMap.ContainsKey("title"))
					{
						productData.Title = (string)jsonMap["title"];
					}
					if (jsonMap.ContainsKey("description"))
					{
						productData.Description = (string)jsonMap["description"];
					}
					if (jsonMap.ContainsKey("smallIconUrl"))
					{
						productData.SmallIconUrl = (string)jsonMap["smallIconUrl"];
					}
					result = productData;
				}
			}
			catch (ApplicationException inner)
			{
				throw new AmazonException("Error encountered while creating Object from dicionary", inner);
			}
			return result;
		}

		// Token: 0x060001C4 RID: 452 RVA: 0x000074D4 File Offset: 0x000056D4
		public static ProductData CreateFromJson(string jsonMessage)
		{
			ProductData result;
			try
			{
				Dictionary<string, object> jsonMap = Json.Deserialize(jsonMessage) as Dictionary<string, object>;
				Jsonable.CheckForErrors(jsonMap);
				result = ProductData.CreateFromDictionary(jsonMap);
			}
			catch (ApplicationException inner)
			{
				throw new AmazonException("Error encountered while UnJsoning", inner);
			}
			return result;
		}

		// Token: 0x060001C5 RID: 453 RVA: 0x00007534 File Offset: 0x00005734
		public static Dictionary<string, ProductData> MapFromJson(Dictionary<string, object> jsonMap)
		{
			Dictionary<string, ProductData> dictionary = new Dictionary<string, ProductData>();
			foreach (KeyValuePair<string, object> keyValuePair in jsonMap)
			{
				ProductData value = ProductData.CreateFromDictionary(keyValuePair.Value as Dictionary<string, object>);
				dictionary.Add(keyValuePair.Key, value);
			}
			return dictionary;
		}

		// Token: 0x060001C6 RID: 454 RVA: 0x000075B8 File Offset: 0x000057B8
		public static List<ProductData> ListFromJson(List<object> array)
		{
			List<ProductData> list = new List<ProductData>();
			foreach (object obj in array)
			{
				list.Add(ProductData.CreateFromDictionary(obj as Dictionary<string, object>));
			}
			return list;
		}
	}
}
