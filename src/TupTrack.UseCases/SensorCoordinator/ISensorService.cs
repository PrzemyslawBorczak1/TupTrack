using System;
using System.Collections.Generic;
using System.Text;

using TupTrack.Domain;
using TupTrack.Domain.Entities;

namespace TupTrack.UseCases.SensorCoordinator
{
    public interface ISensorService : IDisposable, IEnumerable<SensorReading>
    {
        void Start();
        void Stop();

        bool IsSupported();

        void SetSpeed(SensorSpeed speed);

    }
}
