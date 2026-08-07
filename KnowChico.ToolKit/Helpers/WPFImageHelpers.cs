using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Windows.Media.Imaging;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;

namespace KnowChico.ToolKit.Helpers
{
    public static class WPFImageHelpers
    {
        public static Bitmap GetBitmap(BitmapSource source)
        {
            Bitmap bmp = new Bitmap(source.PixelWidth, source.PixelHeight, System.Drawing.Imaging.PixelFormat.Format32bppPArgb);
            BitmapData data = bmp.LockBits(new Rectangle(System.Drawing.Point.Empty, bmp.Size), ImageLockMode.WriteOnly, System.Drawing.Imaging.PixelFormat.Format32bppPArgb);
            source.CopyPixels(Int32Rect.Empty, data.Scan0, data.Height * data.Stride, data.Stride);
            bmp.UnlockBits(data);
            return bmp;
        }

        public static BitmapSource ConvertToBitmapSource(this Bitmap bitmap)
        {
            var bitmapData = bitmap.LockBits(
                new Rectangle(0, 0, bitmap.Width, bitmap.Height),
                ImageLockMode.ReadOnly, bitmap.PixelFormat);

            var bitmapSource = BitmapSource.Create(
                bitmapData.Width, bitmapData.Height,
                bitmap.HorizontalResolution, bitmap.VerticalResolution,
                PixelFormats.Bgr24, null,
                bitmapData.Scan0, bitmapData.Stride * bitmapData.Height, bitmapData.Stride);

            bitmap.UnlockBits(bitmapData);

            return bitmapSource;
        }

        public static BitmapSource ConvertToBitmapSource(this byte[] buffer)
        {
            if (buffer == null)
                return null;

            var bitmap = new BitmapImage();

            using (var stream = new MemoryStream(buffer))
            {
                bitmap.BeginInit();
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.StreamSource = stream;
                bitmap.EndInit();
            }

            bitmap.Freeze(); // optionally make it cross-thread accessible
            return bitmap;
        }

        public static BitmapImage ConvertToBitmapImage(this byte[] buffer)
        {
            if (buffer == null)
                return null;

            var bitmap = new BitmapImage();

            using (var stream = new MemoryStream(buffer))
            {
                bitmap.BeginInit();
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.StreamSource = stream;
                bitmap.EndInit();
            }

            bitmap.Freeze(); // optionally make it cross-thread accessible
            return bitmap;
        }

        public static MemoryStream GetClipboardPNGResizedStreamMemory(double minimumDPIExpect = 200)
        {
            if (Clipboard.ContainsImage())
            {
                BitmapFrame image = GetBitmapFrameFromClipboardDib(); // Clipboard.GetImage();

                using (MemoryStream memTemp = new MemoryStream())
                {
                    PngBitmapEncoder encoderTIFF = new PngBitmapEncoder();
                    encoderTIFF.Frames.Add(image);
                    encoderTIFF.Save(memTemp);
                    BitmapImage bi = new BitmapImage();
                    RenderOptions.SetBitmapScalingMode(bi, BitmapScalingMode.HighQuality);
                    bi.BeginInit();
                    int ScaleX = (int)((image.DpiX < minimumDPIExpect) ? minimumDPIExpect / image.DpiX : 1) + 1;
                    int ScaleY = (int)((image.DpiY < minimumDPIExpect) ? minimumDPIExpect / image.DpiY : 1) + 1;
                    bi.DecodePixelWidth = image.PixelWidth * ScaleX;
                    bi.DecodePixelHeight = image.PixelHeight * ScaleX;
                    bi.StreamSource = memTemp;
                    bi.EndInit();
                    PngBitmapEncoder pngEncoder = new PngBitmapEncoder();
                    pngEncoder.Frames.Add(BitmapFrame.Create(bi));
                    using (MemoryStream memReturn = new MemoryStream())
                    {
                        pngEncoder.Save(memReturn);
                        return memReturn;
                    }
                }
            }
            else
            {
                return null;
            }
        }

        // https://thomaslevesque.com/2009/02/05/wpf-paste-an-image-from-the-clipboard/
        // [WPF] Paste an image from the clipboard (bug in Clipboard.GetImage)
        public static BitmapFrame GetBitmapFrameFromClipboardDib()
        {
            try
            {
                MemoryStream ms = Clipboard.GetData("DeviceIndependentBitmap") as MemoryStream;
                if (ms != null)
                {
                    byte[] dibBuffer = new byte[ms.Length];
                    ms.Read(dibBuffer, 0, dibBuffer.Length);

                    BITMAPINFOHEADER infoHeader =
                        BinaryStructConverter.FromByteArray<BITMAPINFOHEADER>(dibBuffer);

                    int fileHeaderSize = Marshal.SizeOf(typeof(BITMAPFILEHEADER));
                    int infoHeaderSize = infoHeader.biSize;
                    int fileSize = fileHeaderSize + infoHeader.biSize + infoHeader.biSizeImage;

                    BITMAPFILEHEADER fileHeader = new BITMAPFILEHEADER();
                    fileHeader.bfType = BITMAPFILEHEADER.BM;
                    fileHeader.bfSize = fileSize;
                    fileHeader.bfReserved1 = 0;
                    fileHeader.bfReserved2 = 0;
                    fileHeader.bfOffBits = fileHeaderSize + infoHeaderSize + infoHeader.biClrUsed * 4;

                    byte[] fileHeaderBytes =
                        BinaryStructConverter.ToByteArray<BITMAPFILEHEADER>(fileHeader);

                    MemoryStream msBitmap = new MemoryStream();
                    msBitmap.Write(fileHeaderBytes, 0, fileHeaderSize);
                    msBitmap.Write(dibBuffer, 0, dibBuffer.Length);
                    msBitmap.Seek(0, SeekOrigin.Begin);

                    return BitmapFrame.Create(msBitmap);
                }
            }
            catch (Exception es)
            {
                Trace.WriteLine(es.Message);
            }
            return null;
        }

        [StructLayout(LayoutKind.Sequential, Pack = 2)]
        private struct BITMAPFILEHEADER
        {
            public static readonly short BM = 0x4d42; // BM

            public short bfType;
            public int bfSize;
            public short bfReserved1;
            public short bfReserved2;
            public int bfOffBits;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct BITMAPINFOHEADER
        {
            public int biSize;
            public int biWidth;
            public int biHeight;
            public short biPlanes;
            public short biBitCount;
            public int biCompression;
            public int biSizeImage;
            public int biXPelsPerMeter;
            public int biYPelsPerMeter;
            public int biClrUsed;
            public int biClrImportant;
        }
    }


    public static class BinaryStructConverter
    {
        public static T FromByteArray<T>(byte[] bytes) where T : struct
        {
            IntPtr ptr = IntPtr.Zero;
            try
            {
                int size = Marshal.SizeOf(typeof(T));
                ptr = Marshal.AllocHGlobal(size);
                Marshal.Copy(bytes, 0, ptr, size);
                object obj = Marshal.PtrToStructure(ptr, typeof(T));
                return (T)obj;
            }
            finally
            {
                if (ptr != IntPtr.Zero)
                    Marshal.FreeHGlobal(ptr);
            }
        }

        public static byte[] ToByteArray<T>(T obj) where T : struct
        {
            IntPtr ptr = IntPtr.Zero;
            try
            {
                int size = Marshal.SizeOf(typeof(T));
                ptr = Marshal.AllocHGlobal(size);
                Marshal.StructureToPtr(obj, ptr, true);
                byte[] bytes = new byte[size];
                Marshal.Copy(ptr, bytes, 0, size);
                return bytes;
            }
            finally
            {
                if (ptr != IntPtr.Zero)
                    Marshal.FreeHGlobal(ptr);
            }
        }
    }
}
