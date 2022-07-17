using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;
using KnowChico.Screenshot;
using KnowChico.ToolKit.Helpers;
using System.Drawing;
using Tesseract;
using System.IO;
using KnowChico.ToolKit.Helpers;

namespace KnowChico.OCR.Classes
{
    public static class GetTextFromCapture
    {
        public static string DefaultLanguage = "por";
        public static int DefaultDPI = 200;

        public static string GetText(string language = "por", int dpi = 200)
        {
            BitmapSource img_ = ScreenShot.CaptureRegion();
            Bitmap bitmap = WPFImageHelpers.GetBitmap(img_);
            using (var engine = new TesseractEngine(@"./Assets/tessdata", language, EngineMode.Default))
            {
                using (MemoryStream memTemp = new MemoryStream())
                {
                    bitmap.Save(memTemp, System.Drawing.Imaging.ImageFormat.Png);
                    using (var img = Pix.LoadFromMemory(memTemp.ToArray()))
                    {
                        using (var page = engine.Process(img))
                        {
                             return page.GetText();
                        }
                    }
                }
            }
        }

    }
}
