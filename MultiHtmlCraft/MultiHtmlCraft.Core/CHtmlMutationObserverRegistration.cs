using MultiHtmlCraft.Interfaces;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Text;
using System.Linq.Expressions;
using System.Linq;


namespace MultiHtmlCraft.Core
{

    public sealed class CHtmlMutationObserverRegistration : IDynamicMetaObjectProvider
    {
        public CHtmlMutationObserverRegistration(
       CHtmlMutationObserver observer,
        CHtmlNode target,
        CHtmlMutationObserverOptions? options)
        {
            Observer = observer ?? throw new ArgumentNullException(nameof(observer));
            Target = target ?? throw new ArgumentNullException(nameof(target));{ }
            Options = (options ?? throw new ArgumentNullException(nameof(options))).Clone();
        }

        CHtmlNode target;
        public CHtmlMutationObserver Observer { get; init; }
        public CHtmlNode Target { get; init; }
        public CHtmlMutationObserverOptions Options { get; set; }

        public DynamicMetaObject GetMetaObject(Expression parameter)
        {
            return new CHtmlClearScriptDynamicMetaObject<CHtmlMutationObserverRegistration>(parameter, this);
        }
        public void UpdateOptions(CHtmlMutationObserverOptions options)
        {
            ArgumentNullException.ThrowIfNull(options);
            Options = options.Clone();
        }
        public bool MatchesMutation(string mutationType, string? attributeName, bool isDescendant)
        {
            if (isDescendant && !Options.subtree)
                return false;

            return mutationType switch
            {
                "childList" => Options.childList,
                "attributes" => MatchesAttributes(attributeName),
                "characterData" => Options.characterData,
                _ => false
            };
        }
        public string? ResolveOldValue(string mutationType, string? oldValue)
        {
            if (mutationType == "attributes" && Options.attributeOldValue)
                return oldValue;

            if (mutationType == "characterData" && Options.characterDataOldValue)
                return oldValue;

            return null;
        }
        private bool MatchesAttributes(string? attributeName)
        {
            if (!Options.attributes)
                return false;

            if (Options.attributeFilter != null && Options.attributeFilter.Length > 0)
            {
                return attributeName != null && Options.attributeFilter.Contains(attributeName);
            }

            return true;
        }
    }
}

