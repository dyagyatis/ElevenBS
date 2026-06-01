using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Text;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x02000266 RID: 614
	public class ZipStorer : IDisposable
	{
		// Token: 0x1700033C RID: 828
		// (get) Token: 0x06001633 RID: 5683 RVA: 0x0000EFEA File Offset: 0x0000D1EA
		// (set) Token: 0x06001634 RID: 5684 RVA: 0x0000EFF2 File Offset: 0x0000D1F2
		public bool EncodeUTF8 { get; set; }

		// Token: 0x1700033D RID: 829
		// (get) Token: 0x06001635 RID: 5685 RVA: 0x0000EFFB File Offset: 0x0000D1FB
		// (set) Token: 0x06001636 RID: 5686 RVA: 0x0000F003 File Offset: 0x0000D203
		public bool ForceDeflating { get; set; }

		// Token: 0x06001637 RID: 5687 RVA: 0x00085478 File Offset: 0x00083678
		static ZipStorer()
		{
			for (int i = 0; i < ZipStorer.CrcTable.Length; i++)
			{
				uint num = (uint)i;
				for (int j = 0; j < 8; j++)
				{
					if ((num & 1U) != 0U)
					{
						num = 3988292384U ^ (num >> 1);
					}
					else
					{
						num >>= 1;
					}
				}
				ZipStorer.CrcTable[i] = num;
			}
		}

		// Token: 0x06001638 RID: 5688 RVA: 0x0000F00C File Offset: 0x0000D20C
		public static ZipStorer Create(string _filename, string _comment)
		{
			ZipStorer zipStorer = ZipStorer.Create(new FileStream(_filename, FileMode.Create, FileAccess.ReadWrite), _comment);
			zipStorer.Comment = _comment;
			zipStorer.FileName = _filename;
			return zipStorer;
		}

		// Token: 0x06001639 RID: 5689 RVA: 0x0000F02A File Offset: 0x0000D22A
		public static ZipStorer Create(Stream _stream, string _comment)
		{
			return new ZipStorer
			{
				Comment = _comment,
				ZipFileStream = _stream,
				Access = FileAccess.Write
			};
		}

		// Token: 0x0600163A RID: 5690 RVA: 0x0000F046 File Offset: 0x0000D246
		public static ZipStorer Open(string _filename, FileAccess _access)
		{
			ZipStorer zipStorer = ZipStorer.Open(new FileStream(_filename, FileMode.Open, (_access == FileAccess.Read) ? FileAccess.Read : FileAccess.ReadWrite), _access);
			zipStorer.FileName = _filename;
			return zipStorer;
		}

		// Token: 0x0600163B RID: 5691 RVA: 0x000854E0 File Offset: 0x000836E0
		public static ZipStorer Open(Stream _stream, FileAccess _access)
		{
			if (_stream != null)
			{
				if (!_stream.CanSeek && _access != FileAccess.Read)
				{
					throw new InvalidOperationException("Stream cannot seek");
				}
				ZipStorer zipStorer = new ZipStorer
				{
					ZipFileStream = _stream,
					Access = _access
				};
				if (zipStorer.ReadFileInfo())
				{
					return zipStorer;
				}
			}
			throw new InvalidDataException();
		}

		// Token: 0x0600163C RID: 5692 RVA: 0x0008552C File Offset: 0x0008372C
		public void AddFile(Compression _method, string _pathname, string _filenameInZip, string _comment)
		{
			if (this.Access == FileAccess.Read)
			{
				throw new InvalidOperationException("Writing is not alowed");
			}
			FileStream fileStream = new FileStream(_pathname, FileMode.Open, FileAccess.Read);
			this.AddStream(_method, _filenameInZip, fileStream, File.GetLastWriteTime(_pathname), _comment);
			fileStream.Close();
		}

		// Token: 0x0600163D RID: 5693 RVA: 0x00085570 File Offset: 0x00083770
		public void AddStream(Compression _method, string _filenameInZip, Stream _source, DateTime _modTime, string _comment)
		{
			if (this.Access == FileAccess.Read || _source == null || string.IsNullOrEmpty(_filenameInZip))
			{
				throw new InvalidOperationException("Writing is not alowed");
			}
			ZipFileEntry zipFileEntry = new ZipFileEntry
			{
				Method = _method,
				EncodeUTF8 = this.EncodeUTF8,
				FilenameInZip = ZipStorer.NormalizedFilename(_filenameInZip),
				Comment = (_comment ?? ""),
				Crc32 = 0U,
				HeaderOffset = (uint)this.ZipFileStream.Position,
				ModifyTime = _modTime
			};
			this.WriteLocalHeader(ref zipFileEntry);
			zipFileEntry.FileOffset = (uint)this.ZipFileStream.Position;
			this.Store(ref zipFileEntry, _source);
			_source.Close();
			this.UpdateCrcAndSizes(ref zipFileEntry);
			this.Files.Add(zipFileEntry);
		}

		// Token: 0x0600163E RID: 5694 RVA: 0x0008563C File Offset: 0x0008383C
		public void Close()
		{
			if (this.Access != FileAccess.Read)
			{
				uint num = (uint)this.ZipFileStream.Position;
				uint num2 = 0U;
				if (this.CentralDirImage != null)
				{
					this.ZipFileStream.Write(this.CentralDirImage, 0, this.CentralDirImage.Length);
				}
				for (int i = 0; i < this.Files.Count; i++)
				{
					long position = this.ZipFileStream.Position;
					this.WriteCentralDirRecord(this.Files[i]);
					num2 += (uint)(this.ZipFileStream.Position - position);
				}
				if (this.CentralDirImage != null)
				{
					this.WriteEndRecord(num2 + (uint)this.CentralDirImage.Length, num);
				}
				else
				{
					this.WriteEndRecord(num2, num);
				}
			}
			if (this.ZipFileStream != null)
			{
				this.ZipFileStream.Flush();
				this.ZipFileStream.Dispose();
				this.ZipFileStream = null;
			}
		}

		// Token: 0x0600163F RID: 5695 RVA: 0x00085714 File Offset: 0x00083914
		public List<ZipFileEntry> ReadCentralDir()
		{
			if (this.CentralDirImage == null)
			{
				throw new InvalidOperationException("Central directory currently does not exist");
			}
			List<ZipFileEntry> list = new List<ZipFileEntry>();
			int num = 0;
			while (num < this.CentralDirImage.Length && BitConverter.ToUInt32(this.CentralDirImage, num) == 33639248U)
			{
				bool flag = (BitConverter.ToUInt16(this.CentralDirImage, num + 8) & 2048) > 0;
				ushort num2 = BitConverter.ToUInt16(this.CentralDirImage, num + 10);
				uint num3 = BitConverter.ToUInt32(this.CentralDirImage, num + 16);
				uint num4 = BitConverter.ToUInt32(this.CentralDirImage, num + 20);
				uint num5 = BitConverter.ToUInt32(this.CentralDirImage, num + 24);
				ushort num6 = BitConverter.ToUInt16(this.CentralDirImage, num + 28);
				ushort num7 = BitConverter.ToUInt16(this.CentralDirImage, num + 30);
				ushort num8 = BitConverter.ToUInt16(this.CentralDirImage, num + 32);
				uint num9 = BitConverter.ToUInt32(this.CentralDirImage, num + 42);
				uint num10 = (uint)(46 + num6 + num7 + num8);
				Encoding encoding = (flag ? Encoding.UTF8 : ZipStorer.DefaultEncoding);
				ZipFileEntry zipFileEntry = new ZipFileEntry
				{
					Method = (Compression)num2,
					FilenameInZip = encoding.GetString(this.CentralDirImage, num + 46, (int)num6),
					FileOffset = this.GetFileOffset(num9),
					FileSize = num5,
					CompressedSize = num4,
					HeaderOffset = num9,
					HeaderSize = num10,
					Crc32 = num3,
					ModifyTime = DateTime.Now
				};
				if (num8 > 0)
				{
					zipFileEntry.Comment = encoding.GetString(this.CentralDirImage, num + 46 + (int)num6 + (int)num7, (int)num8);
				}
				list.Add(zipFileEntry);
				num += (int)(46 + num6 + num7 + num8);
			}
			return list;
		}

		// Token: 0x06001640 RID: 5696 RVA: 0x000858D0 File Offset: 0x00083AD0
		public bool ExtractFile(ZipFileEntry _zfe, string _filename)
		{
			string directoryName = Path.GetDirectoryName(_filename);
			if (!Directory.Exists(directoryName))
			{
				Directory.CreateDirectory(directoryName);
			}
			if (Directory.Exists(_filename))
			{
				return true;
			}
			bool flag;
			using (Stream stream = new FileStream(_filename, FileMode.Create, FileAccess.Write))
			{
				flag = this.ExtractFile(_zfe, stream);
			}
			File.SetCreationTime(_filename, _zfe.ModifyTime);
			File.SetLastWriteTime(_filename, _zfe.ModifyTime);
			return flag;
		}

		// Token: 0x06001641 RID: 5697 RVA: 0x00085948 File Offset: 0x00083B48
		public bool ExtractFile(ZipFileEntry _zfe, Stream _stream)
		{
			if (_stream == null || !_stream.CanWrite)
			{
				throw new InvalidOperationException("Stream cannot be written");
			}
			byte[] array = new byte[4];
			this.ZipFileStream.Seek((long)((ulong)_zfe.HeaderOffset), SeekOrigin.Begin);
			this.ZipFileStream.Read(array, 0, 4);
			if (BitConverter.ToUInt32(array, 0) != 67324752U)
			{
				return false;
			}
			Stream stream;
			if (_zfe.Method == Compression.Store)
			{
				stream = this.ZipFileStream;
			}
			else
			{
				if (_zfe.Method != Compression.Deflate)
				{
					return false;
				}
				stream = new DeflateStream(this.ZipFileStream, CompressionMode.Decompress, true);
			}
			byte[] array2 = new byte[16384];
			this.ZipFileStream.Seek((long)((ulong)_zfe.FileOffset), SeekOrigin.Begin);
			int num2;
			for (uint num = _zfe.FileSize; num > 0U; num -= (uint)num2)
			{
				num2 = stream.Read(array2, 0, (int)Math.Min((long)((ulong)num), (long)array2.Length));
				_stream.Write(array2, 0, num2);
			}
			_stream.Flush();
			if (_zfe.Method == Compression.Deflate)
			{
				stream.Dispose();
			}
			return true;
		}

		// Token: 0x06001642 RID: 5698 RVA: 0x00085A40 File Offset: 0x00083C40
		public static bool RemoveEntries(ref ZipStorer _zip, List<ZipFileEntry> _zfes)
		{
			if (_zip == null || !(_zip.ZipFileStream is FileStream))
			{
				throw new InvalidOperationException("RemoveEntries is allowed just over streams of type FileStream");
			}
			List<ZipFileEntry> list = _zip.ReadCentralDir();
			string tempFileName = Path.GetTempFileName();
			string tempFileName2 = Path.GetTempFileName();
			try
			{
				ZipStorer zipStorer = ZipStorer.Create(tempFileName, string.Empty);
				foreach (ZipFileEntry zipFileEntry in list)
				{
					if (_zfes != null && !_zfes.Contains(zipFileEntry) && _zip.ExtractFile(zipFileEntry, tempFileName2))
					{
						zipStorer.AddFile(zipFileEntry.Method, tempFileName2, zipFileEntry.FilenameInZip, zipFileEntry.Comment);
					}
				}
				_zip.Close();
				zipStorer.Close();
				File.Delete(_zip.FileName);
				File.Move(tempFileName, _zip.FileName);
				_zip = ZipStorer.Open(_zip.FileName, _zip.Access);
			}
			catch
			{
				return false;
			}
			finally
			{
				if (File.Exists(tempFileName))
				{
					File.Delete(tempFileName);
				}
				if (File.Exists(tempFileName2))
				{
					File.Delete(tempFileName2);
				}
			}
			return true;
		}

		// Token: 0x06001643 RID: 5699 RVA: 0x00085B78 File Offset: 0x00083D78
		private uint GetFileOffset(uint _headerOffset)
		{
			byte[] array = new byte[2];
			this.ZipFileStream.Seek((long)((ulong)(_headerOffset + 26U)), SeekOrigin.Begin);
			this.ZipFileStream.Read(array, 0, 2);
			ushort num = BitConverter.ToUInt16(array, 0);
			this.ZipFileStream.Read(array, 0, 2);
			ushort num2 = BitConverter.ToUInt16(array, 0);
			return (uint)((long)(30 + num + num2) + (long)((ulong)_headerOffset));
		}

		// Token: 0x06001644 RID: 5700 RVA: 0x00085BD8 File Offset: 0x00083DD8
		private void WriteLocalHeader(ref ZipFileEntry _zfe)
		{
			long position = this.ZipFileStream.Position;
			byte[] bytes = (_zfe.EncodeUTF8 ? Encoding.UTF8 : ZipStorer.DefaultEncoding).GetBytes(_zfe.FilenameInZip);
			this.ZipFileStream.Write(new byte[] { 80, 75, 3, 4, 20, 0 }, 0, 6);
			this.ZipFileStream.Write(BitConverter.GetBytes(_zfe.EncodeUTF8 ? 2048 : 0), 0, 2);
			this.ZipFileStream.Write(BitConverter.GetBytes((ushort)_zfe.Method), 0, 2);
			this.ZipFileStream.Write(BitConverter.GetBytes(ZipStorer.DateTimeToDosTime(_zfe.ModifyTime)), 0, 4);
			this.ZipFileStream.Write(new byte[12], 0, 12);
			this.ZipFileStream.Write(BitConverter.GetBytes((ushort)bytes.Length), 0, 2);
			this.ZipFileStream.Write(BitConverter.GetBytes(0), 0, 2);
			this.ZipFileStream.Write(bytes, 0, bytes.Length);
			_zfe.HeaderSize = (uint)(this.ZipFileStream.Position - position);
		}

		// Token: 0x06001645 RID: 5701 RVA: 0x00085CEC File Offset: 0x00083EEC
		private void WriteCentralDirRecord(ZipFileEntry _zfe)
		{
			Encoding encoding = (_zfe.EncodeUTF8 ? Encoding.UTF8 : ZipStorer.DefaultEncoding);
			byte[] bytes = encoding.GetBytes(_zfe.FilenameInZip);
			byte[] bytes2 = encoding.GetBytes(_zfe.Comment);
			this.ZipFileStream.Write(new byte[] { 80, 75, 1, 2, 23, 11, 20, 0 }, 0, 8);
			this.ZipFileStream.Write(BitConverter.GetBytes(_zfe.EncodeUTF8 ? 2048 : 0), 0, 2);
			this.ZipFileStream.Write(BitConverter.GetBytes((ushort)_zfe.Method), 0, 2);
			this.ZipFileStream.Write(BitConverter.GetBytes(ZipStorer.DateTimeToDosTime(_zfe.ModifyTime)), 0, 4);
			this.ZipFileStream.Write(BitConverter.GetBytes(_zfe.Crc32), 0, 4);
			this.ZipFileStream.Write(BitConverter.GetBytes(_zfe.CompressedSize), 0, 4);
			this.ZipFileStream.Write(BitConverter.GetBytes(_zfe.FileSize), 0, 4);
			this.ZipFileStream.Write(BitConverter.GetBytes((ushort)bytes.Length), 0, 2);
			this.ZipFileStream.Write(BitConverter.GetBytes(0), 0, 2);
			this.ZipFileStream.Write(BitConverter.GetBytes((ushort)bytes2.Length), 0, 2);
			this.ZipFileStream.Write(BitConverter.GetBytes(0), 0, 2);
			this.ZipFileStream.Write(BitConverter.GetBytes(0), 0, 2);
			this.ZipFileStream.Write(BitConverter.GetBytes(0), 0, 2);
			this.ZipFileStream.Write(BitConverter.GetBytes(33024), 0, 2);
			this.ZipFileStream.Write(BitConverter.GetBytes(_zfe.HeaderOffset), 0, 4);
			this.ZipFileStream.Write(bytes, 0, bytes.Length);
			this.ZipFileStream.Write(bytes2, 0, bytes2.Length);
		}

		// Token: 0x06001646 RID: 5702 RVA: 0x00085EB8 File Offset: 0x000840B8
		private void WriteEndRecord(uint _size, uint _offset)
		{
			byte[] bytes = (this.EncodeUTF8 ? Encoding.UTF8 : ZipStorer.DefaultEncoding).GetBytes(this.Comment);
			this.ZipFileStream.Write(new byte[] { 80, 75, 5, 6, 0, 0, 0, 0 }, 0, 8);
			this.ZipFileStream.Write(BitConverter.GetBytes((int)((ushort)this.Files.Count + this.ExistingFiles)), 0, 2);
			this.ZipFileStream.Write(BitConverter.GetBytes((int)((ushort)this.Files.Count + this.ExistingFiles)), 0, 2);
			this.ZipFileStream.Write(BitConverter.GetBytes(_size), 0, 4);
			this.ZipFileStream.Write(BitConverter.GetBytes(_offset), 0, 4);
			this.ZipFileStream.Write(BitConverter.GetBytes((ushort)bytes.Length), 0, 2);
			this.ZipFileStream.Write(bytes, 0, bytes.Length);
		}

		// Token: 0x06001647 RID: 5703 RVA: 0x00085F9C File Offset: 0x0008419C
		private void Store(ref ZipFileEntry _zfe, Stream _source)
		{
			byte[] array = new byte[16384];
			uint num = 0U;
			Stream stream = null;
			long position = this.ZipFileStream.Position;
			long position2 = _source.Position;
			if (_zfe.Method == Compression.Store)
			{
				stream = this.ZipFileStream;
			}
			else if (_zfe.Method == Compression.Deflate)
			{
				stream = new DeflateStream(this.ZipFileStream, CompressionMode.Compress, true);
			}
			_zfe.Crc32 = uint.MaxValue;
			int num2;
			do
			{
				num2 = _source.Read(array, 0, array.Length);
				num += (uint)num2;
				if (num2 > 0)
				{
					if (stream != null)
					{
						stream.Write(array, 0, num2);
					}
					uint num3 = 0U;
					while ((ulong)num3 < (ulong)((long)num2))
					{
						_zfe.Crc32 = ZipStorer.CrcTable[(int)((_zfe.Crc32 ^ (uint)array[(int)num3]) & 255U)] ^ (_zfe.Crc32 >> 8);
						num3 += 1U;
					}
				}
			}
			while (num2 == array.Length);
			stream.Flush();
			if (_zfe.Method == Compression.Deflate)
			{
				stream.Dispose();
			}
			_zfe.Crc32 ^= uint.MaxValue;
			_zfe.FileSize = num;
			_zfe.CompressedSize = (uint)(this.ZipFileStream.Position - position);
			if (_zfe.Method == Compression.Deflate && !this.ForceDeflating && _source.CanSeek && _zfe.CompressedSize > _zfe.FileSize)
			{
				_zfe.Method = Compression.Store;
				this.ZipFileStream.Position = position;
				this.ZipFileStream.SetLength(position);
				_source.Position = position2;
				this.Store(ref _zfe, _source);
			}
		}

		// Token: 0x06001648 RID: 5704 RVA: 0x000860F4 File Offset: 0x000842F4
		private static uint DateTimeToDosTime(DateTime _dt)
		{
			return (uint)((_dt.Second / 2) | (_dt.Minute << 5) | (_dt.Hour << 11) | (_dt.Day << 16) | (_dt.Month << 21) | (_dt.Year - 1980 << 25));
		}

		// Token: 0x06001649 RID: 5705 RVA: 0x00086148 File Offset: 0x00084348
		private void UpdateCrcAndSizes(ref ZipFileEntry _zfe)
		{
			long position = this.ZipFileStream.Position;
			this.ZipFileStream.Position = (long)((ulong)(_zfe.HeaderOffset + 8U));
			this.ZipFileStream.Write(BitConverter.GetBytes((ushort)_zfe.Method), 0, 2);
			this.ZipFileStream.Position = (long)((ulong)(_zfe.HeaderOffset + 14U));
			this.ZipFileStream.Write(BitConverter.GetBytes(_zfe.Crc32), 0, 4);
			this.ZipFileStream.Write(BitConverter.GetBytes(_zfe.CompressedSize), 0, 4);
			this.ZipFileStream.Write(BitConverter.GetBytes(_zfe.FileSize), 0, 4);
			this.ZipFileStream.Position = position;
		}

		// Token: 0x0600164A RID: 5706 RVA: 0x000861F8 File Offset: 0x000843F8
		private static string NormalizedFilename(string _filename)
		{
			string text = _filename.Replace('\\', '/');
			int num = text.IndexOf(':');
			if (num >= 0)
			{
				text = text.Remove(0, num + 1);
			}
			return text.Trim(new char[] { '/' });
		}

		// Token: 0x0600164B RID: 5707 RVA: 0x0008623C File Offset: 0x0008443C
		private bool ReadFileInfo()
		{
			if (this.ZipFileStream.Length < 22L)
			{
				return false;
			}
			try
			{
				this.ZipFileStream.Seek(-17L, SeekOrigin.End);
				using (BinaryReader binaryReader = new BinaryReader(this.ZipFileStream))
				{
					for (;;)
					{
						this.ZipFileStream.Seek(-5L, SeekOrigin.Current);
						if (binaryReader.ReadUInt32() == 101010256U)
						{
							break;
						}
						if (this.ZipFileStream.Position <= 0L)
						{
							goto Block_7;
						}
					}
					this.ZipFileStream.Seek(6L, SeekOrigin.Current);
					ushort num = binaryReader.ReadUInt16();
					int num2 = binaryReader.ReadInt32();
					uint num3 = binaryReader.ReadUInt32();
					ushort num4 = binaryReader.ReadUInt16();
					if (this.ZipFileStream.Position + (long)((ulong)num4) != this.ZipFileStream.Length)
					{
						return false;
					}
					this.ExistingFiles = num;
					this.CentralDirImage = new byte[num2];
					this.ZipFileStream.Seek((long)((ulong)num3), SeekOrigin.Begin);
					this.ZipFileStream.Read(this.CentralDirImage, 0, num2);
					this.ZipFileStream.Seek((long)((ulong)num3), SeekOrigin.Begin);
					return true;
					Block_7:;
				}
			}
			catch
			{
			}
			return false;
		}

		// Token: 0x0600164C RID: 5708 RVA: 0x0000F064 File Offset: 0x0000D264
		protected virtual void Dispose(bool disposing)
		{
			if (!this.disposedValue)
			{
				this.Close();
				this.disposedValue = true;
			}
		}

		// Token: 0x0600164D RID: 5709 RVA: 0x00086374 File Offset: 0x00084574
		~ZipStorer()
		{
			this.Dispose(false);
		}

		// Token: 0x0600164E RID: 5710 RVA: 0x0000F07D File Offset: 0x0000D27D
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x04000DA0 RID: 3488
		private List<ZipFileEntry> Files = new List<ZipFileEntry>();

		// Token: 0x04000DA1 RID: 3489
		private string FileName;

		// Token: 0x04000DA2 RID: 3490
		private Stream ZipFileStream;

		// Token: 0x04000DA3 RID: 3491
		private string Comment = "";

		// Token: 0x04000DA4 RID: 3492
		private byte[] CentralDirImage;

		// Token: 0x04000DA5 RID: 3493
		private ushort ExistingFiles;

		// Token: 0x04000DA6 RID: 3494
		private FileAccess Access;

		// Token: 0x04000DA7 RID: 3495
		private static uint[] CrcTable = new uint[256];

		// Token: 0x04000DA8 RID: 3496
		private static Encoding DefaultEncoding = Encoding.GetEncoding(437);

		// Token: 0x04000DA9 RID: 3497
		private bool disposedValue;
	}
}
