using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x020002CB RID: 715
	[SuppressUnmanagedCodeSecurity]
	internal class RawInput
	{
		// Token: 0x06001A95 RID: 6805 RVA: 0x0009D4A0 File Offset: 0x0009B6A0
		public unsafe static void Initialize(IntPtr hwnd, RawInput.FastMouseCallback callback)
		{
			RawInput._mouseCallback = callback;
			RawInput.RAWINPUTDEVICE[] array = new RawInput.RAWINPUTDEVICE[1];
			array[0].usUsagePage = 1;
			array[0].usUsage = 2;
			array[0].dwFlags = 256;
			array[0].hwndTarget = hwnd;
			RawInput.RegisterRawInputDevices(array, 1U, (uint)sizeof(RawInput.RAWINPUTDEVICE));
		}

		// Token: 0x06001A96 RID: 6806 RVA: 0x0009D500 File Offset: 0x0009B700
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe static void ProcessMessage(IntPtr lParam)
		{
			byte* ptr = stackalloc byte[128];
			uint num = 128U;
			uint header_SIZE = (uint)RawInput.HEADER_SIZE;
			if (RawInput.GetRawInputData(lParam, 268435459U, (void*)ptr, ref num, header_SIZE) == -1)
			{
				return;
			}
			RawInput.RawInputHeader* ptr2 = (RawInput.RawInputHeader*)ptr;
			if (ptr2->Type == 0)
			{
				byte* ptr3 = ptr + RawInput.HEADER_SIZE;
				uint num2 = *(uint*)(ptr3 + 4);
				int num3 = *(int*)(ptr3 + 12);
				int num4 = *(int*)(ptr3 + 16);
				if (RawInput._mouseCallback != null)
				{
					RawInput._mouseCallback(ptr2->Device, num3, num4, num2);
				}
			}
		}

		// Token: 0x06001A97 RID: 6807
		[DllImport("user32.dll")]
		private static extern bool RegisterRawInputDevices(RawInput.RAWINPUTDEVICE[] pRawInputDevices, uint uiNumDevices, uint cbSize);

		// Token: 0x06001A98 RID: 6808
		[DllImport("user32.dll")]
		private unsafe static extern int GetRawInputData(IntPtr hRawInput, uint uiCommand, void* pData, ref uint pcbSize, uint cbSizeHeader);

		// Token: 0x040010A2 RID: 4258
		private static RawInput.FastMouseCallback _mouseCallback;

		// Token: 0x040010A3 RID: 4259
		private const int RID_INPUT = 268435459;

		// Token: 0x040010A4 RID: 4260
		private const int RIDEV_INPUTSINK = 256;

		// Token: 0x040010A5 RID: 4261
		private const int STACK_BUFFER_SIZE = 128;

		// Token: 0x040010A6 RID: 4262
		private static readonly int HEADER_SIZE = Marshal.SizeOf(typeof(RawInput.RawInputHeader));

		// Token: 0x020002CC RID: 716
		// (Invoke) Token: 0x06001A9C RID: 6812
		public delegate void FastMouseCallback(IntPtr deviceHandle, int dx, int dy, uint flags);

		// Token: 0x020002CD RID: 717
		internal struct RAWINPUTDEVICE
		{
			// Token: 0x040010A7 RID: 4263
			public ushort usUsagePage;

			// Token: 0x040010A8 RID: 4264
			public ushort usUsage;

			// Token: 0x040010A9 RID: 4265
			public int dwFlags;

			// Token: 0x040010AA RID: 4266
			public IntPtr hwndTarget;
		}

		// Token: 0x020002CE RID: 718
		internal struct RawInputHeader
		{
			// Token: 0x040010AB RID: 4267
			public int Type;

			// Token: 0x040010AC RID: 4268
			public int Size;

			// Token: 0x040010AD RID: 4269
			public IntPtr Device;

			// Token: 0x040010AE RID: 4270
			public IntPtr wParam;
		}
	}
}
