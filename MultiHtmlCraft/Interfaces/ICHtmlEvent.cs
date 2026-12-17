using System;
using System.Collections.Generic;
using System.Text;

namespace MultiHtmlCraft.Interfaces
{
    public interface ICHtmlEvent
    {

        void preventDefault();
        void stopPropagation();

        ICHtmlEventTarget[] composedPath();
        
        void stopImmediatePropagation();


        bool bubbles { get; }
        bool cancelable { get; }
        bool composed { get; }
        bool isTrusted { get; }
        double timeStamp { get; }
        string type { get; }
        bool defaultPrevented { get; }
        int eventPhase { get; }

    }
}
