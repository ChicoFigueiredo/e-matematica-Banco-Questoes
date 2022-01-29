using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Drawing;
using System.IO;
using System.Diagnostics;

namespace Chico.Latex
{
    public class LatexRenderer
    {
        private const string LATEX_INCLUDES = "latex-includes.tex";
        private static List<string> LatexIncludes = new List<string>();
        public LatexRenderer(string _Latex, bool _AutoGenerateImage = true)
        {
            Latex = _Latex;
            AutoGenerateImage = _AutoGenerateImage;
            __initialize();
        }
        public LatexRenderer()
        {
            Latex = "";
            __initialize();
        }

        private void __initialize()
        {
            __generateTempFolder();
        }

        private void __generateTempFolder()
        {
            tempDirectory = Path.GetTempPath() + "bqcf-" + DateTime.Now.ToString("yyyyMMdd-HHmmssffffff") + "-" + Path.GetRandomFileName() + @"\";
            Directory.CreateDirectory(tempDirectory);
            tempFileRoot = Path.GetRandomFileName();
            tempFile = tempDirectory + @"\" + tempFileRoot;
        }

        private string _Latex = "";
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

        private string tempDirectory;
        private string tempFileRoot;
        private string tempFile;

        private Image __LatexImage;
        public Image LatexImage { get => __LatexImage; }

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

        public int DPI { get; set; } = 300;
        public bool AutoGenerateImage { get; set; } = true;
        public bool IsGererating { get; set; } = false;
        public int pendingChanges { get; set; } = 0;


        public bool captureOutput { get; set; } = false;
        public string OutputGeneration { get; set; } = "";
        public string ErrorGeneration { get; set; } = "";


        public int ErrorCode { get; set; } = 0;
        public bool isError { get => ErrorCode != 0; }
        public async Task GenerateImageFromLatex()
        {
            try
            {

                IsGererating = true;
                OnProcessingStart(new EventArgs());
                await Task.Run(() =>
                {
                    while (IsGererating)
                    {
                        try
                        {
                            __generateTempFolder();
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
                            OutputGeneration = "";
                            ErrorGeneration = "";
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
                            proc.WaitForExit(milliseconds: 60000);
                            string _imageFileName = $"{tempFile}.png";
                            if (File.Exists(_imageFileName))
                            {
                                using (FileStream streamImage = new FileStream(_imageFileName, FileMode.Open, FileAccess.Read))
                                    __LatexImage = Image.FromStream(streamImage); 
                                OnChangeImage(new EventImageChangedEventArgs() { image = __LatexImage, imageFileName = _imageFileName });
                            }
                            else
                            {
                                ErrorCode = proc.ExitCode;
                            }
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

        private string writeScript(bool overwrite = true)
        {
            string path = tempFile + ".bat";
            if(!File.Exists(path) || overwrite)
            {
                string scriptBat =
                    //$"PATH=R:\\MiKTeX\\miktex\\bin\\x64\\;%PATH% \n" +
                    $"pdflatex -interaction=nonstopmode {tempFileRoot}.tex \n " +
                    $"pdftocairo -r {DPI} -png -singlefile {tempFileRoot}.pdf {tempFileRoot}";
                using (StreamWriter streamFile = new StreamWriter(path, false))
                    streamFile.Write(scriptBat);
                //File.WriteAllText(path, scriptBat);
            }
            return path;
        }
        private string writeLatex(bool overwrite = true)
        {
            string path = tempFile + ".tex";
            if (!File.Exists(path) || overwrite)
            {
                string scriptLatex = "";
                scriptLatex += $"\\documentclass[preview,varwidth=105mm]{{standalone}} \n";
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


        static void OutputHandlerStd(object sendingProcess, DataReceivedEventArgs outLine)
        {
            Debug.WriteLine(outLine.Data);
        }
        static void OutputHandlerErr(object sendingProcess, DataReceivedEventArgs outLine)
        {
            Debug.WriteLine(outLine.Data);
        }
    }

    public class EventImageChangedEventArgs : EventArgs
    {
        public string imageFileName = "";
        public Image image;
    }

}
