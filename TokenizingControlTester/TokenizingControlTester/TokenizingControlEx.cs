using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Text;

namespace TokenizingControlTester
{
    public class TokenizingControlEx : RichTextBox
    {
    
        #region constructure
        public TokenizingControlEx()
        {
            TextChanged += OnTokenTextChanged;
            TokenMatcher = TokenMatcherDefault;
            TokenTemplate = (DataTemplate)this.Resources["NameTokenTemplate"];
            this.Loaded += new RoutedEventHandler(RichTextBoxEx_Loaded);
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

            (this.Parent as Grid).Children.Add(AssistListBox);
            AssistListBox.MaxHeight = 100;
            AssistListBox.MinWidth = 100;
            AssistListBox.HorizontalAlignment = System.Windows.HorizontalAlignment.Left;
            AssistListBox.VerticalAlignment = System.Windows.VerticalAlignment.Top;
            AssistListBox.Visibility = System.Windows.Visibility.Collapsed;
            AssistListBox.MouseDoubleClick += new MouseButtonEventHandler(AssistListBox_MouseDoubleClick);
            AssistListBox.PreviewKeyDown += new KeyEventHandler(AssistListBox_PreviewKeyDown);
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
                if (matchedRun == null) matchedRun = para.Inlines.LastOrDefault() as Run;
                InlineUIContainer tokenContainer = CreateTokenContainer(selectItemString, selectItemString);
                para.Inlines.InsertBefore(matchedRun, tokenContainer);
                para.Inlines.Remove(matchedRun);
                CaretPosition = tokenContainer.ContentEnd;
                isInserted = true;
                
            }

            AssistListBox.Visibility = System.Windows.Visibility.Collapsed;
            sbLastWords.Clear();
            IsAssistKeyPressed = false;
            return isInserted;
        }
        #endregion
    public static readonly DependencyProperty TokenTemplateProperty =
            DependencyProperty.Register("TokenTemplate", typeof (DataTemplate), typeof (TokenizingControlEx));

        public DataTemplate TokenTemplate
        {
            get { return (DataTemplate) GetValue(TokenTemplateProperty); }
            set { SetValue(TokenTemplateProperty, value); }
        }

        public Func<string, string> TokenMatcher { get; set; }
        public char[] SplintTokens = new char[] { ';', ',' };




        public bool AutoAddWhiteSpaceAfterTriggered
        {
            get { return (bool)GetValue(AutoAddWhiteSpaceAfterTriggeredProperty); }
            set { SetValue(AutoAddWhiteSpaceAfterTriggeredProperty, value); }
        }

        // Using a DependencyProperty as the backing store for AutoAddWhiteSpaceAfterTriggered.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty AutoAddWhiteSpaceAfterTriggeredProperty =
            DependencyProperty.Register("AutoAddWhiteSpaceAfterTriggered", typeof(bool), typeof(TokenizingControlEx), new UIPropertyMetadata(true));

        public IList<String> ContentAssistSource
        {
            get { return (IList<String>)GetValue(ContentAssistSourceProperty); }
            set { SetValue(ContentAssistSourceProperty, value); }
        }

        // Using a DependencyProperty as the backing store for ContentAssistSource.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty ContentAssistSourceProperty =
            DependencyProperty.Register("ContentAssistSource", typeof(IList<String>), typeof(TokenizingControlEx), new UIPropertyMetadata(new List<string>()));

        public IList<char> ContentAssistTriggers
        {
            get { return (IList<char>)GetValue(ContentAssistTriggersProperty); }
            set { SetValue(ContentAssistTriggersProperty, value); }
        }

        // Using a DependencyProperty as the backing store for ContentAssistSource.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty ContentAssistTriggersProperty =
            DependencyProperty.Register("ContentAssistTriggers", typeof(IList<char>), typeof(TokenizingControlEx), new UIPropertyMetadata(new List<char>()));


        public bool UseContentAssistTriggers { get; set; }
        // Using a DependencyProperty as the backing store for ContentAssistSource.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty UseContentAssistTriggersProperty =
            DependencyProperty.Register("UseContentAssistTriggers", typeof(bool), typeof(TokenizingControlEx), new UIPropertyMetadata(true));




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
        private bool IsAssistKeyPressed = false;
        private StringBuilder sbLastWords = new StringBuilder();
        private ListBox AssistListBox = new ListBox();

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
                    AssistListBox.Visibility = System.Windows.Visibility.Collapsed;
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

        private void FilterAssistBoxItemsSource()
        {
            IEnumerable<string> temp = ContentAssistSource.Where(s => s.ToUpper().StartsWith(sbLastWords.ToString().ToUpper()));
            AssistListBox.ItemsSource = temp;
            AssistListBox.SelectedIndex = 0;
            if (temp.Count() == 0)
            {
                AssistListBox.Visibility = System.Windows.Visibility.Collapsed;
            }
            else
            {
                AssistListBox.Visibility = System.Windows.Visibility.Visible;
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
            Rect rect = this.CaretPosition.GetCharacterRect(LogicalDirection.Forward);
            double top = rect.Y >= 20 ? rect.Y + rect.Height : 20;
            top += this.Padding.Top;
            double offset = rect.Height;
            double listBoxHeigth = AssistListBox.ActualHeight > AssistListBox.MaxHeight ? AssistListBox.MaxHeight : AssistListBox.ActualHeight; //AssistListBox.DesiredSize.Height > AssistListBox.MaxHeight ? AssistListBox.MaxHeight : AssistListBox.DesiredSize.Height;
            if (top + listBoxHeigth >= this.ActualHeight)
                offset = -listBoxHeigth;
            else
                offset = rect.Height;
            //AssistListBox.SetCurrentValue(ListBox.MarginProperty, new Thickness(left, top, 0, 0));
            rect.Offset(0, rect.Height + offset);
            AssistListBox.SetCurrentValue(ListBox.MarginProperty, new Thickness(rect.X, rect.Y, 0, 0));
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
                }
            }

            para.Inlines.Remove(matchedRun);
            sbLastWords.Clear();
            IsAssistKeyPressed = false;
            TextChanged += OnTokenTextChanged;
        }

        private InlineUIContainer CreateTokenContainer(string inputText, object token)
        {
            // Note: we are not using the inputText here, but could be used in future

            var presenter = new ContentPresenter()
            {
                Content = token,
                ContentTemplate = TokenTemplate,
                Cursor = Cursors.Hand
            };

            // BaselineAlignment is needed to align with Run
            return new InlineUIContainer(presenter) { BaselineAlignment = BaselineAlignment.TextBottom };
        }


        public List<string> Tokens {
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
                    }
                }
            }

        }

        public string TokenStringList { 
            get => string.Join(", ", Tokens.ToArray<string>()); 
            set {
                List<string> listaTokens = new List<string>(value.Split(SplintTokens));
                Tokens = listaTokens;
            } 
        }

        #endregion

    }
}