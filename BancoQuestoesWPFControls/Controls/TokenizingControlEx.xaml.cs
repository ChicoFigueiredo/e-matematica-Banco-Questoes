using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Text;
using System.Windows.Controls.Primitives;
using System.Windows.Media.Animation;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Media;

namespace BancoQuestoesWPFControls.Controls
{
    /// <summary>
    /// Interação lógica para TokenizingControlEx.xam
    /// </summary>
    public partial class TokenizingControlEx : RichTextBox, INotifyPropertyChanged
    {

        public Func<string, string> TokenMatcher { get; set; }
        public char[] SplintTokens = new char[] { ';', ',' };
        private bool IsAssistKeyPressed = false;
        private StringBuilder sbLastWords = new StringBuilder();
        private ListBox AssistListBox = new ListBox();
        private Popup AssistListBoxPopup = new Popup();

        public event PropertyChangedEventHandler PropertyChanged;

        // Create the OnPropertyChanged method to raise the event
        // The calling member's name will be used as the parameter.
        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }

        #region DependencyProperty

        public DataTemplate TokenTemplate { get; set; }
        public static DependencyProperty TokenTemplateProperty =
            DependencyProperty.Register("TokenTemplate", typeof(DataTemplate), typeof(TokenizingControlEx),
            // binding changed callback: set value of underlying property
            new PropertyMetadata((obj, args) =>
            {
                TokenizingControlEx target = (TokenizingControlEx)obj;
                target.TokenTemplate = (DataTemplate)args.NewValue;
            })
        );

        public bool AutoAddWhiteSpaceAfterTriggered { get; set; }
        public static DependencyProperty AutoAddWhiteSpaceAfterTriggeredProperty =
            DependencyProperty.Register("AutoAddWhiteSpaceAfterTriggered", typeof(bool), typeof(TokenizingControlEx),
            // binding changed callback: set value of underlying property
            new PropertyMetadata((obj, args) =>
            {
                TokenizingControlEx target = (TokenizingControlEx)obj;
                target.AutoAddWhiteSpaceAfterTriggered = (bool)args.NewValue;
            })
        );

        public IList<String> TagListSource { get; set; }
        public static DependencyProperty TagListSourceProperty =
            DependencyProperty.Register("TagListSource", typeof(IList<String>), typeof(TokenizingControlEx),
            // binding changed callback: set value of underlying property
            new PropertyMetadata((obj, args) =>
            {
                TokenizingControlEx target = (TokenizingControlEx)obj;
                target.TagListSource = (IList<String>)args.NewValue;
            })
        );

        public IList<char> ContentAssistTriggers { get; set; } = new char[] { '@' };
        public static DependencyProperty ContentAssistTriggersProperty =
            DependencyProperty.Register("ContentAssistTriggers", typeof(IList<char>), typeof(TokenizingControlEx),
            // binding changed callback: set value of underlying property
            new PropertyMetadata((obj, args) =>
            {
                TokenizingControlEx target = (TokenizingControlEx)obj;
                target.ContentAssistTriggers = (IList<char>)args.NewValue;
            })
        );

        public bool UseContentAssistTriggers { get; set; }
        public static DependencyProperty UseContentAssistTriggersProperty =
            DependencyProperty.Register("UseContentAssistTriggers", typeof(bool), typeof(TokenizingControlEx),
            // binding changed callback: set value of underlying property
            new PropertyMetadata((obj, args) =>
            {
                TokenizingControlEx target = (TokenizingControlEx)obj;
                target.UseContentAssistTriggers = (bool)args.NewValue;
            })
        );

        public bool UseContaisFilter { get; set; }
        public static DependencyProperty UseContaisFilterProperty =
            DependencyProperty.Register("UseContaisFilter", typeof(bool), typeof(TokenizingControlEx),
            // binding changed callback: set value of underlying property
            new PropertyMetadata((obj, args) =>
            {
                TokenizingControlEx target = (TokenizingControlEx)obj;
                target.UseContaisFilter = (bool)args.NewValue;
            })
        );

        #endregion

        #region constructure
        public TokenizingControlEx()
        {
            TextChanged += OnTokenTextChanged;
            TokenMatcher = TokenMatcherDefault;
            this.Loaded += new RoutedEventHandler(RichTextBoxEx_Loaded);
            // inutil por hora
            TokenTemplate = (DataTemplate)this.Resources["NameTokenTemplate"];
        }

        private Grid Involucro = new();
        private void RichTextBox_Loaded(object sender, RoutedEventArgs e)
        {
            
        }

        private DataTemplate generateResource()
        {
            DataTemplate dt = new DataTemplate();
            Storyboard st = new Storyboard();
            DoubleAnimationUsingKeyFrames aukf = new DoubleAnimationUsingKeyFrames();
            return dt;
        }

        void RichTextBoxEx_Loaded(object sender, RoutedEventArgs e)
        {
            //init the assist list box
            if (this.Parent.GetType() != typeof(Grid))
            {
                throw new Exception("this control must be put in Grid control");
            }

            if (ContentAssistTriggers.Count == 0)
            {
                ContentAssistTriggers.Add('@');
            }

            // (this.Parent as Grid).Children.Add(AssistListBox);
            //if ((this.Parent as Grid).Children.Count == 0)
            //
            try
            {
                AssistListBox.MaxHeight = 100;
                AssistListBox.MinWidth = 100;
                AssistListBox.ClipToBounds = true;
                AssistListBox.HorizontalAlignment = System.Windows.HorizontalAlignment.Left;
                AssistListBox.VerticalAlignment = System.Windows.VerticalAlignment.Top;
                AssistListBox.Visibility = System.Windows.Visibility.Collapsed;
                AssistListBox.MouseDoubleClick += new MouseButtonEventHandler(AssistListBox_MouseDoubleClick);
                AssistListBox.PreviewKeyDown += new KeyEventHandler(AssistListBox_PreviewKeyDown);
                AssistListBox.Background = Brushes.White;
                AssistListBox.Visibility = Visibility.Visible;
                (this.Parent as Grid).Children.Add(AssistListBoxPopup);
                AssistListBoxPopup.Child = AssistListBox;
            }
            catch (Exception ex)
            {
                //MessageBox.Show(ex.Message);
                Console.WriteLine(ex.Message);
            }
            //}
        }

        void AssistListBox_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            //if Enter\Tab\Space key is pressed, insert current selected item to richtextbox
            if (e.Key == Key.Enter || e.Key == Key.Tab || e.Key == Key.Space)
            {
                InsertAssistWord();
                e.Handled = true;
            }
            else if (e.Key == Key.Back)
            {
                //Baskspace key is pressed, set focus to richtext box
                if (sbLastWords.Length >= 1)
                {
                    sbLastWords.Remove(sbLastWords.Length - 1, 1);
                }
                this.Focus();
            }
        }

        void AssistListBox_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            InsertAssistWord();
        }

        private bool InsertAssistWord()
        {
            bool isInserted = false;
            if (AssistListBox.SelectedIndex != -1)
            {
                string selectedString = AssistListBox.SelectedItem.ToString().Remove(0, sbLastWords.Length);
                string selectItemString = AssistListBox.SelectedItem.ToString();
                if (AutoAddWhiteSpaceAfterTriggered)
                {
                    selectedString += " ";
                }
                //this.InsertText(selectedString);

                Paragraph para = CaretPosition.Paragraph;
                Run matchedRun = para.Inlines.FirstOrDefault(inline => {
                    Run run = inline as Run;
                    return (run != null && run.Text != "");
                }) as Run;
                if (matchedRun == null) matchedRun = para.Inlines.LastOrDefault() as Run ;
                InlineUIContainer tokenContainer = CreateTokenContainer(selectItemString, selectItemString);
                para.Inlines.InsertBefore(matchedRun, tokenContainer);
                WordUseds.Add(selectItemString.Trim().ToUpper());
                para.Inlines.Remove(matchedRun);
                CaretPosition = tokenContainer.ContentEnd;
                isInserted = true;
                this.Focus();
                OnPropertyChanged("TokenStringList");
            }

            AssistListBoxPopup.Visibility = System.Windows.Visibility.Collapsed;
            AssistListBoxPopup.IsOpen = false;
            sbLastWords.Clear();
            IsAssistKeyPressed = false;
            return isInserted;
        }
        #endregion

        #region check richtextbox's document.blocks is available
        private void CheckMyDocumentAvailable()
        {
            if (this.Document == null)
            {
                this.Document = new System.Windows.Documents.FlowDocument();
            }
            if (Document.Blocks.Count == 0)
            {
                Paragraph para = new Paragraph();
                Document.Blocks.Add(para);
            }
        }
        #endregion

        #region Insert Text
        public void InsertText(string text)
        {
            Focus();
            CaretPosition.InsertTextInRun(text);
            TextPointer pointer = CaretPosition.GetPositionAtOffset(text.Length);
            if (pointer != null)
            {
                CaretPosition = pointer;
            }
        }
        #endregion

        #region Content Assist

        protected override void OnPreviewKeyDown(System.Windows.Input.KeyEventArgs e)
        {
            if (!IsAssistKeyPressed)
            {
                base.OnPreviewKeyDown(e);
                return;
            }

            //ResetAssistListBoxLocation();

            if (e.Key == System.Windows.Input.Key.Back)
            {
                if (sbLastWords.Length > 0)
                {
                    sbLastWords.Remove(sbLastWords.Length - 1, 1);
                    FilterAssistBoxItemsSource();
                }
                else
                {
                    IsAssistKeyPressed = false;
                    sbLastWords.Clear();
                    AssistListBoxPopup.Visibility = System.Windows.Visibility.Collapsed;
                    AssistListBoxPopup.IsOpen = false;
                }
            }

            //enter key pressed, insert the first item to richtextbox
            if ((e.Key == Key.Enter || e.Key == Key.Space || e.Key == Key.Tab))
            {
                AssistListBox.SelectedIndex = 0;
                if (InsertAssistWord())
                {
                    e.Handled = true;
                }
            }

            if (e.Key == Key.Down)
            {
                AssistListBox.Focus();
            }

            base.OnPreviewKeyDown(e);
        }

        HashSet<string> WordUseds = new HashSet<string>();
        private void FilterAssistBoxItemsSource()
        {
            IEnumerable<string> temp;
            if (UseContaisFilter)
                temp = TagListSource?.Where(s => !WordUseds.Contains(s.ToString().ToUpper()) && s.ToUpper().Contains(sbLastWords.ToString().ToUpper()));
            else
                temp = TagListSource?.Where(s => s.ToUpper().StartsWith(sbLastWords.ToString().ToUpper()));
            AssistListBox.ItemsSource = temp;
            AssistListBox.SelectedIndex = 0;
            if (temp.Count() == 0)
            {
                AssistListBoxPopup.Visibility = System.Windows.Visibility.Collapsed;
                AssistListBoxPopup.IsOpen = false;
            }
            else
            {
                AssistListBoxPopup.Visibility = System.Windows.Visibility.Visible;
                AssistListBoxPopup.IsOpen = true;
            }
            ResetAssistListBoxLocation();
        }

        protected override void OnTextInput(System.Windows.Input.TextCompositionEventArgs e)
        {
            base.OnTextInput(e);
            if (IsAssistKeyPressed == false && e.Text.Length == 1)
            {
                if (UseContentAssistTriggers)
                {
                    if (ContentAssistTriggers.Contains(char.Parse(e.Text)))
                    {
                        IsAssistKeyPressed = true;
                        FilterAssistBoxItemsSource();
                        return;
                    }
                }
                else
                {
                    IsAssistKeyPressed = true;
                    if (e.Text != "") sbLastWords.Append(e.Text);
                    FilterAssistBoxItemsSource();
                    return;
                }
            }

            if (IsAssistKeyPressed)
            {
                sbLastWords.Append(e.Text);
                FilterAssistBoxItemsSource();
            }
        }

        private void ResetAssistListBoxLocation()
        {
            AssistListBox.UpdateLayout();
            AssistListBoxPopup.UpdateLayout();
            Rect rect = this.CaretPosition.GetCharacterRect(LogicalDirection.Forward);
            //double top = rect.Y >= this.Margin.Top ? rect.Y + rect.Height : this.Margin.Top;
            //top += this.Padding.Top;
            double offset = rect.Height;
            double listBoxHeigth = AssistListBoxPopup.ActualHeight > AssistListBoxPopup.MaxHeight ? AssistListBoxPopup.MaxHeight : AssistListBoxPopup.ActualHeight; //AssistListBox.DesiredSize.Height > AssistListBox.MaxHeight ? AssistListBox.MaxHeight : AssistListBox.DesiredSize.Height;
            if (rect.Y + listBoxHeigth >= this.ActualHeight)
                offset = -listBoxHeigth;
            else
                offset = rect.Height;
            //AssistListBox.SetCurrentValue(ListBox.MarginProperty, new Thickness(left, top, 0, 0));
            rect.Offset(0, rect.Y + offset - 15);
            AssistListBoxPopup.HorizontalOffset = rect.X;
            //AssistListBoxPopup.SetCurrentValue(Popup.MarginProperty, new Thickness(rect.X, rect.Y, 0, 0));
        }
        #endregion

        #region Tokenizer
        private string TokenMatcherDefault(string text)
        {
            bool containsToken = false;

            foreach (char c in SplintTokens)
                containsToken = containsToken || text.Contains(c);

            if (containsToken)
                return text.Trim();

            return "";
        }

        private void OnTokenTextChanged(object sender, TextChangedEventArgs e)
        {
            var text = CaretPosition.GetTextInRun(LogicalDirection.Backward);
            if (TokenMatcher != null)
            {
                var validTokensFound = TokenMatcher(text);
                if (validTokensFound != "")
                {
                    ReplaceTextWithToken(validTokensFound);
                }
            }
        }

        private void ReplaceTextWithToken(string inputText)
        {
            TextChanged -= OnTokenTextChanged;

            Paragraph para = CaretPosition.Paragraph;

            Run matchedRun = para.Inlines.FirstOrDefault(inline => {
                Run run = inline as Run;
                return (run != null && run.Text.EndsWith(inputText));
            }) as Run;

            string[] tokensFound = inputText.Split(SplintTokens);
            foreach (string token in tokensFound)
            {
                string tokenClean = token.Trim();

                if (tokenClean != "")
                {
                    foreach (char c in SplintTokens)
                        tokenClean = tokenClean.Replace(c, ' ').Trim();

                    InlineUIContainer tokenContainer = CreateTokenContainer(token, tokenClean);
                    para.Inlines.InsertBefore(matchedRun, tokenContainer);
                    WordUseds.Add(tokenClean.Trim().ToUpper());
                }
            }

            para.Inlines.Remove(matchedRun);
            sbLastWords.Clear();
            IsAssistKeyPressed = false;
            TextChanged += OnTokenTextChanged;
            OnPropertyChanged("TokenStringList");
        }

        private InlineUIContainer CreateTokenContainer(string inputText, object token)
        {
            // Note: we are not using the inputText here, but could be used in future

            ContentPresenter presenter = new ContentPresenter()
            {
                Content = token,
                ContentTemplate = TokenTemplate,
                Cursor = Cursors.Hand,
                VerticalAlignment = VerticalAlignment.Center,
            };

            InlineUIContainer ic = new InlineUIContainer(presenter)
            {
                BaselineAlignment = BaselineAlignment.TextBottom,
            };

            ic.Unloaded += (object sender, RoutedEventArgs e) => {
                string tagDeletada = ((sender as InlineUIContainer)?.Child as ContentPresenter)?.Content.ToString().Trim().ToUpper();
                if (tagDeletada != null)
                    if (WordUseds.Contains(tagDeletada))
                        WordUseds.Remove(tagDeletada);
                OnPropertyChanged("TokenStringList");
            };
            ic.Cursor = Cursors.Hand;
            // BaselineAlignment is needed to align with Run
            return ic;
        }


        public List<string> Tokens
        {
            get
            {
                HashSet<string> tokensUnicos = new HashSet<string>();

                foreach (Block b in Document.Blocks)
                {
                    if (b is Paragraph)
                    {
                        Paragraph p = (Paragraph)b;
                        foreach (var i in p.Inlines)
                        {
                            if (i is InlineUIContainer)
                            {
                                InlineUIContainer c = (InlineUIContainer)i;
                                ContentPresenter cp = (ContentPresenter)c.Child;
                                string tokenFound = cp.Content.ToString().Trim();
                                if (!tokensUnicos.Contains(tokenFound))
                                    tokensUnicos.Add(tokenFound);
                            }
                        }
                    }
                }

                return tokensUnicos.OrderBy(w => w).ToList<string>();

            }

            set
            {
                HashSet<string> listaTokens = new HashSet<string>(value.OrderBy(w => w).ToList<string>());
                Document.Blocks.Clear();
                WordUseds.Clear();
                Document.Blocks.Add(new Paragraph());
                Paragraph para = CaretPosition.Paragraph;
                Run matchedRun = new Run();
                para.Inlines.Add(matchedRun);
                foreach (string token in listaTokens)
                {
                    string tokenClean = token.Trim();

                    if (tokenClean != "")
                    {
                        foreach (char c in SplintTokens)
                            tokenClean = tokenClean.Replace(c, ' ').Trim();

                        InlineUIContainer tokenContainer = CreateTokenContainer(token, tokenClean);
                        para.Inlines.InsertBefore(matchedRun, tokenContainer);
                        WordUseds.Add(tokenClean.Trim().ToUpper());
                    }
                }
            }

        }

        public string TokenStringList
        {
            get => string.Join(", ", Tokens.ToArray<string>());
            set
            {
                List<string> listaTokens = new List<string>(value.Split(SplintTokens));
                Tokens = listaTokens;
            }
        }

        public static DependencyProperty TokenStringListProperty =
            DependencyProperty.Register("TokenStringList", typeof(String), typeof(TokenizingControlEx),
            // binding changed callback: set value of underlying property
            new FrameworkPropertyMetadata(
                "",
                FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
                (DependencyObject obj, DependencyPropertyChangedEventArgs args) =>{
                    TokenizingControlEx target = (TokenizingControlEx)obj;
                    target.TokenStringList = (string)args.NewValue;
                })
        );

        #endregion

        private void Image_MouseEnter(object sender, MouseEventArgs e)
        {

        }

        private void Image_MouseLeave(object sender, MouseEventArgs e)
        {

        }

    }
}
