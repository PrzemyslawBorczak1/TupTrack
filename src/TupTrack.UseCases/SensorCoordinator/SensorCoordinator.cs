using TupTrack.Domain;
using TupTrack.UseCases.Repositories;

namespace TupTrack.UseCases.SensorCoordinator
{
    public class SensorCoordinator : ISensorCoordinator
    {
        private readonly List<ISensorService> _services;
        protected ISensorRepository _sensorRepository; 

        public SensorCoordinator(IEnumerable<ISensorService> services, ISensorRepository sensorRepository)
        {
            _services = services.Where(s => s.IsSupported()).ToList();
            _sensorRepository = sensorRepository;
        }


        public void Start()
        {
            foreach (var service in _services)
                service.Start();

        }

        public void Stop()
        {
            foreach (var service in _services)
                service.Stop();

        }

        public void Dispose()
        {
            foreach (var service in _services)
                service.Dispose();

        }

        public void SetSpeed(SensorSpeed speed)
        {
            foreach (var service in _services)
                service.SetSpeed(speed);

        }

        public async Task Save(Guid recordingId)
        {
            foreach (var service in _services)
            {
                await _sensorRepository.Save(service.Select(s =>
                {
                    s.RecordingId = recordingId;
                    return s;
                }));
            }
        }
    }
}
