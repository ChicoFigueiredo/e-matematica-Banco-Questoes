using ICSharpCode.AvalonEdit.CodeCompletion;
using ICSharpCode.AvalonEdit.Document;
using ICSharpCode.AvalonEdit.Editing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BancoQuestoesWPFControls.Classes
{
    #region AutoComplete
    /// Implements AvalonEdit ICompletionData interface to provide the entries in the
    /// completion drop down.
    public class LatexAutoCompletionData : ICompletionData
    {
        public LatexAutoCompletionData()
        {

        }
        public LatexAutoCompletionData(string text, string content)
        {
            this.Text = text;
            this.Content = content;
        }

        public string Text { get; set; }

        private string _content = "";

        // Use this property if you want to show a fancy UIElement in the list.
        public object Content
        {
            get { return _content; }
            set { _content = (string)value?.ToString(); }
        }

        private string _description = "";
        public object Description
        {
            get { return _description; }
            set { _description = (string)value?.ToString(); }
        }

        public System.Windows.Media.ImageSource Image
        {
            get { return null; }
        }

        double _priority = 0;
        public double PrimaryPriority { get => _priority; set => _priority = value; }
        double ICompletionData.Priority { get => _priority; }

        public string AutoComplete { get; set; }

        public string DelimiterTemplateAssistant { get; set; } = "$";

        public void Complete(TextArea textArea, ISegment completionSegment, EventArgs insertionRequestEventArgs)
        {

            string strReplacement = this.AutoComplete.ToString().Substring(1);

            int initialSelectionOffset = completionSegment.Offset;

            int diffOffset = strReplacement.IndexOf(DelimiterTemplateAssistant);
            int diffOffset2 = strReplacement.IndexOf(DelimiterTemplateAssistant, diffOffset + 1);
            int lenghtOfSubst = 0;
            if (diffOffset2 > 0)
                lenghtOfSubst = diffOffset2 - diffOffset;

            //textArea.Document.Replace(textArea.Document.GetOffset(textArea.Caret.Location), 0, strReplacement);
            string strSelecaoAnterior = textArea.Selection.GetText() ?? "";
            //textArea.Selection.ReplaceSelectionWithText(strReplacement);
            textArea.Document.Replace(completionSegment, strReplacement);
            if (diffOffset >= 0)
            {
                textArea.Caret.Offset = initialSelectionOffset + diffOffset;
                //textArea.Selection = Selection.Create(textArea, textArea.Caret.Offset, textArea.Caret.Offset + lenghtOfSubst + 1);
                textArea.Selection = Selection.Create(textArea, textArea.Caret.Offset, textArea.Caret.Offset + lenghtOfSubst + 1);
                if (strSelecaoAnterior != "" && !strSelecaoAnterior.Contains(DelimiterTemplateAssistant))
                    textArea.Selection.ReplaceSelectionWithText(strSelecaoAnterior);
            }

        }
    }
    #endregion
}