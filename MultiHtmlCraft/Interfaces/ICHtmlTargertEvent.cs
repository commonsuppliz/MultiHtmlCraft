using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;


namespace MultiHtmlCraft.Interfaces
{
    public interface ICHtmlEventTarget

    {
        
        void addEventListener(string type, object listener, object? options = null);
        void removeEventListener(string type, object listener, object? options = null);
        bool dispatchEvent(ICHtmlEvent @event);

        




    }
}
