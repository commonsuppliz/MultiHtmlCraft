using System;
using System.Collections.Generic;
using System.Text;

namespace MultiHtmlCraft.Interfaces
{
    public interface IProgressEvent
    {
        string type { get; }
        bool lengthComputable { get; }
        double loaded { get; }
        double total { get; }
        double percentage { get; }
    }
    public interface IProgressEventTarget
    {
        event EventHandler<IProgressEvent>? loadStart;
        event EventHandler<IProgressEvent>? progress;
        event EventHandler<IProgressEvent>? load;
        event EventHandler<IProgressEvent>? error;
        event EventHandler<IProgressEvent>? abort;
        event EventHandler<IProgressEvent>? timeout;
        event EventHandler<IProgressEvent>? loadEnd;
    }
}
