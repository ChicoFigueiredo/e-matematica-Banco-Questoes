using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace BancoQuestoesWPFControls.Controls
{
    class TextBoxTimered: TextBox
    {
        private DispatcherTimer timerDigit = new DispatcherTimer();
        public TimeSpan IntervalWaitTriggerEvent { get => timerDigit.Interval; set => timerDigit.Interval = value; }

        public static DependencyProperty IntervalWaitTriggerEventProperty =
            DependencyProperty.Register("IntervalWaitTriggerEvent", typeof(TimeSpan), typeof(TextBoxTimered),
            // binding changed callback: set value of underlying property
            new PropertyMetadata((obj, args) =>
            {
                TextBoxTimered target = (TextBoxTimered)obj;
                target.IntervalWaitTriggerEvent = (TimeSpan)args.NewValue;
            })
        );
        public event EventHandler OnEndTimeTrigger;

        public TextBoxTimered()
        {
            timerDigit.Interval = new TimeSpan(0, 0, 0, 0, 300);
            timerDigit.IsEnabled = false;
            timerDigit.Tick += TimerDigit_Tick;
            this.KeyUp += TextBoxTimered_KeyUp;
        }

        private void TextBoxTimered_KeyUp(object sender, System.Windows.Input.KeyEventArgs e)
        {
            timerDigit.Start();
        }

        private void TimerDigit_Tick(object sender, EventArgs e)
        {
            timerDigit.Stop();
            OnEndTimeTrigger?.Invoke(this, e);
        }

        
    }
}
