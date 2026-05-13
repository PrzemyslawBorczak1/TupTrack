using System;
using System.Collections.Generic;
using System.Text;

namespace TupTrack.Domain.Entities;

public class Recording
{
    public Guid Id { get; private set; }
    public string? GroupName { get; private set; }
    public DateTime StartTime { get; private set; }
    public DateTime? EndTime { get; private set; }
    public string? Note { get; private set; } = null;
    public RecordingState State { get; private set; } = RecordingState.Ongoing;

    public string DeviceSpec { get; private set; }

    public Recording(DateTime startTime, string deviceSpec, string? groupName)
    {
        Id = Guid.NewGuid();    
        StartTime = startTime;
        DeviceSpec = deviceSpec;
        GroupName = groupName;
    }

    public Recording(Guid id, string? groupName, DateTime startTime, DateTime? endTime, string? note, RecordingState state, string deviceSpec)
    {
        Id = id;
        GroupName = groupName;
        StartTime = startTime;
        EndTime = endTime;
        Note = note;
        State = state;
        DeviceSpec = deviceSpec;
    }
}

