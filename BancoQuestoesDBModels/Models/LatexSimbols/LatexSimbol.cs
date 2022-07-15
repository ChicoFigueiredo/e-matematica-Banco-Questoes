using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;
using KnowChico.ToolKit.Helpers;

namespace BancoQuestoesDBModels.Model.LatexSimbols
{
    public class LatexSimbol
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long IdSimbol { get; set; }

        public int IdSimbolGroup { get; set; }
        public string LatexCommand { get; set; }
        public string UnicodeSimbol { get; set; }
        public string Package { get; set; }
        public bool MathMode { get; set; } = false;
        public bool ForcePNG { get; set; } = false;
        public int PictureIndex { get; set; } = 0;
        public string SVGSimbolOriginal { get; set; }
        public byte[] PNGSimbol { get; set; }
        //public byte[] BitmapSource { get; set; }

        public virtual LatexSimbolGroup SimbolGroup { get; set; }


        [NotMapped]
        private BitmapSource _ImageSource { get; set; }
        
        [NotMapped]
        public BitmapSource Image
        {
            get { 
                if (_ImageSource != null)
                    return _ImageSource;

                _ImageSource = PNGSimbol.ConvertToBitmaSource();
                return _ImageSource;
            }
        }

    }
}
