using BancoQuestoesDBModels.Models.BancoQuestoes;
using BancoQuestoesWPFControls.Controls.TrueFalseControl;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Markup.Primitives;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace BancoQuestoesWPFControls.Controls.QuestionsControls
{
    /// <summary>
    /// Interação lógica para QuestaoType5Alternativas.xam
    /// </summary>
    public partial class QuestaoType5Alternativas : UserControl
    {
        public Questao _question = new Questao();
        public QuestaoType5Alternativas(Questao q)
        {
            _question = q;
            DataContext = _question;
            InitializeComponent();
        }

        private void TrueFalseRadioControl_ValueChanged(object Sender, EventArgs ev)
        {
            //MessageBox.Show((Sender as TrueFalseRadioControl).ToString());
        }


        public PropertyChangedEventHandler PropertyChanged;

        public void NotifyPropertyChanged(string propertyName)
        {
            if (PropertyChanged != null)
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
        }

        private void UserControl_DataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
        {

        }

        private void QuestaoCorpo_KeyUp(object sender, KeyEventArgs e)
        {

        }

        private void Itens_da_Questao_LayoutUpdated(object sender, EventArgs e)
        {
            if (sender != null)
                BindingOperations.GetBindingExpressionBase(sender as TextEditorEx, TextEditorEx.TextSourceProperty).UpdateSource();

        }

        private void TesteBS_LayoutUpdated(object sender, EventArgs e)
        {
            if (sender!= null)
               BindingOperations.GetBindingExpressionBase(sender as TextEditorEx, TextEditorEx.TextSourceProperty).UpdateSource();
        }

        private void TesteBS_DataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if (sender != null)
                BindingOperations.GetBindingExpressionBase(sender as TextEditorEx, TextEditorEx.TextSourceProperty).UpdateSource();
        }

        private void TesteBS_SourceUpdated(object sender, DataTransferEventArgs e)
        {

        }

        private void TesteBS_TargetUpdated(object sender, DataTransferEventArgs e)
        {

        }

        private void TextEditorEx_Loaded(object sender, RoutedEventArgs e)
        {
            if (sender != null)
                BindingOperations.GetBindingExpressionBase(sender as TextEditorEx, TextEditorEx.TextSourceProperty)?.UpdateSource();
                //BindingOperations.GetBindingExpressionBase(sender as TextEditorEx, TextEditorEx.TextSourceProperty)?.UpdateSource();

        }

        private void Itens_da_Questao_Loaded(object sender, RoutedEventArgs e)
        {
            if (sender != null)
                //(sender as ItemsControl).GetBindingExpression(TextEditorEx.TextSourceProperty)?.UpdateSource();
                //BindingOperations.GetBindingExpressionBase(sender as TextEditorEx, TextEditorEx.TextSourceProperty)?.UpdateSource();
                BindingOperations.GetSourceUpdatingBindings((sender as ItemsControl).Parent);
            foreach (BindingExpressionBase be in BindingOperations.GetSourceUpdatingBindings(this))
            {
                be.UpdateSource();
            }

        }

        private void TextEditorEx_Initialized(object sender, EventArgs e)
        {

            if (sender != null)
                // (sender as TextEditorEx).GetBindingExpression(TextEditorEx.TextSourceProperty)?.UpdateSource();
                BindingOperations.GetBindingExpressionBase(sender as TextEditorEx, TextEditorEx.TextSourceProperty)?.UpdateSource();

        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            //BindingOperations.GetSourceUpdatingBindingGroups(TextEditorEx); //.GetBindingExpressionBase(sender as TextEditorEx, TextEditorEx.TextSourceProperty)?.UpdateSource();
            List<BindingExpression> bindingList = new List<BindingExpression>();
            GetBindingsRecursive(this, bindingList);

            foreach (BindingExpression b in bindingList)
            {
                Console.WriteLine(b.ToString());
            }
        }


        void GetBindingsRecursive(DependencyObject dObj, List<BindingExpression> bindingList)
        {
            bindingList.AddRange(DependencyObjectHelper.GetBindingExpressions(dObj));

            int childrenCount = VisualTreeHelper.GetChildrenCount(dObj);
            if (childrenCount > 0)
            {
                for (int i = 0; i < childrenCount; i++)
                {
                    DependencyObject child = VisualTreeHelper.GetChild(dObj, i);
                    GetBindingsRecursive(child, bindingList);
                }
            }
        }

    }

    public static class DependencyObjectHelper
    {
        public static List<BindingExpression> GetBindingExpressions(Object element)
        {
            List<BindingExpression> bindings = new List<BindingExpression>();
            List<DependencyProperty> dpList = new List<DependencyProperty>();
            dpList.AddRange(GetDependencyProperties(element));
            dpList.AddRange(GetAttachedProperties(element));

            foreach (DependencyProperty dp in dpList)
            {
                BindingExpression b = BindingOperations.GetBindingExpression(element as DependencyObject, dp);
                if (b != null)
                {
                    bindings.Add(b);
                }
            }
            return bindings;
        }

        public static List<BindingBase> GetBindingObjects(Object element)
        {
            List<BindingBase> bindings = new List<BindingBase>();
            List<DependencyProperty> dpList = new List<DependencyProperty>();
            dpList.AddRange(GetDependencyProperties(element));
            dpList.AddRange(GetAttachedProperties(element));

            foreach (DependencyProperty dp in dpList)
            {
                BindingBase b = BindingOperations.GetBindingBase(element as DependencyObject, dp);
                BindingExpression be = BindingOperations.GetBindingExpression(element as DependencyObject, dp);
                if (be != null)
                {
                    Console.WriteLine(be.ToString());
                }
                if (b != null)
                {
                    bindings.Add(b);
                }
            }

            return bindings;
        }

        public static List<DependencyProperty> GetDependencyProperties(Object element)
        {
            List<DependencyProperty> properties = new List<DependencyProperty>();
            MarkupObject markupObject = MarkupWriter.GetMarkupObjectFor(element);
            if (markupObject != null)
            {
                foreach (MarkupProperty mp in markupObject.Properties)
                {
                    if (mp.DependencyProperty != null)
                    {
                        properties.Add(mp.DependencyProperty);
                    }
                }
            }

            return properties;
        }

        public static List<DependencyProperty> GetAttachedProperties(Object element)
        {
            List<DependencyProperty> attachedProperties = new List<DependencyProperty>();
            MarkupObject markupObject = MarkupWriter.GetMarkupObjectFor(element);
            if (markupObject != null)
            {
                foreach (MarkupProperty mp in markupObject.Properties)
                {
                    if (mp.IsAttached)
                    {
                        attachedProperties.Add(mp.DependencyProperty);
                    }
                }
            }

            return attachedProperties;
        }
    }
}
