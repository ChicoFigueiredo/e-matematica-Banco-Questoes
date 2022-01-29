using BancoQuestoesWPFControls.Helpers;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Tesseract;

namespace BancoQuestoesWPFControls.Windows
{
    /// <summary>
    /// Lógica interna para OCR_Get.xaml
    /// </summary>
    public partial class OCR_Get : Window
    {
        private Timer animateToolbar = null;
        private int animateToolbarCount = 2;
        private const int animateToolbarCountIncrement = 2;
        private const int animateToolbarMillisecondsTimer = 100;
        private bool ClipboardChanged { get; set; } = false;
        private bool OCRProcessing { get; set; } = false;

        public OCR_Get()
        {
            InitializeComponent();
            LoadCombos();
            this.Height = (System.Windows.SystemParameters.PrimaryScreenHeight * 0.75);
            this.Width = (System.Windows.SystemParameters.PrimaryScreenWidth * 0.75);

        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            if (Clipboard.ContainsImage())
            {
                OCR_Clipboard();
            }
            else
            {
                /*MessageBox.Show("No Image on Clipboard");
                this.Close();*/
            }
            animateToolbar = new Timer(new TimerCallback((state) =>{
                if (OCRProcessing)
                {
                    Dispatcher.BeginInvoke(new Action(() =>{
                        ProgressProcess.Value = animateToolbarCount;
                        ProgressProcess.Visibility = Visibility.Visible;
                        ProgressProcess.UpdateLayout();
                        if (animateToolbarCount + animateToolbarCountIncrement > ProgressProcess.Maximum)
                            animateToolbarCount = 0;
                        else
                        {
                            animateToolbarCount += animateToolbarCountIncrement;
                        }
                            
                    }));
                }
                else
                {
                    if (ProgressProcess.Visibility == Visibility.Visible)
                    {
                        Dispatcher.BeginInvoke(new Action(() => {
                            ProgressProcess.Visibility = Visibility.Hidden;
                            animateToolbarCount = 0;
                            ProgressProcess.Value = animateToolbarCount;
                        }));
                    }
                }
            }),null, new TimeSpan(0,0,0, 1, animateToolbarMillisecondsTimer), new TimeSpan(0, 0, 0, 1, animateToolbarMillisecondsTimer));
        }

        private void LoadCombos()
        {
            selectDPI.Items.Add(new KeyValuePair<int, string>(200, "200 dpi"));
            selectDPI.Items.Add(new KeyValuePair<int, string>(300, "300 dpi"));
            selectDPI.Items.Add(new KeyValuePair<int, string>(500, "500 dpi"));
            selectDPI.Items.Add(new KeyValuePair<int, string>(750, "750 dpi"));
            selectDPI.Items.Add(new KeyValuePair<int, string>(1000, "1000 dpi"));
            selectDPI.Items.Add(new KeyValuePair<int, string>(1500, "1500 dpi"));
            selectDPI.DisplayMemberPath = "Value";
            selectDPI.SelectedValuePath = "Key";
            selectDPI.SelectedIndex = 0;

            selectLanguagem.Items.Add(new KeyValuePair<string, string>("por", "Português"));
            selectLanguagem.Items.Add(new KeyValuePair<string, string>("spa", "Espanhol"));
            selectLanguagem.Items.Add(new KeyValuePair<string, string>("eng", "Inglês"));
            selectLanguagem.DisplayMemberPath = "Value";
            selectLanguagem.SelectedValuePath = "Key";
            selectLanguagem.SelectedIndex = 0;

        }

        private void OCR_Clipboard()
        {
            LabelNotification.Text = "Processando OCR da nova imagem...";
            ProgressProcess.Visibility = Visibility.Visible;
            LabelNotification.UpdateLayout();
            ProgressProcess.UpdateLayout();

            ClipboardOCR.IsEnabled = false;
            ClipboardOCR.Text = "";
            BitmapFrame bfClipBoard = WPFImageHelpers.GetBitmapFrameFromClipboardDib();
            ClipboardSource.Source = bfClipBoard;
            OCRProcessing = true;
            KeyValuePair<int, string> dpi = (KeyValuePair<int, string>)this.selectDPI.SelectedItem;
            KeyValuePair<string, string> lang = (KeyValuePair<string, string>)this.selectLanguagem.SelectedItem;
            ProcessOCR(lang.Key, dpi.Key);
        }

        Thread ocrImage;
        private void ProcessOCR(string language="por", int dpi = 200, Func<bool> callBackOcr = null)
        {
            ocrImage = new Thread(() =>
            {
                using (var engine = new TesseractEngine(@"./Assets/tessdata", language, EngineMode.Default))
                {
                    using (MemoryStream memTemp = WPFImageHelpers.GetClipboardPNGResizedStreamMemory(dpi))
                    {
                        if (memTemp != null)
                        {
                            using (var img = Pix.LoadFromMemory(memTemp.ToArray()))
                            {
                                using (var page = engine.Process(img))
                                {
                                    var text = page.GetText();
                                    Dispatcher.BeginInvoke(new Action(() =>
                                    {
                                        ClipboardOCR.Text = text;
                                        ClipboardOCR.IsEnabled = true;
                                        ClipboardOCR.UpdateLayout();
                                        if (ClipboardChanged)
                                        {
                                            ClipboardChanged = false;
                                            OCR_Clipboard();
                                        } 
                                        else
                                        {
                                            OCRProcessing = false;
                                            LabelNotification.Text = "...";
                                            ProgressProcess.Visibility = Visibility.Hidden;
                                            LabelNotification.UpdateLayout();
                                            callBackOcr?.Invoke();
                                        }
                                    }));

                                }
                            }
                        }
                    }
                }
            });
            ocrImage.SetApartmentState(ApartmentState.STA);
            ocrImage.Start();
        }


        private const int WM_CLIPBOARDUPDATE = 0x031D;

        private IntPtr windowHandle;

        public event EventHandler ClipboardUpdate;

        protected override void OnInitialized(EventArgs e)
        {
            base.OnInitialized(e);

            windowHandle = new WindowInteropHelper(this).EnsureHandle();
            HwndSource.FromHwnd(windowHandle)?.AddHook(HwndHandler);
            Start();
        }

        public static readonly DependencyProperty ClipboardUpdateCommandProperty =
            DependencyProperty.Register("ClipboardUpdateCommand", typeof(ICommand), typeof(OCR_Get), new FrameworkPropertyMetadata(null));

        public ICommand ClipboardUpdateCommand
        {
            get { return (ICommand)GetValue(ClipboardUpdateCommandProperty); }
            set { SetValue(ClipboardUpdateCommandProperty, value); }
        }

        protected virtual void OnClipboardUpdate()
        {
            if (OCRProcessing)
            {
                ClipboardChanged = true;
            }
            else
            {
                OCR_Clipboard();
            }
        }

        public void Start()
        {
            NativeMethods.AddClipboardFormatListener(windowHandle);
        }

        public void Stop()
        {
            NativeMethods.RemoveClipboardFormatListener(windowHandle);
        }

        private IntPtr HwndHandler(IntPtr hwnd, int msg, IntPtr wparam, IntPtr lparam, ref bool handled)
        {
            if (msg == WM_CLIPBOARDUPDATE)
            {
                // fire event
                this.ClipboardUpdate?.Invoke(this, new EventArgs());
                // execute command
                if (this.ClipboardUpdateCommand?.CanExecute(null) ?? false)
                {
                    this.ClipboardUpdateCommand?.Execute(null);
                }
                // call virtual method
                OnClipboardUpdate();
            }
            handled = false;
            return IntPtr.Zero;
        }


        private static class NativeMethods
        {
            [DllImport("user32.dll", SetLastError = true)]
            [return: MarshalAs(UnmanagedType.Bool)]
            public static extern bool AddClipboardFormatListener(IntPtr hwnd);

            [DllImport("user32.dll", SetLastError = true)]
            [return: MarshalAs(UnmanagedType.Bool)]
            public static extern bool RemoveClipboardFormatListener(IntPtr hwnd);
        }

        private void btnFechar_Click(object sender, RoutedEventArgs e)
        {
            if ( this.ocrImage != null)
            {
                if (this.ocrImage.IsAlive)
                {
                    this.ocrImage.Interrupt();
                }
            }
            this.Close();
        }

        private void Grid_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
                DragMove();
        }

        public string ContentToPaste { get; set; } = "";

        private void btnCancelar_Click(object sender, RoutedEventArgs e)
        {
            ContentToPaste = null;
            this.Close();
        }

        private void btnColar_Click(object sender, RoutedEventArgs e)
        {
            ContentToPaste = ClipboardOCR.Text;
            this.Close();
        }

        public string GetOCRString()
        {
            this.ShowDialog();
            return ContentToPaste;
        }

        private void btnMaximizeRestore_Click(object sender, RoutedEventArgs e)
        {
            if (this.WindowState == WindowState.Minimized || this.WindowState == WindowState.Normal)
            {
                IconMaximizeRestore.Kind = MaterialDesignThemes.Wpf.PackIconKind.WindowRestore;
                this.WindowState = WindowState.Maximized;
            }
            else
            {
                IconMaximizeRestore.Kind = MaterialDesignThemes.Wpf.PackIconKind.WindowMaximize;
                this.WindowState = WindowState.Normal;
            }
        }

        private void btnMinimize_Click(object sender, RoutedEventArgs e)
        {
            this.WindowState = WindowState.Minimized;
        }

        private void btnReprocessar_Click(object sender, RoutedEventArgs e)
        {
            OCR_Clipboard();
        }

        private void selectLanguagem_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (this.selectLanguagem.Items.Count > 0 &&  this.selectDPI.Items.Count > 0 )
                btnReprocessar_Click(sender, null);
        }

        private void selectDPI_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (this.selectLanguagem.Items.Count > 0 && this.selectDPI.Items.Count > 0)
                btnReprocessar_Click(sender, null);
        }
    }
}
