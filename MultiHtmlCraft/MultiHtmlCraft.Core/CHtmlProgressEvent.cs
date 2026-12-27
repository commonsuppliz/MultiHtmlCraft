using System;
using System.Collections.Generic;
using System.Text;
using System.Transactions;
using MultiHtmlCraft.Interfaces;
namespace MultiHtmlCraft.Core
{
    public class CHtmlProgressEvent: ICommonObjectInterface, IProgressEvent
    {
        public IMutilversalObjectType multiversalClassType = IMutilversalObjectType.ProgressEvent;

        public CHtmlProgressEvent()
        {

     


            Type = type;
           

        }

        public string Type { get; }
        public bool LengthComputable { get; }
        public double Loaded
        {
            get
            {
                return ___progressEventLoaded;
            }
        }
        public double Total
        {
            get
            {
                return ___progressEventTotal;
            }
        }



        internal double ___percentage = 0;
        public double percentage
        {
            get
            {
                return this.___percentage;
            }
        }
        internal string? ___type;
        public string type
        {
            get
            {
                return ___type;
            }
        }
        public bool lengthComputable
        {
            get
            {
                return this.___lengthComputable;
            }
        }
        internal double ___progressEventLoaded = 0;
        internal double ___progressEventTotal = 0;
        public double loaded
        {
            get
            {
                return this.___progressEventLoaded;
            }
        }
        public double total
        {
            get
            {
                return this.___progressEventTotal;
            }
        }

        double IProgressEvent.loaded
        {
            get
            {
                return ___progressEventLoaded;
            }
        }

        double IProgressEvent.total
        {
            get
            {
                return ___progressEventTotal;
            }
        }

        double IProgressEvent.percentage => percentage;

        IMutilversalObjectType ICommonObjectInterface.multiversalClassType => throw new NotImplementedException();

        internal bool ___lengthComputable = true;


        #region IPropertBox メンバ

        public object ___getPropertyByName(string ___name)
        {
            switch (___name)
            {
                case "type":
                    return this.___type;
                case "lengthComputetable":
                    return this.___lengthComputable;
                case "loaded":
                    return this.___progressEventLoaded;
                case "total":
                    return this.___progressEventTotal;


                default:
                    break;
            }
            if (commonLog.LoggingEnabled && commonLog.LogLevel >= 8)
            {
                commonLog.LogEntry("GetPropertyValue for {0} {1} {2} failed", this.GetType(), this, ___name);
            }
            return null;
        }

        public void ___setPropertyByName(string ___name, object val)
        {
            switch (___name)
            {
                default:
                    if (commonLog.LoggingEnabled && commonLog.LogLevel >= 8)
                    {
                        commonLog.LogEntry("SetPropertyValue for {0} {1}  {2} = {3} failed", this.GetType(), this, ___name, val);
                    }
                    break;
            }
        }
        public void ___setPropertyByIndex(int ___index, object val)
        {
            if (commonLog.LoggingEnabled && commonLog.LogLevel >= 8)
            {
                commonLog.LogEntry("SetPropertyValueIndex for {0} {1}  {2} = {3} failed", this.GetType(), this, ___index, val);
            }
        }
        public object ___getPropertyByIndex(int ___index)
        {
            if (commonLog.LoggingEnabled && commonLog.LogLevel >= 8)
            {
                commonLog.LogEntry("GetPropertyValueInex for {0} {1} {2} failed", this.GetType(), this, ___index);
            }
            return null;
        }

        public bool ___hasPropertyByName(string ___name)
        {
            if (___name == null)
                return false;

            return false;
        }
        public bool ___hasPropertyByIndex(int ___index)
        {
            return true;
        }
        public object ___common_object_clone()
        {
            if (commonLog.LoggingEnabled && commonLog.LogLevel >= 10)
            {
                commonLog.LogEntry("x__Clone {0} {1} called", this.GetType(), this);
            }
            return this;
        }
        public void ___deleteByIndex(int ___index)
        {
            if (commonLog.LoggingEnabled && commonLog.LogLevel >= 10)
            {
                commonLog.LogEntry("___deleteByIndex {0} {1} called : {2}", this.GetType(), this, ___index);
            }
        }
        public void ___deleteByName(string ___name)
        {
            if (commonLog.LoggingEnabled && commonLog.LogLevel >= 10)
            {
                commonLog.LogEntry("___deleteByName {0} {1} called : {2}", this.GetType(), this, ___name);
            }

        }
        public object[] ___getByIds()
        {
            if (commonLog.LoggingEnabled && commonLog.LogLevel >= 10)
            {
                commonLog.LogEntry("___getByIds() {0} {1} called", this.GetType(), this);
            }
            return null;

        }
        public string ___getClassName()
        {
            if (commonLog.LoggingEnabled && commonLog.LogLevel >= 10)
            {
                commonLog.LogEntry("___getClassName {0} {1} called", this.GetType(), this);
            }
            return this.GetType().Name;
        }
        public object ___getDefaultValue()
        {
            if (commonLog.LoggingEnabled && commonLog.LogLevel >= 10)
            {
                commonLog.LogEntry("___getDefaultValue {0} {1} called", this.GetType(), this);
            }
            return null;
        }
        public object ___getParentScope()
        {
            if (commonLog.LoggingEnabled && commonLog.LogLevel >= 10)
            {
                commonLog.LogEntry("___getParentScope {0} {1} called", this.GetType(), this);
            }
            return null;
        }
        public void ___setParentScope(object ___object)
        {
            if (commonLog.LoggingEnabled && commonLog.LogLevel >= 10)
            {
                commonLog.LogEntry("___setParentScope {0} {1} called : {2}", this.GetType(), this, ___object);
            }
        }
        public object ___getProtoType()
        {
            if (commonLog.LoggingEnabled && commonLog.LogLevel >= 10)
            {
                commonLog.LogEntry("___getProtoType {0} {1} called", this.GetType(), this);
            }
            return null;
        }
        public bool ___hasInstance(object ___object)
        {
            if (commonLog.LoggingEnabled && commonLog.LogLevel >= 10)
            {
                commonLog.LogEntry("___hasInstance {0} {1} called : {2}", this.GetType(), this, ___object);
            }
            return false;
        }
        public bool ___instanceEquals(object ___object)
        {
            if (commonLog.LoggingEnabled && commonLog.LogLevel >= 10)
            {
                commonLog.LogEntry("___instanceEquals {0} {1} called : {2}", this.GetType(), this, ___object);
            }
            return object.ReferenceEquals(this, ___object);
        }
        public void ___setProtoType(object ___object)
        {
            if (commonLog.LoggingEnabled && commonLog.LogLevel >= 10)
            {
                commonLog.LogEntry("___setProtoType {0} {1} called : {2}", this.GetType(), this, ___object);
            }
        }

        #endregion
    }
}
