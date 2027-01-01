// Copyright (c) 2027 SynesthesiaDev <synesthesiadev@proton.me>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using System.Diagnostics.Tracing;

namespace Synesthesia.Engine.Util.Statistics;

// https://medium.com/criteo-labs/c-in-process-clr-event-listeners-with-net-core-2-2-ef4075c14e87
// https://github.com/ppy/osu-framework/blob/5b63f685ccf45aaecb2bbd89d49f702ac2ffe022/osu.Framework/Statistics/DotNetRuntimeListener.cs
internal sealed class DotNetRuntimeListener : EventListener
{
    private const int gc_keyword = 0x0000001;

    private const string source_runtime = "Microsoft-Windows-DotNETRuntime";
    private const string source_arraypool = "System.Buffers.ArrayPoolEventSource";

    protected override void OnEventSourceCreated(EventSource eventSource)
    {
        switch (eventSource.Name)
        {
            case source_runtime:
                EnableEvents(eventSource, EventLevel.Verbose, (EventKeywords)gc_keyword);
                break;

            case source_arraypool:
                EnableEvents(eventSource, EventLevel.Verbose, EventKeywords.All);
                break;
        }
    }

    protected override void OnEventWritten(EventWrittenEventArgs data)
    {
        switch (data.EventSource.Name)
        {
            case source_arraypool:

                switch ((ArrayPoolEventType)data.EventId)
                {
                    case ArrayPoolEventType.BufferAllocated:
                        EngineStatistics.Increment(EngineStatistics.Type.ArrayPoolAllocated);
                        break;

                    case ArrayPoolEventType.BufferRented:
                        EngineStatistics.Increment(EngineStatistics.Type.ArrayPoolRented);
                        EngineStatistics.Increment(EngineStatistics.Type.ArrayPoolInFlight);
                        break;

                    case ArrayPoolEventType.BufferReturned:

                        EngineStatistics.Decrement(EngineStatistics.Type.ArrayPoolInFlight);
                        break;
                }
                break;
        }
    }

    private enum ArrayPoolEventType
    {
        BufferRented = 1,
        BufferAllocated,
        BufferReturned
    }
}
