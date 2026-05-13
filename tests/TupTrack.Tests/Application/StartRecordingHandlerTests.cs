using System;
using System.Threading.Tasks;
using TupTrack.Domain;
using TupTrack.Domain.Entities;
using TupTrack.UseCases.DTOs;
using TupTrack.UseCases.Handlers;
using TupTrack.UseCases.Repositories;
using TupTrack.UseCases.SensorCoordinator;
using Xunit;

namespace TupTrack.Tests.Application
{
    public class StartRecordingHandlerTests
    {
        private sealed class FakeRecordingRepository : IRecordingRepository
        {
            public Recording? Recording { get; private set; }
            public Guid? FailedRecordingId { get; private set; }
            public string? FailureReason { get; private set; }

            public Task AddRecording(Recording recording)
            {
                Recording = recording;
                return Task.CompletedTask;
            }

            public Task MarkAsFailed(Guid recordingId, string? failureReason)
            {
                FailedRecordingId = recordingId;
                FailureReason = failureReason;
                return Task.CompletedTask;
            }

            public Task<Room> GetRoomAsync(string roomName) => Task.FromResult(new Room(roomName, null));
        }

        private sealed class FakeSensorCoordinator : ISensorCoordinator
        {
            public SensorSpeed? SpeedSet { get; private set; }
            public bool Started { get; private set; }
            public bool ThrowOnStart { get; set; }

            public void SetSpeed(SensorSpeed speed) => SpeedSet = speed;

            public void Start()
            {
                if (ThrowOnStart)
                    throw new InvalidOperationException("sensor-failed");

                Started = true;
            }

            public void Stop() { }

            public void Dispose() { }
        }

       

        [Fact]
        public async Task Handle_ShouldPersistRecordingAndStartSensors()
        {
            var repo = new FakeRecordingRepository();
            var sensors = new FakeSensorCoordinator();
            var sut = new StartRecordingHandler(sensors, repo);

            var id = await sut.Handle(new StartRecordingDTO
            {
                GroupName = "Group1",
                StartTime = DateTime.UtcNow,
                SensorSpeed = SensorSpeed.Fast
            });

            Assert.NotEqual(Guid.Empty, id);
            Assert.NotNull(repo.Recording);
            Assert.Equal(id, repo.Recording!.Id);
            Assert.Equal("Group1", repo.Recording.GroupName);
            Assert.True(sensors.Started);
            Assert.Equal(SensorSpeed.Fast, sensors.SpeedSet);
            Assert.Null(repo.FailedRecordingId);
            Assert.Null(repo.FailureReason);
        }

        [Fact]
        public async Task Handle_WhenSensorStartFails_ShouldMarkRecordingAsFailed()
        {
            var repo = new FakeRecordingRepository();
            var sensors = new FakeSensorCoordinator { ThrowOnStart = true };
            var sut = new StartRecordingHandler(sensors, repo);

            var id = await sut.Handle(new StartRecordingDTO
            {
                GroupName = "Group1",
                StartTime = DateTime.UtcNow,
                SensorSpeed = SensorSpeed.Fast
            });

            Assert.Equal(id, repo.FailedRecordingId);
            Assert.Equal("sensor-failed", repo.FailureReason);
        }
    }
}
