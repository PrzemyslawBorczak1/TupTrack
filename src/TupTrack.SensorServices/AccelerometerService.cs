using System.Collections;
using TupTrack.UseCases.SensorCoordinator;
using Domain = TupTrack.Domain;
using TupTrack.Domain.Entities;
using System.Numerics;

namespace TupTrack.SensorServices
{
    public class AccelerometerService : SensorService<Vector3>, ISensorService
    {

        private SensorSpeed _sensorSpeed = SensorSpeed.Fastest;
        private bool isRecording = false;
      
        public void SetSpeed(Domain.SensorSpeed speed)
        {
            var value = Converters.ConvertDomainToServiceSpeed(speed);

            if (_sensorSpeed == value)
                return;

            _sensorSpeed = value;
            if (Accelerometer.IsMonitoring)
            {
                Accelerometer.Stop();
                Accelerometer.Start(_sensorSpeed);
            }
        }

        public AccelerometerService() : base() { }
        public bool IsSupported() => Accelerometer.IsSupported;

        public void Start()
        {

            if (isRecording)
                return;

            Clear();

            Accelerometer.ReadingChanged += Handler;
            Accelerometer.Start(_sensorSpeed);

            isRecording = true;
        }
        private void Handler(object? sender, AccelerometerChangedEventArgs arg)
        {
            Add(arg.Reading.Acceleration);
        }

        public void Stop()
        {

            if (!isRecording)
                return;

            Accelerometer.Stop();
            Accelerometer.ReadingChanged -= Handler;
            isRecording = false;
        }

        public void Dispose()
        {
            Stop();
            Clear();
        }

        public IEnumerator<SensorReading> GetEnumerator()
        {
            foreach (var (val, time) in EnumerateValues())
            {
                yield return (new SensorReading(Guid.Empty, Domain.SensorType.Accelerometer, 0, time, val.X));
                yield return (new SensorReading(Guid.Empty, Domain.SensorType.Accelerometer, 1, time, val.Y));
                yield return (new SensorReading(Guid.Empty, Domain.SensorType.Accelerometer, 2, time, val.Z));
            }
        }

      

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

    }
    
}
