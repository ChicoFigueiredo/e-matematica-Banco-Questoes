using ICSharpCode.AvalonEdit;
using ICSharpCode.AvalonEdit.Editing;
using ICSharpCode.AvalonEdit.CodeCompletion;
using ICSharpCode.AvalonEdit.Highlighting;
using ICSharpCode.AvalonEdit.Highlighting.Xshd;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Xml;
using System.Text.RegularExpressions;
using System.IO;
using System.Text.Json;
using System.Windows.Controls.Primitives;
using System.Windows.Controls;
using System.Windows.Media;
using KnowChico.DB.BancoQuestoes;
//using KnowChico.DB.BancoQuestoesAdmin;
using KnowChico.DB.Classes;
using KnowChico.DB.LatexSimbols;
using KnowChico.ToolKit.Helpers;
using System.Windows.Media.Imaging;
using System.Diagnostics;
using KnowChico.OCR.Windows;
using KnowChico.OCR.Classes;
using Microsoft.Extensions.DependencyInjection;
using Questoes;

namespace KnowChico.Controls.Latex
{
    public class TextEditorEx : TextEditor, INotifyPropertyChanged
    {
        CompletionWindow completionWindow;

        #region Constructor
        static List<LatexAutoCompletionData> parametersAutocomplete;
        private Popup ToolbarControlPopup = new Popup();
        private ToolBar ToolbarControl = new ToolBar();
        private Dictionary<string, Button> listToolBarShotCurts = new Dictionary<string, Button>();
        private object currentTextEditorArea = null;
        //private static dbBancoQuestoesAdmin dbAppConfigs = DBModels.CreateBancoQuestoesAdminContext();

        private static dbLatexMetadata dbLatex = GlobalVariables.serviceProvider.GetService<dbLatexMetadata>();

        static TextEditorEx()
        {
            AvalonEditCommands.IndentSelection.InputGestures.Clear();
            if (File.Exists(Properties.Settings.Default.LatexHighlightingFile))
            {
                using (XmlTextReader reader = new XmlTextReader(Properties.Settings.Default.LatexHighlightingFile))
                {
                    HighlightingManager.Instance.RegisterHighlighting(
                        "LaTeX", 
                        new string[0],
                        HighlightingLoader.Load(reader,HighlightingManager.Instance)
                    );
                }
            }

            //LoadAutoCompleteList();
            //GenerateToolbar();
        }

        private void LoadAutoCompleteList()
        {
            try
            {
                parametersAutocomplete = dbLatex.LatexAutoCompletes.Select(s => new LatexAutoCompletionData()
                {
                    Content = s.Content,
                    Text = s.Text,
                    AutoComplete = s.AutoComplete,
                    Description = s.AutoComplete,
                    PrimaryPriority = s.PrimaryPriority
                }).ToList<LatexAutoCompletionData>();
            }
            catch (Exception ex)
            {
                if (File.Exists(Properties.Settings.Default.LatexAutoCompleteFile))
                {
                    string jsonString = File.ReadAllText(Properties.Settings.Default.LatexAutoCompleteFile);
                    parametersAutocomplete = JsonSerializer.Deserialize<List<LatexAutoCompletionData>>(jsonString);
                }
            }

        }

        private void GenerateShortcut()
        {

            List<LatexIconMenu> iconesMenu = dbLatex.LatexIconMenus.Where(w => w.idLatexIconMenu_SubGroup == BancoQuestoesConstants.defaultButtonsLatexEditor).ToList();
            iconesMenu
                .ForEach(i => {
                    if (i.vKeyShortcut != null)
                    {
                        Button b = new Button();
                        b.Tag = i.vTemplateLatex;
                        b.Click += (sender, e) =>
                        {
                            ToolBar toolBarFloat = (sender as Button).Parent as ToolBar;
                            TextEditorEx textEditor = GlobalVariables.LatexEditorAtual;
                            TextArea textArea = textEditor.TextArea;
                            Button btn = sender as Button;
                            string strReplacement = btn.Tag.ToString();

                            int initialSelectionOffset = textArea.Selection.IsEmpty ?
                                                                  textArea.Caret.Offset :
                                                                  Math.Min(textArea.Document.GetOffset(textArea.Selection.StartPosition.Line, textArea.Selection.StartPosition.Column),
                                                                  textArea.Document.GetOffset(textArea.Selection.EndPosition.Line, textArea.Selection.EndPosition.Column));

                            int diffOffset = strReplacement.IndexOf(textEditor.DelimiterTemplateAssistant);
                            int diffOffset2 = strReplacement.IndexOf(textEditor.DelimiterTemplateAssistant, diffOffset + 1);
                            int lenghtOfSubst = 0;
                            if (diffOffset2 > 0)
                                lenghtOfSubst = diffOffset2 - diffOffset;

                            //textArea.Document.Replace(textArea.Document.GetOffset(textArea.Caret.Location), 0, strReplacement);
                            string strSelecaoAnterior = textArea.Selection.GetText() ?? "";
                            textArea.Selection.ReplaceSelectionWithText(strReplacement);
                            if (diffOffset >= 0)
                            {
                                textArea.Caret.Offset = initialSelectionOffset + diffOffset;
                                //textArea.Selection = Selection.Create(textArea, textArea.Caret.Offset, textArea.Caret.Offset + lenghtOfSubst + 1);
                                textArea.Selection = Selection.Create(textArea, textArea.Caret.Offset, textArea.Caret.Offset + lenghtOfSubst + 1);
                                if (strSelecaoAnterior != "" && !strSelecaoAnterior.Contains(textEditor.DelimiterTemplateAssistant))
                                    textArea.Selection.ReplaceSelectionWithText(strSelecaoAnterior);
                            }
                        };
                        if (!listToolBarShotCurts.ContainsKey(i.vKeyShortcut.ToUpper()))
                            listToolBarShotCurts.Add(i.vKeyShortcut.ToUpper(), b);
                    }
                });
        }

        private void GenerateToolbar()
        {
            ToolbarControl.Padding = new Thickness(0, 0, 0, 0);

            List<LatexIconMenu> iconesMenu = dbLatex.LatexIconMenus.Where(w => w.idLatexIconMenu_SubGroup == BancoQuestoesConstants.defaultButtonsLatexEditor).ToList();
            iconesMenu
                .ForEach(i =>
                {
                    Button b = new Button();
                    BitmapImage bi = new BitmapImage();
                    bi.BeginInit();
                    bi.StreamSource = new MemoryStream(Convert.FromBase64String(i.vImagemBase64));
                    bi.EndInit();
                    Image img = new Image() { Source = bi, Width=20, Height=20 };
                    b.Content = img;
                    b.Tag = i.vTemplateLatex;
                    b.Click += (sender, e) =>
                    {
                        ToolBar toolBarFloat = (sender as Button).Parent as ToolBar;
                        TextEditorEx textEditor = toolBarFloat.Tag as TextEditorEx;
                        TextArea textArea = textEditor.TextArea;
                        Button btn = sender as Button;
                        string strReplacement = btn.Tag.ToString();

                        int initialSelectionOffset = textArea.Selection.IsEmpty ? 
                                                              textArea.Caret.Offset:
                                                              Math.Min(textArea.Document.GetOffset(textArea.Selection.StartPosition.Line, textArea.Selection.StartPosition.Column),
                                                              textArea.Document.GetOffset(textArea.Selection.EndPosition.Line, textArea.Selection.EndPosition.Column));

                        int diffOffset = strReplacement.IndexOf(textEditor.DelimiterTemplateAssistant);
                        int diffOffset2 = strReplacement.IndexOf(textEditor.DelimiterTemplateAssistant, diffOffset + 1);
                        int lenghtOfSubst = 0;
                        if (diffOffset2 > 0)
                            lenghtOfSubst = diffOffset2 - diffOffset;

                        //textArea.Document.Replace(textArea.Document.GetOffset(textArea.Caret.Location), 0, strReplacement);
                        string strSelecaoAnterior = textArea.Selection.GetText() ?? "";
                        textArea.Selection.ReplaceSelectionWithText(strReplacement);
                        if (diffOffset >= 0)
                        {
                            textArea.Caret.Offset = initialSelectionOffset + diffOffset;
                            //textArea.Selection = Selection.Create(textArea, textArea.Caret.Offset, textArea.Caret.Offset + lenghtOfSubst + 1);
                            textArea.Selection = Selection.Create(textArea, textArea.Caret.Offset, textArea.Caret.Offset + lenghtOfSubst + 1);
                            if (strSelecaoAnterior != "" && !strSelecaoAnterior.Contains(textEditor.DelimiterTemplateAssistant))
                                textArea.Selection.ReplaceSelectionWithText(strSelecaoAnterior);
                        }
                    };
                    b.Margin = new Thickness(1);
                    b.Padding = new Thickness(2);
                    ToolbarControl.Items.Add(b);
                    if (i.vKeyShortcut != null)
                    {
                        if (!listToolBarShotCurts.ContainsKey(i.vKeyShortcut.ToUpper()))
                            listToolBarShotCurts.Add(i.vKeyShortcut.ToUpper(), b);
                    }
                });

            ToolbarControl.Margin = new Thickness(0);
            ToolbarControlPopup.AllowsTransparency = true;
            ToolbarControlPopup.Margin = new Thickness(0);
            ToolbarControlPopup.Placement = PlacementMode.Top;
            ToolbarControlPopup.Child = ToolbarControl;

        }


        public TextEditorEx()
        {
            LoadAutoCompleteList();
            //GenerateToolbar();
            GenerateShortcut();



            TextArea.TextEntering += TexEditorEx_TextArea_TextEntering;
            TextArea.TextEntered += TexEditorEx_TextArea_TextEntered;
            TextArea.KeyDown += TexEditorEx_TextArea_KeyDown;
            this.GotFocus += (s, e) => {
                Debug.WriteLine("got");
                Panel gridParent = UseContainerPanelContainer ? getParentGrid(((s as TextEditorEx).Parent as FrameworkElement)) : (s as TextEditorEx).Parent as Panel;
                gridParent.Children.Add(ToolbarControlPopup);
                ToolbarControl.Tag = this;
                ToolbarControlPopup.IsOpen = true;
                currentTextEditorArea = this;
                CurrentControl.Global = this;
                GlobalVariables.LatexEditorAtual = this;

                Fluent.RibbonTabControl TabControl = (GlobalVariables.TabEdicaoAtual.Parent as Fluent.RibbonTabControl);
                if (TabControl != null)
                    if (TabControl.SelectedItem != GlobalVariables.TabEdicaoAtual && TabControl.SelectedItem != GlobalVariables.TabSimbolosAtual)
                        TabControl.SelectedItem = GlobalVariables.TabEdicaoAtual;
            };
            this.LostFocus += (s, e) => {
                Debug.WriteLine("lost");
                Panel gridParent = UseContainerPanelContainer ? getParentGrid(((s as TextEditorEx).Parent as FrameworkElement)) : (s as TextEditorEx).Parent as Panel;
                gridParent.Children.Remove(ToolbarControlPopup);
                if (currentTextEditorArea != null)
                    if (currentTextEditorArea == this)
                    {
                        ToolbarControl.Tag = null;
                        ToolbarControlPopup.IsOpen = false;
                        currentTextEditorArea = null;
                    }

                if (CurrentControl.Global == this)
                    CurrentControl.Global = null;
            };

        }

        Panel getParentGrid(FrameworkElement c)
        {
            FrameworkElement cc = c;
            while(cc != null)
            {
                if (cc.Parent is Grid)
                    return (cc.Parent as Grid);
                cc = cc.Parent as FrameworkElement;
            }
            return c as Panel ;
        }

        #endregion

        #region Dependency Property
        public static DependencyProperty TextSourceProperty =
            DependencyProperty.Register("TextSource", typeof(string), typeof(TextEditorEx),
            new FrameworkPropertyMetadata(default(string),
                FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
                (obj, args) =>
                {
                    TextEditorEx target = (TextEditorEx)obj;
                    //target.TextSource = (string)args.NewValue;
                    if (args.NewValue != null)
                        if(target.TextSource != args.NewValue?.ToString())
                            target.TextSource = args.NewValue?.ToString()??"";
                }
            )
        );

        public string TextSource
        {
            get
            {
                SetValue(TextSourceProperty, this.Text);
                return (string)GetValue(TextSourceProperty);
            } //return base.Text; }
            set
            {
                if (this.Text != value)
                    this.Text = value;
                SetValue(TextSourceProperty, value);
                RaisePropertyChanged("TextSource");
            } //OnPropertyChanged("Text");  base.Text = value; try { base.Text = value; } catch (Exception ex) { Console.WriteLine(ex.Message); }
        }

        public int Length { get { return base.Text.Length; } }

        protected override void OnTextChanged(EventArgs e)
        {
            //SetValue(TextProperty, base.Text);
            TextSource = this.Text;
            base.OnTextChanged(e);
            RaisePropertyChanged("Length");
            RaisePropertyChanged("TextSource");
        }

        public static DependencyProperty UseContainerPanelContainerProperty =
            DependencyProperty.Register("UseContainerPanelContainer", typeof(bool), typeof(TextEditorEx),
            // binding changed callback: set value of underlying property
            new PropertyMetadata((obj, args) =>
            {
                TextEditorEx target = (TextEditorEx)obj;
                target.UseContainerPanelContainer = (bool)args.NewValue;
            })
        );
        public bool UseContainerPanelContainer { get; set; }


        public event PropertyChangedEventHandler PropertyChanged;
        public void RaisePropertyChanged(string info)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(info));
            }
        }


        public string DelimiterTemplateAssistant { get; set; } = "§";

        public static DependencyProperty DelimiterTemplateAssistantProperty =
            DependencyProperty.Register("DelimiterTemplateAssistant", typeof(string), typeof(TextEditorEx),
            // binding changed callback: set value of underlying property
            new PropertyMetadata((obj, args) =>
            {
                TextEditorEx target = (TextEditorEx)obj;
                target.Text = (string)args.NewValue;
            })
        );
        #endregion

        #region AutoComplete
        void TexEditorEx_TextArea_TextEntered(object sender, TextCompositionEventArgs e)
        {
            if (e.Text == "\\")
            {
                // Open code completion after the user has pressed dot:
                completionWindow = new CompletionWindow(this.TextArea);
                IList<ICompletionData> data = completionWindow.CompletionList.CompletionData;
                parametersAutocomplete.ForEach(e => { e.DelimiterTemplateAssistant = this.DelimiterTemplateAssistant; data.Add(e); });
                completionWindow.Show();
                completionWindow.Closed += delegate {
                    completionWindow = null;
                };
            }
        }

        void TexEditorEx_TextArea_TextEntering(object sender, TextCompositionEventArgs e)
        {
            if (e.Text.Length > 0 && completionWindow != null)
            {
                if (!char.IsLetterOrDigit(e.Text[0]))
                {
                    // Whenever a non-letter is typed while the completion window is open,
                    // insert the currently selected element.
                    completionWindow.CompletionList.RequestInsertion(e);
                }
            }
            // Do not set e.Handled=true.
            // We still want to insert the character that was typed.
        }
        #endregion

        #region Shift Tab -> next autocompletion
        string strFindAutomaticComplete { get => @$"[{DelimiterTemplateAssistant}][}}]|[{DelimiterTemplateAssistant}].*?[{DelimiterTemplateAssistant}]"; }
        public void TexEditorEx_TextArea_KeyDown(object sender, KeyEventArgs e)
        {
            if (sender is TextArea)
            {
                if (e.Key == Key.Tab && ((Keyboard.Modifiers & (ModifierKeys.Control)) == (ModifierKeys.Control) || (Keyboard.Modifiers & (ModifierKeys.Control | ModifierKeys.Shift)) == (ModifierKeys.Control | ModifierKeys.Shift)))
                {
                    Regex findAutomaticComplete;
                    TextArea textArea = (TextArea)sender;
                    Match m;

                    if ((Keyboard.Modifiers & (ModifierKeys.Control | ModifierKeys.Shift)) == (ModifierKeys.Control | ModifierKeys.Shift))
                    {
                        findAutomaticComplete = new Regex(strFindAutomaticComplete, RegexOptions.IgnoreCase | RegexOptions.Multiline | RegexOptions.RightToLeft);
                        m = textArea.Selection.GetText().Contains(DelimiterTemplateAssistant) ?
                                findAutomaticComplete.Match(textArea.Document.Text, textArea.Document.GetOffset(textArea.Selection.StartPosition.Line, textArea.Selection.StartPosition.Column)) :
                                findAutomaticComplete.Match(textArea.Document.Text, textArea.Caret.Offset);
                    }
                    else
                    {
                        findAutomaticComplete = new Regex(strFindAutomaticComplete, RegexOptions.IgnoreCase | RegexOptions.Multiline);
                        m = textArea.Selection.GetText().Contains(DelimiterTemplateAssistant) ?
                                findAutomaticComplete.Match(textArea.Document.Text, textArea.Document.GetOffset(textArea.Selection.EndPosition.Line, textArea.Selection.EndPosition.Column)) :
                                findAutomaticComplete.Match(textArea.Document.Text, textArea.Caret.Offset);
                    };

                    if (m.Success)
                    {
                        int adjustSelectionOfEscolha = m.Value.EndsWith("}") ? 1 : 0;
                        textArea.Selection = Selection.Create(textArea, m.Index, m.Index + m.Length - adjustSelectionOfEscolha);
                        textArea.Caret.Position = textArea.Selection.EndPosition;
                        e.Handled = true;
                        return;
                    }
                    
                }
                else if (listToolBarShotCurts.ContainsKey(e.Key.ToString().Last().ToString().ToUpper()) && ((e.KeyboardDevice.Modifiers & (ModifierKeys.Control)) == (ModifierKeys.Control)))
                {
                        listToolBarShotCurts[e.Key.ToString().Last().ToString().ToUpper()].RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));
                }
                else if (e.Key == Key.V && ((Keyboard.Modifiers & (ModifierKeys.Control | ModifierKeys.Alt)) == (ModifierKeys.Control | ModifierKeys.Alt)))
                {
                    OCR_Get ocr = new OCR_Get();
                    string textOCR = ocr.GetOCRString();
                    if ((textOCR ?? "").Trim() != "")
                    {
                        TextArea ta = (TextArea)sender;
                        ta.Selection.ReplaceSelectionWithText(textOCR);
                    }
                }
                else if (e.Key == Key.V && ((Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control || (Keyboard.Modifiers & (ModifierKeys.Control | ModifierKeys.Shift)) == (ModifierKeys.Control | ModifierKeys.Shift)))
                {
                    //if (Clipboard.ContainsImage())
                    //{
                    //    winInsertImages insImg = new();
                    //    insImg.ShowDialog();
                    //}
                }
                //else if (e.Key == Key.PrintScreen && ((Keyboard.Modifiers & ModifierKeys.Windows) == ModifierKeys.Windows))
                else if (e.Key == Key.F12)
                {
                    e.Handled = true;
                    string textOCR = GetTextFromCapture.GetText();
                    if ((textOCR??"").Trim() != "")
                    {
                        TextArea ta = (TextArea)sender;
                        ta.Selection.ReplaceSelectionWithText(textOCR);
                    }
                }
            }
            Trace.WriteLine(e.Key.ToString()+ " - " + e.KeyboardDevice.Modifiers.ToString() );
            e.Handled = false;
            return;
        }
        #endregion
    }

}
