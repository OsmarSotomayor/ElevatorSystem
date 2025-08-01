using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Elevator_Core.Interfaces
{
    public interface IElevatorTimer
    {
        event System.Timers.ElapsedEventHandler Elapsed;
        double Interval { get; set; }
        void Start();
        void Stop();
    }

    public class SystemElevatorTimer : IElevatorTimer
    {
        private readonly System.Timers.Timer _timer;

        public SystemElevatorTimer()
        {
            _timer = new System.Timers.Timer();
        }

        public event System.Timers.ElapsedEventHandler Elapsed
        {
            add => _timer.Elapsed += value;
            remove => _timer.Elapsed -= value;
        }

        public double Interval
        {
            get => _timer.Interval;
            set => _timer.Interval = value;
        }

        public void Start() => _timer.Start();
        public void Stop() => _timer.Stop();
    }
}
