using MultiHtmlCraft.Interfaces;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Text;
using System.Linq.Expressions;


namespace MultiHtmlCraft.Core
{

    public sealed class CHtmlMutationObserverRegistration
    {
        public required CHtmlMutationObserver Observer { get; init; }
        public required CHtmlNode Target { get; init; }
        public required CHtmlMutationObserverOptions Options { get; set; }
    }
}

