using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using com.amazon.device.iap.cpt.json;
using UnityEngine;

namespace com.amazon.device.iap.cpt
{
	// Token: 0x02000020 RID: 32
	public abstract class AmazonIapV2Impl : MonoBehaviour, IAmazonIapV2
	{
		// Token: 0x060000EC RID: 236 RVA: 0x000051C8 File Offset: 0x000033C8
		private AmazonIapV2Impl()
		{
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x060000EE RID: 238 RVA: 0x00005208 File Offset: 0x00003408
		public static IAmazonIapV2 Instance
		{
			get
			{
				return AmazonIapV2Impl.Builder.instance;
			}
		}

		// Token: 0x060000EF RID: 239 RVA: 0x00005210 File Offset: 0x00003410
		public static void callback(string jsonMessage)
		{
			try
			{
				AmazonIapV2Impl.logger.Debug("Executing callback");
				Dictionary<string, object> dictionary = Json.Deserialize(jsonMessage) as Dictionary<string, object>;
				string callerId = dictionary["callerId"] as string;
				Dictionary<string, object> response = dictionary["response"] as Dictionary<string, object>;
				AmazonIapV2Impl.callbackCaller(response, callerId);
			}
			catch (KeyNotFoundException inner)
			{
				AmazonIapV2Impl.logger.Debug("callerId not found in callback");
				throw new AmazonException("Internal Error: Unknown callback id", inner);
			}
			catch (AmazonException ex)
			{
				AmazonIapV2Impl.logger.Debug("Async call threw exception: " + ex.ToString());
			}
		}

		// Token: 0x060000F0 RID: 240 RVA: 0x000052E0 File Offset: 0x000034E0
		private static void callbackCaller(Dictionary<string, object> response, string callerId)
		{
			IDelegator delegator = null;
			try
			{
				Jsonable.CheckForErrors(response);
				object obj = AmazonIapV2Impl.callbackLock;
				lock (obj)
				{
					delegator = AmazonIapV2Impl.callbackDictionary[callerId];
					AmazonIapV2Impl.callbackDictionary.Remove(callerId);
					delegator.ExecuteSuccess(response);
				}
			}
			catch (AmazonException e)
			{
				object obj2 = AmazonIapV2Impl.callbackLock;
				lock (obj2)
				{
					if (delegator == null)
					{
						delegator = AmazonIapV2Impl.callbackDictionary[callerId];
					}
					AmazonIapV2Impl.callbackDictionary.Remove(callerId);
					delegator.ExecuteError(e);
				}
			}
		}

		// Token: 0x060000F1 RID: 241 RVA: 0x000053C0 File Offset: 0x000035C0
		public static void FireEvent(string jsonMessage)
		{
			try
			{
				AmazonIapV2Impl.logger.Debug("eventReceived");
				Dictionary<string, object> dictionary = Json.Deserialize(jsonMessage) as Dictionary<string, object>;
				string key = dictionary["eventId"] as string;
				Dictionary<string, object> dictionary2 = null;
				if (dictionary.ContainsKey("response"))
				{
					dictionary2 = (dictionary["response"] as Dictionary<string, object>);
					Jsonable.CheckForErrors(dictionary2);
				}
				object obj = AmazonIapV2Impl.eventLock;
				lock (obj)
				{
					foreach (IDelegator delegator in AmazonIapV2Impl.eventListeners[key])
					{
						if (dictionary2 != null)
						{
							delegator.ExecuteSuccess(dictionary2);
						}
						else
						{
							delegator.ExecuteSuccess();
						}
					}
				}
			}
			catch (AmazonException ex)
			{
				AmazonIapV2Impl.logger.Debug("Event call threw exception: " + ex.ToString());
			}
		}

		// Token: 0x060000F2 RID: 242
		public abstract RequestOutput GetUserData();

		// Token: 0x060000F3 RID: 243
		public abstract RequestOutput Purchase(SkuInput skuInput);

		// Token: 0x060000F4 RID: 244
		public abstract RequestOutput GetProductData(SkusInput skusInput);

		// Token: 0x060000F5 RID: 245
		public abstract RequestOutput GetPurchaseUpdates(ResetInput resetInput);

		// Token: 0x060000F6 RID: 246
		public abstract void NotifyFulfillment(NotifyFulfillmentInput notifyFulfillmentInput);

		// Token: 0x060000F7 RID: 247
		public abstract void UnityFireEvent(string jsonMessage);

		// Token: 0x060000F8 RID: 248
		public abstract void AddGetUserDataResponseListener(GetUserDataResponseDelegate responseDelegate);

		// Token: 0x060000F9 RID: 249
		public abstract void RemoveGetUserDataResponseListener(GetUserDataResponseDelegate responseDelegate);

		// Token: 0x060000FA RID: 250
		public abstract void AddPurchaseResponseListener(PurchaseResponseDelegate responseDelegate);

		// Token: 0x060000FB RID: 251
		public abstract void RemovePurchaseResponseListener(PurchaseResponseDelegate responseDelegate);

		// Token: 0x060000FC RID: 252
		public abstract void AddGetProductDataResponseListener(GetProductDataResponseDelegate responseDelegate);

		// Token: 0x060000FD RID: 253
		public abstract void RemoveGetProductDataResponseListener(GetProductDataResponseDelegate responseDelegate);

		// Token: 0x060000FE RID: 254
		public abstract void AddGetPurchaseUpdatesResponseListener(GetPurchaseUpdatesResponseDelegate responseDelegate);

		// Token: 0x060000FF RID: 255
		public abstract void RemoveGetPurchaseUpdatesResponseListener(GetPurchaseUpdatesResponseDelegate responseDelegate);

		// Token: 0x04000074 RID: 116
		private static AmazonLogger logger;

		// Token: 0x04000075 RID: 117
		private static readonly Dictionary<string, IDelegator> callbackDictionary = new Dictionary<string, IDelegator>();

		// Token: 0x04000076 RID: 118
		private static readonly object callbackLock = new object();

		// Token: 0x04000077 RID: 119
		private static readonly Dictionary<string, List<IDelegator>> eventListeners = new Dictionary<string, List<IDelegator>>();

		// Token: 0x04000078 RID: 120
		private static readonly object eventLock = new object();

		// Token: 0x02000021 RID: 33
		private abstract class AmazonIapV2Base : AmazonIapV2Impl
		{
			// Token: 0x06000100 RID: 256 RVA: 0x00005508 File Offset: 0x00003708
			public AmazonIapV2Base()
			{
				AmazonIapV2Impl.logger = new AmazonLogger(base.GetType().Name);
			}

			// Token: 0x06000102 RID: 258 RVA: 0x0000553C File Offset: 0x0000373C
			protected void Start()
			{
				if (AmazonIapV2Impl.AmazonIapV2Base.startCalled)
				{
					return;
				}
				object obj = AmazonIapV2Impl.AmazonIapV2Base.startLock;
				lock (obj)
				{
					if (!AmazonIapV2Impl.AmazonIapV2Base.startCalled)
					{
						this.Init();
						this.RegisterCallback();
						this.RegisterEventListener();
						this.RegisterCrossPlatformTool();
						AmazonIapV2Impl.AmazonIapV2Base.startCalled = true;
					}
				}
			}

			// Token: 0x06000103 RID: 259
			protected abstract void Init();

			// Token: 0x06000104 RID: 260
			protected abstract void RegisterCallback();

			// Token: 0x06000105 RID: 261
			protected abstract void RegisterEventListener();

			// Token: 0x06000106 RID: 262
			protected abstract void RegisterCrossPlatformTool();

			// Token: 0x06000107 RID: 263 RVA: 0x000055B8 File Offset: 0x000037B8
			public override void UnityFireEvent(string jsonMessage)
			{
				AmazonIapV2Impl.FireEvent(jsonMessage);
			}

			// Token: 0x06000108 RID: 264 RVA: 0x000055C0 File Offset: 0x000037C0
			public override RequestOutput GetUserData()
			{
				this.Start();
				return RequestOutput.CreateFromJson(this.GetUserDataJson("{}"));
			}

			// Token: 0x06000109 RID: 265 RVA: 0x000055D8 File Offset: 0x000037D8
			private string GetUserDataJson(string jsonMessage)
			{
				Stopwatch stopwatch = new Stopwatch();
				stopwatch.Start();
				string result = this.NativeGetUserDataJson(jsonMessage);
				stopwatch.Stop();
				AmazonIapV2Impl.logger.Debug(string.Format("Successfully called native code in {0} ms", stopwatch.ElapsedMilliseconds));
				return result;
			}

			// Token: 0x0600010A RID: 266
			protected abstract string NativeGetUserDataJson(string jsonMessage);

			// Token: 0x0600010B RID: 267 RVA: 0x00005620 File Offset: 0x00003820
			public override RequestOutput Purchase(SkuInput skuInput)
			{
				this.Start();
				return RequestOutput.CreateFromJson(this.PurchaseJson(skuInput.ToJson()));
			}

			// Token: 0x0600010C RID: 268 RVA: 0x0000563C File Offset: 0x0000383C
			private string PurchaseJson(string jsonMessage)
			{
				Stopwatch stopwatch = new Stopwatch();
				stopwatch.Start();
				string result = this.NativePurchaseJson(jsonMessage);
				stopwatch.Stop();
				AmazonIapV2Impl.logger.Debug(string.Format("Successfully called native code in {0} ms", stopwatch.ElapsedMilliseconds));
				return result;
			}

			// Token: 0x0600010D RID: 269
			protected abstract string NativePurchaseJson(string jsonMessage);

			// Token: 0x0600010E RID: 270 RVA: 0x00005684 File Offset: 0x00003884
			public override RequestOutput GetProductData(SkusInput skusInput)
			{
				this.Start();
				return RequestOutput.CreateFromJson(this.GetProductDataJson(skusInput.ToJson()));
			}

			// Token: 0x0600010F RID: 271 RVA: 0x000056A0 File Offset: 0x000038A0
			private string GetProductDataJson(string jsonMessage)
			{
				Stopwatch stopwatch = new Stopwatch();
				stopwatch.Start();
				string result = this.NativeGetProductDataJson(jsonMessage);
				stopwatch.Stop();
				AmazonIapV2Impl.logger.Debug(string.Format("Successfully called native code in {0} ms", stopwatch.ElapsedMilliseconds));
				return result;
			}

			// Token: 0x06000110 RID: 272
			protected abstract string NativeGetProductDataJson(string jsonMessage);

			// Token: 0x06000111 RID: 273 RVA: 0x000056E8 File Offset: 0x000038E8
			public override RequestOutput GetPurchaseUpdates(ResetInput resetInput)
			{
				this.Start();
				return RequestOutput.CreateFromJson(this.GetPurchaseUpdatesJson(resetInput.ToJson()));
			}

			// Token: 0x06000112 RID: 274 RVA: 0x00005704 File Offset: 0x00003904
			private string GetPurchaseUpdatesJson(string jsonMessage)
			{
				Stopwatch stopwatch = new Stopwatch();
				stopwatch.Start();
				string result = this.NativeGetPurchaseUpdatesJson(jsonMessage);
				stopwatch.Stop();
				AmazonIapV2Impl.logger.Debug(string.Format("Successfully called native code in {0} ms", stopwatch.ElapsedMilliseconds));
				return result;
			}

			// Token: 0x06000113 RID: 275
			protected abstract string NativeGetPurchaseUpdatesJson(string jsonMessage);

			// Token: 0x06000114 RID: 276 RVA: 0x0000574C File Offset: 0x0000394C
			public override void NotifyFulfillment(NotifyFulfillmentInput notifyFulfillmentInput)
			{
				this.Start();
				Jsonable.CheckForErrors(Json.Deserialize(this.NotifyFulfillmentJson(notifyFulfillmentInput.ToJson())) as Dictionary<string, object>);
			}

			// Token: 0x06000115 RID: 277 RVA: 0x0000577C File Offset: 0x0000397C
			private string NotifyFulfillmentJson(string jsonMessage)
			{
				Stopwatch stopwatch = new Stopwatch();
				stopwatch.Start();
				string result = this.NativeNotifyFulfillmentJson(jsonMessage);
				stopwatch.Stop();
				AmazonIapV2Impl.logger.Debug(string.Format("Successfully called native code in {0} ms", stopwatch.ElapsedMilliseconds));
				return result;
			}

			// Token: 0x06000116 RID: 278
			protected abstract string NativeNotifyFulfillmentJson(string jsonMessage);

			// Token: 0x06000117 RID: 279 RVA: 0x000057C4 File Offset: 0x000039C4
			public override void AddGetUserDataResponseListener(GetUserDataResponseDelegate responseDelegate)
			{
				this.Start();
				string key = "getUserDataResponse";
				object eventLock = AmazonIapV2Impl.eventLock;
				lock (eventLock)
				{
					if (AmazonIapV2Impl.eventListeners.ContainsKey(key))
					{
						AmazonIapV2Impl.eventListeners[key].Add(new GetUserDataResponseDelegator(responseDelegate));
					}
					else
					{
						List<IDelegator> list = new List<IDelegator>();
						list.Add(new GetUserDataResponseDelegator(responseDelegate));
						AmazonIapV2Impl.eventListeners.Add(key, list);
					}
				}
			}

			// Token: 0x06000118 RID: 280 RVA: 0x0000585C File Offset: 0x00003A5C
			public override void RemoveGetUserDataResponseListener(GetUserDataResponseDelegate responseDelegate)
			{
				this.Start();
				string key = "getUserDataResponse";
				object eventLock = AmazonIapV2Impl.eventLock;
				lock (eventLock)
				{
					if (AmazonIapV2Impl.eventListeners.ContainsKey(key))
					{
						foreach (IDelegator delegator in AmazonIapV2Impl.eventListeners[key])
						{
							GetUserDataResponseDelegator getUserDataResponseDelegator = (GetUserDataResponseDelegator)delegator;
							if (getUserDataResponseDelegator.responseDelegate == responseDelegate)
							{
								AmazonIapV2Impl.eventListeners[key].Remove(getUserDataResponseDelegator);
								break;
							}
						}
					}
				}
			}

			// Token: 0x06000119 RID: 281 RVA: 0x0000593C File Offset: 0x00003B3C
			public override void AddPurchaseResponseListener(PurchaseResponseDelegate responseDelegate)
			{
				this.Start();
				string key = "purchaseResponse";
				object eventLock = AmazonIapV2Impl.eventLock;
				lock (eventLock)
				{
					if (AmazonIapV2Impl.eventListeners.ContainsKey(key))
					{
						AmazonIapV2Impl.eventListeners[key].Add(new PurchaseResponseDelegator(responseDelegate));
					}
					else
					{
						List<IDelegator> list = new List<IDelegator>();
						list.Add(new PurchaseResponseDelegator(responseDelegate));
						AmazonIapV2Impl.eventListeners.Add(key, list);
					}
				}
			}

			// Token: 0x0600011A RID: 282 RVA: 0x000059D4 File Offset: 0x00003BD4
			public override void RemovePurchaseResponseListener(PurchaseResponseDelegate responseDelegate)
			{
				this.Start();
				string key = "purchaseResponse";
				object eventLock = AmazonIapV2Impl.eventLock;
				lock (eventLock)
				{
					if (AmazonIapV2Impl.eventListeners.ContainsKey(key))
					{
						foreach (IDelegator delegator in AmazonIapV2Impl.eventListeners[key])
						{
							PurchaseResponseDelegator purchaseResponseDelegator = (PurchaseResponseDelegator)delegator;
							if (purchaseResponseDelegator.responseDelegate == responseDelegate)
							{
								AmazonIapV2Impl.eventListeners[key].Remove(purchaseResponseDelegator);
								break;
							}
						}
					}
				}
			}

			// Token: 0x0600011B RID: 283 RVA: 0x00005AB4 File Offset: 0x00003CB4
			public override void AddGetProductDataResponseListener(GetProductDataResponseDelegate responseDelegate)
			{
				this.Start();
				string key = "getProductDataResponse";
				object eventLock = AmazonIapV2Impl.eventLock;
				lock (eventLock)
				{
					if (AmazonIapV2Impl.eventListeners.ContainsKey(key))
					{
						AmazonIapV2Impl.eventListeners[key].Add(new GetProductDataResponseDelegator(responseDelegate));
					}
					else
					{
						List<IDelegator> list = new List<IDelegator>();
						list.Add(new GetProductDataResponseDelegator(responseDelegate));
						AmazonIapV2Impl.eventListeners.Add(key, list);
					}
				}
			}

			// Token: 0x0600011C RID: 284 RVA: 0x00005B4C File Offset: 0x00003D4C
			public override void RemoveGetProductDataResponseListener(GetProductDataResponseDelegate responseDelegate)
			{
				this.Start();
				string key = "getProductDataResponse";
				object eventLock = AmazonIapV2Impl.eventLock;
				lock (eventLock)
				{
					if (AmazonIapV2Impl.eventListeners.ContainsKey(key))
					{
						foreach (IDelegator delegator in AmazonIapV2Impl.eventListeners[key])
						{
							GetProductDataResponseDelegator getProductDataResponseDelegator = (GetProductDataResponseDelegator)delegator;
							if (getProductDataResponseDelegator.responseDelegate == responseDelegate)
							{
								AmazonIapV2Impl.eventListeners[key].Remove(getProductDataResponseDelegator);
								break;
							}
						}
					}
				}
			}

			// Token: 0x0600011D RID: 285 RVA: 0x00005C2C File Offset: 0x00003E2C
			public override void AddGetPurchaseUpdatesResponseListener(GetPurchaseUpdatesResponseDelegate responseDelegate)
			{
				this.Start();
				string key = "getPurchaseUpdatesResponse";
				object eventLock = AmazonIapV2Impl.eventLock;
				lock (eventLock)
				{
					if (AmazonIapV2Impl.eventListeners.ContainsKey(key))
					{
						AmazonIapV2Impl.eventListeners[key].Add(new GetPurchaseUpdatesResponseDelegator(responseDelegate));
					}
					else
					{
						List<IDelegator> list = new List<IDelegator>();
						list.Add(new GetPurchaseUpdatesResponseDelegator(responseDelegate));
						AmazonIapV2Impl.eventListeners.Add(key, list);
					}
				}
			}

			// Token: 0x0600011E RID: 286 RVA: 0x00005CC4 File Offset: 0x00003EC4
			public override void RemoveGetPurchaseUpdatesResponseListener(GetPurchaseUpdatesResponseDelegate responseDelegate)
			{
				this.Start();
				string key = "getPurchaseUpdatesResponse";
				object eventLock = AmazonIapV2Impl.eventLock;
				lock (eventLock)
				{
					if (AmazonIapV2Impl.eventListeners.ContainsKey(key))
					{
						foreach (IDelegator delegator in AmazonIapV2Impl.eventListeners[key])
						{
							GetPurchaseUpdatesResponseDelegator getPurchaseUpdatesResponseDelegator = (GetPurchaseUpdatesResponseDelegator)delegator;
							if (getPurchaseUpdatesResponseDelegator.responseDelegate == responseDelegate)
							{
								AmazonIapV2Impl.eventListeners[key].Remove(getPurchaseUpdatesResponseDelegator);
								break;
							}
						}
					}
				}
			}

			// Token: 0x04000079 RID: 121
			private static readonly object startLock = new object();

			// Token: 0x0400007A RID: 122
			private static volatile bool startCalled = false;
		}

		// Token: 0x02000022 RID: 34
		private class AmazonIapV2Default : AmazonIapV2Impl.AmazonIapV2Base
		{
			// Token: 0x06000120 RID: 288 RVA: 0x00005DAC File Offset: 0x00003FAC
			protected override void Init()
			{
			}

			// Token: 0x06000121 RID: 289 RVA: 0x00005DB0 File Offset: 0x00003FB0
			protected override void RegisterCallback()
			{
			}

			// Token: 0x06000122 RID: 290 RVA: 0x00005DB4 File Offset: 0x00003FB4
			protected override void RegisterEventListener()
			{
			}

			// Token: 0x06000123 RID: 291 RVA: 0x00005DB8 File Offset: 0x00003FB8
			protected override void RegisterCrossPlatformTool()
			{
			}

			// Token: 0x06000124 RID: 292 RVA: 0x00005DBC File Offset: 0x00003FBC
			protected override string NativeGetUserDataJson(string jsonMessage)
			{
				return "{}";
			}

			// Token: 0x06000125 RID: 293 RVA: 0x00005DC4 File Offset: 0x00003FC4
			protected override string NativePurchaseJson(string jsonMessage)
			{
				return "{}";
			}

			// Token: 0x06000126 RID: 294 RVA: 0x00005DCC File Offset: 0x00003FCC
			protected override string NativeGetProductDataJson(string jsonMessage)
			{
				return "{}";
			}

			// Token: 0x06000127 RID: 295 RVA: 0x00005DD4 File Offset: 0x00003FD4
			protected override string NativeGetPurchaseUpdatesJson(string jsonMessage)
			{
				return "{}";
			}

			// Token: 0x06000128 RID: 296 RVA: 0x00005DDC File Offset: 0x00003FDC
			protected override string NativeNotifyFulfillmentJson(string jsonMessage)
			{
				return "{}";
			}
		}

		// Token: 0x02000023 RID: 35
		private abstract class AmazonIapV2DelegatesBase : AmazonIapV2Impl.AmazonIapV2Base
		{
			// Token: 0x0600012A RID: 298 RVA: 0x00005DEC File Offset: 0x00003FEC
			protected override void Init()
			{
				this.NativeInit();
			}

			// Token: 0x0600012B RID: 299 RVA: 0x00005DF4 File Offset: 0x00003FF4
			protected override void RegisterCallback()
			{
				this.callbackDelegate = new AmazonIapV2Impl.CallbackDelegate(AmazonIapV2Impl.callback);
				this.NativeRegisterCallback(this.callbackDelegate);
			}

			// Token: 0x0600012C RID: 300 RVA: 0x00005E14 File Offset: 0x00004014
			protected override void RegisterEventListener()
			{
				this.eventDelegate = new AmazonIapV2Impl.CallbackDelegate(AmazonIapV2Impl.FireEvent);
				this.NativeRegisterEventListener(this.eventDelegate);
			}

			// Token: 0x0600012D RID: 301 RVA: 0x00005E34 File Offset: 0x00004034
			protected override void RegisterCrossPlatformTool()
			{
				this.NativeRegisterCrossPlatformTool("XAMARIN");
			}

			// Token: 0x0600012E RID: 302 RVA: 0x00005E44 File Offset: 0x00004044
			public override void UnityFireEvent(string jsonMessage)
			{
				throw new NotSupportedException("UnityFireEvent is not supported");
			}

			// Token: 0x0600012F RID: 303
			protected abstract void NativeInit();

			// Token: 0x06000130 RID: 304
			protected abstract void NativeRegisterCallback(AmazonIapV2Impl.CallbackDelegate callback);

			// Token: 0x06000131 RID: 305
			protected abstract void NativeRegisterEventListener(AmazonIapV2Impl.CallbackDelegate callback);

			// Token: 0x06000132 RID: 306
			protected abstract void NativeRegisterCrossPlatformTool(string crossPlatformTool);

			// Token: 0x0400007B RID: 123
			private const string CrossPlatformTool = "XAMARIN";

			// Token: 0x0400007C RID: 124
			protected AmazonIapV2Impl.CallbackDelegate callbackDelegate;

			// Token: 0x0400007D RID: 125
			protected AmazonIapV2Impl.CallbackDelegate eventDelegate;
		}

		// Token: 0x02000024 RID: 36
		private class Builder
		{
			// Token: 0x0400007E RID: 126
			internal static readonly IAmazonIapV2 instance = AmazonIapV2Impl.AmazonIapV2UnityAndroid.Instance;
		}

		// Token: 0x02000025 RID: 37
		private class AmazonIapV2UnityAndroid : AmazonIapV2Impl.AmazonIapV2UnityBase
		{
			// Token: 0x06000136 RID: 310
			[DllImport("AmazonIapV2Bridge")]
			private static extern string nativeRegisterCallbackGameObject(string name);

			// Token: 0x06000137 RID: 311
			[DllImport("AmazonIapV2Bridge")]
			private static extern string nativeInit();

			// Token: 0x06000138 RID: 312
			[DllImport("AmazonIapV2Bridge")]
			private static extern string nativeGetUserDataJson(string jsonMessage);

			// Token: 0x06000139 RID: 313
			[DllImport("AmazonIapV2Bridge")]
			private static extern string nativePurchaseJson(string jsonMessage);

			// Token: 0x0600013A RID: 314
			[DllImport("AmazonIapV2Bridge")]
			private static extern string nativeGetProductDataJson(string jsonMessage);

			// Token: 0x0600013B RID: 315
			[DllImport("AmazonIapV2Bridge")]
			private static extern string nativeGetPurchaseUpdatesJson(string jsonMessage);

			// Token: 0x0600013C RID: 316
			[DllImport("AmazonIapV2Bridge")]
			private static extern string nativeNotifyFulfillmentJson(string jsonMessage);

			// Token: 0x17000034 RID: 52
			// (get) Token: 0x0600013D RID: 317 RVA: 0x00005E6C File Offset: 0x0000406C
			public new static AmazonIapV2Impl.AmazonIapV2UnityAndroid Instance
			{
				get
				{
					return AmazonIapV2Impl.AmazonIapV2UnityBase.getInstance<AmazonIapV2Impl.AmazonIapV2UnityAndroid>();
				}
			}

			// Token: 0x0600013E RID: 318 RVA: 0x00005E74 File Offset: 0x00004074
			protected override void NativeInit()
			{
				AmazonIapV2Impl.AmazonIapV2UnityAndroid.nativeInit();
			}

			// Token: 0x0600013F RID: 319 RVA: 0x00005E7C File Offset: 0x0000407C
			protected override void RegisterCallback()
			{
				AmazonIapV2Impl.AmazonIapV2UnityAndroid.nativeRegisterCallbackGameObject(base.gameObject.name);
			}

			// Token: 0x06000140 RID: 320 RVA: 0x00005E90 File Offset: 0x00004090
			protected override void RegisterEventListener()
			{
				AmazonIapV2Impl.AmazonIapV2UnityAndroid.nativeRegisterCallbackGameObject(base.gameObject.name);
			}

			// Token: 0x06000141 RID: 321 RVA: 0x00005EA4 File Offset: 0x000040A4
			protected override void NativeRegisterCrossPlatformTool(string crossPlatformTool)
			{
			}

			// Token: 0x06000142 RID: 322 RVA: 0x00005EA8 File Offset: 0x000040A8
			protected override string NativeGetUserDataJson(string jsonMessage)
			{
				return AmazonIapV2Impl.AmazonIapV2UnityAndroid.nativeGetUserDataJson(jsonMessage);
			}

			// Token: 0x06000143 RID: 323 RVA: 0x00005EB0 File Offset: 0x000040B0
			protected override string NativePurchaseJson(string jsonMessage)
			{
				return AmazonIapV2Impl.AmazonIapV2UnityAndroid.nativePurchaseJson(jsonMessage);
			}

			// Token: 0x06000144 RID: 324 RVA: 0x00005EB8 File Offset: 0x000040B8
			protected override string NativeGetProductDataJson(string jsonMessage)
			{
				return AmazonIapV2Impl.AmazonIapV2UnityAndroid.nativeGetProductDataJson(jsonMessage);
			}

			// Token: 0x06000145 RID: 325 RVA: 0x00005EC0 File Offset: 0x000040C0
			protected override string NativeGetPurchaseUpdatesJson(string jsonMessage)
			{
				return AmazonIapV2Impl.AmazonIapV2UnityAndroid.nativeGetPurchaseUpdatesJson(jsonMessage);
			}

			// Token: 0x06000146 RID: 326 RVA: 0x00005EC8 File Offset: 0x000040C8
			protected override string NativeNotifyFulfillmentJson(string jsonMessage)
			{
				return AmazonIapV2Impl.AmazonIapV2UnityAndroid.nativeNotifyFulfillmentJson(jsonMessage);
			}
		}

		// Token: 0x02000026 RID: 38
		private abstract class AmazonIapV2UnityBase : AmazonIapV2Impl.AmazonIapV2Base
		{
			// Token: 0x06000149 RID: 329 RVA: 0x00005EEC File Offset: 0x000040EC
			public static T getInstance<T>() where T : AmazonIapV2Impl.AmazonIapV2UnityBase
			{
				if (AmazonIapV2Impl.AmazonIapV2UnityBase.quit)
				{
					return (T)((object)null);
				}
				if (AmazonIapV2Impl.AmazonIapV2UnityBase.instance != null)
				{
					return (T)((object)AmazonIapV2Impl.AmazonIapV2UnityBase.instance);
				}
				object obj = AmazonIapV2Impl.AmazonIapV2UnityBase.initLock;
				T result;
				lock (obj)
				{
					Type typeFromHandle = typeof(T);
					AmazonIapV2Impl.AmazonIapV2UnityBase.assertTrue(AmazonIapV2Impl.AmazonIapV2UnityBase.instance == null || (AmazonIapV2Impl.AmazonIapV2UnityBase.instance != null && AmazonIapV2Impl.AmazonIapV2UnityBase.instanceType == typeFromHandle), "Only 1 instance of 1 subtype of AmazonIapV2UnityBase can exist.");
					if (AmazonIapV2Impl.AmazonIapV2UnityBase.instance == null)
					{
						AmazonIapV2Impl.AmazonIapV2UnityBase.instanceType = typeFromHandle;
						GameObject gameObject = new GameObject();
						AmazonIapV2Impl.AmazonIapV2UnityBase.instance = gameObject.AddComponent<T>();
						gameObject.name = typeFromHandle.ToString() + "_Singleton";
						UnityEngine.Object.DontDestroyOnLoad(gameObject);
					}
					result = (T)((object)AmazonIapV2Impl.AmazonIapV2UnityBase.instance);
				}
				return result;
			}

			// Token: 0x0600014A RID: 330 RVA: 0x00005FF8 File Offset: 0x000041F8
			public void OnDestroy()
			{
				AmazonIapV2Impl.AmazonIapV2UnityBase.quit = true;
			}

			// Token: 0x0600014B RID: 331 RVA: 0x00006004 File Offset: 0x00004204
			private static void assertTrue(bool statement, string errorMessage)
			{
				if (!statement)
				{
					throw new AmazonException("FATAL: An internal error occurred", new InvalidOperationException(errorMessage));
				}
			}

			// Token: 0x0600014C RID: 332 RVA: 0x00006020 File Offset: 0x00004220
			protected override void Init()
			{
				this.NativeInit();
			}

			// Token: 0x0600014D RID: 333 RVA: 0x00006028 File Offset: 0x00004228
			protected override void RegisterCrossPlatformTool()
			{
				this.NativeRegisterCrossPlatformTool("UNITY");
			}

			// Token: 0x0600014E RID: 334
			protected abstract void NativeInit();

			// Token: 0x0600014F RID: 335
			protected abstract void NativeRegisterCrossPlatformTool(string crossPlatformTool);

			// Token: 0x0400007F RID: 127
			private const string CrossPlatformTool = "UNITY";

			// Token: 0x04000080 RID: 128
			private static AmazonIapV2Impl.AmazonIapV2UnityBase instance;

			// Token: 0x04000081 RID: 129
			private static Type instanceType;

			// Token: 0x04000082 RID: 130
			private static volatile bool quit = false;

			// Token: 0x04000083 RID: 131
			private static object initLock = new object();
		}

		// Token: 0x02000911 RID: 2321
		// (Invoke) Token: 0x06003C15 RID: 15381
		protected delegate void CallbackDelegate(string jsonMessage);
	}
}
