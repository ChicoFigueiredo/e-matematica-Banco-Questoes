using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;

namespace TokenizingControlTester
{
    public class TokenizingControl : RichTextBox
    {
        public static readonly DependencyProperty TokenTemplateProperty =
            DependencyProperty.Register("TokenTemplate", typeof (DataTemplate), typeof (TokenizingControl));

        public DataTemplate TokenTemplate
        {
            get { return (DataTemplate) GetValue(TokenTemplateProperty); }
            set { SetValue(TokenTemplateProperty, value); }
        }

        public Func<string, string> TokenMatcher { get; set; }
        public char[] SplintTokens = new char[] { ';', ',' };

        public TokenizingControl()
        {
            TextChanged += OnTokenTextChanged;
            TokenMatcher = TokenMatcherDefault;
        }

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

            TextChanged += OnTokenTextChanged;
        }

        private InlineUIContainer CreateTokenContainer(string inputText, object token)
        {
            // Note: we are not using the inputText here, but could be used in future

            var presenter = new ContentPresenter()
            {
                Content = token,
                ContentTemplate = TokenTemplate,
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

    }
}