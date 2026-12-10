using MultiHtmlCraft.Interfaces;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Text;
using System.Linq.Expressions;


namespace MultiHtmlCraft.Core
{

    public class CHtmlMutationObserverRecord 
    {
 
        public string Type { get; init; } = string.Empty;
        public CHtmlNode? Target { get; init; }
        public List<CHtmlNode>? AddedNodes { get; init; }
        public List<CHtmlNode>? RemovedNodes { get; init; }
        public string? PreviousSiblingId { get; init; }
        public string? NextSiblingId { get; init; }
        public string? AttributeName { get; init; }
        public string? OldValue { get; init; }
        public DynamicMetaObject GetMetaObject(Expression parameter)
        {
            return new CHtmlClearScriptDynamicMetaObject<CHtmlMutationObserverRecord>(parameter, this);
        }
    }

    public class CHtmlMutationObserverOptions
    {
        public bool childList { get; set; }
        public bool attributes { get; set; }
        public bool characterData { get; set; }
        public bool subtree { get; set; }
        public bool attributeOldValue { get; set; }
        public bool characterDataOldValue { get; set; }
        public string[]? attributeFilter { get; set; }
        public CHtmlMutationObserverOptions Clone()
        {
            string[]? attributeFilterNew = null;
            if (this.attributeFilter != null)
            {
                attributeFilterNew = new string[this.attributeFilter.Length];
                Array.Copy(this.attributeFilter, attributeFilterNew, this.attributeFilter.Length);
            }
            { }
            return new CHtmlMutationObserverOptions
            {
                childList = childList,
                attributes = attributes,
                characterData = characterData,
                subtree = subtree,
                attributeOldValue = attributeOldValue,
                characterDataOldValue = characterDataOldValue,
                attributeFilter = attributeFilterNew
            };
        }
    }
}

