using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using Ionic.Zlib;

namespace Ionic.Zip
{
	// Token: 0x020002A5 RID: 677
	[ComVisible(true)]
	[Guid("ebc25cf6-9120-4283-b972-0e5520d00005")]
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	public class ZipFile : IDisposable, IEnumerable, IEnumerable<ZipEntry>
	{
		// Token: 0x06000E54 RID: 3668 RVA: 0x000354B4 File Offset: 0x000336B4
		public ZipFile(string fileName)
		{
			try
			{
				this._InitInstance(fileName, null);
			}
			catch (Exception innerException)
			{
				throw new ZipException(string.Format("Could not read {0} as a zip file", fileName), innerException);
			}
		}

		// Token: 0x06000E55 RID: 3669 RVA: 0x0003555C File Offset: 0x0003375C
		public ZipFile(string fileName, Encoding encoding)
		{
			try
			{
				this.AlternateEncoding = encoding;
				this.AlternateEncodingUsage = ZipOption.Always;
				this._InitInstance(fileName, null);
			}
			catch (Exception innerException)
			{
				throw new ZipException(string.Format("{0} is not a valid zip file", fileName), innerException);
			}
		}

		// Token: 0x06000E56 RID: 3670 RVA: 0x00035614 File Offset: 0x00033814
		public ZipFile()
		{
			this._InitInstance(null, null);
		}

		// Token: 0x06000E57 RID: 3671 RVA: 0x00035684 File Offset: 0x00033884
		public ZipFile(Encoding encoding)
		{
			this.AlternateEncoding = encoding;
			this.AlternateEncodingUsage = ZipOption.Always;
			this._InitInstance(null, null);
		}

		// Token: 0x06000E58 RID: 3672 RVA: 0x00035704 File Offset: 0x00033904
		public ZipFile(string fileName, TextWriter statusMessageWriter)
		{
			try
			{
				this._InitInstance(fileName, statusMessageWriter);
			}
			catch (Exception innerException)
			{
				throw new ZipException(string.Format("{0} is not a valid zip file", fileName), innerException);
			}
		}

		// Token: 0x06000E59 RID: 3673 RVA: 0x000357AC File Offset: 0x000339AC
		public ZipFile(string fileName, TextWriter statusMessageWriter, Encoding encoding)
		{
			try
			{
				this.AlternateEncoding = encoding;
				this.AlternateEncodingUsage = ZipOption.Always;
				this._InitInstance(fileName, statusMessageWriter);
			}
			catch (Exception innerException)
			{
				throw new ZipException(string.Format("{0} is not a valid zip file", fileName), innerException);
			}
		}

		// Token: 0x1400001F RID: 31
		// (add) Token: 0x06000E5B RID: 3675 RVA: 0x00035880 File Offset: 0x00033A80
		// (remove) Token: 0x06000E5C RID: 3676 RVA: 0x0003589C File Offset: 0x00033A9C
		public event EventHandler<SaveProgressEventArgs> SaveProgress;

		// Token: 0x14000020 RID: 32
		// (add) Token: 0x06000E5D RID: 3677 RVA: 0x000358B8 File Offset: 0x00033AB8
		// (remove) Token: 0x06000E5E RID: 3678 RVA: 0x000358D4 File Offset: 0x00033AD4
		public event EventHandler<ReadProgressEventArgs> ReadProgress;

		// Token: 0x14000021 RID: 33
		// (add) Token: 0x06000E5F RID: 3679 RVA: 0x000358F0 File Offset: 0x00033AF0
		// (remove) Token: 0x06000E60 RID: 3680 RVA: 0x0003590C File Offset: 0x00033B0C
		public event EventHandler<ExtractProgressEventArgs> ExtractProgress;

		// Token: 0x14000022 RID: 34
		// (add) Token: 0x06000E61 RID: 3681 RVA: 0x00035928 File Offset: 0x00033B28
		// (remove) Token: 0x06000E62 RID: 3682 RVA: 0x00035944 File Offset: 0x00033B44
		public event EventHandler<AddProgressEventArgs> AddProgress;

		// Token: 0x14000023 RID: 35
		// (add) Token: 0x06000E63 RID: 3683 RVA: 0x00035960 File Offset: 0x00033B60
		// (remove) Token: 0x06000E64 RID: 3684 RVA: 0x0003597C File Offset: 0x00033B7C
		public event EventHandler<ZipErrorEventArgs> ZipError;

		// Token: 0x06000E65 RID: 3685 RVA: 0x00035998 File Offset: 0x00033B98
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x06000E66 RID: 3686 RVA: 0x000359A0 File Offset: 0x00033BA0
		public ZipEntry AddItem(string fileOrDirectoryName)
		{
			return this.AddItem(fileOrDirectoryName, null);
		}

		// Token: 0x06000E67 RID: 3687 RVA: 0x000359AC File Offset: 0x00033BAC
		public ZipEntry AddItem(string fileOrDirectoryName, string directoryPathInArchive)
		{
			if (File.Exists(fileOrDirectoryName))
			{
				return this.AddFile(fileOrDirectoryName, directoryPathInArchive);
			}
			if (Directory.Exists(fileOrDirectoryName))
			{
				return this.AddDirectory(fileOrDirectoryName, directoryPathInArchive);
			}
			throw new FileNotFoundException(string.Format("That file or directory ({0}) does not exist!", fileOrDirectoryName));
		}

		// Token: 0x06000E68 RID: 3688 RVA: 0x000359F4 File Offset: 0x00033BF4
		public ZipEntry AddFile(string fileName)
		{
			return this.AddFile(fileName, null);
		}

		// Token: 0x06000E69 RID: 3689 RVA: 0x00035A00 File Offset: 0x00033C00
		public ZipEntry AddFile(string fileName, string directoryPathInArchive)
		{
			string nameInArchive = ZipEntry.NameInArchive(fileName, directoryPathInArchive);
			ZipEntry ze = ZipEntry.CreateFromFile(fileName, nameInArchive);
			if (this.Verbose)
			{
				this.StatusMessageTextWriter.WriteLine("adding {0}...", fileName);
			}
			return this._InternalAddEntry(ze);
		}

		// Token: 0x06000E6A RID: 3690 RVA: 0x00035A40 File Offset: 0x00033C40
		public void RemoveEntries(ICollection<ZipEntry> entriesToRemove)
		{
			if (entriesToRemove == null)
			{
				throw new ArgumentNullException("entriesToRemove");
			}
			foreach (ZipEntry entry in entriesToRemove)
			{
				this.RemoveEntry(entry);
			}
		}

		// Token: 0x06000E6B RID: 3691 RVA: 0x00035AB0 File Offset: 0x00033CB0
		public void RemoveEntries(ICollection<string> entriesToRemove)
		{
			if (entriesToRemove == null)
			{
				throw new ArgumentNullException("entriesToRemove");
			}
			foreach (string fileName in entriesToRemove)
			{
				this.RemoveEntry(fileName);
			}
		}

		// Token: 0x06000E6C RID: 3692 RVA: 0x00035B20 File Offset: 0x00033D20
		public void AddFiles(IEnumerable<string> fileNames)
		{
			this.AddFiles(fileNames, null);
		}

		// Token: 0x06000E6D RID: 3693 RVA: 0x00035B2C File Offset: 0x00033D2C
		public void UpdateFiles(IEnumerable<string> fileNames)
		{
			this.UpdateFiles(fileNames, null);
		}

		// Token: 0x06000E6E RID: 3694 RVA: 0x00035B38 File Offset: 0x00033D38
		public void AddFiles(IEnumerable<string> fileNames, string directoryPathInArchive)
		{
			this.AddFiles(fileNames, false, directoryPathInArchive);
		}

		// Token: 0x06000E6F RID: 3695 RVA: 0x00035B44 File Offset: 0x00033D44
		public void AddFiles(IEnumerable<string> fileNames, bool preserveDirHierarchy, string directoryPathInArchive)
		{
			if (fileNames == null)
			{
				throw new ArgumentNullException("fileNames");
			}
			this._addOperationCanceled = false;
			this.OnAddStarted();
			if (preserveDirHierarchy)
			{
				foreach (string text in fileNames)
				{
					if (this._addOperationCanceled)
					{
						break;
					}
					if (directoryPathInArchive != null)
					{
						string fullPath = Path.GetFullPath(Path.Combine(directoryPathInArchive, Path.GetDirectoryName(text)));
						this.AddFile(text, fullPath);
					}
					else
					{
						this.AddFile(text, null);
					}
				}
			}
			else
			{
				foreach (string fileName in fileNames)
				{
					if (this._addOperationCanceled)
					{
						break;
					}
					this.AddFile(fileName, directoryPathInArchive);
				}
			}
			if (!this._addOperationCanceled)
			{
				this.OnAddCompleted();
			}
		}

		// Token: 0x06000E70 RID: 3696 RVA: 0x00035C78 File Offset: 0x00033E78
		public void UpdateFiles(IEnumerable<string> fileNames, string directoryPathInArchive)
		{
			if (fileNames == null)
			{
				throw new ArgumentNullException("fileNames");
			}
			this.OnAddStarted();
			foreach (string fileName in fileNames)
			{
				this.UpdateFile(fileName, directoryPathInArchive);
			}
			this.OnAddCompleted();
		}

		// Token: 0x06000E71 RID: 3697 RVA: 0x00035CF8 File Offset: 0x00033EF8
		public ZipEntry UpdateFile(string fileName)
		{
			return this.UpdateFile(fileName, null);
		}

		// Token: 0x06000E72 RID: 3698 RVA: 0x00035D04 File Offset: 0x00033F04
		public ZipEntry UpdateFile(string fileName, string directoryPathInArchive)
		{
			string fileName2 = ZipEntry.NameInArchive(fileName, directoryPathInArchive);
			if (this[fileName2] != null)
			{
				this.RemoveEntry(fileName2);
			}
			return this.AddFile(fileName, directoryPathInArchive);
		}

		// Token: 0x06000E73 RID: 3699 RVA: 0x00035D34 File Offset: 0x00033F34
		public ZipEntry UpdateDirectory(string directoryName)
		{
			return this.UpdateDirectory(directoryName, null);
		}

		// Token: 0x06000E74 RID: 3700 RVA: 0x00035D40 File Offset: 0x00033F40
		public ZipEntry UpdateDirectory(string directoryName, string directoryPathInArchive)
		{
			return this.AddOrUpdateDirectoryImpl(directoryName, directoryPathInArchive, AddOrUpdateAction.AddOrUpdate);
		}

		// Token: 0x06000E75 RID: 3701 RVA: 0x00035D4C File Offset: 0x00033F4C
		public void UpdateItem(string itemName)
		{
			this.UpdateItem(itemName, null);
		}

		// Token: 0x06000E76 RID: 3702 RVA: 0x00035D58 File Offset: 0x00033F58
		public void UpdateItem(string itemName, string directoryPathInArchive)
		{
			if (File.Exists(itemName))
			{
				this.UpdateFile(itemName, directoryPathInArchive);
			}
			else
			{
				if (!Directory.Exists(itemName))
				{
					throw new FileNotFoundException(string.Format("That file or directory ({0}) does not exist!", itemName));
				}
				this.UpdateDirectory(itemName, directoryPathInArchive);
			}
		}

		// Token: 0x06000E77 RID: 3703 RVA: 0x00035DA8 File Offset: 0x00033FA8
		public ZipEntry AddEntry(string entryName, string content)
		{
			return this.AddEntry(entryName, content, Encoding.Default);
		}

		// Token: 0x06000E78 RID: 3704 RVA: 0x00035DB8 File Offset: 0x00033FB8
		public ZipEntry AddEntry(string entryName, string content, Encoding encoding)
		{
			MemoryStream memoryStream = new MemoryStream();
			StreamWriter streamWriter = new StreamWriter(memoryStream, encoding);
			streamWriter.Write(content);
			streamWriter.Flush();
			memoryStream.Seek(0L, SeekOrigin.Begin);
			return this.AddEntry(entryName, memoryStream);
		}

		// Token: 0x06000E79 RID: 3705 RVA: 0x00035DF4 File Offset: 0x00033FF4
		public ZipEntry AddEntry(string entryName, Stream stream)
		{
			ZipEntry zipEntry = ZipEntry.CreateForStream(entryName, stream);
			zipEntry.SetEntryTimes(DateTime.Now, DateTime.Now, DateTime.Now);
			if (this.Verbose)
			{
				this.StatusMessageTextWriter.WriteLine("adding {0}...", entryName);
			}
			return this._InternalAddEntry(zipEntry);
		}

		// Token: 0x06000E7A RID: 3706 RVA: 0x00035E44 File Offset: 0x00034044
		public ZipEntry AddEntry(string entryName, WriteDelegate writer)
		{
			ZipEntry ze = ZipEntry.CreateForWriter(entryName, writer);
			if (this.Verbose)
			{
				this.StatusMessageTextWriter.WriteLine("adding {0}...", entryName);
			}
			return this._InternalAddEntry(ze);
		}

		// Token: 0x06000E7B RID: 3707 RVA: 0x00035E7C File Offset: 0x0003407C
		public ZipEntry AddEntry(string entryName, OpenDelegate opener, CloseDelegate closer)
		{
			ZipEntry zipEntry = ZipEntry.CreateForJitStreamProvider(entryName, opener, closer);
			zipEntry.SetEntryTimes(DateTime.Now, DateTime.Now, DateTime.Now);
			if (this.Verbose)
			{
				this.StatusMessageTextWriter.WriteLine("adding {0}...", entryName);
			}
			return this._InternalAddEntry(zipEntry);
		}

		// Token: 0x06000E7C RID: 3708 RVA: 0x00035ECC File Offset: 0x000340CC
		private ZipEntry _InternalAddEntry(ZipEntry ze)
		{
			ze._container = new ZipContainer(this);
			ze.CompressionMethod = this.CompressionMethod;
			ze.CompressionLevel = this.CompressionLevel;
			ze.ExtractExistingFile = this.ExtractExistingFile;
			ze.ZipErrorAction = this.ZipErrorAction;
			ze.SetCompression = this.SetCompression;
			ze.AlternateEncoding = this.AlternateEncoding;
			ze.AlternateEncodingUsage = this.AlternateEncodingUsage;
			ze.Password = this._Password;
			ze.Encryption = this.Encryption;
			ze.EmitTimesInWindowsFormatWhenSaving = this._emitNtfsTimes;
			ze.EmitTimesInUnixFormatWhenSaving = this._emitUnixTimes;
			this.InternalAddEntry(ze.FileName, ze);
			this.AfterAddEntry(ze);
			return ze;
		}

		// Token: 0x06000E7D RID: 3709 RVA: 0x00035F80 File Offset: 0x00034180
		public ZipEntry UpdateEntry(string entryName, string content)
		{
			return this.UpdateEntry(entryName, content, Encoding.Default);
		}

		// Token: 0x06000E7E RID: 3710 RVA: 0x00035F90 File Offset: 0x00034190
		public ZipEntry UpdateEntry(string entryName, string content, Encoding encoding)
		{
			this.RemoveEntryForUpdate(entryName);
			return this.AddEntry(entryName, content, encoding);
		}

		// Token: 0x06000E7F RID: 3711 RVA: 0x00035FA4 File Offset: 0x000341A4
		public ZipEntry UpdateEntry(string entryName, WriteDelegate writer)
		{
			this.RemoveEntryForUpdate(entryName);
			return this.AddEntry(entryName, writer);
		}

		// Token: 0x06000E80 RID: 3712 RVA: 0x00035FB8 File Offset: 0x000341B8
		public ZipEntry UpdateEntry(string entryName, OpenDelegate opener, CloseDelegate closer)
		{
			this.RemoveEntryForUpdate(entryName);
			return this.AddEntry(entryName, opener, closer);
		}

		// Token: 0x06000E81 RID: 3713 RVA: 0x00035FCC File Offset: 0x000341CC
		public ZipEntry UpdateEntry(string entryName, Stream stream)
		{
			this.RemoveEntryForUpdate(entryName);
			return this.AddEntry(entryName, stream);
		}

		// Token: 0x06000E82 RID: 3714 RVA: 0x00035FE0 File Offset: 0x000341E0
		private void RemoveEntryForUpdate(string entryName)
		{
			if (string.IsNullOrEmpty(entryName))
			{
				throw new ArgumentNullException("entryName");
			}
			string directoryPathInArchive = null;
			if (entryName.IndexOf('\\') != -1)
			{
				directoryPathInArchive = Path.GetDirectoryName(entryName);
				entryName = Path.GetFileName(entryName);
			}
			string fileName = ZipEntry.NameInArchive(entryName, directoryPathInArchive);
			if (this[fileName] != null)
			{
				this.RemoveEntry(fileName);
			}
		}

		// Token: 0x06000E83 RID: 3715 RVA: 0x00036040 File Offset: 0x00034240
		public ZipEntry AddEntry(string entryName, byte[] byteContent)
		{
			if (byteContent == null)
			{
				throw new ArgumentException("bad argument", "byteContent");
			}
			MemoryStream stream = new MemoryStream(byteContent);
			return this.AddEntry(entryName, stream);
		}

		// Token: 0x06000E84 RID: 3716 RVA: 0x00036074 File Offset: 0x00034274
		public ZipEntry UpdateEntry(string entryName, byte[] byteContent)
		{
			this.RemoveEntryForUpdate(entryName);
			return this.AddEntry(entryName, byteContent);
		}

		// Token: 0x06000E85 RID: 3717 RVA: 0x00036088 File Offset: 0x00034288
		public ZipEntry AddDirectory(string directoryName)
		{
			return this.AddDirectory(directoryName, null);
		}

		// Token: 0x06000E86 RID: 3718 RVA: 0x00036094 File Offset: 0x00034294
		public ZipEntry AddDirectory(string directoryName, string directoryPathInArchive)
		{
			return this.AddOrUpdateDirectoryImpl(directoryName, directoryPathInArchive, AddOrUpdateAction.AddOnly);
		}

		// Token: 0x06000E87 RID: 3719 RVA: 0x000360A0 File Offset: 0x000342A0
		public ZipEntry AddDirectoryByName(string directoryNameInArchive)
		{
			ZipEntry zipEntry = ZipEntry.CreateFromNothing(directoryNameInArchive);
			zipEntry._container = new ZipContainer(this);
			zipEntry.MarkAsDirectory();
			zipEntry.AlternateEncoding = this.AlternateEncoding;
			zipEntry.AlternateEncodingUsage = this.AlternateEncodingUsage;
			zipEntry.SetEntryTimes(DateTime.Now, DateTime.Now, DateTime.Now);
			zipEntry.EmitTimesInWindowsFormatWhenSaving = this._emitNtfsTimes;
			zipEntry.EmitTimesInUnixFormatWhenSaving = this._emitUnixTimes;
			zipEntry._Source = ZipEntrySource.Stream;
			this.InternalAddEntry(zipEntry.FileName, zipEntry);
			this.AfterAddEntry(zipEntry);
			return zipEntry;
		}

		// Token: 0x06000E88 RID: 3720 RVA: 0x00036128 File Offset: 0x00034328
		private ZipEntry AddOrUpdateDirectoryImpl(string directoryName, string rootDirectoryPathInArchive, AddOrUpdateAction action)
		{
			if (rootDirectoryPathInArchive == null)
			{
				rootDirectoryPathInArchive = string.Empty;
			}
			return this.AddOrUpdateDirectoryImpl(directoryName, rootDirectoryPathInArchive, action, true, 0);
		}

		// Token: 0x06000E89 RID: 3721 RVA: 0x00036144 File Offset: 0x00034344
		internal void InternalAddEntry(string name, ZipEntry entry)
		{
			this._entries.Add(name, entry);
			this._zipEntriesAsList = null;
			this._contentsChanged = true;
		}

		// Token: 0x06000E8A RID: 3722 RVA: 0x00036164 File Offset: 0x00034364
		private ZipEntry AddOrUpdateDirectoryImpl(string directoryName, string rootDirectoryPathInArchive, AddOrUpdateAction action, bool recurse, int level)
		{
			if (this.Verbose)
			{
				this.StatusMessageTextWriter.WriteLine("{0} {1}...", (action != AddOrUpdateAction.AddOnly) ? "Adding or updating" : "adding", directoryName);
			}
			if (level == 0)
			{
				this._addOperationCanceled = false;
				this.OnAddStarted();
			}
			if (this._addOperationCanceled)
			{
				return null;
			}
			string text = rootDirectoryPathInArchive;
			ZipEntry zipEntry = null;
			if (level > 0)
			{
				int num = directoryName.Length;
				for (int i = level; i > 0; i--)
				{
					num = directoryName.LastIndexOfAny("/\\".ToCharArray(), num - 1, num - 1);
				}
				text = directoryName.Substring(num + 1);
				text = Path.Combine(rootDirectoryPathInArchive, text);
			}
			if (level > 0 || rootDirectoryPathInArchive != string.Empty)
			{
				zipEntry = ZipEntry.CreateFromFile(directoryName, text);
				zipEntry._container = new ZipContainer(this);
				zipEntry.AlternateEncoding = this.AlternateEncoding;
				zipEntry.AlternateEncodingUsage = this.AlternateEncodingUsage;
				zipEntry.MarkAsDirectory();
				zipEntry.EmitTimesInWindowsFormatWhenSaving = this._emitNtfsTimes;
				zipEntry.EmitTimesInUnixFormatWhenSaving = this._emitUnixTimes;
				if (!this._entries.ContainsKey(zipEntry.FileName))
				{
					this.InternalAddEntry(zipEntry.FileName, zipEntry);
					this.AfterAddEntry(zipEntry);
				}
				text = zipEntry.FileName;
			}
			if (!this._addOperationCanceled)
			{
				string[] files = Directory.GetFiles(directoryName);
				if (recurse)
				{
					foreach (string fileName in files)
					{
						if (this._addOperationCanceled)
						{
							break;
						}
						if (action == AddOrUpdateAction.AddOnly)
						{
							this.AddFile(fileName, text);
						}
						else
						{
							this.UpdateFile(fileName, text);
						}
					}
					if (!this._addOperationCanceled)
					{
						string[] directories = Directory.GetDirectories(directoryName);
						foreach (string text2 in directories)
						{
							FileAttributes attributes = File.GetAttributes(text2);
							if (this.AddDirectoryWillTraverseReparsePoints || (attributes & FileAttributes.ReparsePoint) == (FileAttributes)0)
							{
								this.AddOrUpdateDirectoryImpl(text2, rootDirectoryPathInArchive, action, recurse, level + 1);
							}
						}
					}
				}
			}
			if (level == 0)
			{
				this.OnAddCompleted();
			}
			return zipEntry;
		}

		// Token: 0x06000E8B RID: 3723 RVA: 0x0003638C File Offset: 0x0003458C
		public static bool CheckZip(string zipFileName)
		{
			return ZipFile.CheckZip(zipFileName, false, null);
		}

		// Token: 0x06000E8C RID: 3724 RVA: 0x00036398 File Offset: 0x00034598
		public static bool CheckZip(string zipFileName, bool fixIfNecessary, TextWriter writer)
		{
			ZipFile zipFile = null;
			ZipFile zipFile2 = null;
			bool flag = true;
			try
			{
				zipFile = new ZipFile();
				zipFile.FullScan = true;
				zipFile.Initialize(zipFileName);
				zipFile2 = ZipFile.Read(zipFileName);
				foreach (ZipEntry zipEntry in zipFile)
				{
					foreach (ZipEntry zipEntry2 in zipFile2)
					{
						if (zipEntry.FileName == zipEntry2.FileName)
						{
							if (zipEntry._RelativeOffsetOfLocalHeader != zipEntry2._RelativeOffsetOfLocalHeader)
							{
								flag = false;
								if (writer != null)
								{
									writer.WriteLine("{0}: mismatch in RelativeOffsetOfLocalHeader  (0x{1:X16} != 0x{2:X16})", zipEntry.FileName, zipEntry._RelativeOffsetOfLocalHeader, zipEntry2._RelativeOffsetOfLocalHeader);
								}
							}
							if (zipEntry._CompressedSize != zipEntry2._CompressedSize)
							{
								flag = false;
								if (writer != null)
								{
									writer.WriteLine("{0}: mismatch in CompressedSize  (0x{1:X16} != 0x{2:X16})", zipEntry.FileName, zipEntry._CompressedSize, zipEntry2._CompressedSize);
								}
							}
							if (zipEntry._UncompressedSize != zipEntry2._UncompressedSize)
							{
								flag = false;
								if (writer != null)
								{
									writer.WriteLine("{0}: mismatch in UncompressedSize  (0x{1:X16} != 0x{2:X16})", zipEntry.FileName, zipEntry._UncompressedSize, zipEntry2._UncompressedSize);
								}
							}
							if (zipEntry.CompressionMethod != zipEntry2.CompressionMethod)
							{
								flag = false;
								if (writer != null)
								{
									writer.WriteLine("{0}: mismatch in CompressionMethod  (0x{1:X4} != 0x{2:X4})", zipEntry.FileName, zipEntry.CompressionMethod, zipEntry2.CompressionMethod);
								}
							}
							if (zipEntry.Crc != zipEntry2.Crc)
							{
								flag = false;
								if (writer != null)
								{
									writer.WriteLine("{0}: mismatch in Crc32  (0x{1:X4} != 0x{2:X4})", zipEntry.FileName, zipEntry.Crc, zipEntry2.Crc);
								}
							}
							break;
						}
					}
				}
				zipFile2.Dispose();
				zipFile2 = null;
				if (!flag && fixIfNecessary)
				{
					string text = Path.GetFileNameWithoutExtension(zipFileName);
					text = string.Format("{0}_fixed.zip", text);
					zipFile.Save(text);
				}
			}
			finally
			{
				if (zipFile != null)
				{
					zipFile.Dispose();
				}
				if (zipFile2 != null)
				{
					zipFile2.Dispose();
				}
			}
			return flag;
		}

		// Token: 0x06000E8D RID: 3725 RVA: 0x00036630 File Offset: 0x00034830
		public static void FixZipDirectory(string zipFileName)
		{
			using (ZipFile zipFile = new ZipFile())
			{
				zipFile.FullScan = true;
				zipFile.Initialize(zipFileName);
				zipFile.Save(zipFileName);
			}
		}

		// Token: 0x06000E8E RID: 3726 RVA: 0x00036688 File Offset: 0x00034888
		public static bool CheckZipPassword(string zipFileName, string password)
		{
			bool result = false;
			try
			{
				using (ZipFile zipFile = ZipFile.Read(zipFileName))
				{
					foreach (ZipEntry zipEntry in zipFile)
					{
						if (!zipEntry.IsDirectory && zipEntry.UsesEncryption)
						{
							zipEntry.ExtractWithPassword(Stream.Null, password);
						}
					}
				}
				result = true;
			}
			catch (BadPasswordException)
			{
			}
			return result;
		}

		// Token: 0x1700012A RID: 298
		// (get) Token: 0x06000E8F RID: 3727 RVA: 0x0003675C File Offset: 0x0003495C
		public string Info
		{
			get
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append(string.Format("          ZipFile: {0}\n", this.Name));
				if (!string.IsNullOrEmpty(this._Comment))
				{
					stringBuilder.Append(string.Format("          Comment: {0}\n", this._Comment));
				}
				if (this._versionMadeBy != 0)
				{
					stringBuilder.Append(string.Format("  version made by: 0x{0:X4}\n", this._versionMadeBy));
				}
				if (this._versionNeededToExtract != 0)
				{
					stringBuilder.Append(string.Format("needed to extract: 0x{0:X4}\n", this._versionNeededToExtract));
				}
				stringBuilder.Append(string.Format("       uses ZIP64: {0}\n", this.InputUsesZip64));
				stringBuilder.Append(string.Format("     disk with CD: {0}\n", this._diskNumberWithCd));
				if (this._OffsetOfCentralDirectory == 4294967295U)
				{
					stringBuilder.Append(string.Format("      CD64 offset: 0x{0:X16}\n", this._OffsetOfCentralDirectory64));
				}
				else
				{
					stringBuilder.Append(string.Format("        CD offset: 0x{0:X8}\n", this._OffsetOfCentralDirectory));
				}
				stringBuilder.Append("\n");
				foreach (ZipEntry zipEntry in this._entries.Values)
				{
					stringBuilder.Append(zipEntry.Info);
				}
				return stringBuilder.ToString();
			}
		}

		// Token: 0x1700012B RID: 299
		// (get) Token: 0x06000E90 RID: 3728 RVA: 0x000368F4 File Offset: 0x00034AF4
		private string ArchiveNameForEvent
		{
			get
			{
				return (this._name == null) ? "(stream)" : this._name;
			}
		}

		// Token: 0x06000E91 RID: 3729 RVA: 0x00036914 File Offset: 0x00034B14
		internal bool OnSaveBlock(ZipEntry entry, long bytesXferred, long totalBytesToXfer)
		{
			EventHandler<SaveProgressEventArgs> saveProgress = this.SaveProgress;
			if (saveProgress != null)
			{
				SaveProgressEventArgs saveProgressEventArgs = SaveProgressEventArgs.ByteUpdate(this.ArchiveNameForEvent, entry, bytesXferred, totalBytesToXfer);
				saveProgress(this, saveProgressEventArgs);
				if (saveProgressEventArgs.Cancel)
				{
					this._saveOperationCanceled = true;
				}
			}
			return this._saveOperationCanceled;
		}

		// Token: 0x06000E92 RID: 3730 RVA: 0x00036960 File Offset: 0x00034B60
		private void OnSaveEntry(int current, ZipEntry entry, bool before)
		{
			EventHandler<SaveProgressEventArgs> saveProgress = this.SaveProgress;
			if (saveProgress != null)
			{
				SaveProgressEventArgs saveProgressEventArgs = new SaveProgressEventArgs(this.ArchiveNameForEvent, before, this._entries.Count, current, entry);
				saveProgress(this, saveProgressEventArgs);
				if (saveProgressEventArgs.Cancel)
				{
					this._saveOperationCanceled = true;
				}
			}
		}

		// Token: 0x06000E93 RID: 3731 RVA: 0x000369B0 File Offset: 0x00034BB0
		private void OnSaveEvent(ZipProgressEventType eventFlavor)
		{
			EventHandler<SaveProgressEventArgs> saveProgress = this.SaveProgress;
			if (saveProgress != null)
			{
				SaveProgressEventArgs saveProgressEventArgs = new SaveProgressEventArgs(this.ArchiveNameForEvent, eventFlavor);
				saveProgress(this, saveProgressEventArgs);
				if (saveProgressEventArgs.Cancel)
				{
					this._saveOperationCanceled = true;
				}
			}
		}

		// Token: 0x06000E94 RID: 3732 RVA: 0x000369F4 File Offset: 0x00034BF4
		private void OnSaveStarted()
		{
			EventHandler<SaveProgressEventArgs> saveProgress = this.SaveProgress;
			if (saveProgress != null)
			{
				SaveProgressEventArgs saveProgressEventArgs = SaveProgressEventArgs.Started(this.ArchiveNameForEvent);
				saveProgress(this, saveProgressEventArgs);
				if (saveProgressEventArgs.Cancel)
				{
					this._saveOperationCanceled = true;
				}
			}
		}

		// Token: 0x06000E95 RID: 3733 RVA: 0x00036A34 File Offset: 0x00034C34
		private void OnSaveCompleted()
		{
			EventHandler<SaveProgressEventArgs> saveProgress = this.SaveProgress;
			if (saveProgress != null)
			{
				SaveProgressEventArgs e = SaveProgressEventArgs.Completed(this.ArchiveNameForEvent);
				saveProgress(this, e);
			}
		}

		// Token: 0x06000E96 RID: 3734 RVA: 0x00036A64 File Offset: 0x00034C64
		private void OnReadStarted()
		{
			EventHandler<ReadProgressEventArgs> readProgress = this.ReadProgress;
			if (readProgress != null)
			{
				ReadProgressEventArgs e = ReadProgressEventArgs.Started(this.ArchiveNameForEvent);
				readProgress(this, e);
			}
		}

		// Token: 0x06000E97 RID: 3735 RVA: 0x00036A94 File Offset: 0x00034C94
		private void OnReadCompleted()
		{
			EventHandler<ReadProgressEventArgs> readProgress = this.ReadProgress;
			if (readProgress != null)
			{
				ReadProgressEventArgs e = ReadProgressEventArgs.Completed(this.ArchiveNameForEvent);
				readProgress(this, e);
			}
		}

		// Token: 0x06000E98 RID: 3736 RVA: 0x00036AC4 File Offset: 0x00034CC4
		internal void OnReadBytes(ZipEntry entry)
		{
			EventHandler<ReadProgressEventArgs> readProgress = this.ReadProgress;
			if (readProgress != null)
			{
				ReadProgressEventArgs e = ReadProgressEventArgs.ByteUpdate(this.ArchiveNameForEvent, entry, this.ReadStream.Position, this.LengthOfReadStream);
				readProgress(this, e);
			}
		}

		// Token: 0x06000E99 RID: 3737 RVA: 0x00036B04 File Offset: 0x00034D04
		internal void OnReadEntry(bool before, ZipEntry entry)
		{
			EventHandler<ReadProgressEventArgs> readProgress = this.ReadProgress;
			if (readProgress != null)
			{
				ReadProgressEventArgs e = (!before) ? ReadProgressEventArgs.After(this.ArchiveNameForEvent, entry, this._entries.Count) : ReadProgressEventArgs.Before(this.ArchiveNameForEvent, this._entries.Count);
				readProgress(this, e);
			}
		}

		// Token: 0x1700012C RID: 300
		// (get) Token: 0x06000E9A RID: 3738 RVA: 0x00036B60 File Offset: 0x00034D60
		private long LengthOfReadStream
		{
			get
			{
				if (this._lengthOfReadStream == -99L)
				{
					this._lengthOfReadStream = ((!this._ReadStreamIsOurs) ? -1L : SharedUtilities.GetFileLength(this._name));
				}
				return this._lengthOfReadStream;
			}
		}

		// Token: 0x06000E9B RID: 3739 RVA: 0x00036B9C File Offset: 0x00034D9C
		private void OnExtractEntry(int current, bool before, ZipEntry currentEntry, string path)
		{
			EventHandler<ExtractProgressEventArgs> extractProgress = this.ExtractProgress;
			if (extractProgress != null)
			{
				ExtractProgressEventArgs extractProgressEventArgs = new ExtractProgressEventArgs(this.ArchiveNameForEvent, before, this._entries.Count, current, currentEntry, path);
				extractProgress(this, extractProgressEventArgs);
				if (extractProgressEventArgs.Cancel)
				{
					this._extractOperationCanceled = true;
				}
			}
		}

		// Token: 0x06000E9C RID: 3740 RVA: 0x00036BEC File Offset: 0x00034DEC
		internal bool OnExtractBlock(ZipEntry entry, long bytesWritten, long totalBytesToWrite)
		{
			EventHandler<ExtractProgressEventArgs> extractProgress = this.ExtractProgress;
			if (extractProgress != null)
			{
				ExtractProgressEventArgs extractProgressEventArgs = ExtractProgressEventArgs.ByteUpdate(this.ArchiveNameForEvent, entry, bytesWritten, totalBytesToWrite);
				extractProgress(this, extractProgressEventArgs);
				if (extractProgressEventArgs.Cancel)
				{
					this._extractOperationCanceled = true;
				}
			}
			return this._extractOperationCanceled;
		}

		// Token: 0x06000E9D RID: 3741 RVA: 0x00036C38 File Offset: 0x00034E38
		internal bool OnSingleEntryExtract(ZipEntry entry, string path, bool before)
		{
			EventHandler<ExtractProgressEventArgs> extractProgress = this.ExtractProgress;
			if (extractProgress != null)
			{
				ExtractProgressEventArgs extractProgressEventArgs = (!before) ? ExtractProgressEventArgs.AfterExtractEntry(this.ArchiveNameForEvent, entry, path) : ExtractProgressEventArgs.BeforeExtractEntry(this.ArchiveNameForEvent, entry, path);
				extractProgress(this, extractProgressEventArgs);
				if (extractProgressEventArgs.Cancel)
				{
					this._extractOperationCanceled = true;
				}
			}
			return this._extractOperationCanceled;
		}

		// Token: 0x06000E9E RID: 3742 RVA: 0x00036C98 File Offset: 0x00034E98
		internal bool OnExtractExisting(ZipEntry entry, string path)
		{
			EventHandler<ExtractProgressEventArgs> extractProgress = this.ExtractProgress;
			if (extractProgress != null)
			{
				ExtractProgressEventArgs extractProgressEventArgs = ExtractProgressEventArgs.ExtractExisting(this.ArchiveNameForEvent, entry, path);
				extractProgress(this, extractProgressEventArgs);
				if (extractProgressEventArgs.Cancel)
				{
					this._extractOperationCanceled = true;
				}
			}
			return this._extractOperationCanceled;
		}

		// Token: 0x06000E9F RID: 3743 RVA: 0x00036CE0 File Offset: 0x00034EE0
		private void OnExtractAllCompleted(string path)
		{
			EventHandler<ExtractProgressEventArgs> extractProgress = this.ExtractProgress;
			if (extractProgress != null)
			{
				ExtractProgressEventArgs e = ExtractProgressEventArgs.ExtractAllCompleted(this.ArchiveNameForEvent, path);
				extractProgress(this, e);
			}
		}

		// Token: 0x06000EA0 RID: 3744 RVA: 0x00036D10 File Offset: 0x00034F10
		private void OnExtractAllStarted(string path)
		{
			EventHandler<ExtractProgressEventArgs> extractProgress = this.ExtractProgress;
			if (extractProgress != null)
			{
				ExtractProgressEventArgs e = ExtractProgressEventArgs.ExtractAllStarted(this.ArchiveNameForEvent, path);
				extractProgress(this, e);
			}
		}

		// Token: 0x06000EA1 RID: 3745 RVA: 0x00036D40 File Offset: 0x00034F40
		private void OnAddStarted()
		{
			EventHandler<AddProgressEventArgs> addProgress = this.AddProgress;
			if (addProgress != null)
			{
				AddProgressEventArgs addProgressEventArgs = AddProgressEventArgs.Started(this.ArchiveNameForEvent);
				addProgress(this, addProgressEventArgs);
				if (addProgressEventArgs.Cancel)
				{
					this._addOperationCanceled = true;
				}
			}
		}

		// Token: 0x06000EA2 RID: 3746 RVA: 0x00036D80 File Offset: 0x00034F80
		private void OnAddCompleted()
		{
			EventHandler<AddProgressEventArgs> addProgress = this.AddProgress;
			if (addProgress != null)
			{
				AddProgressEventArgs e = AddProgressEventArgs.Completed(this.ArchiveNameForEvent);
				addProgress(this, e);
			}
		}

		// Token: 0x06000EA3 RID: 3747 RVA: 0x00036DB0 File Offset: 0x00034FB0
		internal void AfterAddEntry(ZipEntry entry)
		{
			EventHandler<AddProgressEventArgs> addProgress = this.AddProgress;
			if (addProgress != null)
			{
				AddProgressEventArgs addProgressEventArgs = AddProgressEventArgs.AfterEntry(this.ArchiveNameForEvent, entry, this._entries.Count);
				addProgress(this, addProgressEventArgs);
				if (addProgressEventArgs.Cancel)
				{
					this._addOperationCanceled = true;
				}
			}
		}

		// Token: 0x06000EA4 RID: 3748 RVA: 0x00036DFC File Offset: 0x00034FFC
		internal bool OnZipErrorSaving(ZipEntry entry, Exception exc)
		{
			if (this.ZipError != null)
			{
				object @lock = this.LOCK;
				lock (@lock)
				{
					ZipErrorEventArgs zipErrorEventArgs = ZipErrorEventArgs.Saving(this.Name, entry, exc);
					this.ZipError(this, zipErrorEventArgs);
					if (zipErrorEventArgs.Cancel)
					{
						this._saveOperationCanceled = true;
					}
				}
			}
			return this._saveOperationCanceled;
		}

		// Token: 0x06000EA5 RID: 3749 RVA: 0x00036E7C File Offset: 0x0003507C
		public void ExtractAll(string path)
		{
			this._InternalExtractAll(path, true);
		}

		// Token: 0x06000EA6 RID: 3750 RVA: 0x00036E88 File Offset: 0x00035088
		public void ExtractAll(string path, ExtractExistingFileAction extractExistingFile)
		{
			this.ExtractExistingFile = extractExistingFile;
			this._InternalExtractAll(path, true);
		}

		// Token: 0x06000EA7 RID: 3751 RVA: 0x00036E9C File Offset: 0x0003509C
		private void _InternalExtractAll(string path, bool overrideExtractExistingProperty)
		{
			bool flag = this.Verbose;
			this._inExtractAll = true;
			try
			{
				this.OnExtractAllStarted(path);
				int num = 0;
				foreach (ZipEntry zipEntry in this._entries.Values)
				{
					if (flag)
					{
						this.StatusMessageTextWriter.WriteLine("\n{1,-22} {2,-8} {3,4}   {4,-8}  {0}", new object[]
						{
							"Name",
							"Modified",
							"Size",
							"Ratio",
							"Packed"
						});
						this.StatusMessageTextWriter.WriteLine(new string('-', 72));
						flag = false;
					}
					if (this.Verbose)
					{
						this.StatusMessageTextWriter.WriteLine("{1,-22} {2,-8} {3,4:F0}%   {4,-8} {0}", new object[]
						{
							zipEntry.FileName,
							zipEntry.LastModified.ToString("yyyy-MM-dd HH:mm:ss"),
							zipEntry.UncompressedSize,
							zipEntry.CompressionRatio,
							zipEntry.CompressedSize
						});
						if (!string.IsNullOrEmpty(zipEntry.Comment))
						{
							this.StatusMessageTextWriter.WriteLine("  Comment: {0}", zipEntry.Comment);
						}
					}
					zipEntry.Password = this._Password;
					this.OnExtractEntry(num, true, zipEntry, path);
					if (overrideExtractExistingProperty)
					{
						zipEntry.ExtractExistingFile = this.ExtractExistingFile;
					}
					zipEntry.Extract(path);
					num++;
					this.OnExtractEntry(num, false, zipEntry, path);
					if (this._extractOperationCanceled)
					{
						break;
					}
				}
				if (!this._extractOperationCanceled)
				{
					foreach (ZipEntry zipEntry2 in this._entries.Values)
					{
						if (zipEntry2.IsDirectory || zipEntry2.FileName.EndsWith("/"))
						{
							string fileOrDirectory = (!zipEntry2.FileName.StartsWith("/")) ? Path.Combine(path, zipEntry2.FileName) : Path.Combine(path, zipEntry2.FileName.Substring(1));
							zipEntry2._SetTimes(fileOrDirectory, false);
						}
					}
					this.OnExtractAllCompleted(path);
				}
			}
			finally
			{
				this._inExtractAll = false;
			}
		}

		// Token: 0x06000EA8 RID: 3752 RVA: 0x00037148 File Offset: 0x00035348
		public static ZipFile Read(string fileName)
		{
			return ZipFile.Read(fileName, null, null, null);
		}

		// Token: 0x06000EA9 RID: 3753 RVA: 0x00037154 File Offset: 0x00035354
		public static ZipFile Read(string fileName, ReadOptions options)
		{
			if (options == null)
			{
				throw new ArgumentNullException("options");
			}
			return ZipFile.Read(fileName, options.StatusMessageWriter, options.Encoding, options.ReadProgress);
		}

		// Token: 0x06000EAA RID: 3754 RVA: 0x0003718C File Offset: 0x0003538C
		private static ZipFile Read(string fileName, TextWriter statusMessageWriter, Encoding encoding, EventHandler<ReadProgressEventArgs> readProgress)
		{
			ZipFile zipFile = new ZipFile();
			zipFile.AlternateEncoding = (encoding ?? ZipFile.DefaultEncoding);
			zipFile.AlternateEncodingUsage = ZipOption.Always;
			zipFile._StatusMessageTextWriter = statusMessageWriter;
			zipFile._name = fileName;
			if (readProgress != null)
			{
				zipFile.ReadProgress = readProgress;
			}
			if (zipFile.Verbose)
			{
				zipFile._StatusMessageTextWriter.WriteLine("reading from {0}...", fileName);
			}
			ZipFile.ReadIntoInstance(zipFile);
			zipFile._fileAlreadyExists = true;
			return zipFile;
		}

		// Token: 0x06000EAB RID: 3755 RVA: 0x00037200 File Offset: 0x00035400
		public static ZipFile Read(Stream zipStream)
		{
			return ZipFile.Read(zipStream, null, null, null);
		}

		// Token: 0x06000EAC RID: 3756 RVA: 0x0003720C File Offset: 0x0003540C
		public static ZipFile Read(Stream zipStream, ReadOptions options)
		{
			if (options == null)
			{
				throw new ArgumentNullException("options");
			}
			return ZipFile.Read(zipStream, options.StatusMessageWriter, options.Encoding, options.ReadProgress);
		}

		// Token: 0x06000EAD RID: 3757 RVA: 0x00037244 File Offset: 0x00035444
		private static ZipFile Read(Stream zipStream, TextWriter statusMessageWriter, Encoding encoding, EventHandler<ReadProgressEventArgs> readProgress)
		{
			if (zipStream == null)
			{
				throw new ArgumentNullException("zipStream");
			}
			ZipFile zipFile = new ZipFile();
			zipFile._StatusMessageTextWriter = statusMessageWriter;
			zipFile._alternateEncoding = (encoding ?? ZipFile.DefaultEncoding);
			zipFile._alternateEncodingUsage = ZipOption.Always;
			if (readProgress != null)
			{
				ZipFile zipFile2 = zipFile;
				zipFile2.ReadProgress = (EventHandler<ReadProgressEventArgs>)Delegate.Combine(zipFile2.ReadProgress, readProgress);
			}
			zipFile._readstream = ((zipStream.Position != 0L) ? new OffsetStream(zipStream) : zipStream);
			zipFile._ReadStreamIsOurs = false;
			if (zipFile.Verbose)
			{
				zipFile._StatusMessageTextWriter.WriteLine("reading from stream...");
			}
			ZipFile.ReadIntoInstance(zipFile);
			return zipFile;
		}

		// Token: 0x06000EAE RID: 3758 RVA: 0x000372EC File Offset: 0x000354EC
		private static void ReadIntoInstance(ZipFile zf)
		{
			Stream readStream = zf.ReadStream;
			try
			{
				zf._readName = zf._name;
				if (!readStream.CanSeek)
				{
					ZipFile.ReadIntoInstance_Orig(zf);
					return;
				}
				zf.OnReadStarted();
				uint num = ZipFile.ReadFirstFourBytes(readStream);
				if (num == 101010256U)
				{
					return;
				}
				int num2 = 0;
				bool flag = false;
				long num3 = readStream.Length - 64L;
				long num4 = Math.Max(readStream.Length - 16384L, 10L);
				do
				{
					if (num3 < 0L)
					{
						num3 = 0L;
					}
					readStream.Seek(num3, SeekOrigin.Begin);
					long num5 = SharedUtilities.FindSignature(readStream, 101010256);
					if (num5 != -1L)
					{
						flag = true;
					}
					else
					{
						if (num3 == 0L)
						{
							break;
						}
						num2++;
						num3 -= (long)(32 * (num2 + 1) * num2);
					}
				}
				while (!flag && num3 > num4);
				if (flag)
				{
					zf._locEndOfCDS = readStream.Position - 4L;
					byte[] array = new byte[16];
					readStream.Read(array, 0, array.Length);
					zf._diskNumberWithCd = (uint)BitConverter.ToUInt16(array, 2);
					if (zf._diskNumberWithCd == 65535U)
					{
						throw new ZipException("Spanned archives with more than 65534 segments are not supported at this time.");
					}
					zf._diskNumberWithCd += 1U;
					int startIndex = 12;
					uint num6 = BitConverter.ToUInt32(array, startIndex);
					if (num6 == 4294967295U)
					{
						ZipFile.Zip64SeekToCentralDirectory(zf);
					}
					else
					{
						zf._OffsetOfCentralDirectory = num6;
						readStream.Seek((long)((ulong)num6), SeekOrigin.Begin);
					}
					ZipFile.ReadCentralDirectory(zf);
				}
				else
				{
					readStream.Seek(0L, SeekOrigin.Begin);
					ZipFile.ReadIntoInstance_Orig(zf);
				}
			}
			catch (Exception innerException)
			{
				if (zf._ReadStreamIsOurs && zf._readstream != null)
				{
					try
					{
						zf._readstream.Dispose();
						zf._readstream = null;
					}
					finally
					{
					}
				}
				throw new ZipException("Cannot read that as a ZipFile", innerException);
			}
			zf._contentsChanged = false;
		}

		// Token: 0x06000EAF RID: 3759 RVA: 0x000374FC File Offset: 0x000356FC
		private static void Zip64SeekToCentralDirectory(ZipFile zf)
		{
			Stream readStream = zf.ReadStream;
			byte[] array = new byte[16];
			readStream.Seek(-40L, SeekOrigin.Current);
			readStream.Read(array, 0, 16);
			long num = BitConverter.ToInt64(array, 8);
			zf._OffsetOfCentralDirectory = uint.MaxValue;
			zf._OffsetOfCentralDirectory64 = num;
			readStream.Seek(num, SeekOrigin.Begin);
			uint num2 = (uint)SharedUtilities.ReadInt(readStream);
			if (num2 != 101075792U)
			{
				throw new BadReadException(string.Format("  Bad signature (0x{0:X8}) looking for ZIP64 EoCD Record at position 0x{1:X8}", num2, readStream.Position));
			}
			readStream.Read(array, 0, 8);
			long num3 = BitConverter.ToInt64(array, 0);
			array = new byte[num3];
			readStream.Read(array, 0, array.Length);
			num = BitConverter.ToInt64(array, 36);
			readStream.Seek(num, SeekOrigin.Begin);
		}

		// Token: 0x06000EB0 RID: 3760 RVA: 0x000375BC File Offset: 0x000357BC
		private static uint ReadFirstFourBytes(Stream s)
		{
			return (uint)SharedUtilities.ReadInt(s);
		}

		// Token: 0x06000EB1 RID: 3761 RVA: 0x000375D4 File Offset: 0x000357D4
		private static void ReadCentralDirectory(ZipFile zf)
		{
			bool flag = false;
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			ZipEntry zipEntry;
			while ((zipEntry = ZipEntry.ReadDirEntry(zf, dictionary)) != null)
			{
				zipEntry.ResetDirEntry();
				zf.OnReadEntry(true, null);
				if (zf.Verbose)
				{
					zf.StatusMessageTextWriter.WriteLine("entry {0}", zipEntry.FileName);
				}
				zf._entries.Add(zipEntry.FileName, zipEntry);
				if (zipEntry._InputUsesZip64)
				{
					flag = true;
				}
				dictionary.Add(zipEntry.FileName, null);
			}
			if (flag)
			{
				zf.UseZip64WhenSaving = Zip64Option.Always;
			}
			if (zf._locEndOfCDS > 0L)
			{
				zf.ReadStream.Seek(zf._locEndOfCDS, SeekOrigin.Begin);
			}
			ZipFile.ReadCentralDirectoryFooter(zf);
			if (zf.Verbose && !string.IsNullOrEmpty(zf.Comment))
			{
				zf.StatusMessageTextWriter.WriteLine("Zip file Comment: {0}", zf.Comment);
			}
			if (zf.Verbose)
			{
				zf.StatusMessageTextWriter.WriteLine("read in {0} entries.", zf._entries.Count);
			}
			zf.OnReadCompleted();
		}

		// Token: 0x06000EB2 RID: 3762 RVA: 0x000376EC File Offset: 0x000358EC
		private static void ReadIntoInstance_Orig(ZipFile zf)
		{
			zf.OnReadStarted();
			zf._entries = new Dictionary<string, ZipEntry>();
			if (zf.Verbose)
			{
				if (zf.Name == null)
				{
					zf.StatusMessageTextWriter.WriteLine("Reading zip from stream...");
				}
				else
				{
					zf.StatusMessageTextWriter.WriteLine("Reading zip {0}...", zf.Name);
				}
			}
			bool first = true;
			ZipContainer zc = new ZipContainer(zf);
			ZipEntry zipEntry;
			while ((zipEntry = ZipEntry.ReadEntry(zc, first)) != null)
			{
				if (zf.Verbose)
				{
					zf.StatusMessageTextWriter.WriteLine("  {0}", zipEntry.FileName);
				}
				zf._entries.Add(zipEntry.FileName, zipEntry);
				first = false;
			}
			try
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				ZipEntry zipEntry2;
				while ((zipEntry2 = ZipEntry.ReadDirEntry(zf, dictionary)) != null)
				{
					ZipEntry zipEntry3 = zf._entries[zipEntry2.FileName];
					if (zipEntry3 != null)
					{
						zipEntry3._Comment = zipEntry2.Comment;
						if (zipEntry2.IsDirectory)
						{
							zipEntry3.MarkAsDirectory();
						}
					}
					dictionary.Add(zipEntry2.FileName, null);
				}
				if (zf._locEndOfCDS > 0L)
				{
					zf.ReadStream.Seek(zf._locEndOfCDS, SeekOrigin.Begin);
				}
				ZipFile.ReadCentralDirectoryFooter(zf);
				if (zf.Verbose && !string.IsNullOrEmpty(zf.Comment))
				{
					zf.StatusMessageTextWriter.WriteLine("Zip file Comment: {0}", zf.Comment);
				}
			}
			catch (ZipException)
			{
			}
			catch (IOException)
			{
			}
			zf.OnReadCompleted();
		}

		// Token: 0x06000EB3 RID: 3763 RVA: 0x000378A0 File Offset: 0x00035AA0
		private static void ReadCentralDirectoryFooter(ZipFile zf)
		{
			Stream readStream = zf.ReadStream;
			int num = SharedUtilities.ReadSignature(readStream);
			int num2 = 0;
			byte[] array;
			if ((long)num == 101075792L)
			{
				array = new byte[52];
				readStream.Read(array, 0, array.Length);
				long num3 = BitConverter.ToInt64(array, 0);
				if (num3 < 44L)
				{
					throw new ZipException("Bad size in the ZIP64 Central Directory.");
				}
				zf._versionMadeBy = BitConverter.ToUInt16(array, num2);
				num2 += 2;
				zf._versionNeededToExtract = BitConverter.ToUInt16(array, num2);
				num2 += 2;
				zf._diskNumberWithCd = BitConverter.ToUInt32(array, num2);
				num2 += 2;
				array = new byte[num3 - 44L];
				readStream.Read(array, 0, array.Length);
				num = SharedUtilities.ReadSignature(readStream);
				if ((long)num != 117853008L)
				{
					throw new ZipException("Inconsistent metadata in the ZIP64 Central Directory.");
				}
				array = new byte[16];
				readStream.Read(array, 0, array.Length);
				num = SharedUtilities.ReadSignature(readStream);
			}
			if ((long)num != 101010256L)
			{
				readStream.Seek(-4L, SeekOrigin.Current);
				throw new BadReadException(string.Format("Bad signature ({0:X8}) at position 0x{1:X8}", num, readStream.Position));
			}
			array = new byte[16];
			zf.ReadStream.Read(array, 0, array.Length);
			if (zf._diskNumberWithCd == 0U)
			{
				zf._diskNumberWithCd = (uint)BitConverter.ToUInt16(array, 2);
			}
			ZipFile.ReadZipFileComment(zf);
		}

		// Token: 0x06000EB4 RID: 3764 RVA: 0x000379F4 File Offset: 0x00035BF4
		private static void ReadZipFileComment(ZipFile zf)
		{
			byte[] array = new byte[2];
			zf.ReadStream.Read(array, 0, array.Length);
			short num = (short)((int)array[0] + (int)array[1] * 256);
			if (num > 0)
			{
				array = new byte[(int)num];
				zf.ReadStream.Read(array, 0, array.Length);
				string @string = zf.AlternateEncoding.GetString(array, 0, array.Length);
				zf.Comment = @string;
			}
		}

		// Token: 0x06000EB5 RID: 3765 RVA: 0x00037A60 File Offset: 0x00035C60
		public static bool IsZipFile(string fileName)
		{
			return ZipFile.IsZipFile(fileName, false);
		}

		// Token: 0x06000EB6 RID: 3766 RVA: 0x00037A6C File Offset: 0x00035C6C
		public static bool IsZipFile(string fileName, bool testExtract)
		{
			bool result = false;
			try
			{
				if (!File.Exists(fileName))
				{
					return false;
				}
				using (FileStream fileStream = File.Open(fileName, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
				{
					result = ZipFile.IsZipFile(fileStream, testExtract);
				}
			}
			catch (IOException)
			{
			}
			catch (ZipException)
			{
			}
			return result;
		}

		// Token: 0x06000EB7 RID: 3767 RVA: 0x00037B14 File Offset: 0x00035D14
		public static bool IsZipFile(Stream stream, bool testExtract)
		{
			if (stream == null)
			{
				throw new ArgumentNullException("stream");
			}
			bool result = false;
			try
			{
				if (!stream.CanRead)
				{
					return false;
				}
				Stream @null = Stream.Null;
				using (ZipFile zipFile = ZipFile.Read(stream, null, null, null))
				{
					if (testExtract)
					{
						foreach (ZipEntry zipEntry in zipFile)
						{
							if (!zipEntry.IsDirectory)
							{
								zipEntry.Extract(@null);
							}
						}
					}
				}
				result = true;
			}
			catch (IOException)
			{
			}
			catch (ZipException)
			{
			}
			return result;
		}

		// Token: 0x06000EB8 RID: 3768 RVA: 0x00037C30 File Offset: 0x00035E30
		private void DeleteFileWithRetry(string filename)
		{
			bool flag = false;
			int num = 3;
			int num2 = 0;
			while (num2 < num && !flag)
			{
				try
				{
					File.Delete(filename);
					flag = true;
				}
				catch (UnauthorizedAccessException)
				{
					Console.WriteLine("************************************************** Retry delete.");
					Thread.Sleep(200 + num2 * 200);
				}
				num2++;
			}
		}

		// Token: 0x06000EB9 RID: 3769 RVA: 0x00037CA4 File Offset: 0x00035EA4
		public void Save()
		{
			try
			{
				bool flag = false;
				this._saveOperationCanceled = false;
				this._numberOfSegmentsForMostRecentSave = 0U;
				this.OnSaveStarted();
				if (this.WriteStream == null)
				{
					throw new BadStateException("You haven't specified where to save the zip.");
				}
				if (this._name != null && this._name.EndsWith(".exe") && !this._SavingSfx)
				{
					throw new BadStateException("You specified an EXE for a plain zip file.");
				}
				if (!this._contentsChanged)
				{
					this.OnSaveCompleted();
					if (this.Verbose)
					{
						this.StatusMessageTextWriter.WriteLine("No save is necessary....");
					}
					return;
				}
				this.Reset(true);
				if (this.Verbose)
				{
					this.StatusMessageTextWriter.WriteLine("saving....");
				}
				if (this._entries.Count >= 65535 && this._zip64 == Zip64Option.Default)
				{
					throw new ZipException("The number of entries is 65535 or greater. Consider setting the UseZip64WhenSaving property on the ZipFile instance.");
				}
				int num = 0;
				ICollection<ZipEntry> collection;
				if (this.SortEntriesBeforeSaving)
				{
					ICollection<ZipEntry> entriesSorted = this.EntriesSorted;
					collection = entriesSorted;
				}
				else
				{
					collection = this.Entries;
				}
				ICollection<ZipEntry> collection2 = collection;
				foreach (ZipEntry zipEntry in collection2)
				{
					this.OnSaveEntry(num, zipEntry, true);
					zipEntry.Write(this.WriteStream);
					if (this._saveOperationCanceled)
					{
						break;
					}
					num++;
					this.OnSaveEntry(num, zipEntry, false);
					if (this._saveOperationCanceled)
					{
						break;
					}
					if (zipEntry.IncludedInMostRecentSave)
					{
						flag |= zipEntry.OutputUsedZip64.Value;
					}
				}
				if (this._saveOperationCanceled)
				{
					return;
				}
				ZipSegmentedStream zipSegmentedStream = this.WriteStream as ZipSegmentedStream;
				this._numberOfSegmentsForMostRecentSave = ((zipSegmentedStream == null) ? 1U : zipSegmentedStream.CurrentSegment);
				bool flag2 = ZipOutput.WriteCentralDirectoryStructure(this.WriteStream, collection2, this._numberOfSegmentsForMostRecentSave, this._zip64, this.Comment, new ZipContainer(this));
				this.OnSaveEvent(ZipProgressEventType.Saving_AfterSaveTempArchive);
				this._hasBeenSaved = true;
				this._contentsChanged = false;
				flag = (flag || flag2);
				this._OutputUsesZip64 = new bool?(flag);
				if (this._name != null && (this._temporaryFileName != null || zipSegmentedStream != null))
				{
					this.WriteStream.Dispose();
					if (this._saveOperationCanceled)
					{
						return;
					}
					if (this._fileAlreadyExists && this._readstream != null)
					{
						this._readstream.Close();
						this._readstream = null;
						foreach (ZipEntry zipEntry2 in collection2)
						{
							ZipSegmentedStream zipSegmentedStream2 = zipEntry2._archiveStream as ZipSegmentedStream;
							if (zipSegmentedStream2 != null)
							{
								zipSegmentedStream2.Dispose();
							}
							zipEntry2._archiveStream = null;
						}
					}
					string text = null;
					if (File.Exists(this._name))
					{
						text = this._name + "." + Path.GetRandomFileName();
						if (File.Exists(text))
						{
							this.DeleteFileWithRetry(text);
						}
						File.Move(this._name, text);
					}
					this.OnSaveEvent(ZipProgressEventType.Saving_BeforeRenameTempArchive);
					File.Move((zipSegmentedStream == null) ? this._temporaryFileName : zipSegmentedStream.CurrentTempName, this._name);
					this.OnSaveEvent(ZipProgressEventType.Saving_AfterRenameTempArchive);
					if (text != null)
					{
						try
						{
							if (File.Exists(text))
							{
								File.Delete(text);
							}
						}
						catch
						{
						}
					}
					this._fileAlreadyExists = true;
				}
				ZipFile.NotifyEntriesSaveComplete(collection2);
				this.OnSaveCompleted();
				this._JustSaved = true;
			}
			finally
			{
				this.CleanupAfterSaveOperation();
			}
		}

		// Token: 0x06000EBA RID: 3770 RVA: 0x000380B4 File Offset: 0x000362B4
		private static void NotifyEntriesSaveComplete(ICollection<ZipEntry> c)
		{
			foreach (ZipEntry zipEntry in c)
			{
				zipEntry.NotifySaveComplete();
			}
		}

		// Token: 0x06000EBB RID: 3771 RVA: 0x00038114 File Offset: 0x00036314
		private void RemoveTempFile()
		{
			try
			{
				if (File.Exists(this._temporaryFileName))
				{
					File.Delete(this._temporaryFileName);
				}
			}
			catch (IOException ex)
			{
				if (this.Verbose)
				{
					this.StatusMessageTextWriter.WriteLine("ZipFile::Save: could not delete temp file: {0}.", ex.Message);
				}
			}
		}

		// Token: 0x06000EBC RID: 3772 RVA: 0x00038184 File Offset: 0x00036384
		private void CleanupAfterSaveOperation()
		{
			if (this._name != null)
			{
				if (this._writestream != null)
				{
					try
					{
						this._writestream.Dispose();
					}
					catch (IOException)
					{
					}
				}
				this._writestream = null;
				if (this._temporaryFileName != null)
				{
					this.RemoveTempFile();
					this._temporaryFileName = null;
				}
			}
		}

		// Token: 0x06000EBD RID: 3773 RVA: 0x000381F8 File Offset: 0x000363F8
		public void Save(string fileName)
		{
			if (this._name == null)
			{
				this._writestream = null;
			}
			else
			{
				this._readName = this._name;
			}
			this._name = fileName;
			if (Directory.Exists(this._name))
			{
				throw new ZipException("Bad Directory", new ArgumentException("That name specifies an existing directory. Please specify a filename.", "fileName"));
			}
			this._contentsChanged = true;
			this._fileAlreadyExists = File.Exists(this._name);
			this.Save();
		}

		// Token: 0x06000EBE RID: 3774 RVA: 0x00038278 File Offset: 0x00036478
		public void Save(Stream outputStream)
		{
			if (outputStream == null)
			{
				throw new ArgumentNullException("outputStream");
			}
			if (!outputStream.CanWrite)
			{
				throw new ArgumentException("Must be a writable stream.", "outputStream");
			}
			this._name = null;
			this._writestream = new CountingStream(outputStream);
			this._contentsChanged = true;
			this._fileAlreadyExists = false;
			this.Save();
		}

		// Token: 0x1700012D RID: 301
		// (get) Token: 0x06000EBF RID: 3775 RVA: 0x000382D8 File Offset: 0x000364D8
		// (set) Token: 0x06000EC0 RID: 3776 RVA: 0x000382E0 File Offset: 0x000364E0
		public bool FullScan { get; set; }

		// Token: 0x1700012E RID: 302
		// (get) Token: 0x06000EC1 RID: 3777 RVA: 0x000382EC File Offset: 0x000364EC
		// (set) Token: 0x06000EC2 RID: 3778 RVA: 0x000382F4 File Offset: 0x000364F4
		public bool SortEntriesBeforeSaving { get; set; }

		// Token: 0x1700012F RID: 303
		// (get) Token: 0x06000EC3 RID: 3779 RVA: 0x00038300 File Offset: 0x00036500
		// (set) Token: 0x06000EC4 RID: 3780 RVA: 0x00038308 File Offset: 0x00036508
		public bool AddDirectoryWillTraverseReparsePoints { get; set; }

		// Token: 0x17000130 RID: 304
		// (get) Token: 0x06000EC5 RID: 3781 RVA: 0x00038314 File Offset: 0x00036514
		// (set) Token: 0x06000EC6 RID: 3782 RVA: 0x0003831C File Offset: 0x0003651C
		public int BufferSize
		{
			get
			{
				return this._BufferSize;
			}
			set
			{
				this._BufferSize = value;
			}
		}

		// Token: 0x17000131 RID: 305
		// (get) Token: 0x06000EC7 RID: 3783 RVA: 0x00038328 File Offset: 0x00036528
		// (set) Token: 0x06000EC8 RID: 3784 RVA: 0x00038330 File Offset: 0x00036530
		public int CodecBufferSize { get; set; }

		// Token: 0x17000132 RID: 306
		// (get) Token: 0x06000EC9 RID: 3785 RVA: 0x0003833C File Offset: 0x0003653C
		// (set) Token: 0x06000ECA RID: 3786 RVA: 0x00038344 File Offset: 0x00036544
		public bool FlattenFoldersOnExtract { get; set; }

		// Token: 0x17000133 RID: 307
		// (get) Token: 0x06000ECB RID: 3787 RVA: 0x00038350 File Offset: 0x00036550
		// (set) Token: 0x06000ECC RID: 3788 RVA: 0x00038358 File Offset: 0x00036558
		public CompressionStrategy Strategy
		{
			get
			{
				return this._Strategy;
			}
			set
			{
				this._Strategy = value;
			}
		}

		// Token: 0x17000134 RID: 308
		// (get) Token: 0x06000ECD RID: 3789 RVA: 0x00038364 File Offset: 0x00036564
		// (set) Token: 0x06000ECE RID: 3790 RVA: 0x0003836C File Offset: 0x0003656C
		public string Name
		{
			get
			{
				return this._name;
			}
			set
			{
				this._name = value;
			}
		}

		// Token: 0x17000135 RID: 309
		// (get) Token: 0x06000ECF RID: 3791 RVA: 0x00038378 File Offset: 0x00036578
		// (set) Token: 0x06000ED0 RID: 3792 RVA: 0x00038380 File Offset: 0x00036580
		public CompressionLevel CompressionLevel { get; set; }

		// Token: 0x17000136 RID: 310
		// (get) Token: 0x06000ED1 RID: 3793 RVA: 0x0003838C File Offset: 0x0003658C
		// (set) Token: 0x06000ED2 RID: 3794 RVA: 0x00038394 File Offset: 0x00036594
		public CompressionMethod CompressionMethod
		{
			get
			{
				return this._compressionMethod;
			}
			set
			{
				this._compressionMethod = value;
			}
		}

		// Token: 0x17000137 RID: 311
		// (get) Token: 0x06000ED3 RID: 3795 RVA: 0x000383A0 File Offset: 0x000365A0
		// (set) Token: 0x06000ED4 RID: 3796 RVA: 0x000383A8 File Offset: 0x000365A8
		public string Comment
		{
			get
			{
				return this._Comment;
			}
			set
			{
				this._Comment = value;
				this._contentsChanged = true;
			}
		}

		// Token: 0x17000138 RID: 312
		// (get) Token: 0x06000ED5 RID: 3797 RVA: 0x000383B8 File Offset: 0x000365B8
		// (set) Token: 0x06000ED6 RID: 3798 RVA: 0x000383C0 File Offset: 0x000365C0
		public bool EmitTimesInWindowsFormatWhenSaving
		{
			get
			{
				return this._emitNtfsTimes;
			}
			set
			{
				this._emitNtfsTimes = value;
			}
		}

		// Token: 0x17000139 RID: 313
		// (get) Token: 0x06000ED7 RID: 3799 RVA: 0x000383CC File Offset: 0x000365CC
		// (set) Token: 0x06000ED8 RID: 3800 RVA: 0x000383D4 File Offset: 0x000365D4
		public bool EmitTimesInUnixFormatWhenSaving
		{
			get
			{
				return this._emitUnixTimes;
			}
			set
			{
				this._emitUnixTimes = value;
			}
		}

		// Token: 0x1700013A RID: 314
		// (get) Token: 0x06000ED9 RID: 3801 RVA: 0x000383E0 File Offset: 0x000365E0
		internal bool Verbose
		{
			get
			{
				return this._StatusMessageTextWriter != null;
			}
		}

		// Token: 0x06000EDA RID: 3802 RVA: 0x000383F0 File Offset: 0x000365F0
		public bool ContainsEntry(string name)
		{
			return this._entries.ContainsKey(SharedUtilities.NormalizePathForUseInZipFile(name));
		}

		// Token: 0x1700013B RID: 315
		// (get) Token: 0x06000EDB RID: 3803 RVA: 0x00038404 File Offset: 0x00036604
		// (set) Token: 0x06000EDC RID: 3804 RVA: 0x0003840C File Offset: 0x0003660C
		public bool CaseSensitiveRetrieval
		{
			get
			{
				return this._CaseSensitiveRetrieval;
			}
			set
			{
				if (value != this._CaseSensitiveRetrieval)
				{
					this._CaseSensitiveRetrieval = value;
					this._initEntriesDictionary();
				}
			}
		}

		// Token: 0x1700013C RID: 316
		// (get) Token: 0x06000EDD RID: 3805 RVA: 0x00038428 File Offset: 0x00036628
		// (set) Token: 0x06000EDE RID: 3806 RVA: 0x0003844C File Offset: 0x0003664C
		[Obsolete("Beginning with v1.9.1.6 of DotNetZip, this property is obsolete.  It will be removed in a future version of the library. Your applications should  use AlternateEncoding and AlternateEncodingUsage instead.")]
		public bool UseUnicodeAsNecessary
		{
			get
			{
				return this._alternateEncoding == Encoding.GetEncoding("UTF-8") && this._alternateEncodingUsage == ZipOption.AsNecessary;
			}
			set
			{
				if (value)
				{
					this._alternateEncoding = Encoding.GetEncoding("UTF-8");
					this._alternateEncodingUsage = ZipOption.AsNecessary;
				}
				else
				{
					this._alternateEncoding = ZipFile.DefaultEncoding;
					this._alternateEncodingUsage = ZipOption.Default;
				}
			}
		}

		// Token: 0x1700013D RID: 317
		// (get) Token: 0x06000EDF RID: 3807 RVA: 0x00038490 File Offset: 0x00036690
		// (set) Token: 0x06000EE0 RID: 3808 RVA: 0x00038498 File Offset: 0x00036698
		public Zip64Option UseZip64WhenSaving
		{
			get
			{
				return this._zip64;
			}
			set
			{
				this._zip64 = value;
			}
		}

		// Token: 0x1700013E RID: 318
		// (get) Token: 0x06000EE1 RID: 3809 RVA: 0x000384A4 File Offset: 0x000366A4
		public bool? RequiresZip64
		{
			get
			{
				if (this._entries.Count > 65534)
				{
					return new bool?(true);
				}
				if (!this._hasBeenSaved || this._contentsChanged)
				{
					return null;
				}
				foreach (ZipEntry zipEntry in this._entries.Values)
				{
					if (zipEntry.RequiresZip64.Value)
					{
						return new bool?(true);
					}
				}
				return new bool?(false);
			}
		}

		// Token: 0x1700013F RID: 319
		// (get) Token: 0x06000EE2 RID: 3810 RVA: 0x00038570 File Offset: 0x00036770
		public bool? OutputUsedZip64
		{
			get
			{
				return this._OutputUsesZip64;
			}
		}

		// Token: 0x17000140 RID: 320
		// (get) Token: 0x06000EE3 RID: 3811 RVA: 0x00038578 File Offset: 0x00036778
		public bool? InputUsesZip64
		{
			get
			{
				if (this._entries.Count > 65534)
				{
					return new bool?(true);
				}
				foreach (ZipEntry zipEntry in this)
				{
					if (zipEntry.Source != ZipEntrySource.ZipFile)
					{
						return null;
					}
					if (zipEntry._InputUsesZip64)
					{
						return new bool?(true);
					}
				}
				return new bool?(false);
			}
		}

		// Token: 0x17000141 RID: 321
		// (get) Token: 0x06000EE4 RID: 3812 RVA: 0x00038628 File Offset: 0x00036828
		// (set) Token: 0x06000EE5 RID: 3813 RVA: 0x00038640 File Offset: 0x00036840
		[Obsolete("use AlternateEncoding instead.")]
		public Encoding ProvisionalAlternateEncoding
		{
			get
			{
				if (this._alternateEncodingUsage == ZipOption.AsNecessary)
				{
					return this._alternateEncoding;
				}
				return null;
			}
			set
			{
				this._alternateEncoding = value;
				this._alternateEncodingUsage = ZipOption.AsNecessary;
			}
		}

		// Token: 0x17000142 RID: 322
		// (get) Token: 0x06000EE6 RID: 3814 RVA: 0x00038650 File Offset: 0x00036850
		// (set) Token: 0x06000EE7 RID: 3815 RVA: 0x00038658 File Offset: 0x00036858
		public Encoding AlternateEncoding
		{
			get
			{
				return this._alternateEncoding;
			}
			set
			{
				this._alternateEncoding = value;
			}
		}

		// Token: 0x17000143 RID: 323
		// (get) Token: 0x06000EE8 RID: 3816 RVA: 0x00038664 File Offset: 0x00036864
		// (set) Token: 0x06000EE9 RID: 3817 RVA: 0x0003866C File Offset: 0x0003686C
		public ZipOption AlternateEncodingUsage
		{
			get
			{
				return this._alternateEncodingUsage;
			}
			set
			{
				this._alternateEncodingUsage = value;
			}
		}

		// Token: 0x17000144 RID: 324
		// (get) Token: 0x06000EEA RID: 3818 RVA: 0x00038678 File Offset: 0x00036878
		public static Encoding DefaultEncoding
		{
			get
			{
				return ZipFile._defaultEncoding;
			}
		}

		// Token: 0x17000145 RID: 325
		// (get) Token: 0x06000EEB RID: 3819 RVA: 0x00038680 File Offset: 0x00036880
		// (set) Token: 0x06000EEC RID: 3820 RVA: 0x00038688 File Offset: 0x00036888
		public TextWriter StatusMessageTextWriter
		{
			get
			{
				return this._StatusMessageTextWriter;
			}
			set
			{
				this._StatusMessageTextWriter = value;
			}
		}

		// Token: 0x17000146 RID: 326
		// (get) Token: 0x06000EED RID: 3821 RVA: 0x00038694 File Offset: 0x00036894
		// (set) Token: 0x06000EEE RID: 3822 RVA: 0x0003869C File Offset: 0x0003689C
		public string TempFileFolder
		{
			get
			{
				return this._TempFileFolder;
			}
			set
			{
				this._TempFileFolder = value;
				if (value == null)
				{
					return;
				}
				if (!Directory.Exists(value))
				{
					throw new FileNotFoundException(string.Format("That directory ({0}) does not exist.", value));
				}
			}
		}

		// Token: 0x17000147 RID: 327
		// (get) Token: 0x06000EF0 RID: 3824 RVA: 0x00038714 File Offset: 0x00036914
		// (set) Token: 0x06000EEF RID: 3823 RVA: 0x000386D4 File Offset: 0x000368D4
		public string Password
		{
			private get
			{
				return this._Password;
			}
			set
			{
				this._Password = value;
				if (this._Password == null)
				{
					this.Encryption = EncryptionAlgorithm.None;
				}
				else if (this.Encryption == EncryptionAlgorithm.None)
				{
					this.Encryption = EncryptionAlgorithm.PkzipWeak;
				}
			}
		}

		// Token: 0x17000148 RID: 328
		// (get) Token: 0x06000EF1 RID: 3825 RVA: 0x0003871C File Offset: 0x0003691C
		// (set) Token: 0x06000EF2 RID: 3826 RVA: 0x00038724 File Offset: 0x00036924
		public ExtractExistingFileAction ExtractExistingFile { get; set; }

		// Token: 0x17000149 RID: 329
		// (get) Token: 0x06000EF3 RID: 3827 RVA: 0x00038730 File Offset: 0x00036930
		// (set) Token: 0x06000EF4 RID: 3828 RVA: 0x0003874C File Offset: 0x0003694C
		public ZipErrorAction ZipErrorAction
		{
			get
			{
				if (this.ZipError != null)
				{
					this._zipErrorAction = ZipErrorAction.InvokeErrorEvent;
				}
				return this._zipErrorAction;
			}
			set
			{
				this._zipErrorAction = value;
				if (this._zipErrorAction != ZipErrorAction.InvokeErrorEvent && this.ZipError != null)
				{
					this.ZipError = null;
				}
			}
		}

		// Token: 0x1700014A RID: 330
		// (get) Token: 0x06000EF5 RID: 3829 RVA: 0x00038774 File Offset: 0x00036974
		// (set) Token: 0x06000EF6 RID: 3830 RVA: 0x0003877C File Offset: 0x0003697C
		public EncryptionAlgorithm Encryption
		{
			get
			{
				return this._Encryption;
			}
			set
			{
				if (value == EncryptionAlgorithm.Unsupported)
				{
					throw new InvalidOperationException("You may not set Encryption to that value.");
				}
				this._Encryption = value;
			}
		}

		// Token: 0x1700014B RID: 331
		// (get) Token: 0x06000EF7 RID: 3831 RVA: 0x00038798 File Offset: 0x00036998
		// (set) Token: 0x06000EF8 RID: 3832 RVA: 0x000387A0 File Offset: 0x000369A0
		public SetCompressionCallback SetCompression { get; set; }

		// Token: 0x1700014C RID: 332
		// (get) Token: 0x06000EF9 RID: 3833 RVA: 0x000387AC File Offset: 0x000369AC
		// (set) Token: 0x06000EFA RID: 3834 RVA: 0x000387B4 File Offset: 0x000369B4
		public int MaxOutputSegmentSize
		{
			get
			{
				return this._maxOutputSegmentSize;
			}
			set
			{
				if (value < 65536 && value != 0)
				{
					throw new ZipException("The minimum acceptable segment size is 65536.");
				}
				this._maxOutputSegmentSize = value;
			}
		}

		// Token: 0x1700014D RID: 333
		// (get) Token: 0x06000EFB RID: 3835 RVA: 0x000387DC File Offset: 0x000369DC
		public int NumberOfSegmentsForMostRecentSave
		{
			get
			{
				return (int)(this._numberOfSegmentsForMostRecentSave + 1U);
			}
		}

		// Token: 0x1700014E RID: 334
		// (get) Token: 0x06000EFD RID: 3837 RVA: 0x00038824 File Offset: 0x00036A24
		// (set) Token: 0x06000EFC RID: 3836 RVA: 0x000387E8 File Offset: 0x000369E8
		public long ParallelDeflateThreshold
		{
			get
			{
				return this._ParallelDeflateThreshold;
			}
			set
			{
				if (value != 0L && value != -1L && value < 65536L)
				{
					throw new ArgumentOutOfRangeException("ParallelDeflateThreshold should be -1, 0, or > 65536");
				}
				this._ParallelDeflateThreshold = value;
			}
		}

		// Token: 0x1700014F RID: 335
		// (get) Token: 0x06000EFE RID: 3838 RVA: 0x0003882C File Offset: 0x00036A2C
		// (set) Token: 0x06000EFF RID: 3839 RVA: 0x00038834 File Offset: 0x00036A34
		public int ParallelDeflateMaxBufferPairs
		{
			get
			{
				return this._maxBufferPairs;
			}
			set
			{
				if (value < 4)
				{
					throw new ArgumentOutOfRangeException("ParallelDeflateMaxBufferPairs", "Value must be 4 or greater.");
				}
				this._maxBufferPairs = value;
			}
		}

		// Token: 0x06000F00 RID: 3840 RVA: 0x00038854 File Offset: 0x00036A54
		public override string ToString()
		{
			return string.Format("ZipFile::{0}", this.Name);
		}

		// Token: 0x17000150 RID: 336
		// (get) Token: 0x06000F01 RID: 3841 RVA: 0x00038868 File Offset: 0x00036A68
		public static Version LibraryVersion
		{
			get
			{
				return Assembly.GetExecutingAssembly().GetName().Version;
			}
		}

		// Token: 0x06000F02 RID: 3842 RVA: 0x0003887C File Offset: 0x00036A7C
		internal void NotifyEntryChanged()
		{
			this._contentsChanged = true;
		}

		// Token: 0x06000F03 RID: 3843 RVA: 0x00038888 File Offset: 0x00036A88
		internal Stream StreamForDiskNumber(uint diskNumber)
		{
			if (diskNumber + 1U == this._diskNumberWithCd || (diskNumber == 0U && this._diskNumberWithCd == 0U))
			{
				return this.ReadStream;
			}
			return ZipSegmentedStream.ForReading(this._readName ?? this._name, diskNumber, this._diskNumberWithCd);
		}

		// Token: 0x06000F04 RID: 3844 RVA: 0x000388DC File Offset: 0x00036ADC
		internal void Reset(bool whileSaving)
		{
			if (this._JustSaved)
			{
				using (ZipFile zipFile = new ZipFile())
				{
					zipFile._readName = (zipFile._name = ((!whileSaving) ? this._name : (this._readName ?? this._name)));
					zipFile.AlternateEncoding = this.AlternateEncoding;
					zipFile.AlternateEncodingUsage = this.AlternateEncodingUsage;
					ZipFile.ReadIntoInstance(zipFile);
					foreach (ZipEntry zipEntry in zipFile)
					{
						foreach (ZipEntry zipEntry2 in this)
						{
							if (zipEntry.FileName == zipEntry2.FileName)
							{
								zipEntry2.CopyMetaData(zipEntry);
								break;
							}
						}
					}
				}
				this._JustSaved = false;
			}
		}

		// Token: 0x06000F05 RID: 3845 RVA: 0x00038A38 File Offset: 0x00036C38
		public void Initialize(string fileName)
		{
			try
			{
				this._InitInstance(fileName, null);
			}
			catch (Exception innerException)
			{
				throw new ZipException(string.Format("{0} is not a valid zip file", fileName), innerException);
			}
		}

		// Token: 0x06000F06 RID: 3846 RVA: 0x00038A88 File Offset: 0x00036C88
		private void _initEntriesDictionary()
		{
			StringComparer comparer = (!this.CaseSensitiveRetrieval) ? StringComparer.OrdinalIgnoreCase : StringComparer.Ordinal;
			this._entries = ((this._entries != null) ? new Dictionary<string, ZipEntry>(this._entries, comparer) : new Dictionary<string, ZipEntry>(comparer));
		}

		// Token: 0x06000F07 RID: 3847 RVA: 0x00038AD8 File Offset: 0x00036CD8
		private void _InitInstance(string zipFileName, TextWriter statusMessageWriter)
		{
			this._name = zipFileName;
			this._StatusMessageTextWriter = statusMessageWriter;
			this._contentsChanged = true;
			this.AddDirectoryWillTraverseReparsePoints = true;
			this.CompressionLevel = CompressionLevel.Default;
			this.ParallelDeflateThreshold = 524288L;
			this._initEntriesDictionary();
			if (File.Exists(this._name))
			{
				if (this.FullScan)
				{
					ZipFile.ReadIntoInstance_Orig(this);
				}
				else
				{
					ZipFile.ReadIntoInstance(this);
				}
				this._fileAlreadyExists = true;
			}
		}

		// Token: 0x17000151 RID: 337
		// (get) Token: 0x06000F08 RID: 3848 RVA: 0x00038B50 File Offset: 0x00036D50
		private List<ZipEntry> ZipEntriesAsList
		{
			get
			{
				if (this._zipEntriesAsList == null)
				{
					this._zipEntriesAsList = new List<ZipEntry>(this._entries.Values);
				}
				return this._zipEntriesAsList;
			}
		}

		// Token: 0x17000152 RID: 338
		public ZipEntry this[int ix]
		{
			get
			{
				return this.ZipEntriesAsList[ix];
			}
		}

		// Token: 0x17000153 RID: 339
		public ZipEntry this[string fileName]
		{
			get
			{
				string text = SharedUtilities.NormalizePathForUseInZipFile(fileName);
				if (this._entries.ContainsKey(text))
				{
					return this._entries[text];
				}
				text = text.Replace("/", "\\");
				if (this._entries.ContainsKey(text))
				{
					return this._entries[text];
				}
				return null;
			}
		}

		// Token: 0x17000154 RID: 340
		// (get) Token: 0x06000F0B RID: 3851 RVA: 0x00038BF0 File Offset: 0x00036DF0
		public ICollection<string> EntryFileNames
		{
			get
			{
				return this._entries.Keys;
			}
		}

		// Token: 0x17000155 RID: 341
		// (get) Token: 0x06000F0C RID: 3852 RVA: 0x00038C00 File Offset: 0x00036E00
		public ICollection<ZipEntry> Entries
		{
			get
			{
				return this._entries.Values;
			}
		}

		// Token: 0x17000156 RID: 342
		// (get) Token: 0x06000F0D RID: 3853 RVA: 0x00038C10 File Offset: 0x00036E10
		public ICollection<ZipEntry> EntriesSorted
		{
			get
			{
				List<ZipEntry> list = new List<ZipEntry>();
				foreach (ZipEntry item in this.Entries)
				{
					list.Add(item);
				}
				StringComparison sc = (!this.CaseSensitiveRetrieval) ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
				list.Sort((ZipEntry x, ZipEntry y) => string.Compare(x.FileName, y.FileName, sc));
				return list.AsReadOnly();
			}
		}

		// Token: 0x17000157 RID: 343
		// (get) Token: 0x06000F0E RID: 3854 RVA: 0x00038CB0 File Offset: 0x00036EB0
		public int Count
		{
			get
			{
				return this._entries.Count;
			}
		}

		// Token: 0x06000F0F RID: 3855 RVA: 0x00038CC0 File Offset: 0x00036EC0
		public void RemoveEntry(ZipEntry entry)
		{
			if (entry == null)
			{
				throw new ArgumentNullException("entry");
			}
			this._entries.Remove(SharedUtilities.NormalizePathForUseInZipFile(entry.FileName));
			this._zipEntriesAsList = null;
			this._contentsChanged = true;
		}

		// Token: 0x06000F10 RID: 3856 RVA: 0x00038D04 File Offset: 0x00036F04
		public void RemoveEntry(string fileName)
		{
			string fileName2 = ZipEntry.NameInArchive(fileName, null);
			ZipEntry zipEntry = this[fileName2];
			if (zipEntry == null)
			{
				throw new ArgumentException("The entry you specified was not found in the zip archive.");
			}
			this.RemoveEntry(zipEntry);
		}

		// Token: 0x06000F11 RID: 3857 RVA: 0x00038D3C File Offset: 0x00036F3C
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06000F12 RID: 3858 RVA: 0x00038D4C File Offset: 0x00036F4C
		protected virtual void Dispose(bool disposeManagedResources)
		{
			if (!this._disposed)
			{
				if (disposeManagedResources)
				{
					if (this._ReadStreamIsOurs && this._readstream != null)
					{
						this._readstream.Dispose();
						this._readstream = null;
					}
					if (this._temporaryFileName != null && this._name != null && this._writestream != null)
					{
						this._writestream.Dispose();
						this._writestream = null;
					}
					if (this.ParallelDeflater != null)
					{
						this.ParallelDeflater.Dispose();
						this.ParallelDeflater = null;
					}
				}
				this._disposed = true;
			}
		}

		// Token: 0x17000158 RID: 344
		// (get) Token: 0x06000F13 RID: 3859 RVA: 0x00038DEC File Offset: 0x00036FEC
		internal Stream ReadStream
		{
			get
			{
				if (this._readstream == null && (this._readName != null || this._name != null))
				{
					this._readstream = File.Open(this._readName ?? this._name, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
					this._ReadStreamIsOurs = true;
				}
				return this._readstream;
			}
		}

		// Token: 0x17000159 RID: 345
		// (get) Token: 0x06000F14 RID: 3860 RVA: 0x00038E48 File Offset: 0x00037048
		// (set) Token: 0x06000F15 RID: 3861 RVA: 0x00038ED4 File Offset: 0x000370D4
		private Stream WriteStream
		{
			get
			{
				if (this._writestream != null)
				{
					return this._writestream;
				}
				if (this._name == null)
				{
					return this._writestream;
				}
				if (this._maxOutputSegmentSize != 0)
				{
					this._writestream = ZipSegmentedStream.ForWriting(this._name, this._maxOutputSegmentSize);
					return this._writestream;
				}
				SharedUtilities.CreateAndOpenUniqueTempFile(this.TempFileFolder ?? Path.GetDirectoryName(this._name), out this._writestream, out this._temporaryFileName);
				return this._writestream;
			}
			set
			{
				if (value != null)
				{
					throw new ZipException("Cannot set the stream to a non-null value.");
				}
				this._writestream = null;
			}
		}

		// Token: 0x06000F16 RID: 3862 RVA: 0x00038EF0 File Offset: 0x000370F0
		public IEnumerator<ZipEntry> GetEnumerator()
		{
			foreach (ZipEntry e in this._entries.Values)
			{
				yield return e;
			}
			yield break;
		}

		// Token: 0x06000F17 RID: 3863 RVA: 0x00038F0C File Offset: 0x0003710C
		[DispId(-4)]
		public IEnumerator GetNewEnum()
		{
			return this.GetEnumerator();
		}

		// Token: 0x040009EB RID: 2539
		private long _lengthOfReadStream = -99L;

		// Token: 0x040009EC RID: 2540
		private TextWriter _StatusMessageTextWriter;

		// Token: 0x040009ED RID: 2541
		private bool _CaseSensitiveRetrieval;

		// Token: 0x040009EE RID: 2542
		private Stream _readstream;

		// Token: 0x040009EF RID: 2543
		private Stream _writestream;

		// Token: 0x040009F0 RID: 2544
		private ushort _versionMadeBy;

		// Token: 0x040009F1 RID: 2545
		private ushort _versionNeededToExtract;

		// Token: 0x040009F2 RID: 2546
		private uint _diskNumberWithCd;

		// Token: 0x040009F3 RID: 2547
		private int _maxOutputSegmentSize;

		// Token: 0x040009F4 RID: 2548
		private uint _numberOfSegmentsForMostRecentSave;

		// Token: 0x040009F5 RID: 2549
		private ZipErrorAction _zipErrorAction;

		// Token: 0x040009F6 RID: 2550
		private bool _disposed;

		// Token: 0x040009F7 RID: 2551
		private Dictionary<string, ZipEntry> _entries;

		// Token: 0x040009F8 RID: 2552
		private List<ZipEntry> _zipEntriesAsList;

		// Token: 0x040009F9 RID: 2553
		private string _name;

		// Token: 0x040009FA RID: 2554
		private string _readName;

		// Token: 0x040009FB RID: 2555
		private string _Comment;

		// Token: 0x040009FC RID: 2556
		internal string _Password;

		// Token: 0x040009FD RID: 2557
		private bool _emitNtfsTimes = true;

		// Token: 0x040009FE RID: 2558
		private bool _emitUnixTimes;

		// Token: 0x040009FF RID: 2559
		private CompressionStrategy _Strategy;

		// Token: 0x04000A00 RID: 2560
		private CompressionMethod _compressionMethod = CompressionMethod.Deflate;

		// Token: 0x04000A01 RID: 2561
		private bool _fileAlreadyExists;

		// Token: 0x04000A02 RID: 2562
		private string _temporaryFileName;

		// Token: 0x04000A03 RID: 2563
		private bool _contentsChanged;

		// Token: 0x04000A04 RID: 2564
		private bool _hasBeenSaved;

		// Token: 0x04000A05 RID: 2565
		private string _TempFileFolder;

		// Token: 0x04000A06 RID: 2566
		private bool _ReadStreamIsOurs = true;

		// Token: 0x04000A07 RID: 2567
		private object LOCK = new object();

		// Token: 0x04000A08 RID: 2568
		private bool _saveOperationCanceled;

		// Token: 0x04000A09 RID: 2569
		private bool _extractOperationCanceled;

		// Token: 0x04000A0A RID: 2570
		private bool _addOperationCanceled;

		// Token: 0x04000A0B RID: 2571
		private EncryptionAlgorithm _Encryption;

		// Token: 0x04000A0C RID: 2572
		private bool _JustSaved;

		// Token: 0x04000A0D RID: 2573
		private long _locEndOfCDS = -1L;

		// Token: 0x04000A0E RID: 2574
		private uint _OffsetOfCentralDirectory;

		// Token: 0x04000A0F RID: 2575
		private long _OffsetOfCentralDirectory64;

		// Token: 0x04000A10 RID: 2576
		private bool? _OutputUsesZip64;

		// Token: 0x04000A11 RID: 2577
		internal bool _inExtractAll;

		// Token: 0x04000A12 RID: 2578
		private Encoding _alternateEncoding = Encoding.GetEncoding("utf-8");

		// Token: 0x04000A13 RID: 2579
		private ZipOption _alternateEncodingUsage;

		// Token: 0x04000A14 RID: 2580
		private static Encoding _defaultEncoding = Encoding.GetEncoding("utf-8");

		// Token: 0x04000A15 RID: 2581
		private int _BufferSize = ZipFile.BufferSizeDefault;

		// Token: 0x04000A16 RID: 2582
		internal ParallelDeflateOutputStream ParallelDeflater;

		// Token: 0x04000A17 RID: 2583
		private long _ParallelDeflateThreshold;

		// Token: 0x04000A18 RID: 2584
		private int _maxBufferPairs = 16;

		// Token: 0x04000A19 RID: 2585
		internal Zip64Option _zip64;

		// Token: 0x04000A1A RID: 2586
		private bool _SavingSfx;

		// Token: 0x04000A1B RID: 2587
		public static readonly int BufferSizeDefault = 32768;
	}
}
