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
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace BancoQuestoesWPFControls.Controls.TrueFalseControl
{
    /// <summary>
    /// Interação lógica para TrueFalseRadioControl.xam
    /// </summary>
    public partial class TrueFalseRadioControl : UserControl, INotifyPropertyChanged
    {
        public bool BooleanTrue { get; set; } = false;
        public bool BooleanFalse { get; set; } = true;

        #region Value
        public static DependencyProperty ValueProperty =
            DependencyProperty.Register("Value", typeof(bool), typeof(TrueFalseRadioControl),
            new PropertyMetadata(false, (obj, args) => {
                TrueFalseRadioControl target = (TrueFalseRadioControl)obj;
                target.Value = (bool)args.NewValue;
            })
        );
        private bool _Value { get; set; } = false;
        public bool Value
        {
            get => _Value;
            set { 
                _Value = value;
                BooleanTrue = _Value;
                BooleanFalse = !_Value;
                OnPropertyChanged("Value");
                if (ValueChanged != null)
                {
                    ValueChanged(this, EventArgs.Empty);
                }
            }
        }
        #endregion 


        #region LabelTrue
        public static DependencyProperty LabelTrueProperty =
            DependencyProperty.Register("LabelTrue", typeof(string), typeof(TrueFalseRadioControl),
            new PropertyMetadata("Certo",(obj, args) => {
                TrueFalseRadioControl target = (TrueFalseRadioControl)obj;
                target.LabelTrue = (string)args.NewValue;
            })
        );
        private string _LabelTrue = "Certo";
        public string LabelTrue
        {
            get => _LabelTrue;
            set { _LabelTrue = value; OnPropertyChanged("LabelTrue"); }
        }
        #endregion 

        #region LabelFalse
        private string _LabelFalse = "Errado";
        public string LabelFalse
        {
            get { return _LabelFalse;  }
            set { _LabelFalse = value; OnPropertyChanged("LabelFalse"); }
        }
        public static DependencyProperty LabelFalseProperty =
            DependencyProperty.Register("LabelFalse", typeof(string), typeof(TrueFalseRadioControl),
            new PropertyMetadata("Errado",(obj, args) => {
                TrueFalseRadioControl target = (TrueFalseRadioControl)obj;
                target.LabelFalse = (string)args.NewValue;
            })
        );
        #endregion 

        public TrueFalseRadioControl()
        {
            InitializeComponent();
        }

        private void TrueButton_Checked(object sender, RoutedEventArgs e)
        {
            this.Value = true;
        }

        private void FalseButton_Checked(object sender, RoutedEventArgs e)
        {
            this.Value = false;
        }

        public override string ToString()
        {
            return Value ? LabelTrue : LabelFalse;
        }

        public delegate void delegateValueChanged(Object Sender, EventArgs ev);
        public event delegateValueChanged ValueChanged;

        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged(String name)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(name));
            }
        }
        

    }
}
