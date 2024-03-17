using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Drawing;
using System.IO;
using System.Diagnostics;
using System.Threading.Channels;
using LatexRender5.Queue;
using KnowChico.DB.BancoQuestoes;
using System.Windows;
using System.Drawing.Imaging;

namespace Chico.Latex
{
    public class LatexRender
    {
        private const string LATEX_INCLUDES = "latex-includes.tex";
        private static List<string> LatexIncludes = new List<string>();

        private string tempDirectory;
        private string tempFileRoot;
        private string __PNGFileRendered;

        public int DPI { get; set; } = 600;
        public bool AutoGenerateImage { get; set; } = true;
        public bool IsGererating { get; set; } = false;
        public int pendingChanges { get; set; } = 0;


        public bool captureOutput { get; set; } = true;
        public string StdOut_Text { get; set; } = "";
        public string StdErr_Text { get; set; } = "";

        private string _Latex = "";

        public int ErrorCode { get; set; } = 0;
        public bool isError { get => ErrorCode != 0; }
        private Image __LatexImage;
        public Image LatexImage { get => __LatexImage; }

        //private readonly Channel<LatexJob> _queue;

        //public LatexRender(Channel<LatexJob> queue)
        //{
        //    _queue = queue;
        //}

        private Questao _questao;
        private double _largura;
        private double _margin;

        public LatexRender(LatexJob j)
        {
            _questao = j.Questao_a_Renderizar;
            _largura = j.largura;
            _margin = j.margin;
            DPI = (int)j.dpi;
        }

        public async Task GenerateLatexPreview(bool WithResponse = true)
        {
            __generateTempFolder();
            if (Directory.Exists(Path.Combine(_questao.QuestionPath,"images")) )
            {
                try
                {
                    DirectoryInfo d = new(Path.Combine(_questao.QuestionPath, "images"));
                    string _pathTempImages = Path.Combine(tempDirectory, "images");
                    Directory.CreateDirectory(_pathTempImages);
                    d.GetFiles().ToList().ForEach(f => f.CopyTo(Path.Combine(_pathTempImages,f.Name))); 
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }

            }

            switch (_questao.Tipo_Questao)
            {
                case TiposQuestoes.Grupo_de_Questões:
                case TiposQuestoes.Com_5_Alternativas:
                    FormatQuestionGroup(WithResponse);
                    break;

                case TiposQuestoes.Discursiva:
                    FormatDiscursive(WithResponse);
                    break;
            }


            await GenerateImageFromLatex();
            if (!Directory.Exists(_questao.idPublicationNavigation.FolderPath))
                Directory.CreateDirectory(_questao.idPublicationNavigation.FolderPath);

            string questionPath = Path.Combine(_questao.idPublicationNavigation.FolderPath, $"idQuestion{_questao.IdQuestao}");
            if (!Directory.Exists(questionPath))
                Directory.CreateDirectory(questionPath);

            string questionPreview = Path.Combine(questionPath, $"preview.png");
            try
            {
                File.Move($"{__PNGFileRendered}.png", questionPreview,true);
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }


        public void FormatQuestionGroup(bool WithResponse = true)
        {
            List<Questao_Itens> itensQuestao = _questao.Questao_Itens.OrderBy(o => o.Ordem).ThenBy(o => o.IdQuestao).ToList();

            _Latex = "\\RaggedRight\n\n";
            _Latex += _questao.latexQuestao + "\n\n" + @"\vspace{5mm}" + "\n\n";
            itensQuestao.ForEach(i => {
                _Latex += i.Marcacao + ") " + i.latexItem + "\n\n";
            });


            if (WithResponse)
            {
                string _Latex_Resp = "";
                if (_questao.latexResposta?.Trim().Length > 0)
                {
                    _Latex_Resp += _questao.latexResposta + "\n\n";
                    _Latex_Resp += "\n\n" + @"\vspace{5mm}" + "\n\n";

                    if (itensQuestao.Count(c => c.Correta) > 0)
                    {
                        _Latex_Resp += "Correta: [" + itensQuestao.Where(w => w.Correta).First().Marcacao.ToUpper() + "]";
                        _Latex_Resp += "\n\n" + @"\vspace{5mm}" + "\n\n";
                    }
                }
                itensQuestao.ForEach(i => {
                    if (i.latexResposta?.Trim().Length > 0)
                        _Latex_Resp += (i.Correta ? "[X] " : "") + i.Marcacao + ") " + i.latexResposta + "\n\n";
                });

                _Latex_Resp = "\n\n" + @"\vspace{5mm}" + "\n" + @"\hrule" + "\n" + @"\vspace{5mm}" + "\n\n\n" + _Latex_Resp;

                _Latex_Resp += "\n\n" + @"\vspace{5mm}" + "\n\n";
                _Latex_Resp += _questao.latexComplemento + "\n\n";
                _Latex_Resp += "\n\n" + @"\vspace{5mm}" + "\n\n";

                _Latex += _Latex_Resp;
            }
        }


        public void FormatDiscursive(bool WithResponse = true)
        {
            _Latex = "\\RaggedRight\n\n";
            _Latex += _questao.latexQuestao + "\n\n" + @"\vspace{5mm}" + "\n\n";

            if (WithResponse)
            {
                _Latex += "\n\n" + @"\vspace{5mm}" + "\n" + @"\hrule" + "\n" + @"\vspace{5mm}";
                if (_questao.latexResposta?.Trim().Length > 0)
                {
                    _Latex += _questao.latexResposta + "\n\n";
                    _Latex += "\n\n" + @"\vspace{5mm}" + "\n\n";
                }
            }
        }


        private void __generateTempFolder()
        {
            tempDirectory = Path.GetTempPath() + "bqcf-" + DateTime.Now.ToString("yyyyMMdd-HHmmssffffff") + "-" + Path.GetRandomFileName() + @"\";
            Directory.CreateDirectory(tempDirectory);
            tempFileRoot = Path.GetRandomFileName();
            __PNGFileRendered = tempDirectory + @"\" + tempFileRoot;
        }

        public string Latex
        {
            get => _Latex;
            set
            {
                if (_Latex != value?.Trim())
                {
                    _Latex = value?.Trim();
                    if (AutoGenerateImage && _Latex != "") { 
                        if (pendingChanges==0)
                            _ = GenerateImageFromLatex();
                        pendingChanges++;
                    }
                }
            }
        }


        public event EventHandler<EventImageChangedEventArgs> EventImageChanged;
        protected virtual void OnChangeImage(EventImageChangedEventArgs e)
        {
            EventImageChanged?.Invoke(this, e);
        }

        public event EventHandler EventProcessingStart;
        protected virtual void OnProcessingStart(EventArgs e)
        {
            EventProcessingStart?.Invoke(this, e);
        }

        public event EventHandler EventProcessingEnd;
        protected virtual void OnProcessingEnd(EventArgs e)
        {
            EventProcessingEnd?.Invoke(this, e);
        }

        public async Task GenerateImageFromLatex()
        {
            try
            {
                IsGererating = true;
                OnProcessingStart(new EventArgs());
                await Task.Run(async () =>
                {
                    while (IsGererating)
                    {
                        try
                        {
                            DirectoryInfo di = new DirectoryInfo(tempDirectory);
                            di.GetFiles().ToList().ForEach(f => f.Delete());

                            string scriptFile = writeScript(true);
                            string latexFile = writeLatex();
                            Process proc = new Process
                            {
                                StartInfo = new ProcessStartInfo
                                {
                                    FileName = scriptFile,
                                    WorkingDirectory = tempDirectory,
                                    Arguments = "",
                                    UseShellExecute = false,
                                    RedirectStandardOutput = this.captureOutput,
                                    RedirectStandardError = this.captureOutput,
                                    CreateNoWindow = true,
                            WindowStyle = ProcessWindowStyle.Maximized
                                }
                            };
                            StdOut_Text = "";
                            StdErr_Text = "";
                            if (this.captureOutput)
                            {
                                proc.OutputDataReceived += new DataReceivedEventHandler(OutputHandlerStd);
                                proc.ErrorDataReceived += new DataReceivedEventHandler(OutputHandlerErr);
                            }
                            proc.Start();
                            if (this.captureOutput)
                            {
                                proc.BeginOutputReadLine();
                                proc.BeginErrorReadLine();
                            }
                            await proc.WaitForExitAsync();
                            if (proc.ExitCode != 0)
                            {

                            }
                            
                            string _imageFileName = $"{__PNGFileRendered}.png";
                            if (this.StdOut_Text.Contains("! Emergency stop."))
                            {
                                GenerateErroImage( Path.Combine(tempDirectory,_imageFileName) );
                            }
                            
                            //if (File.Exists(_imageFileName))
                            //{
                                //using (FileStream streamImage = new FileStream(_imageFileName, FileMode.Open, FileAccess.Read))
                                //    __LatexImage = Image.FromStream(streamImage); 
                                //OnChangeImage(new EventImageChangedEventArgs() { image = __LatexImage, imageFileName = _imageFileName });
                            //}
                            //else
                            //{
                                ErrorCode = proc.ExitCode;
                            //}
                        } catch (Exception e) {
                            Console.WriteLine(e.Message);
                        } finally
                        {
                            if (pendingChanges == 0)
                            {
                                OnProcessingEnd(new EventArgs());
                                IsGererating = false;
                            }
                            else
                            {
                                OnProcessingStart(new EventArgs());
                                pendingChanges = 0;
                            }
                                
                        }
                    }
                });
            } catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
        }

        private void GenerateErroImage(string ImagePath)
        {
            Image img = DrawText(StdOut_Text, new Font("Lucida Console", 10), Color.White, Color.Red, (int) _largura * 5);
            img.Save(ImagePath, ImageFormat.Png);
        }

        private Image DrawText(String text, Font font, Color textColor, Color backColor, int width = 500)
        {
            //first, create a dummy bitmap just to get a graphics object
            Image img = new Bitmap(1, 1);
            Graphics drawing = Graphics.FromImage(img);

            //measure the string to see how big the image needs to be
            SizeF textSize = drawing.MeasureString(text, font, width);

            //free up the dummy image and old graphics object
            img.Dispose();
            drawing.Dispose();

            //create a new image of the right size
            img = new Bitmap((int)textSize.Width, (int)textSize.Height);

            drawing = Graphics.FromImage(img);

            //paint the background
            drawing.Clear(backColor);

            //create a brush for the text
            Brush textBrush = new SolidBrush(textColor);

            drawing.DrawString(text, font, textBrush, 0, 0);

            drawing.Save();

            textBrush.Dispose();
            drawing.Dispose();

            return img;

        }
        private string writeScript(bool overwrite = true)
        {
            string path = __PNGFileRendered + ".bat";
            if(!File.Exists(path) || overwrite)
            {
                string scriptBat =
                    //$"PATH=R:\\MiKTeX\\miktex\\bin\\x64\\;%PATH% \n" +
                    //pdflatex.exe -synctex=1 -interaction=nonstopmode "document2".tex -aux-directory=zz.auxiliar -output-directory=zz.pdf --extra-mem-bot=100000000 --extra-mem-top=100000000
                    $"pdflatex -synctex=1 -interaction=nonstopmode \"{tempFileRoot}.tex\"  -aux-directory=zz.auxiliar --extra-mem-bot=100000000 --extra-mem-top=100000000 \n\n " +
                    $"pdftocairo -r {DPI} -png -singlefile {tempFileRoot}.pdf {tempFileRoot}";
                using (StreamWriter streamFile = new StreamWriter(path, false))
                    streamFile.Write(scriptBat);
                //File.WriteAllText(path, scriptBat);
            }
            return path;
        }
        private string writeLatex(bool overwrite = true)
        {
            string path = __PNGFileRendered + ".tex";
            if (!File.Exists(path) || overwrite)
            {
                string scriptLatex = "";
                scriptLatex += $"\\documentclass[preview,varwidth={_largura}mm,border={_margin}mm]{{standalone}} \n";
                scriptLatex += insertPackages();
                scriptLatex += @"\begin{document} " + "\n";
                scriptLatex += _Latex  + "\n";
                scriptLatex += @"\end{document}" + "\n";


                using (StreamWriter streamFile = new StreamWriter(path, false))
                    streamFile.Write(scriptLatex);
            }
            return path;
        }

        private string insertPackages(string latex="")
        {
            if (LatexIncludes.Count <= 0 && File.Exists(LATEX_INCLUDES))
            {
                LatexIncludes = new List<string>(File.ReadAllLines(LATEX_INCLUDES));
            }
            return String.Join("\n", LatexIncludes.ToArray());
        }


        private void OutputHandlerStd(object sendingProcess, DataReceivedEventArgs outLine)
        {
            Debug.WriteLine(outLine.Data);
            StdOut_Text += outLine.Data + "\n";
        }

        private void OutputHandlerErr(object sendingProcess, DataReceivedEventArgs outLine)
        {
            Debug.WriteLine(outLine.Data);
            StdErr_Text += outLine.Data + "\n";
        }
    }

    public class EventImageChangedEventArgs : EventArgs
    {
        public string imageFileName = "";
        public Image image;
    }

}

        //public LatexRenderer(string _Latex, bool _AutoGenerateImage = true)
        //{
        //    Latex = _Latex;
        //    AutoGenerateImage = _AutoGenerateImage;
        //    __initialize();
        //}

        //public LatexRenderer()
        //{
        //    Latex = "";
        //    __initialize();
        //}

        //private void __initialize()
        //{
        //    __generateTempFolder();
        //}