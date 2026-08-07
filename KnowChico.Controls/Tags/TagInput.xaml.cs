using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace BancoQuestoesWPFControls.Controls
{
    /// <summary>
    /// Interação lógica para TagInput.xam
    /// </summary>
    public partial class TagInput : UserControl
    {
        public TagInput()
        {
            InitializeComponent();
            InitRichTextBoxSource();
            InitRichTextBoxIntellisenseTrigger();
        }


        public List<String> TagListSource
        {
            get { return (List<String>)GetValue(ContentAssistSourceProperty); }
            set { SetValue(ContentAssistSourceProperty, value); }
        }

        // Using a DependencyProperty as the backing store for ContentAssisteSource.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty ContentAssistSourceProperty =
            DependencyProperty.Register("TagListSource", typeof(List<String>), typeof(TagInput), new UIPropertyMetadata(new List<string>(), TagListSourceChanged));


        private static void TagListSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is TagInput)
                (d as TagInput).Tokenizer.TagListSource = (d as TagInput).TagListSource;
        }

        public List<char> ContentAssistTriggers
        {
            get { return (List<char>)GetValue(ContentAssistTriggersProperty); }
            set { SetValue(ContentAssistTriggersProperty, value); }
        }


        // Using a DependencyProperty as the backing store for ContentAssistTriggers.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty ContentAssistTriggersProperty =
            DependencyProperty.Register("ContentAssistTriggers", typeof(List<char>), typeof(TagInput), new FrameworkPropertyMetadata(new List<char>()));

                public Boolean UseContentAssistTriggers
        {
            get { return (Boolean)GetValue(UseContentAssistTriggersProperty); }
            set { SetValue(UseContentAssistTriggersProperty, value); Tokenizer.UseContentAssistTriggers = value; }
        }

        // Using a DependencyProperty as the backing store for ContentAssistSource.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty UseContentAssistTriggersProperty =
            DependencyProperty.Register("UseContentAssistTriggers", typeof(Boolean), typeof(TagInput), new FrameworkPropertyMetadata(false));

        public Boolean UseContaisFilter
        {
            get { return (Boolean)this.GetValue(UseContaisFilterProperty); }
            set { this.SetValue(UseContaisFilterProperty, value); }
        }
        // Using a DependencyProperty as the backing store for ContentAssistSource.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty UseContaisFilterProperty =
            DependencyProperty.RegisterAttached("UseContaisFilter", typeof(Boolean), typeof(TagInput), new FrameworkPropertyMetadata(false, new PropertyChangedCallback(UseContaisFilterChanged)));


        private static void UseContaisFilterChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {  
            if (d is TagInput)
                (d as TagInput).Tokenizer.UseContaisFilter = (d as TagInput).UseContaisFilter;
        }

        private void InitRichTextBoxIntellisenseTrigger()
        {
            ContentAssistTriggers.Add('@');
            ContentAssistTriggers.Add('.');
            UseContentAssistTriggers = false;
        }

        private void InitRichTextBoxSource()
        {
            
        }

        private void Image_MouseEnter(object sender, MouseEventArgs e)
        {
            this.Cursor = Cursors.Hand;
        }

        private void Image_MouseLeave(object sender, MouseEventArgs e)
        {
            this.Cursor = Cursors.Arrow;
        }
    }
}
