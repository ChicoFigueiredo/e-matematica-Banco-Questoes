using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Threading;

namespace BancoQuestoesWPFControls.Controls
{
    class SliderTimered : Slider
    {
        private DispatcherTimer timerDigit = new DispatcherTimer();
        public TimeSpan IntervalWaitTriggerEvent { get => timerDigit.Interval; set => timerDigit.Interval = value; }
        public event EventHandler OnEndTimeTrigger;

        public SliderTimered()
        {
            timerDigit.Interval = new TimeSpan(0, 0, 0, 0, 300);
            timerDigit.IsEnabled = false;
            timerDigit.Tick += TimerDigit_Tick;
            this.ValueChanged += SliderTimered_ValueChanged;
        }

        private void SliderTimered_ValueChanged(object sender, System.Windows.RoutedPropertyChangedEventArgs<double> e)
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
