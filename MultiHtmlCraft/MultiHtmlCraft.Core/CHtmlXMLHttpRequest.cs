using MultiHtmlCraft.Interfaces;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Dynamic;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Net;
using System.Net.Http;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MultiHtmlCraft.Core
{

    public class CHtmlXMLHttpRequest : CHtmlNode, ICommonObjectInterface , IDisposable, IDynamicMetaObjectProvider
    {
        internal delegate object? SendCallback(params object?[] sendArgs);

        // Proxy object used as JS 'this' so CLR properties are discoverable by the JS engine
        private sealed class XhrThisProxy : CHtmlElement
        {
            public string responseText { get; set; }
            public double status { get; set; }
            public string statusText { get; set; }
            public double readyState { get; set; }
            public string responseType { get; set; }
        }

        private static HttpClient ___httpClient = CHtmlMultiversalWindow.getHttpClient(); // allow fallback init

        internal System.WeakReference ___MultiversalWindowWeakReference = null;

        internal static Dictionary<string, int> CHtmlXMLHttpRequestProperties = getXhrProperties();
        internal static Dictionary<string, int> CHtmlXMLHttpRequestMethods = getXhrMethods();

        private static Dictionary<string, int> getXhrMethods()
        {
            return new Dictionary<string, int>
    {
        { "open", 1 },
        { "send", 1 },
        { "abort", 1 },
        { "setRequestHeader", 1 },
        { "getAllResponseHeaders", 1 },
        { "getResponseHeader", 1 },
        { "addEventListener", 1 },
        { "removeEventListener", 1 },
        { "dispatchEvent", 1 }
    };
        }

        private static Dictionary<string, int> getXhrProperties()
        {
            return new Dictionary<string, int>
    {
        { "readyState", 1 },
        { "status", 1 },
        { "statusText", 1 },
        { "responseText", 1 },
        { "responseType", 1 },
        { "responseXML", 1 },
        { "response", 1 },
        { "onprogress", 1 },
        { "onabort", 1 },
        { "ontimeout", 1 },
        { "onerror", 1 },
        { "onload", 1 },
        { "onloadstart", 1 },
        { "onloadend", 1 },
        { "onreadystatechange", 1 },
        { "async", 1 },
        { "timeout", 1 },
        { "withCredentials", 1 },
        { "responseURL", 1 }
    };
        }

        bool ___isAsync = false;
        double ___timeout = 3000; // default 3 seconds
        string ___method = string.Empty;

        internal string ___functionName = null;
        internal Stream ___responseStream = null;
        internal string ___responseText = string.Empty;
        internal string ___Response_Content_Type = string.Empty; // byteContent-type header full value
        internal string ___ResponseTextCachedEncodingName = string.Empty; // detected encoding name

        internal Dictionary<string, string> ___requestHeaders = new Dictionary<string, string>();
        internal Dictionary<string, object> ___responseHeaders = new Dictionary<string, object>();

        internal string ___baseThreadURL = null;
        internal IMultiversalScriptScope ___scope = null;
        internal string ___sessionGUID = null;
        public long OwnerHostHandle = 0;
        internal object ___load_functionobject = null;
        internal object ___loadstart_functionobject = null;
        internal object ___loadend_functionobject = null;
        internal object ___progressfunctionobject = null;
        internal object ___readystatechagefunctionObject = null;
        internal object ___abortfunctionobject = null;

        internal object ___timeoutfunctionobject = null;

        internal object ___onerror_function = null;

        internal bool ___withCredencials = false;

        internal string ___url = string.Empty;

        private int ___readyState = 0; // add field for state tracking

        public static event EventHandler? InstanceCreated;
        public CHtmlXMLHttpRequest()
        {
            var window = this.___getMultiversalWindow();
            base.___multiversalClassType = IMutilversalObjectType.XMLHttpRequest;

            this.___baseThreadURL = "";
            this.___functionName = "";
            this.___sessionGUID = "";

            // CHtmlXMLHttpRequest.InstanceCreated += CHtmlXMLHttpRequest.OnInstanceCreated;
            if (InstanceCreated != null)
            {
                InstanceCreated?.Invoke(this, EventArgs.Empty);
            }


        }

        public static void OnInstanceCreated(object? sender, EventArgs e)
        {
            if (commonLog.LoggingEnabled && commonLog.LogLevel >= 10)
            {
                commonLog.LogEntry("CHtmlXMLHttpRequest_InstanceCreated...");
            }
        }



    public void overrideMimeType(object ___mimeTypeObject)
        {
      
        }

        ~CHtmlXMLHttpRequest()
        {
            this.CleanUp();
        }
        private void CleanUp()
        {
            try
            {
               
            }
            catch { }
            

            this.___scope = null;
            this.___baseThreadURL = null;
            ___load_functionobject = null;
            this.___readystatechagefunctionObject = null;

        }

        public void Dispose()
        {
            this.CleanUp();
        }
        /*
        private object ProcRequsest(string procName, bool IsGet, params object[] args)
        {
            if (this.___unicusXmlHttp == null)
            {
                if (commonLog.LoggingEnabled &&commonLog.LogLevel  >= 10)
                {
                   commonLog.LogEntry("Please init object first!");
                }
                return null;
            }
            if (XmlMethodList != null)
            {
                try
                {
                    switch (procName.ToLower())
                    {
                        case "open":
                            procName = "open5";
                            if (args == null || args.Length < 2)
                            {
                                return null;
                            }
                            break;
                        default:
                            break;
                    }
                    object o = XmlMethodList[procName];
                    if (o != null)
                    {
                        if (args != null && args.Length > 0)
                        {
                            if (commonLog.LoggingEnabled &&commonLog.LogLevel  >= 10)
                            {
                               commonLog.LogEntry("ProcRequest Begin :{0} {1} : {2} {3}", procName, o, args.Length, args[0]);
                            }
                        }
                        else
                        {
                            if (commonLog.LoggingEnabled &&commonLog.LogLevel >= 10)
                            {
                               commonLog.LogEntry("ProcRequest Begin :{0} {1} ", procName, o);
                            }
                        }
                        if (o is System.Reflection.MethodInfo)
                        {
                            MethodInfo methodInfo = o as MethodInfo;
                            return methodInfo.Invoke(this.___unicusXmlHttp, args);
                        }
                        else if (o is System.Reflection.PropertyInfo)
                        {
                            PropertyInfo pInfo = o as PropertyInfo;
                            if (IsGet)
                            {
                                return pInfo.GetValue(this.___unicusXmlHttp, null);

                            }
                            else
                            {
                                if (args.Length > 0)
                                {
                                    if (commonLog.LoggingEnabled &&commonLog.LogLevel  >= 10)
                                    {
                                       commonLog.LogEntry("ProcRequest :{0} {1} ", procName, args[0]);
                                    }
                                    pInfo.SetValue(this.___unicusXmlHttp, args[0], null);
                                }
                                else
                                {
                                    pInfo.SetValue(this.___unicusXmlHttp, null, null);
                                }
                            }
                        }
                    }

                }
                catch (Exception ex)
                {
                    if (commonLog.LoggingEnabled &&commonLog.LogLevel  >= 10)
                    {
                       commonLog.LogEntry("ProcRequest error {0}", ex.Message);
                    }
                }
            }
            return null;
        }
         */

        /*
         public static void finishInit(Scriptable scope,
                                 FunctionObject constructor,
                                 Scriptable prototype)
         {

           
               
         }
         */





     
        public void setRequestHeader(string headerName, object value)
        {
            this.___requestHeaders[headerName] = commonHTML.GetStringValue(value);
        }

        public string getAllResponseHeaders()
        {
            return String.Empty;
        }
        /*
        public void addEventListener(params object[] args)
        {
            if (args == null)
                return;
            if (args.Length == 2)
            {
                this.___addEventListener_inner(args[0], args[1], null);
            }
            else
            {
                this.___addEventListener_inner(args[0], args[1], args[2]);
            }
        }
        */
        public void addEventListener(object ___nameObj, object ___objFunction, object? ___objParam = null)
        {
            this.___addEventListener_inner(___nameObj, ___objFunction, ___objParam);
        }


        public void removeEventListener(string ___otype,object ___olistener,object ___ouseCapture)
        {
            this.___removeEventListenerInner(___otype, ___olistener, ___ouseCapture);
        }
        public void removeEventListener(string ___otype, object ___olistener)
        {
            this.___removeEventListenerInner(___otype, ___olistener, null);
        }

        internal void ___removeEventListenerInner(string ___otype, object ___olistener, object ___ouseCapture)
        {
            if (commonLog.LoggingEnabled &&commonLog.LogLevel >= 10)
            {
               commonLog.LogEntry("entering {0}.___({1}, {2}, {3})", this, ___otype, ___olistener,  ___ouseCapture);
            }
            if(string.IsNullOrEmpty(___otype) == false)
            {
                switch(___otype)
                {
                    case "load":
                        this.___load_functionobject = null;
                        break;
                    case "loadstart":
                        this.___loadstart_functionobject = null;
                        break;
                    case "loadend":
                        this.___loadend_functionobject = null;
                        break;
                    case "onerror":
                    case "error":
                        this.___onerror_function  = null;
                        break;
                    case "progress":
                        this.___progressfunctionobject  = null;
                        break;
                    case "abort":
                        this.___abortfunctionobject = null;
                        break;
                    case "timeout":
                        this.___timeoutfunctionobject  = null;
                        break;
                    case "readystatechange":
                        this.___readystatechagefunctionObject = null;
                        break;
                    default:
                        if (commonLog.LoggingEnabled &&commonLog.LogLevel >= 10)
                        {
                           commonLog.LogEntry("TODO: {0}.___({1}, {2}, {3})", this, ___otype, ___olistener, ___ouseCapture);
                        }
                        break;
                }
            }
                
        }
        /// <summary>
        /// Dispatches the specified event to the current element.
        /// </summary>
        /// <param name="___eventObject"></param>
        /// <returns>Returns true if the EventEvent.preventDefault() was not called by any of the event listeners that handled the event. The Event.preventDefault() method prevents the default action for the event from occurring. Otherwise, returns false.</returns>
        public bool dispatchEvent(object ___eventObject)
        {
            if (commonLog.LoggingEnabled &&commonLog.LogLevel >= 10)
            {
               commonLog.LogEntry("TODO: {0}.dispatchEvent({1})", this, ___eventObject);
            }
            return false;
        }
        public bool dispatchEvent(object ___event1, object ___event2)
        {
            if (commonLog.LoggingEnabled &&commonLog.LogLevel >= 10)
            {
               commonLog.LogEntry("TODO: {0}.dispatchEvent({1})", this, ___event1);
            }
            return false;
        }
        private void ___addEventListener_inner(object ___nameObj, object ___objFunction, object? ___objParam = null)
        {
            if (commonLog.LoggingEnabled &&commonLog.LogLevel >= 10)
            {
               commonLog.LogEntry("calling {0}.addEventListener({1}, {2}, {3})", this, ___nameObj, ___objFunction, ___objParam );
            }
            string ___strEventName = "";
            ___strEventName = commonHTML.GetStringValue(___nameObj);
            if (___strEventName.Length != 0)
            {
                switch (___strEventName)
                {
                    case "onload":
                    case "load":
                    case "Load":
                    case "LOAD":
                        this.onload = ___objFunction;
                        return;
                    case "progress":
                        this.onprogress = ___objFunction;
                        return;
                    case "error":
                        this.onerror = ___objFunction;
                        return;
                    case "onreadystatechange":
                    case "readystatechange":
                    case "ReadyStateChange":
                    case "Readystatechange":
                        this.onreadystatechange = ___objFunction;
                        return;
                    case "onloadstart":
                        this.onloadstart = ___objFunction;
                        return;

                    case "onloadend":
                    case "loadend":
                        this.onloadend = ___objFunction;
                        return;

                        /*
                    case "abort":
                        this.abort = ___objFunction;
                        return;
                        */
                    default:
                        if (commonLog.LoggingEnabled &&commonLog.LogLevel >= 10)
                        {
                           commonLog.LogEntry("{0}.addEventListener({1}, {2}, {3}) failed", this, ___nameObj, ___objFunction, ___objParam);
                        }
                        return;
                }
            }
        }
        public string getResponseHeader(object ___objectName)
        {
            return String.Empty;
   
        }
        public void GetInstance()
        {



        }
        public void open(params object[] args)
        {
            string _method = commonHTML.GetStringValue(args[0]);
            string _url = commonHTML.GetStringValue(args[1]);
            bool _async = false;
            if (args == null || args.Length < 2)
            {
                if (commonLog.LoggingEnabled && commonLog.LogLevel >= 3)
                {
                    commonLog.LogEntry($"CHtmlXMLHttpResust {this}.open is called with invalid arguments count: {args?.Length ?? 0}, returning void");
                }
                return;
            }

            if (args == null || args.Length < 2)
                return;

            string method = commonHTML.GetStringValue(args[0]);
            string url = commonHTML.GetStringValue(args[1]);
            bool async = args.Length > 2
                ? commonTypeConverter.convertObjectToBoolean(args[2], false)
                : true;

            ___open_inner(new object[] { method, url, async });
        }


        private async Task ___open_inner(params object[] args)
        {
            try {
                if (args != null)
                {
                    switch (args.Length)
                    {
                        case 2:
                            ___method = commonHTML.GetStringValue(args[0]);
                            ___url = commonHTML.GetStringValue(args[1]);
                            break;
                        case >=3:
                            ___method = commonHTML.GetStringValue(args[0]);
                            ___url = commonHTML.GetStringValue(args[1]);
                            ___isAsync = commonTypeConverter.convertObjectToBoolean(args[2], false);
                            break;
                        default:
                            throw new NotImplementedException("XMLHttpRequest open invalid arguments");
                    }
                    if (commonLog.LoggingEnabled && commonLog.LogLevel >= 10)
                    {
                        commonLog.LogEntry("called {0} XMLHTTPRequest open({1}, {2}, {3})", this, ___method, ___url, ___isAsync);
                    }
                    ___readyState = 1; // OPENED
                    if(___readystatechagefunctionObject!=null) ___execFunctionObject("readystatechange");
                }
            }catch(Exception xhrOpenException)
            {
                if (commonLog.LoggingEnabled && commonLog.LogLevel >= 10)
                {
                    commonLog.LogEntry("XMLHTTPRequest open() exception", xhrOpenException);
                }
            }
        }
 

        public void send() { ___send_inner(null); }
        
        public void send(params object[] sendData) { ___send_inner(sendData); }
        private async void ___send_inner(params object[] sendDataArgs)
        {
            if (commonLog.LoggingEnabled && commonLog.LogLevel >= 7)
            {
                commonLog.LogEntry($"{this} entering send({string.Join(", ", sendDataArgs ?? new object[0])}) URL:{this.___url} baseThreadUrl:{this.___baseThreadURL}");
            }
            if(___httpClient==null) {
                var handler = new HttpClientHandler
                {
                    
                    AutomaticDecompression = DecompressionMethods.All
                };
                ___httpClient = new HttpClient(handler);
            }
            string xhrUrl = string.Empty;
            bool isError = false;
            try
            {
                if (!(___url.StartsWith("http://", StringComparison.OrdinalIgnoreCase) || ___url.StartsWith("https://", StringComparison.OrdinalIgnoreCase)))
                {
                    xhrUrl = commonHTML.GetAbsoluteUri(this.___baseThreadURL, this.___baseThreadURL, this.___url);
                }
                else
                {
                    xhrUrl = this.___url;
                }
                if (___progressfunctionobject != null) { ___execFunctionObject("progress"); }
                if (___isAsync)
                {
                    ___responseStream = await GetContentAsync(xhrUrl,sendDataArgs);
                }
                else
                {
                    ___responseStream = GetContentSync(xhrUrl,sendDataArgs);
                }
                if (___responseStream == null)
                {
                    isError = true;
                }
                else
                {
                    ___readyState = 3; if(___readystatechagefunctionObject!=null) ___execFunctionObject("readystatechange"); // LOADING
                }
                ___updateResponseTextFromStream();
                ___readyState = 4; if(___readystatechagefunctionObject!=null) ___execFunctionObject("readystatechange"); // DONE
                if (___status >= 400) { isError = true; }
            }
            catch (Exception xhrSendError)
            {
                isError = true;
                if (commonLog.LoggingEnabled && commonLog.LogLevel >= 10)
                {
                    commonLog.LogEntry($"XMLHTTPRequest send() exception : {xhrUrl}", xhrSendError);
                }
            }
            // Fire appropriate events
            if (isError)
            {
                if (this.___onerror_function != null || this.onerror != null) { ___execFunctionObject("error"); }
            }
            else
            {
                if (this.___load_functionobject != null) { ___execFunctionObject("load"); }
                if (___loadend_functionobject != null) { ___execFunctionObject("loadend"); }
            }
        }
        private void ___execFunctionObject(string _funcName)
        {
            object fncObject = null;
            bool fncFound = false;
            switch(_funcName)
            {
                case "load":
                case  "onload":
                    if (this.___load_functionobject != null)
                    {
                        fncObject = this.___load_functionobject;
                        fncFound = true;
                    }
                    break;
                case "onloadend":
                case "loadend":
                    if(this.___loadend_functionobject != null)
                    {
                        fncObject = this.___loadend_functionobject;
                        fncFound = true;
                    }
                    break;
                case "progress":
                    if (___progressfunctionobject != null)
                    {
                        fncObject = this.___progressfunctionobject;
                        fncFound = true;
                    }
                    break;
                case "readystatechange":
                    if(___readystatechagefunctionObject != null)
                    {
                        fncObject = this.___readystatechagefunctionObject;
                        fncFound = true;
                    }
                    break;
                case "error":
                case "onerror":
                    if (this.___onerror_function != null)
                    {
                        fncObject = this.___onerror_function;
                        fncFound = true;
                    }
                    break;
            }
            if(fncFound && fncObject != null)
            {
                if(commonLog.LoggingEnabled && commonLog.LogLevel >= 3)
                {
                    commonLog.LogEntry("CHtmlXTTPRequest has function {0} to execute {1}", _funcName, fncObject);
                }
                try
                {
                    if(this.___MultiversalWindowWeakReference != null)
                    {
                        CHtmlMultiversalWindow ___window = this.___MultiversalWindowWeakReference.Target as CHtmlMultiversalWindow;
                        if (string.Equals(_funcName, "load", StringComparison.OrdinalIgnoreCase))
                        {
                            _ = this.responseText; // ensure cached
                        }
                        var thisProxy = new XhrThisProxy
                        {
                            responseText = this.___responseText,
                            status = this.___status,
                            statusText = this.statusText,
                            readyState = this.readyState,
                            responseType = this.___responseType
                        };
                        ___window.___executeEventFunction(_funcName, thisProxy, fncObject, new object[] { ___window.___event }, 1);
                    }
                }
                catch (Exception ex)
                {
                    if (commonLog.LoggingEnabled && commonLog.LogLevel >= 1)
                    {
                        commonLog.LogEntry("CHtmlXTTPRequest function {0} invoke error: {1}", _funcName, ex);
                    }
                }
            }
            return;
        }
        private object? ___abortFunction;
        public void abort()
        {
            if(commonLog.LoggingEnabled && commonLog.LogLevel >= 7)
            {
                commonLog.LogEntry($"TODO : {this}.abort() is enter");
            }
            return;
        }

        /**
         * @return Returns the readyState.
         */
        public double readyState
        {
            get { return ___readyState; }
        }
        private double ___status = 0;
        public double status
        {
            get
            {
                return ___status;
            }
        }
        public object onreadystatechange
        {
            get
            {
                return this.___readystatechagefunctionObject;
            }
            set
            {
                this.___set_onreadystatechange(value);
            }
        }
        public object onload
        {
            get
            {
                return this.___load_functionobject;
            }
            set
            {
                if(commonLog.LoggingEnabled && commonLog.LogLevel >= 10)
                {
                    commonLog.LogEntry("setting {0}.onload = {1} ", this, value);
                }
                ___set_load_functionchange(value);
            }
        }
        public object onloadend
        {
            get
            {
                return this.___loadend_functionobject;
            }
            set
            {
                if (commonLog.LoggingEnabled && commonLog.LogLevel >= 10)
                {
                    commonLog.LogEntry("setting {0}.onloadend = {1} ", this, value);
                }
                this.___loadend_functionobject = value;
            }
        }
        public object onprogress
        {
            get
            {
                return this.___progressfunctionobject;
            }
            set
            {
                if (commonLog.LoggingEnabled && commonLog.LogLevel >= 10)
                {
                    commonLog.LogEntry("setting {0}.onprogress = {1} ", this, value);
                }
                this.___progressfunctionobject = value;
            }
        }
        public object onabort
        {
            get
            {
                return this.___abortfunctionobject;
            }
            set
            {
                if (commonLog.LoggingEnabled && commonLog.LogLevel >= 10)
                {
                    commonLog.LogEntry("setting {0}.onabort = {1} ", this, value);
                }
                this.___abortfunctionobject = value;
            }
        }
        public object ontimeout
        {
            get
            {
                return this.___timeoutfunctionobject;
            }
            set
            {
                if (commonLog.LoggingEnabled && commonLog.LogLevel >= 10)
                {
                    commonLog.LogEntry("setting {0}.ontimeout = {1} ", this, value);
                }
                this.___timeoutfunctionobject = value;
            }
        }
        public object onloadstart
        {
            get
            {
                return this.___loadstart_functionobject;
            }
            set
            {
                if (commonLog.LoggingEnabled && commonLog.LogLevel >= 10)
                {
                    commonLog.LogEntry("setting {0}.onloadstart = {1} ", this, value);
                }
                this.___loadstart_functionobject = value;
            }
        }
        public string responseType
        {
            get
            {
                return this.___responseType;
            }
            set
            {
                this.___responseType = value;
            }
        }
        public string response
        {
            get
            {
                return this.___getResponseText();
            }
        }
        public object responseXML
        {
            get
            {
                if(commonLog.LoggingEnabled && commonLog.LogLevel >= 10)
                {
                    commonLog.LogEntry("CHtmlXMLHttpRequest.responseXML is called");
                }
                var xmlDoc = commonHTML.createXMLDocumentFromString(___responseText, "utf-8", this.___url);
                return xmlDoc;
            }
        }
        public string responseURL
        {
            get
            {
                return this.___url;
            }
        }
        public string statusText
        {
            get
            {
                switch(___status)
                {
                    case 200:
                        return "OK";
                    case 0: // loading 
                        return string.Empty;
                    default:
                        {
                            return "NotFound";
                        }
                }
                return String.Empty;
            }
        }
        /**
         * @return Returns the responseText.
         */
        public string responseText
        {
            get
            {
                return ___getResponseText();
            }
        }

        /**
         * @return Returns the responseXML as a DOM Document.
         */

        public void setResponseType(string ___type)
        {
            this.___responseType = ___type;
        }
        public double timeout
        {
            get { return ___timeout; }
            set { ___timeout = value; }
        }
        internal string ___responseType = string.Empty;






        /**
         * @return Returns the http status text.
         */

        /*
        * @param onreadystatechange The onreadystatechange to set.
         */
        //[org.mozilla.javascript.annotations.JSSetter]



        public bool async
        {
            get { return ___isAsync; }
            set {___isAsync = value; }
        }

        public object onerror
        {
            get
            {
                return this.___onerror_function;
            }set
            {
                this.___onerror_function = value;
            }
        }
        public bool withCredentials
        {
            get { return this.___withCredencials; }
            set { this.___withCredencials = value; }
        }

        internal void ___set_load_functionchange(object _value)
        {
            try
            {
                this.___functionName = "load";
                this.___load_functionobject = _value;

            }
            catch (Exception ex)
            {
                if (commonLog.LoggingEnabled &&commonLog.LogLevel >= 10)
                {
                   commonLog.LogEntry("ERROR onreadystatechange : " + ex.Message);
                }
            }

        }


        internal string ___getResponseText()
        {
            // Always refresh from stream if available
            if (___responseStream != null)
            {
                ___updateResponseTextFromStream();
            }
            return ___responseText;
        }
        private void ___updateResponseTextFromStream()
        {
            if (___responseStream == null)
            {
                ___responseText = string.Empty;
                return;
            }
            try
            {
                if (___responseStream.CanSeek)
                {
                    try { ___responseStream.Position = 0; } catch { }
                }
                using var ms = new MemoryStream();
                ___responseStream.CopyTo(ms);
                var rawBytes = ms.ToArray();
                int bomSkip;
                var enc = ___detectEncoding(rawBytes, ___Response_Content_Type, out bomSkip);
                ___ResponseTextCachedEncodingName = enc.WebName;
                ___responseText = (rawBytes.Length > bomSkip)
                    ? enc.GetString(rawBytes, bomSkip, rawBytes.Length - bomSkip)
                    : string.Empty;
            }
            catch (Exception ex)
            {
                if (commonLog.LoggingEnabled && commonLog.LogLevel >= 5)
                {
                    commonLog.LogEntry("___updateResponseTextFromStream error", ex);
                }
                ___responseText = string.Empty;
            }
        }
        private static string ___getCharsetFromContentType(string contentType)
        {
            if (string.IsNullOrEmpty(contentType)) return null;
            var idx = contentType.IndexOf("charset", StringComparison.OrdinalIgnoreCase);
            if (idx < 0) return null;
            var part = contentType.Substring(idx);
            var eq = part.IndexOf('=');
            if (eq < 0) return null;
            var val = part.Substring(eq + 1).Trim().Trim('\'','"');
            var semi = val.IndexOf(';');
            if (semi >= 0) val = val.Substring(0, semi);
            return val.Trim();
        }
        private static Encoding ___detectEncoding(byte[] bytes, string contentType, out int bomSkip)
        {
            bomSkip = 0;
            if (bytes != null && bytes.Length >= 3 && bytes[0] == 0xEF && bytes[1] == 0xBB && bytes[2] == 0xBF)
            {
                bomSkip = 3; return Encoding.UTF8;
            }
            if (bytes != null && bytes.Length >= 2)
            {
                if (bytes[0] == 0xFE && bytes[1] == 0xFF) { bomSkip = 2; return Encoding.BigEndianUnicode; }
                if (bytes[0] == 0xFF && bytes[1] == 0xFE) { bomSkip = 2; return Encoding.Unicode; }
            }
            var charset = ___getCharsetFromContentType(contentType);
            if (!string.IsNullOrEmpty(charset))
            {
                try { return Encoding.GetEncoding(charset); } catch { }
            }
            return Encoding.UTF8;
        }

        internal void ___set_onreadystatechange(object _val)
        {
            if (commonLog.LoggingEnabled &&commonLog.LogLevel >= 10)
            {
               commonLog.LogEntry("setting {0}.onreadystatechange = {1} ", this, _val);
            }
            try
            {
                this.___functionName = "readystatechange";
                this.___readystatechagefunctionObject = _val;

            }
            catch (Exception exFinal)
            {
                if (commonLog.LoggingEnabled &&commonLog.LogLevel >= 10)
                {
                   commonLog.LogEntry("ERROR onreadystatechange : ", exFinal);
                }
            }
        }
        internal void ___set_onloadchange(object _val)
        {
            if (commonLog.LoggingEnabled &&commonLog.LogLevel >= 10)
            {
               commonLog.LogEntry("setting {0}.onload = {1} ", this, _val);
            }
            try
            {
                this.___functionName = "load";
                this.___load_functionobject = _val;
                

                
            }
            catch (Exception exFinal)
            {
                if (commonLog.LoggingEnabled &&commonLog.LogLevel >= 10)
                {
                   commonLog.LogEntry("ERROR setting onload : ", exFinal);
                }
            }

        }


        internal void ___execute_onload_Inner(object sender, EventArgs args)
        {

            object ___function_object = this.___load_functionobject;
            if (___function_object == null)
            {
                ___function_object = this.___loadend_functionobject;
            }
            this.___execute_function_inner("onload", ___function_object);
        }


        private void ___execute_onstatechange_Inner(object sender, EventArgs args)
        {
            object ___function_object = ___readystatechagefunctionObject;

            if (___function_object != null)
            {
                this.___execute_function_inner("onstatechange", ___function_object);
            }

        }
        internal void ___execute_function_inner(string statusName, object ___function_object)
        {

            CHtmlMultiversalWindow ___multiWindow = null;
            IMultiversalScriptProcessor ___processor = null;
            CHtmlScriptResult _scriptElement = null;
    
        }

        private CHtmlMultiversalWindow ___getMultiversalWindow()
        {
            if (this.___MultiversalWindowWeakReference != null)
            {
                return this.___MultiversalWindowWeakReference.Target as CHtmlMultiversalWindow;
            }
            return null;
        }
        public DynamicMetaObject GetMetaObject(Expression parameter)
        {
            return new CHtmlClearScriptDynamicMetaObject<CHtmlXMLHttpRequest>(parameter, this);
        }
        public object GetDynamicMember(string name)
        {
            object objValue = null;
            objValue = this.___getPropertyByName(name);
            if (commonLog.LoggingEnabled && commonLog.LogLevel >= 5)
            {
                commonLog.LogEntry("{0}.GetDynamicMember({1} returns : {2}", this, name, objValue);
            }
            return objValue;
        }

        #region IPropertBox メンバ



        public virtual object ___getPropertyByName(string ___name)
        {
            if (commonLog.LoggingEnabled &&commonLog.LogLevel >= 8)
            {
               commonLog.LogEntry("GetPropertyValue for {0} {1} ", this, ___name);
            }
            switch (___name)
            {
                case "open":
                    {
                        Func<object, object, object, object> open =
                            (method, url, async) =>
                            {
                                this.open(method, url, async);
                                return null!;
                            };

                        return open;
                    }

                case "send":
                    {
                        SendCallback send = sendArgs =>
                        {
                            object?[] actualArgs = sendArgs ?? Array.Empty<object?>();
                            if (actualArgs.Length == 0 || actualArgs[0] == null)
                            {
                                this.send();
                            }
                            else
                            {
                                this.send(actualArgs[0]);
                            }

                            return null;
                        };
                        return send;
                    }

                case "setRequestHeader":
                    {
                        Action<object, object> setRequestHeader =
                            (headerName, value) =>
                            {
                                string name =
                                    headerName?.ToString() ?? string.Empty;

                                this.setRequestHeader(name, value);
                            };

                        return setRequestHeader;
                    }

                case "abort":
                    {
                        Action abort = this.abort;
                        return abort;
                    }

                case "getAllResponseHeaders":
                    {
                        Func<string> getAllResponseHeaders =
                            this.getAllResponseHeaders;

                        return getAllResponseHeaders;
                    }

                case "getResponseHeader":
                    {
                        Func<object, string> getResponseHeader =
                            nameObject => this.getResponseHeader(nameObject);

                        return getResponseHeader;
                    }

                case "addEventListener":
                    {

                        /*
                        Action<object, object, object?> addEventListener =
                            (eventName, handler, options) =>
                                this.addEventListener(eventName, handler, options);

                        return addEventListener;
                        */
                        /*
                        Action<object, object> addEventListener =
            (eventName, handler) =>
                this.addEventListener(eventName, handler, null);

                        return addEventListener;
                        */
                        Action<object, object> addEventListener = (eventName, handler) =>
                        {
                            System.Diagnostics.Debug.WriteLine($"[XHR] addEventListener called: {eventName}, handler={handler?.GetType().FullName}");
                            try
                            {
                                this.addEventListener(eventName, handler, null);
                            }
                            catch (Exception ex)
                            {
                                System.Diagnostics.Debug.WriteLine($"[XHR] addEventListener threw: {ex}");
                                throw;
                            }
                        };

                        return addEventListener;
                    }
                case "onprogress":
                    return ___progressfunctionobject;
                case "onload":
                    return this.___load_functionobject;
                case "onreadystatechange":
                    return this.___readystatechagefunctionObject;
                case "onerror":
                    return this.onerror;
                case "responseText":
                case "responsetext":
                    return this.responseText;
                case "responseXML":
                case "responseXml":
                case "responsexml":
                    return this.responseXML;
                case "status":
                    return this.___status;
                case "statusText":
                case "statustext":
                    return this.statusText;
                case "readyState":
                case "readystate":
                    return this.readyState;
                case "async":
                    return false;
                case "ontimeout":
                    return this.ontimeout;
                case "response":
                    return null;
                case "withCredentials":
                    return this.___withCredencials;
                case "onloadend":
                    return this.___loadend_functionobject;
                case "length":
                    return 0;
                case "responseType":
                case "responsetype":
                    return this.___responseType;
                default:
                    break;
            }
            object ___propValue;
            if (this.___properties.TryGetValue(___name, out ___propValue))
            {
                return ___propValue;
            }
            if (commonLog.LoggingEnabled &&commonLog.LogLevel >= 8)
            {
               commonLog.LogEntry("getPropertyValue for {0} {1} failed", this, ___name);
            }
            return null;
        }

        public virtual  void ___setPropertyByName(string ___name, object ___val)
        {
            if (commonLog.LoggingEnabled &&commonLog.LogLevel >= 8)
            {
               commonLog.LogEntry("entring setPropertyValue for {0} : {1} = {2} ...", this, ___name, ___val);
            }
            switch (___name)
            {
                case "onload":
                case "onLoad":
                    this.___load_functionobject = ___val; 
                    break;
                case "onloadend":
                    this.___loadend_functionobject = ___val;
                    break;
                case "onloadstart":
                    this.___loadstart_functionobject = ___val;
                    break;
                case "onprogress":
                     ___progressfunctionobject = ___val;
                    break;
                case "onreadystatechange":
                    this.___readystatechagefunctionObject = ___val;
                    break;
                case "timeout":

                    break;
                case "responsetype":
                case "responseType":
                    this.___responseType = commonHTML.GetStringValue(___val);
                    break;
                case "abort":
                case "onabort":
                    this.onabort = ___val;
                    break;
                case "onerror":
                    this.onerror = ___val;
                    break;
                case "ontimeout":
                    this.ontimeout  = ___val;
                    break;
                case "async":
                case "Async":
                    this.async = commonData.convertObjectToBoolean(___val);
                    break;
                case "withCredentials":
                    this.___withCredencials = commonData.convertObjectToBoolean(___val);
                    break;
                default:
                    if (commonLog.LoggingEnabled &&commonLog.LogLevel >= 8)
                    {
                       commonLog.LogEntry("SetPropertyValue for {0} {1}  {2} = {3} failed", this.GetType(), this, ___name, ___val);
                    }
                    this.___properties[___name] = ___val;
                    break;
            }
        }
        public virtual  void ___setPropertyByIndex(int ___index, object val)
        {
            if (commonLog.LoggingEnabled &&commonLog.LogLevel >= 8)
            {
               commonLog.LogEntry("SetPropertyValueIndex for {0} {1}  {2} = {3} failed", this.GetType(), this, ___index, val);
            }
        }
        public virtual object ___getPropertyByIndex(int ___index)
        {
            if (commonLog.LoggingEnabled &&commonLog.LogLevel >= 8)
            {
               commonLog.LogEntry("GetPropertyValueInex for {0} {1} {2} failed", this.GetType(), this, ___index);
            }
            return null;
        }

        public virtual  bool ___hasPropertyByName(string ___name)
        {

            return false;
        }
        public virtual bool ___hasPropertyByIndex(int ___index)
        {
            return true;
        }
        public virtual object ___common_object_clone()
        {
            if (commonLog.LoggingEnabled &&commonLog.LogLevel >= 10)
            {
               commonLog.LogEntry("x__Clone {0} {1} called", this.GetType(), this);
            }
            return this;
        }
        public virtual  void ___deleteByIndex(int ___index)
        {
            if (commonLog.LoggingEnabled &&commonLog.LogLevel >= 10)
            {
               commonLog.LogEntry("___deleteByIndex {0} {1} called : {2}", this.GetType(), this, ___index);
            }
        }
        public virtual  void ___deleteByName(string ___name)
        {
            if (commonLog.LoggingEnabled &&commonLog.LogLevel >= 10)
            {
               commonLog.LogEntry("___deleteByName {0} {1} called : {2}", this.GetType(), this, ___name);
            }

        }
        public virtual  object[] ___getByIds()
        {
            if (commonLog.LoggingEnabled &&commonLog.LogLevel >= 10)
            {
               commonLog.LogEntry("___getByIds() {0} {1} called", this.GetType(), this);
            }
            return null;

        }
        public virtual  string ___getClassName()
        {
            return "XMLHttpRequest";
        }
        public virtual  object ___getDefaultValue()
        {
            if (commonLog.LoggingEnabled &&commonLog.LogLevel >= 10)
            {
               commonLog.LogEntry("___getDefaultValue {0} {1} called", this.GetType(), this);
            }
            return null;
        }
        public virtual object ___getParentScope()
        {
            if (commonLog.LoggingEnabled &&commonLog.LogLevel >= 10)
            {
               commonLog.LogEntry("___getParentScope {0} {1} called", this.GetType(), this);
            }
            return null;
        }
        public virtual  void ___setParentScope(object ___object)
        {
            if (commonLog.LoggingEnabled &&commonLog.LogLevel >= 10)
            {
               commonLog.LogEntry("___setParentScope {0} {1} called : {2}", this.GetType(), this, ___object);
            }
        }
        public virtual  object ___getProtoType()
        {
            if (commonLog.LoggingEnabled &&commonLog.LogLevel >= 10)
            {
               commonLog.LogEntry("___getProtoType {0} {1} called", this.GetType(), this);
            }
            return null;
        }
        public virtual bool ___hasInstance(object ___object)
        {
            if (commonLog.LoggingEnabled &&commonLog.LogLevel >= 10)
            {
               commonLog.LogEntry("___hasInstance {0} {1} called : {2}", this.GetType(), this, ___object);
            }
            return false;
        }
        public virtual bool ___instanceEquals(object ___object)
        {
            if (commonLog.LoggingEnabled &&commonLog.LogLevel >= 10)
            {
               commonLog.LogEntry("___instanceEquals {0} {1} called : {2}", this.GetType(), this, ___object);
            }
            return object.ReferenceEquals(this, ___object);
        }
        public virtual void ___setProtoType(object ___object)
        {
            if (commonLog.LoggingEnabled &&commonLog.LogLevel >= 10)
            {
               commonLog.LogEntry("___setProtoType {0} {1} called : {2}", this.GetType(), this, ___object);
            }
        }
        public new IMutilversalObjectType multiversalClassType
        {
            get
            {
                return IMutilversalObjectType.XMLHttpRequest;
            }
        }

#endregion
        public bool isPrototypeOf(object ___protoObject)
        {
            if (commonLog.LoggingEnabled &&commonLog.LogLevel >= 8)
            {
               commonLog.LogEntry("calling {0}.isPrototpyeOf('{1}') ", this, ___protoObject);
            }

            return true;
        }
        #region IDyamicMetaObjectProvider support to get and set properties

        public void SetDynamicMember(string name, object value)
        {
            if(CHtmlXMLHttpRequestProperties.ContainsKey(name))
            {
                this.___setPropertyByName(name, value);
                return;
            }
            if (commonLog.LoggingEnabled && commonLog.LogLevel >= 5)
            {
                commonLog.LogEntry("{0}.SettDynamicMember({1} is called value: {2}", this, name, value);
            }
            this.___properties[name] = value;
        }
        public IEnumerable<string> GetDynamicMemberNames()
        {
            List<string> members = new List<string>();
            members.AddRange(CHtmlXMLHttpRequestProperties.Keys);
            members.AddRange(CHtmlXMLHttpRequestMethods.Keys);

            if (this.___properties.Count > 0)
            {
                members.AddRange(this.___properties.Keys);
            }
            return members;
        }
        #endregion

        // internal helpers for network fetch
        private Stream GetContentSync(string url, object[]? sendDataArgs)
        {
            if (___httpClient == null)
            {
                ___httpClient = new HttpClient(new HttpClientHandler
                {
                    AutomaticDecompression = DecompressionMethods.All
                });
            }

            using var request = new HttpRequestMessage(
                new HttpMethod(string.IsNullOrWhiteSpace(___method)
                    ? "GET"
                    : ___method),
                url);

            object? body =
                sendDataArgs != null && sendDataArgs.Length > 0
                    ? sendDataArgs[0]
                    : null;

            if (body != null &&
                !string.Equals(___method, "GET", StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(___method, "HEAD", StringComparison.OrdinalIgnoreCase))
            {
                request.Content = new StringContent(
                    commonHTML.GetStringValue(body),
                    Encoding.UTF8,
                    "text/plain");
            }

            foreach (var header in ___requestHeaders)
            {
                if (!request.Headers.TryAddWithoutValidation(
                        header.Key,
                        header.Value))
                {
                    request.Content?.Headers.TryAddWithoutValidation(
                        header.Key,
                        header.Value);
                }
            }

            HttpResponseMessage response;

            try
            {
                response = ___httpClient
                    .SendAsync(request)
                    .GetAwaiter()
                    .GetResult();
            }
            catch (Exception ex)
            {
                if (commonLog.LoggingEnabled)
                {
                    commonLog.LogEntry(
                        "XMLHttpRequest synchronous request failed: {0}",
                        ex);
                }

                return null;
            }

            if (response == null)
                return null;

            ___status = (double)response.StatusCode;
            ___responseHeaders.Clear();

            foreach (var header in response.Headers)
            {
                ___responseHeaders[header.Key] =
                    string.Join(", ", header.Value);
            }

            foreach (var header in response.Content.Headers)
            {
                ___responseHeaders[header.Key] =
                    string.Join(", ", header.Value);
            }

            ___Response_Content_Type =
                response.Content.Headers.ContentType?.ToString() ?? string.Empty;

            ___readyState = 2;

            if (___readystatechagefunctionObject != null)
            {
                ___execFunctionObject("readystatechange");
            }

            try
            {
                return response.Content
                    .ReadAsStreamAsync()
                    .GetAwaiter()
                    .GetResult();
            }
            catch (Exception ex)
            {
                if (commonLog.LoggingEnabled)
                {
                    commonLog.LogEntry(
                        "XMLHttpRequest response stream read failed: {0}",
                        ex);
                }

                return null;
            }
        }
        private async Task<Stream> GetContentAsync(string url, object[]? sendDataArgs)
        {
            if (___httpClient == null)
            {
                ___httpClient = new HttpClient(new HttpClientHandler
                {
                    AutomaticDecompression = DecompressionMethods.All
                });
            }

            using var request = new HttpRequestMessage(
                new HttpMethod(string.IsNullOrWhiteSpace(___method) ? "GET" : ___method),
                url);

            object? body = sendDataArgs != null && sendDataArgs.Length > 0
                ? sendDataArgs[0]
                : null;

            if (body != null &&
                !string.Equals(___method, "GET", StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(___method, "HEAD", StringComparison.OrdinalIgnoreCase))
            {
                request.Content = new StringContent(
                    commonHTML.GetStringValue(body),
                    Encoding.UTF8,
                    "text/plain");
            }

            foreach (var header in ___requestHeaders)
            {
                if (!request.Headers.TryAddWithoutValidation(header.Key, header.Value))
                {
                    request.Content?.Headers.TryAddWithoutValidation(
                        header.Key,
                        header.Value);
                }
            }

            HttpResponseMessage response = await ___httpClient.SendAsync(request);

            ___status = (double)response.StatusCode;
            ___responseHeaders.Clear();

            foreach (var header in response.Headers)
                ___responseHeaders[header.Key] = string.Join(", ", header.Value);

            foreach (var header in response.Content.Headers)
                ___responseHeaders[header.Key] = string.Join(", ", header.Value);

            ___Response_Content_Type =
                response.Content.Headers.ContentType?.ToString() ?? string.Empty;

            ___readyState = 2;

            if (___readystatechagefunctionObject != null)
                ___execFunctionObject("readystatechange");

            return await response.Content.ReadAsStreamAsync();
        }
    }

}
