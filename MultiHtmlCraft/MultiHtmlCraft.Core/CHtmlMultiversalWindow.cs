using Microsoft.ClearScript;
using MultiHtmlCraft.Interfaces;
using NiLExpression = NiL.JS.Expressions.Expression;
using LinqExpression = System.Linq.Expressions.Expression;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Dynamic;
using System.Linq.Expressions;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Reflection.Metadata.Ecma335;
using System.Text.Json;

using NiL.JS.BaseLibrary;
using NLog;
using Avalonia.Controls;
using System.Drawing.Imaging;
using System.Net.Sockets;
using Microsoft.ClearScript.JavaScript;
using ClearScriptProcessor;
using Microsoft.ClearScript.V8;









#if WINDOWS
using System.Windows.Forms;
#endif
using System.Xml.Linq;



namespace MultiHtmlCraft.Core
{

    public  class CHtmlMultiversalWindow :  Interfaces.IMultiversalWindow, IDisposable
    {
        internal static readonly Dictionary<string, int> CHtmlMultiversalWindowProperties = InitializeCHtmlMultiversalWindowProperties();
        internal static readonly Dictionary<string, int> CHtmlMultiversalWindowMethods = InitializeCHtmlMultiversalWindowMethods();

        internal static readonly Dictionary<string, int> CHtmlMultiversalWindow___createObjectCallableObjectClassNames = InitializeCHtmlMultiversalWindow___createObjectCallableObjectClassNames();

        private static Dictionary<string, int> InitializeCHtmlMultiversalWindowProperties()
        {
            try
            {
                Dictionary<string, int> chtmlMultiversalWindowProperties = new Dictionary<string, int>
        {
            { "availHeight", 0 },
            { "availWidth", 1 },
            { "bufferDepth", 2 },
            { "colorDepth", 3 },
            { "deviceXDPI", 4 },
            { "deviceYDPI", 5 },
            { "systemYDPI", 6 },
            { "systemXDPI", 7 },
            { "fontSmoothingEnabled", 8 },
            { "height", 9 },
            { "logicalXDPI", 10 },
            { "logicalYDPI", 11 },
            { "updateInterval", 12 },
            { "width", 13 },
            { "pixelDepth", 14 },
            { "orientation", 15 },
            { "mozOrientation", 16 },
            { "msOrientation", 17 },
            { "webkitOrientation", 18 },
            { "innerWidth", 19},
            { "innerHeight", 20},
            { "outerWidth", 21},
            { "outerHeight", 22},
            { "performance", 23},
            { "screenX", 24},
            { "screenY", 25},
            { "scrollX", 26},
            { "scrollY", 27},
            { "pageXOffset", 28},
            { "pageYOffset", 29},
            { "scrollLeft", 30},
            { "scrollTop", 31},
            { "devicePixelRatio", 32},
            {"localStorage", 33 },
            {"sessionStorage", 34 },
            {"indexedDB", 35 },
            {"crypto", 36 },
            {"speechSynthesis", 37 },
            {"navigator", 38 },
            {"location", 39 },
            {"history", 40 },
            {"console", 41 },
            {"external", 42 },
            {"event", 43 },
            


        };
                return chtmlMultiversalWindowProperties;
            } catch (Exception ex)
            {
                if (commonLog.LoggingEnabled && commonLog.LogLevel >= 10)
                {
                    commonLog.LogEntry("InitializeCHtmlMultiversalWindowProperties() Exception. " + ex.Message);
                }
            }
            return new Dictionary<string, int>();
        }
        private static Dictionary<string, int> InitializeCHtmlMultiversalWindowMethods()
        {
   
            try
            {
                var methods = new Dictionary<string, int>
            {
                { "alert", 0 },
                { "confirm", 1 },
                { "prompt", 2 },
                { "open", 3 },
                { "close", 4 },
                { "print", 5 },
                { "focus", 6 },
                { "blur", 7 },
                { "scrollTo", 8 },
                { "scrollBy", 9 },
                { "resizeTo", 10 },
                { "resizeBy", 11 },
                { "moveTo", 12 },
                { "moveBy", 13 },
                { "postMessage", 14 },
                { "requestAnimationFrame", 15 },
                { "cancelAnimationFrame", 16 },
                { "setTimeout", 17 },
                { "clearTimeout", 18 },
                { "setInterval", 19 },
                { "clearInterval", 20 },
                { "getComputedStyle", 21 },
                { "matchMedia", 22 },
                { "getSelection", 23 },
                { "webkitRequestFileSystem", 26 },
                { "webkitResolveLocalFileSystemURL", 27 },
                { "webkitStorageInfo", 28 },
                { "webkitRequestAnimationFrame", 29 },
                { "webkitCancelAnimationFrame", 30 }




            };
                return methods; 
            }
            catch (Exception ex)
            {
                if (commonLog.LoggingEnabled && commonLog.LogLevel >= 10)
                {
                    commonLog.LogEntry("InitializeCHtmlMultiversalWindowMethods() Exception. " + ex.Message);
                }
            }
            return new Dictionary<string, int>();
        }
        internal static Dictionary<string, int> InitializeCHtmlMultiversalWindow___createObjectCallableObjectClassNames()
        {
            var list = new Dictionary<string, int>();
            list["Image"] = 0;
            list["Video"] = 1;
            list["Audio"] = 2;
            list["XMLHttpRequest"] = 3;
            list["DOMParser"] = 4;
            list["MessageChannel"] = 5;
            list["MessagePort"] = 5;
            list["MessageEvent"] = 5;
            list["Message"] = 6;
            list["Blob"] = 7;
            list["FileReader"] = 8;
            list["MutationObserver"] = 9;
            list["Canvas"] = 10;
            list["Option"] = 11;
            list["File"] = 12;
            list["TextDecoder"] = 13;
            list["TextEncoder"] = 14;
            list["URL"] = 15;
            list["FormData"] = 16;
            list["CustomEvent"] = 17;
            list["Event"] = 18;
            list["MouseEvent"] = 19;
            list["KeyboardEvent"] = 20;
            list["TouchEvent"] = 20;
            list["Worker"] = 21;
            list["SharedWorker"] = 22;
            list["SpeechSynthesisUtterance"] = 23;
            list["SpeechRecognition"] = 24;
            return list;

        }

        private static HttpClient? ___httpClient = null;
        public delegate void UrlEventHandler(object sender, string _url);
        public event UrlEventHandler UrlChanged;
        internal bool ___isWindowNavigating = false;
        internal CHtmlMultiversalScriptsHost ___multiversalScriptsHost = null;
        private bool ___IsDispoing = false;
        /// <summary>
        /// Window Level is used to determine the order of window navigation such as IFrame, Window, Popup, etc.
        /// </summary>
        public int ___WindowLevel = 1;
        internal string ___id = null; // keep this field as null as defult value.
        internal string ___name = null; // keep this field as null as defult value.
        private static int MAX_WINDOW_LEVEL_PERFORM_NAVIGATE = 5;
        internal int ___NavigateMethodCallCount;
        private bool ___Disposing = false;
        public string ___URL_WIP = null;
        public string ___URL_Request_Current = null;
        private System.WeakReference ___renderingTargetManagedControlWeakReference = null;

        enum IMultiversalScriptScopeDisposeResult
        {
            Success = 0,
            Timeout = 1,
            Failed = 2,
        }

        private IMultiversalScriptScriptEngineType ___multiversalScriptScriptEngineTypeInternal = IMultiversalScriptScriptEngineType.Unknown;
        public IMultiversalScriptScriptEngineType ___muultiversalScriptScriptEngineType
        {
            get { 
                return ___multiversalScriptScriptEngineTypeInternal;
            }
            set {
                ___multiversalScriptScriptEngineTypeInternal = value;
            }
        }

        private IMultiversalWindowType ___multiversalWindowType = IMultiversalWindowType.NormalWindow;
        private static System.Collections.Generic.SortedList<System.RuntimeTypeHandle, object> ___MultivarsalScopeTypes = new SortedList<System.RuntimeTypeHandle, object>(new RuntimeTypeHandleComparer());
        private System.WeakReference ___TopMultiversalWindowWeakReference = null;
        public  System.WeakReference ___parentMultiversalWindowWeakReference = null;
        public System.WeakReference ___parentDocumentWeakReference = null;
        public System.WeakReference ___ownerElementWeakReference = null;
        public CHtmlWindowURL ___WindowURLObjectInstance = null;
        internal System.DateTime ___windowAnimationStartTime = DateTime.Now;
        public delegate IMultiversalScriptScope delegateCreateMultiversalScope(Interfaces.IMultiversalWindow multi);
        private System.Collections.Generic.Dictionary<string, DateTime> ___multiversalRedirectURLList = new Dictionary<string, DateTime>();
        /// <summary>
        /// If there is no timer interval event but control needs to create
        /// how long timer can be wait.
        /// it is beyond this limit.
        /// Timer should be disposed
        /// </summary>
        private static int[] ___MultiversalTimerControlIntervalArray = new int[] { 100, 250, 500, 3000, 5000, 10000, 15000 };
        //private int ___TimerControlCreatingPendingCount = 0;
        /// <summary>
        /// Store properties for this window.
        /// </summary>
        internal Dictionary<string, object> ___properties = new Dictionary<string, object>();

        internal System.WeakReference ___HiddenPanelControlReference = null;
        /// <summary>
        /// Stores Script Scope
        /// </summary>
        internal System.Collections.Generic.Dictionary<string, IMultiversalScriptScope> ___MultiversalScopeList;

        private object ___WindowPropertiesLockingObject = new object();
        internal System.Collections.Generic.SortedList<string, object> ___WindowsPropertiesList = new System.Collections.Generic.SortedList<string, object>(StringComparer.Ordinal);

        private object ___PrototypeSampleObject = new object();
        internal CHtmlLocationBase ___locationBase = null;
        public delegate void MultiversalWindowNavigateDelegate2(string ___url, string ___referer);
        public delegate void MultiversalWindowNavigateDelegate5(string ___url, string ___referer, string ___method, string ___data, bool ___asRedirect);
        /// <summary>
        /// Document to be parsed
        /// </summary>
        public CHtmlDocument ___document = null;

        internal string ___windowName = null;

        internal System.Collections.Generic.Dictionary<string, System.WeakReference> ___MultiversalCallingNameList = null;

        internal IMultiversalScriptScope ___MultiversalScriptScopeDefaultLanguage = null;
        /// <summary>
        /// Counter keep traks how many redirected 
        /// </summary>
        public int ___RedirectCount = 0;

        private static int HTTP_REDIRECT_LIMIT = 15;

        private readonly object ___ChildWindowControlCreationPendingList_LockingObject = new object();
        internal System.Threading.Timer ___multiHtmlCraftWindowTimer = null;
        private object ___multiHtmlCraftWindowTimerLockingObject = new object();

        private double ___innerWidth = 0;
        private double ___innerHeight = 0;

        private double ___outerWidth = 0;

        private double ___outerHeight = 0;

        private double ___pageXOffset = 0;

        private double ___pageYOffset = 0;

        private double ___scrollLeft = 0;
        private double ___scrollTop = 0;
        private double ___screenX = 0;

        private double ___screenY = 0;

        private double ___scrollX = 0;
        private double ___scrollY = 0;

        private double ___devicePixelRatio = 0;







        #region WindowObjects
        internal CHtmlConsole ___console = null;
        internal CHtmlWindowExternal ___external = null;
        internal CHtmlNavigator ___navigator = null;
        internal CHtmlHistoryList ___history = null;
        public CHtmlWindowEvent ___event = null;
        internal CHtmlPerformance ___performance = null;

        internal CHtmlScreen ___screen = null;

        internal CHtmlWebSpeechSynthehesis ___speechSynthehesis = null;

        public delegate void controlVoidDelegete();

        internal CHtmlCrypto ___crypto = null;

        internal CHtmlMultiversalRootNode ___WindowPrototypeRootNode = ___createMultiversalWindowStandardProtypeNode();
        private string ___WindowStatusString = null;
        private bool ___IsWindowClosed = false;
        public static int ___MultiversalLockTimeout = 500;
        internal static System.Collections.Generic.SortedList<System.RuntimeTypeHandle, string> ____FunctionTypeHandleList = new SortedList<System.RuntimeTypeHandle, string>(new RuntimeTypeHandleComparer());
        internal System.Collections.ArrayList ___dynamicallyCreateObjectList = null;

        internal static bool ___isActiveXObjectSupportedGlobal = false;
        internal bool ___isActiveXObjectSupportedThisWindow = false;
        internal ICHtmlMultiversalControlInterface? ___multiversalControl = null;
        private class RuntimeTypeHandleComparer : System.Collections.Generic.IComparer<System.RuntimeTypeHandle>
        {
            public int Compare(System.RuntimeTypeHandle typeX, System.RuntimeTypeHandle typeY)
            {
                return (int)(typeX.Value.ToInt64() - typeY.Value.ToInt64());
            }
        }
        #endregion
        public CHtmlMultiversalWindow()
            : this(null, true, IMultiversalWindowType.NormalWindow)
        {
        }
        public bool hasHttpClient
        {
            get { if (___httpClient != null) return true;else return false; }
        }
        public static void setHttpClient(HttpClient client)
        {
            ___httpClient = client;
        }
        public static HttpClient getHttpClient()
        {
            return ___httpClient;
        }
       public void setMultiversalControl(Interfaces.ICHtmlMultiversalControlInterface multiversalControl)
        {
            this.___multiversalControl = multiversalControl;
        }


        public CHtmlMultiversalWindow(CHtmlMultiversalWindow parentMultiversalWindow, bool IsInitializeStandardObjects, IMultiversalWindowType ___windowType, params string[] args)
        {
            this.___multiversalWindowType = ___windowType;
            this.___multiversalScriptsHost = new CHtmlMultiversalScriptsHost();
            this.___locationBase = new CHtmlLocationBase();
            this.___locationBase.ownerElement = this;
            this.___console = new CHtmlConsole();
            if (parentMultiversalWindow != null)
            {
                this.___parentMultiversalWindowWeakReference = new WeakReference(parentMultiversalWindow, false);
                //parentMultiversalWindow.childMultiversalWindows[this.GetHashCode()] = new WeakReference(this, false);

            }
            switch(___windowType)
            {
                case IMultiversalWindowType.NormalWindow:
                    this.___event = new CHtmlWindowEvent();
                    break;

                case IMultiversalWindowType.WorkerWindow: // Web Worker Window
                case IMultiversalWindowType.SharedWorkerWindow: // Shared Worker Window

                    break;
            }

            CHtmlMultiversalWindow topWidnow = this.___getTopMultiversalWindow();
            if (topWidnow != null)
            {
                this.___TopMultiversalWindowWeakReference = new WeakReference(topWidnow, false);
            }
            this.___MultiversalScopeList = new Dictionary<string, IMultiversalScriptScope>(StringComparer.Ordinal);
        }
        public object document
        {
            get
            {

                try
                {
                    // Ensure the window properties list exposes the CLR document instance so
                    // script engines binding to window.document receive the host object
                    if (this.___WindowsPropertiesList != null && this.___document != null)
                    {
                        if (!this.___WindowsPropertiesList.ContainsKey("document"))
                        {
                            this.___WindowsPropertiesList["document"] = this.___document;
                        }
                    }
                }
                catch { }

                return ___document;
            }
        }

        internal int ___currentMinTimerInterval = 0;
        internal int ___currentMaxTimerInterval = 0;
        internal void ___resetWindowTimerInterval(int __StartupMilliseconds, int ___interval)
        {
            if (this.___multiHtmlCraftWindowTimer != null)
            {

                try
                {
                    if (___interval < 25)
                    {
                        ___interval = 25;
                    }
                    this.___multiHtmlCraftWindowTimer.Change(__StartupMilliseconds, ___interval);
                    if (commonLog.LoggingEnabled && commonLog.LogLevel >= 30)
                    {
                        commonLog.LogEntry("Reset DocumentTimerInterval({0}, {1})", __StartupMilliseconds, ___interval);
                    }
                }
                catch (Exception ex)
                {
                    if (commonLog.LoggingEnabled && commonLog.LogLevel >= 7)
                    {
                        commonLog.LogEntry("ChangeDocumentTimerInterval Error : {0}. but it is ok.", ex.Message);
                    }

                }

            }
        }
        internal void startMultiHtmlCraftWindowTimer(int _minInterval, int _maxInterval)
        {
            ___currentMaxTimerInterval = _maxInterval;
            ___currentMinTimerInterval = _minInterval;
            if (this.___multiHtmlCraftWindowTimer == null)
            {
                try
                {

                    if (System.Threading.Monitor.TryEnter(this.___multiHtmlCraftWindowTimerLockingObject) == true)
                    {


                            System.Threading.TimerCallback tb = new System.Threading.TimerCallback(this.CHtmlMultiversaWindowlTimer_Elapsed);
                            this.___multiHtmlCraftWindowTimer = new System.Threading.Timer(tb);
                            this.___multiHtmlCraftWindowTimer.Change(_maxInterval, _minInterval);
                    }
                }
                catch (Exception ex)
                {
                    if (commonLog.LoggingEnabled && commonLog.LogLevel >= 10)
                    {
                        commonLog.LogEntry("startMultiHtmlCraftWindowTimer() Exception. " + ex.Message);
                    }
                }
                finally
                {
                    System.Threading.Monitor.Exit(this.___multiHtmlCraftWindowTimerLockingObject);
                }

            }
        }



        public CHtmlMultiversalWindow(CHtmlMultiversalWindow parentMultiversalWindow, bool IsInitializeStandardObjects)
            : this(parentMultiversalWindow, IsInitializeStandardObjects, IMultiversalWindowType.NormalWindow)
        {
        }
        public CHtmlMultiversalWindow(Interfaces.IMultiversalWindow parentMultiversalWindow, bool IsInitializeStandardObjects, IMultiversalWindowType ___windowType)
        {
            switch (___windowType)
            {

                case IMultiversalWindowType.NormalWindow:
                    ___multiversalScriptsHost = new CHtmlMultiversalScriptsHost();
                    ___multiHtmlCraftWindowTimer = null;
                    break;
                default:
                    break;
            }

            this.___locationBase = new CHtmlLocationBase();
            this.___locationBase.ownerElement = this;
            this.___multiversalWindowType = ___windowType;
            if (parentMultiversalWindow != null)
            {
                this.___parentMultiversalWindowWeakReference = new WeakReference(parentMultiversalWindow, false);

                parentMultiversalWindow.___setChildMultiversalWindow(this);

            }
            CHtmlMultiversalWindow topWidnow = this.___getTopMultiversalWindow();
            if (topWidnow != null)
            {
                this.___TopMultiversalWindowWeakReference = new WeakReference(topWidnow, false);
            }
            this.___MultiversalScopeList = new Dictionary<string, IMultiversalScriptScope>(StringComparer.Ordinal);


            this.___MultiversalCallingNameList = new Dictionary<string, System.WeakReference>(StringComparer.OrdinalIgnoreCase);

            this.___history = new CHtmlHistoryList();
            this.___history.___ownerRendererWeakReference = new WeakReference(this, false);

            if (this.___crypto == null)
            {
                this.___crypto = new CHtmlCrypto();
            }
            if (this.___console == null)
            {
                this.___console = new CHtmlConsole();
            }
            if (this.___external == null)
            {
                this.___external = new CHtmlWindowExternal();
            }
            if (this.___navigator == null)
            {
                this.___navigator = new CHtmlNavigator();
            }
            if(this.___screen == null)
            {
                this.___screen = new CHtmlScreen();
            }

            this.___WindowURLObjectInstance = new CHtmlWindowURL();
            if (this.___event == null)
            {
                this.___event = new CHtmlWindowEvent();
                this.___event.___isMultiversalMode = true;
                this.___event.___ownerMultiversalWindowWeakReference = new WeakReference(this, false);
                this.___event.___eventSourceType = CHtmlWindowEvent.CHtmlWindowEventEventType.staticwindow;
                this.___event.___prototypeWeakReference = this.___WindowPrototypeRootNode.___EventPrototypeWeakReference;
            }

            if (this.___speechSynthehesis == null)
            {
                this.___speechSynthehesis = new CHtmlWebSpeechSynthehesis();
            }
            if (this.___performance == null)
            {
                this.___performance = new CHtmlPerformance();
            }
            else
            {
                if (this.___performance != null)
                {
                    if (this.___performance.timing != null)
                    {
                        // clear performance timing data now.
                        this.___performance.timing.___clearCounterData();
                    }
                }
            }


        }
        ~CHtmlMultiversalWindow()
        {
            this.___IsDispoing = true;
            this.___CleanUp();
        }
        public int ___getScriptProcessorCount()
        {
            if (this.___MultiversalScopeList != null)
            {
                return this.___MultiversalScopeList.Count;
            }
            return 0;
        }
        public override string ToString()
        {
            if (this.___windowName == null || this.___windowName.Length == 0)
            {
                return "CHtmlMultiversalWindow(" + this.___WindowLevel.ToString() + ")";
            }
            else
            {
                return "CHtmlMultiversalWindow(" + this.___WindowLevel.ToString() + "    \'" + this.___windowName + "\')";
            }
        }
        private void ___CleanUp()
        {
            try
            {
                if (this.___isWindowNavigating == false)
                {
                    this.___isWindowNavigating = true;
                }
                this.___setChildMultiversalWindowNavigatingStatus();
                if (this.___document != null)
                {
                    this.___document.Dispose();
                }


            }
            catch (Exception ex)
            {
                if (commonLog.LoggingEnabled && commonLog.LogLevel >= 10)
                {
                    commonLog.LogEntry("CleanUp Timer Error. but cont...", ex.Message);
                }
            }
        }

        public object console
        {
            get
            {
                if (this.___console == null)
                {
                    this.___console = new CHtmlConsole();
                }
                return this.___console;
            }
        }
        public object navigator
        {
            get
            {
                if (this.___navigator == null)
                {
                    this.___navigator = new CHtmlNavigator();
                }
                return this.___navigator;
            }
        }
        public object location
        {
            get
            {
  
                return this.___locationBase;
            }
        }
        public object performance
        {
            get
            {
                if (this.___performance == null)
                {
                    this.___performance = new CHtmlPerformance();
                }
                return this.___performance;
            }
        }
        public object screen
        {
            get
            {
                if (this.___screen == null)
                {
                    this.___screen = new CHtmlScreen();
                }
                return this.___screen;
            }
        }

        public object history
        {
            get
            {
                if (this.___history == null)
                {
                    this.___history = new CHtmlHistoryList();
                }
                return this.___history;
            }
        }





        public static void registerFunctionObjectType(Type ___scriptableType, string ___callingName)
        {
            ____FunctionTypeHandleList[___scriptableType.TypeHandle] = ___callingName;
        }
        internal void ___clearWindowEvent()
        {
            if (this.___event != null)
            {
                this.___event.___resetToDefaults();
            }
        }
        public void ___copyWindowEventValuesFromWindowEvent(CHtmlWindowEvent ___newEvent)
        {
            if (this.___event == null)
            {
                return;
            }else 
            {
                this.___event.___resetToDefaults();

            }
            this.___event.___copyWindowEventValuesFromWindowEvent(___newEvent);
        }
        /*
         internal void ___addChildMultiversalWindowToCreateControl(CHtmlMultiversalWindow ___childMultiversalWindow)
         {
             if (this.___ChildWindowControlCreationPendingList == null)
             {
                 this.___ChildWindowControlCreationPendingList = new List<WeakReference>();
             }
             if (System.Threading.Monitor.TryEnter(___ChildWindowControlCreationPendingList, 5000))
             {
                 this.___ChildWindowControlCreationPendingList.Add(new WeakReference(___childMultiversalWindow));
                 System.Threading.Monitor.Exit(___ChildWindowControlCreationPendingList);
             }
             if (this.___multiHtmlCraftWindowTimer == null)
             {
                 System.Windows.Forms.MethodInvoker invoker = new System.Windows.Forms.MethodInvoker(this.___startCreationChildControlBaseduponPendingList);
                 invoker.Invoke();
             }
         }

         internal void ___startCreationChildControlBaseduponPendingList()
         {

             if (this.___multiHtmlCraftWindowTimer == null)
             {
                 if (System.Threading.Monitor.TryEnter(this.___multiHtmlCraftWindowTimerLockingObject, 1000) == true)
                 {
                     try
                     {
                         System.Threading.TimerCallback tb = new System.Threading.TimerCallback(this.___MultiversalTimerParentChildCreation_Tick);

                         this.___multiHtmlCraftWindowTimer = new System.Threading.Timer(tb);
                         this.___multiHtmlCraftWindowTimer.Change(250, 250);
                     }
                     catch (Exception ex)
                     {
                         if (commonLog.LoggingEnabled && commonLog.LogLevel >= 10)
                         {
                             commonLog.LogEntry("___startCreationChildControlBaseduponPendingList() Exception. " + ex.Message);
                         }
                     }
                     finally
                     {
                         System.Threading.Monitor.Exit(this.___multiHtmlCraftWindowTimerLockingObject);
                     }
                 }
             }
         }
         */
        public System.Collections.Generic.Dictionary<int, System.WeakReference> childMultiversalWindows = new Dictionary<int, WeakReference>();
        private static CHtmlMultiversalRootNode ___createMultiversalWindowStandardProtypeNode()
        {
            CHtmlMultiversalRootNode rootPrototypeNode = new CHtmlMultiversalRootNode();
            rootPrototypeNode.___IsPrototype = true;

            CHtmlHistoryList ___historyPrototype = new CHtmlHistoryList();

            ___historyPrototype.___IsPrototype = true;
            //  ___historyPrototype.defineFunctionProperties(CHtmlHistoryList.___HistoryObjectFunctionPropertiesNames, typeof(CHtmlHistoryList), org.mozilla.javascript.ScriptableObject.DONTENUM);
            rootPrototypeNode.___childNodes.Add(___historyPrototype);
            rootPrototypeNode.___HistoryPrototypeWeakReference = new WeakReference(___historyPrototype, false);

            CHtmlXPathResult ___xpathResultPrototype = new CHtmlXPathResult();
            ___xpathResultPrototype.___IsPrototype = true;
            ___xpathResultPrototype.setParentNode(rootPrototypeNode);
            rootPrototypeNode.___XPathResultPrototypeWeakReference = new WeakReference(___xpathResultPrototype, false);
            rootPrototypeNode.___childNodes.Add(___xpathResultPrototype);

            CHtmlAttribute ___attrPrototype = new CHtmlAttribute();
            ___attrPrototype.___multiversalClassType = IMutilversalObjectType.Attr;
            ___attrPrototype.___IsPrototype = true;
            ___attrPrototype.setParentNode(rootPrototypeNode);
            rootPrototypeNode.___AttrProtoTypeWeakReference = new WeakReference(___attrPrototype, false);
            rootPrototypeNode.___childNodes.Add(___attrPrototype);

            CHtmlCanvasContext2D ___C2DPrototype = new CHtmlCanvasContext2D(true);
            ___C2DPrototype.___IsPrototype = true;
            ___C2DPrototype.___multiversalClassType = IMutilversalObjectType.CanvasRenderingContext2D;
            ___C2DPrototype.___CanvasContextModeType = CanvasContextModeType.Canvas2DPrototype;
            ___C2DPrototype.setParentNode(rootPrototypeNode);
            rootPrototypeNode.___childNodes.Add(___C2DPrototype);
            rootPrototypeNode.___CanvasContextPrototypeWeakReference = new WeakReference(___C2DPrototype, false);

            CHtmlCanvasContext2D ___canvasWebGLPrototype = new CHtmlCanvasContext2D(true);
            ___canvasWebGLPrototype.___IsPrototype = true;
            ___canvasWebGLPrototype.___CanvasContextModeType = CanvasContextModeType.WebGLPrototype;
            ___canvasWebGLPrototype.setParentNode(rootPrototypeNode);
            rootPrototypeNode.___childNodes.Add(___canvasWebGLPrototype);
            rootPrototypeNode.___CanvasWebGLRenderingContextPrototypeWeakReference = new WeakReference(___canvasWebGLPrototype, false);


            CHtmlAudioContext ___canvasAudioContextPrototype = new CHtmlAudioContext(true);
            ___canvasAudioContextPrototype.___multiversalClassType = IMutilversalObjectType.AudioContext;
            ___canvasAudioContextPrototype.___IsPrototype = true;
            ___canvasAudioContextPrototype.___CanvasContextModeType = CanvasContextModeType.CanvasAudioContextPrototype;
            ___canvasAudioContextPrototype.setParentNode(rootPrototypeNode);
            rootPrototypeNode.___childNodes.Add(___canvasAudioContextPrototype);
            rootPrototypeNode.___AudioContextPrototypeWeakReference = new WeakReference(___canvasAudioContextPrototype, false);

            CHtmlAudioBufferSourceNode ___audioBufferSouceNodePrototype = new CHtmlAudioBufferSourceNode();
            ___audioBufferSouceNodePrototype.___IsPrototype = true;
            ___audioBufferSouceNodePrototype.___multiversalClassType = IMutilversalObjectType.AudioBufferSourceNode;
            ___audioBufferSouceNodePrototype.setParentNode(rootPrototypeNode);
            rootPrototypeNode.___childNodes.Add(___audioBufferSouceNodePrototype);
            rootPrototypeNode.___AudioBuuferSourceNodeWeakReference = new WeakReference(___audioBufferSouceNodePrototype, false);

            CHtmlAudioOscillatorNode ___audioOscillatorNodeProtoType = new CHtmlAudioOscillatorNode();
            ___audioOscillatorNodeProtoType.___IsPrototype = true;
            ___audioOscillatorNodeProtoType.___multiversalClassType = IMutilversalObjectType.OscillatorNode;
            ___audioOscillatorNodeProtoType.setParentNode(rootPrototypeNode);
            rootPrototypeNode.___childNodes.Add(___audioOscillatorNodeProtoType);
            rootPrototypeNode.___AudioOscillatorNodeWeakReference = new WeakReference(___audioOscillatorNodeProtoType);


            CHtmlNavigator ___navigatorPrototype = new CHtmlNavigator();
            ___navigatorPrototype.___multiversalClassType = IMutilversalObjectType.Navigator;
            ___navigatorPrototype.___IsPrototype = true;
            ___navigatorPrototype.setParentNode(rootPrototypeNode);

            rootPrototypeNode.___childNodes.Add(___navigatorPrototype);
            rootPrototypeNode.___NavigatorPrototypeWeakReference = new WeakReference(___navigatorPrototype, false);

            CHtmlConsole ___consolePrototype = new CHtmlConsole();
            ___consolePrototype.___multiversalClassType = IMutilversalObjectType.Console;
            ___consolePrototype.___IsPrototype = true;
            ___consolePrototype.setParentNode(rootPrototypeNode);
            rootPrototypeNode.___childNodes.Add(___consolePrototype);
            rootPrototypeNode.___ConsolePrototypeWeakReference = new WeakReference(___consolePrototype, false);

            CHtmlWindowEvent ___keyboardEventPrototype = new CHtmlWindowEvent();
            ___keyboardEventPrototype.___multiversalClassType = IMutilversalObjectType.KeyboardEvent;
            ___keyboardEventPrototype.setParentNode(rootPrototypeNode);
            rootPrototypeNode.___childNodes.Add(___keyboardEventPrototype);
            rootPrototypeNode.___KeyboardEventWeakReference = new WeakReference(___keyboardEventPrototype, false);


            /* HTMLCollection Prototype */
            CHtmlCollection ___htmlCollectionPrototype = new CHtmlCollection();
            ___htmlCollectionPrototype.___multiversalClassType = IMutilversalObjectType.HTMLCollection;
            ___htmlCollectionPrototype.___IsPrototype = true;
            ___htmlCollectionPrototype.___CollectionType = CHtmlHTMLCollectionType.HTMLCollectionPrototype;
            rootPrototypeNode.___childNodes.Add(___htmlCollectionPrototype);
            rootPrototypeNode.___HTMLCollectionPrototypeWeakReference = new WeakReference(___htmlCollectionPrototype, false);

            /* NodeList Prototype */
            CHtmlCollection ___nodeListPrototype = new CHtmlCollection();
            ___nodeListPrototype.___multiversalClassType = IMutilversalObjectType.NodeList;
            ___nodeListPrototype.___IsPrototype = true;
            ___nodeListPrototype.___CollectionType = CHtmlHTMLCollectionType.NodeListPrototype;
            rootPrototypeNode.___childNodes.Add(___nodeListPrototype);
            rootPrototypeNode.___NodeListPrototypeWeakReference = new WeakReference(___nodeListPrototype, false);


            CHtmlElement ___elementPrototype = new CHtmlElement();
            ___elementPrototype.___multiversalClassType = IMutilversalObjectType.Element;
            ___elementPrototype.___SetTagNameOnly("#ELEMENT_PROTOTYPE");
            ___elementPrototype.___elementTagType = CHtmlElementType._ELEMENT_PROTOTYPE;
            ___elementPrototype.___IsPrototype = true;
            ___elementPrototype.setParentNode(rootPrototypeNode);
            rootPrototypeNode.___childNodes.Add(___elementPrototype);

            rootPrototypeNode.___ElementPrototypeWeakReference = new WeakReference(___elementPrototype, false);

            CHtmlElement ___HTMLElementPrototype = new CHtmlElement();
            ___HTMLElementPrototype.___multiversalClassType = IMutilversalObjectType.HTMLElement;
            ___HTMLElementPrototype.___SetTagNameOnly("#HTMLELEMENT_PROTOTYPE");
            ___HTMLElementPrototype.___elementTagType = CHtmlElementType._HTMLELEMENT_PROTOTYPE;
            ___HTMLElementPrototype.___IsPrototype = true;
            ___HTMLElementPrototype.setParentNode(___elementPrototype);
            ___elementPrototype.___childNodes.Add(___HTMLElementPrototype);

            rootPrototypeNode.___HTMLElementPrototypeWeakReference = new WeakReference(___HTMLElementPrototype, false);



            CHtmlElement ___WindowHTMLCanvasElementPrototype = null;
            CHtmlElement ___WindowHTMLHtmlElementPrototype = null;
            CHtmlElement ___WindowHTMLIFrameElementPrototype = null;
            CHtmlElement ___WindowHTMLFrameElementPrototype = null;
            CHtmlElement ___WindowHTMLInputElementPrototype = null;
            CHtmlElement ___WindowHTMLFormElementPrototype = null;
            CHtmlMediaElement ___WindowHTMLMediaElementPrototype = null;
            CHtmlVideoElement ___WindowHTMLVideoElementPrototype = null;
            CHtmlMediaElement ___WindowHTMLAudioElementPrototype = null;
            CHtmlElement ___WindowHTMLLinkElementPrototype = null;
            CHtmlElement ___WindowHTMLAnchorElementPrototype = null;
            CHtmlElement ___WindowHTMLScriptElementPrototype = null;
            CHtmlElement ___WindowHTMLImageElementPrototype = null;


            CHtmlWindowEvent ___WindowEventPrototype = null;
            CHtmlWindowEvent ___WindowMouseEventPrototype = null;
            CHtmlCSSStyleSheet ___WindowStylePrototype = null;
            CHtmlCanvasContext2D ___WindowCanvasContextPrototype = null;
            CHtmlCanvasContextExtenstionObject ___WindowCanvasExtenstionPrototype = null;
            CHtmlCSSRule ___WindowCSSRulePrototype = null;
            CHtmlCSSStyleSheet ___WindowCSSStyleSheetPrototype = null;


            ___WindowHTMLCanvasElementPrototype = new CHtmlElement();
            ___WindowHTMLCanvasElementPrototype.___SetTagNameOnly("CANVAS");
            ___WindowHTMLCanvasElementPrototype.___elementTagType = CHtmlElementType.CANVAS;
            ___WindowHTMLCanvasElementPrototype.___multiversalClassType = IMutilversalObjectType.HTMLCanvasElement;

            ___WindowHTMLCanvasElementPrototype.___IsPrototype = true;
            ___WindowHTMLCanvasElementPrototype.setParentNode ( ___HTMLElementPrototype);
            ___HTMLElementPrototype.___childNodes.Add(___WindowHTMLCanvasElementPrototype);

            rootPrototypeNode.___HTMLCanvasElementPrototypeWeakReference = new WeakReference(___WindowHTMLCanvasElementPrototype, false);


            ___WindowHTMLAudioElementPrototype = new CHtmlMediaElement();
            ___WindowHTMLAudioElementPrototype.___SetTagNameOnly("AUDIO");
            ___WindowHTMLAudioElementPrototype.___elementTagType = CHtmlElementType.AUDIO;
            ___WindowHTMLAudioElementPrototype.___IsPrototype = true;
            ___WindowHTMLAudioElementPrototype.setParentNode(___HTMLElementPrototype);
            ___WindowHTMLAudioElementPrototype.___multiversalClassType = IMutilversalObjectType.HTMLAudioElement;
            ___HTMLElementPrototype.___childNodes.Add(___WindowHTMLAudioElementPrototype);

            rootPrototypeNode.___HTMLAudioElementPrototypeWeakReference = new WeakReference(___WindowHTMLMediaElementPrototype, false);


            ___WindowHTMLVideoElementPrototype = new CHtmlVideoElement();
            ___WindowHTMLVideoElementPrototype.___SetTagNameOnly("VIDEO");
            ___WindowHTMLVideoElementPrototype.___elementTagType = CHtmlElementType.VIDEO;
            ___WindowHTMLVideoElementPrototype.___IsPrototype = true;
            ___WindowHTMLVideoElementPrototype.setParentNode( ___HTMLElementPrototype);
            ___WindowHTMLVideoElementPrototype.___multiversalClassType = IMutilversalObjectType.HTMLVideoElement;
            ___HTMLElementPrototype.___childNodes.Add(___WindowHTMLVideoElementPrototype);

            rootPrototypeNode.___HTMLVideoElementPrototypeWeakReference = new WeakReference(___WindowHTMLVideoElementPrototype, false);


            ___WindowHTMLInputElementPrototype = new CHtmlElement();

            ___WindowHTMLInputElementPrototype.___SetTagNameOnly("INPUT");
            ___WindowHTMLInputElementPrototype.___multiversalClassType = IMutilversalObjectType.HTMLInputElement;
            ___WindowHTMLInputElementPrototype.___elementTagType = CHtmlElementType.INPUT;
            ___WindowHTMLInputElementPrototype.___IsPrototype = true;
            ___WindowHTMLInputElementPrototype.setParentNode(___HTMLElementPrototype);
            ___HTMLElementPrototype.___childNodes.Add(___WindowHTMLInputElementPrototype);

            rootPrototypeNode.___HTMLInputElementPrototypeWeakReference = new WeakReference(___WindowHTMLInputElementPrototype, false);

            ___WindowHTMLImageElementPrototype = new CHtmlElement();
            ___WindowHTMLImageElementPrototype.___SetTagNameOnly("IMG");
            ___WindowHTMLImageElementPrototype.___multiversalClassType = IMutilversalObjectType.HTMLImageElement;
            ___WindowHTMLImageElementPrototype.___elementTagType = CHtmlElementType.IMG;
            ___WindowHTMLImageElementPrototype.___IsPrototype = true;
            ___WindowHTMLImageElementPrototype.setParentNode( ___HTMLElementPrototype);
            ___HTMLElementPrototype.___childNodes.Add(___WindowHTMLImageElementPrototype);

            rootPrototypeNode.___HTMLImageElementPrototypeWeakReference = new WeakReference(___WindowHTMLImageElementPrototype, false);


            ___WindowHTMLHtmlElementPrototype = new CHtmlElement();
            ___WindowHTMLHtmlElementPrototype.___SetTagNameOnly("HTML");
            ___WindowHTMLHtmlElementPrototype.___multiversalClassType = IMutilversalObjectType.HTMLHtmlElement;
            ___WindowHTMLHtmlElementPrototype.___elementTagType = CHtmlElementType.HTML;
            ___WindowHTMLHtmlElementPrototype.___IsPrototype = true;
            ___WindowHTMLHtmlElementPrototype.setParentNode( ___HTMLElementPrototype);
            ___HTMLElementPrototype.___childNodes.Add(___WindowHTMLHtmlElementPrototype);

            rootPrototypeNode.___HTMLHtmlElementPrototypeWeakReference = new WeakReference(___WindowHTMLHtmlElementPrototype, false);


            ___WindowHTMLFormElementPrototype = new CHtmlElement();
            ___WindowHTMLFormElementPrototype.___SetTagNameOnly("FORM");
            ___WindowHTMLFormElementPrototype.___elementTagType = CHtmlElementType.FORM;
            ___WindowHTMLFormElementPrototype.___multiversalClassType = IMutilversalObjectType.HTMLFormElement;
            ___WindowHTMLFormElementPrototype.___IsPrototype = true;
            ___WindowHTMLFormElementPrototype.setParentNode( ___HTMLElementPrototype);
            ___HTMLElementPrototype.___childNodes.Add(___WindowHTMLFormElementPrototype);

            rootPrototypeNode.___HTMLFormElementPrototypeWeakReference = new WeakReference(___WindowHTMLFormElementPrototype, false);


            ___WindowHTMLIFrameElementPrototype = new CHtmlElement();
            ___WindowHTMLIFrameElementPrototype.___SetTagNameOnly("IFRAME");
            ___WindowHTMLIFrameElementPrototype.___multiversalClassType = IMutilversalObjectType.HTMLIFrameElement;
            ___WindowHTMLIFrameElementPrototype.___elementTagType = CHtmlElementType.IFRAME;
            ___WindowHTMLIFrameElementPrototype.___IsPrototype = true;
            ___WindowHTMLIFrameElementPrototype.setParentNode(___HTMLElementPrototype);
            ___HTMLElementPrototype.___childNodes.Add(___WindowHTMLIFrameElementPrototype);

            rootPrototypeNode.___HTMLIFrameElementPrototypeWeakReference = new WeakReference(___WindowHTMLIFrameElementPrototype, false);

            ___WindowHTMLFrameElementPrototype = new CHtmlElement();
            ___WindowHTMLFrameElementPrototype.___SetTagNameOnly("FRAME");
            ___WindowHTMLFrameElementPrototype.___multiversalClassType = IMutilversalObjectType.HTMLFrameElement;
            ___WindowHTMLFrameElementPrototype.___elementTagType = CHtmlElementType.FRAME;
            ___WindowHTMLFrameElementPrototype.___IsPrototype = true;
            ___WindowHTMLFrameElementPrototype.setParentNode( ___HTMLElementPrototype);
            ___HTMLElementPrototype.___childNodes.Add(___WindowHTMLFrameElementPrototype);

            rootPrototypeNode.___HTMLFrameElementPrototypeWeakReference = new WeakReference(___WindowHTMLFrameElementPrototype, false);



            ___WindowHTMLLinkElementPrototype = new CHtmlElement();
            ___WindowHTMLLinkElementPrototype.___SetTagNameOnly("LINK");
            ___WindowHTMLLinkElementPrototype.___elementTagType = CHtmlElementType.LINK;
            ___WindowHTMLLinkElementPrototype.___IsPrototype = true;
            ___WindowHTMLLinkElementPrototype.setParentNode ( ___HTMLElementPrototype);
            ___HTMLElementPrototype.___childNodes.Add(___WindowHTMLLinkElementPrototype);


            rootPrototypeNode.___HTMLLinkElementPrototypeWeakReference = new WeakReference(___WindowHTMLLinkElementPrototype, false);

            ___WindowHTMLAnchorElementPrototype = new CHtmlElement();
            ___WindowHTMLAnchorElementPrototype.___SetTagNameOnly("A");
            ___WindowHTMLAudioElementPrototype.___multiversalClassType = IMutilversalObjectType.HTMLAnchorElement;
            ___WindowHTMLAnchorElementPrototype.___elementTagType = CHtmlElementType.A;
            ___WindowHTMLAnchorElementPrototype.___IsPrototype = true;
            ___WindowHTMLAnchorElementPrototype.setParentNode ( ___HTMLElementPrototype);
            ___HTMLElementPrototype.___childNodes.Add(___WindowHTMLAnchorElementPrototype);

            rootPrototypeNode.___HTMLAnchorElementPrototypeWeakReference = new WeakReference(___WindowHTMLAnchorElementPrototype, false);


            ___WindowHTMLScriptElementPrototype = new CHtmlElement();
            ___WindowHTMLScriptElementPrototype.___SetTagNameOnly("SCRIPT");
            ___WindowHTMLScriptElementPrototype.___elementTagType = CHtmlElementType.SCRIPT;
            ___WindowHTMLScriptElementPrototype.___multiversalClassType = IMutilversalObjectType.HTMLScriptElement;
            ___WindowHTMLScriptElementPrototype.___IsPrototype = true;
            ___WindowHTMLScriptElementPrototype.setParentNode ( ___HTMLElementPrototype);
            ___HTMLElementPrototype.___childNodes.Add(___WindowHTMLScriptElementPrototype);
            rootPrototypeNode.___HTMLScriptElementPrototypeWeakReference = new WeakReference(___WindowHTMLScriptElementPrototype, false);


            CHtmlElement ___WindowOptionElementPrototype = new CHtmlElement();
            ___WindowOptionElementPrototype.___SetTagNameOnly("OPTION");
            ___WindowOptionElementPrototype.___multiversalClassType = IMutilversalObjectType.HTMLOptionElement;
            ___WindowOptionElementPrototype.___elementTagType = CHtmlElementType.OPTION;
            ___WindowOptionElementPrototype.___IsPrototype = true;
            ___WindowOptionElementPrototype.setParentNode ( ___HTMLElementPrototype);
            ___HTMLElementPrototype.___childNodes.Add(___WindowOptionElementPrototype);
            rootPrototypeNode.___HTMLOptionElementPrototypeWeakReference = new WeakReference(___WindowOptionElementPrototype, false);

            CHtmlElement ___WindowOptGroupElementPrototype = new CHtmlElement();
            ___WindowOptGroupElementPrototype.___SetTagNameOnly("OPTGROUP");
            ___WindowOptGroupElementPrototype.___multiversalClassType = IMutilversalObjectType.HTMLOptGroupElement;
            ___WindowOptGroupElementPrototype.___elementTagType = CHtmlElementType.OPTGROUP;
            ___WindowOptGroupElementPrototype.___IsPrototype = true;
            ___WindowOptGroupElementPrototype.setParentNode ( ___HTMLElementPrototype);
            ___HTMLElementPrototype.___childNodes.Add(___WindowOptGroupElementPrototype);
            rootPrototypeNode.___HTMLOptGroupElementPrototypeWeakReference = new WeakReference(___WindowOptGroupElementPrototype, false);

            CHtmlElement ___WindowSourceElementPrototype = new CHtmlElement();
            ___WindowSourceElementPrototype.___multiversalClassType = IMutilversalObjectType.HTMLSourceElement;
            ___WindowSourceElementPrototype.___SetTagNameOnly("SOURCE");
            ___WindowSourceElementPrototype.___elementTagType = CHtmlElementType.SOURCE;
            ___WindowSourceElementPrototype.___IsPrototype = true;
            ___WindowSourceElementPrototype.setParentNode(___HTMLElementPrototype);
            ___HTMLElementPrototype.___childNodes.Add(___WindowSourceElementPrototype);
            rootPrototypeNode.___HTMLSourceElementPrototypeWeakReference = new WeakReference(___WindowSourceElementPrototype, false);

            CHtmlElement ___WindowHTMLButtonElementPrototype = new CHtmlElement();
            ___WindowHTMLButtonElementPrototype.___SetTagNameOnly("BUTTON");
            ___WindowHTMLButtonElementPrototype.___elementTagType = CHtmlElementType.BUTTON;
            ___WindowHTMLButtonElementPrototype.___IsPrototype = true;
            ___WindowHTMLButtonElementPrototype.___multiversalClassType = IMutilversalObjectType.HTMLButtonElement;
            ___WindowHTMLButtonElementPrototype.setParentNode (___HTMLElementPrototype);
            ___HTMLElementPrototype.___childNodes.Add(___WindowHTMLButtonElementPrototype);

            rootPrototypeNode.___HTMLButtonElementPrototypeWeakReference = new WeakReference(___WindowHTMLButtonElementPrototype, false);



            CHtmlElement ___WindowSelectElementPrototype = new CHtmlElement();
            ___WindowSelectElementPrototype.___SetTagNameOnly("SELECT");
            ___WindowSelectElementPrototype.___elementTagType = CHtmlElementType.SELECT;
            ___WindowSelectElementPrototype.___multiversalClassType = IMutilversalObjectType.HTMLSelectElement;
            ___WindowSelectElementPrototype.___IsPrototype = true;
            ___WindowSelectElementPrototype.setParentNode (___HTMLElementPrototype);
            ___HTMLElementPrototype.___childNodes.Add(___WindowSelectElementPrototype);

            rootPrototypeNode.___HTMLSelectElementPrototypeWeakReference = new WeakReference(___WindowSelectElementPrototype, false);



            CHtmlElement ___WindowTableElementPrototype = new CHtmlElement();
            ___WindowTableElementPrototype.___SetTagNameOnly("TABLE");
            ___WindowTableElementPrototype.___elementTagType = CHtmlElementType.TABLE;
            ___WindowTableElementPrototype.___multiversalClassType = IMutilversalObjectType.HTMLTableElement;
            ___WindowTableElementPrototype.___IsPrototype = true;
            ___WindowTableElementPrototype.setParentNode(___HTMLElementPrototype);
            ___HTMLElementPrototype.___childNodes.Add(___WindowTableElementPrototype);
            rootPrototypeNode.___HTMLTableElementPrototypeWeakReference = new WeakReference(___WindowTableElementPrototype, false);

            CHtmlElement ___WindowTableSectionElementPrototype = new CHtmlElement();
            ___WindowTableSectionElementPrototype.___SetTagNameOnly("THEAD");
            ___WindowTableSectionElementPrototype.___elementTagType = CHtmlElementType.THEAD;
            ___WindowTableSectionElementPrototype.___IsPrototype = true;
            ___WindowTableSectionElementPrototype.setParentNode(___HTMLElementPrototype);
            ___HTMLElementPrototype.___childNodes.Add(___WindowTableSectionElementPrototype);
            rootPrototypeNode.___HTMLTableSectionElementPrototypeWeakReference = new WeakReference(___WindowTableElementPrototype, false);


            CHtmlElement ___WindowTableRowElementPrototype = new CHtmlElement();
            ___WindowTableRowElementPrototype.___SetTagNameOnly("TR");
            ___WindowTableRowElementPrototype.___multiversalClassType = IMutilversalObjectType.HTMLTableRowElement;
            ___WindowTableRowElementPrototype.___elementTagType = CHtmlElementType.TR;
            ___WindowTableRowElementPrototype.___IsPrototype = true;
            ___WindowTableRowElementPrototype.setParentNode(___HTMLElementPrototype);
            ___HTMLElementPrototype.___childNodes.Add(___WindowTableRowElementPrototype);

            rootPrototypeNode.___HTMLTableRowElementPrototypeWeakReference = new WeakReference(___WindowTableRowElementPrototype, false);

            CHtmlElement ___WindowTableCellElementPrototype = new CHtmlElement();
            ___WindowTableCellElementPrototype.___SetTagNameOnly("TD");
            ___WindowTableCellElementPrototype.___multiversalClassType = IMutilversalObjectType.HTMLTableCellElement;
            ___WindowTableCellElementPrototype.___elementTagType = CHtmlElementType.TD;
            ___WindowTableCellElementPrototype.___IsPrototype = true;
            ___WindowTableCellElementPrototype.setParentNode(___HTMLElementPrototype);
            ___HTMLElementPrototype.___childNodes.Add(___WindowTableCellElementPrototype);
            rootPrototypeNode.___HTMLTableCellElementPrototypeWeakReference = new WeakReference(___WindowTableCellElementPrototype, false);

            CHtmlElement ___WindowTableColElementPrototype = new CHtmlElement();
            ___WindowTableColElementPrototype.___SetTagNameOnly("COL");
            ___WindowTableColElementPrototype.___multiversalClassType = IMutilversalObjectType.HTMLTableColElement;
            ___WindowTableColElementPrototype.___elementTagType = CHtmlElementType.COL;
            ___WindowTableColElementPrototype.___IsPrototype = true;
            ___WindowTableColElementPrototype.setParentNode(___HTMLElementPrototype);
            ___HTMLElementPrototype.___childNodes.Add(___WindowTableColElementPrototype);
            rootPrototypeNode.___HTMLTableColElementPrototypeWeakReference = new WeakReference(___WindowTableColElementPrototype, false);

            CHtmlElement ___WindowTextAreaElementPrototype = new CHtmlElement();
            ___WindowTextAreaElementPrototype.___SetTagNameOnly("TEXTAREA");
            ___WindowTextAreaElementPrototype.___multiversalClassType = IMutilversalObjectType.HTMLTextAreaElement;
            ___WindowTextAreaElementPrototype.___elementTagType = CHtmlElementType.TEXTAREA;
            ___WindowTextAreaElementPrototype.___IsPrototype = true;
            ___WindowTextAreaElementPrototype.setParentNode(___HTMLElementPrototype);
            ___HTMLElementPrototype.___childNodes.Add(___WindowTextAreaElementPrototype);
            rootPrototypeNode.___HTMLTextAreaElementPrototypeWeakReference = new WeakReference(___WindowTextAreaElementPrototype, false);

            CHtmlElement ___WindowUListPrototype = new CHtmlElement();
            ___WindowUListPrototype.___SetTagNameOnly("U");
            ___WindowUListPrototype.___elementTagType = CHtmlElementType.U;
            ___WindowUListPrototype.___IsPrototype = true;
            ___WindowUListPrototype.setParentNode(___HTMLElementPrototype);
            ___HTMLElementPrototype.___childNodes.Add(___WindowUListPrototype.parentNode);
            rootPrototypeNode.___HTMLUListElementPrototypeWeakReference = new WeakReference(___WindowUListPrototype.parentNode, false);

            CHtmlElement ___WindowLIElementPrototype = new CHtmlElement();
            ___WindowLIElementPrototype.___SetTagNameOnly("LI");
            ___WindowLIElementPrototype.___elementTagType = CHtmlElementType.LI;
            ___WindowLIElementPrototype.___IsPrototype = true;
            ___WindowLIElementPrototype.setParentNode(___HTMLElementPrototype);
            ___HTMLElementPrototype.___childNodes.Add(___WindowLIElementPrototype.parentNode);
            rootPrototypeNode.___HTMLIElementPrototypeWeakReference = new WeakReference(___WindowLIElementPrototype.parentNode, false);




            CHtmlElement ___WindowBodyElementPrototype = new CHtmlElement();
            ___WindowBodyElementPrototype.___SetTagNameOnly("BODY");
            ___WindowBodyElementPrototype.___multiversalClassType = IMutilversalObjectType.HTMLBodyElement;
            ___WindowBodyElementPrototype.___elementTagType = CHtmlElementType.BODY;
            ___WindowBodyElementPrototype.___IsPrototype = true;
            ___WindowBodyElementPrototype.setParentNode(___HTMLElementPrototype);
            ___HTMLElementPrototype.___childNodes.Add(___WindowBodyElementPrototype);
            rootPrototypeNode.___HTMLBodyElementPrototypeWeakReference = new WeakReference(___WindowBodyElementPrototype, false);

            CHtmlElement ___WindowHeadElementPrototype = new CHtmlElement();
            ___WindowHeadElementPrototype.___SetTagNameOnly("HEAD");
            ___WindowHeadElementPrototype.___multiversalClassType = IMutilversalObjectType.HTMLHeadElement;
            ___WindowHeadElementPrototype.___elementTagType = CHtmlElementType.HEAD;
            ___WindowHeadElementPrototype.___IsPrototype = true;
            ___WindowHeadElementPrototype.setParentNode(___HTMLElementPrototype);
            ___HTMLElementPrototype.___childNodes.Add(___WindowHeadElementPrototype);
            rootPrototypeNode.___HTMLHeadElementPrototypeWeakReference = new WeakReference(___WindowHeadElementPrototype, false);


            CHtmlElement ___WindowBaseElementPrototype = new CHtmlElement();
            ___WindowBaseElementPrototype.___SetTagNameOnly("BASE");
            ___WindowBaseElementPrototype.___elementTagType = CHtmlElementType.BASE;
            ___WindowBaseElementPrototype.___IsPrototype = true;
            ___WindowBaseElementPrototype.setParentNode(___HTMLElementPrototype);
            ___HTMLElementPrototype.___childNodes.Add(___WindowBaseElementPrototype);
            rootPrototypeNode.___HTMLBaseElementPrototypeWeakReference = new WeakReference(___WindowBaseElementPrototype, false);

            CHtmlElement ___WindowDivElementPrototype = new CHtmlElement();
            ___WindowDivElementPrototype.___SetTagNameOnly("DIV");
            ___WindowDivElementPrototype.___multiversalClassType = IMutilversalObjectType.HTMLDivElement;
            ___WindowDivElementPrototype.___elementTagType = CHtmlElementType.DIV;
            ___WindowDivElementPrototype.___IsPrototype = true;
            ___WindowDivElementPrototype.setParentNode(___HTMLElementPrototype);
            ___HTMLElementPrototype.___childNodes.Add(___WindowDivElementPrototype);
            rootPrototypeNode.___HTMLDivElementPrototypeWeakReference = new WeakReference(___WindowDivElementPrototype, false);

            CHtmlElement ___WindowSpanElementPrototype = new CHtmlElement();
            ___WindowSpanElementPrototype.___multiversalClassType = IMutilversalObjectType.HTMLSpanElement;
            ___WindowSpanElementPrototype.___SetTagNameOnly("SPAN");
            ___WindowSpanElementPrototype.___elementTagType = CHtmlElementType.SPAN;
            ___WindowSpanElementPrototype.___IsPrototype = true;
            ___WindowSpanElementPrototype.setParentNode(___HTMLElementPrototype);
            ___HTMLElementPrototype.___childNodes.Add(___WindowSpanElementPrototype);
            rootPrototypeNode.___HTMLSpanElementPrototypeWeakReference = new WeakReference(___WindowSpanElementPrototype, false);

            CHtmlElement ___WindowObjectElementPrototype = new CHtmlElement();
            ___WindowObjectElementPrototype.___multiversalClassType = IMutilversalObjectType.HTMLObjectElement;
            ___WindowObjectElementPrototype.___SetTagNameOnly("OBJECT");
            ___WindowObjectElementPrototype.___elementTagType = CHtmlElementType.OBJECT;
            ___WindowObjectElementPrototype.___IsPrototype = true;
            ___WindowObjectElementPrototype.setParentNode(___HTMLElementPrototype);
            ___HTMLElementPrototype.___childNodes.Add(___WindowObjectElementPrototype);
            rootPrototypeNode.___HTMLObjectElementPrototypeWeakReference = new WeakReference(___WindowObjectElementPrototype, false);

            CHtmlElement ___WindowStyleElementPrototype = new CHtmlElement();
            ___WindowStyleElementPrototype.___multiversalClassType = IMutilversalObjectType.HTMLStyleElement;
            ___WindowStyleElementPrototype.___SetTagNameOnly("STYLE");
            ___WindowStyleElementPrototype.___elementTagType = CHtmlElementType.STYLE;
            ___WindowStyleElementPrototype.___IsPrototype = true;
            ___WindowStyleElementPrototype.setParentNode(___HTMLElementPrototype);
            ___HTMLElementPrototype.___childNodes.Add(___WindowStyleElementPrototype);
            rootPrototypeNode.___HTMLStyleElementPrototypeWeakReference = new WeakReference(___WindowStyleElementPrototype, false);

            CHtmlElement ___WindowTemplateElementPrototype = new CHtmlElement();
            ___WindowTemplateElementPrototype.___multiversalClassType = IMutilversalObjectType.HTMLTemplateElement;
            ___WindowTemplateElementPrototype.___SetTagNameOnly("TEMPLATE");
            ___WindowTemplateElementPrototype.___elementTagType = CHtmlElementType.TEMPLATE;
            ___WindowTemplateElementPrototype.___IsPrototype = true;
            ___WindowTemplateElementPrototype.setParentNode(___HTMLElementPrototype);
            ___HTMLElementPrototype.___childNodes.Add(___WindowTemplateElementPrototype);
            rootPrototypeNode.___HTMLTemplateElementPrototypeWeakReference = new WeakReference(___WindowTemplateElementPrototype, false);

            CHtmlElement ___WindowAreaElementPrototype = new CHtmlElement();
            ___WindowAreaElementPrototype.___multiversalClassType = IMutilversalObjectType.HTMLAreaElement;
            ___WindowAreaElementPrototype.___SetTagNameOnly("AREA");
            ___WindowAreaElementPrototype.___elementTagType = CHtmlElementType.AREA;
            ___WindowAreaElementPrototype.___IsPrototype = true;
            ___WindowAreaElementPrototype.setParentNode(___HTMLElementPrototype);
            ___HTMLElementPrototype.___childNodes.Add(___WindowAreaElementPrototype);
            rootPrototypeNode.___HTMLAreaElementPrototypeWeakReference = new WeakReference(___WindowAreaElementPrototype, false);

            CHtmlSVGElement ___WindowSVGElementPrototype = new CHtmlSVGElement();
            ___WindowSVGElementPrototype.___multiversalClassType = IMutilversalObjectType.SVGElement;
            ___WindowSVGElementPrototype.___SetTagNameOnly("SVG");
            ___WindowSVGElementPrototype.___elementTagType = CHtmlElementType.SVG;
            ___WindowSVGElementPrototype.___IsPrototype = true;
            ___WindowSVGElementPrototype.setParentNode(___HTMLElementPrototype);
            ___HTMLElementPrototype.___childNodes.Add(___WindowSVGElementPrototype);
            rootPrototypeNode.___SVGElementPrototypeWeakReference = new WeakReference(___WindowSVGElementPrototype, false);

            CHtmlElement ___WindowHTMLDatalistElementPrototype = new CHtmlElement();
            ___WindowHTMLDatalistElementPrototype.___multiversalClassType = IMutilversalObjectType.HTMLDataListElement;
            ___WindowHTMLDatalistElementPrototype.___SetTagNameOnly("DATALIST");
            ___WindowHTMLDatalistElementPrototype.___elementTagType = CHtmlElementType.DATALIST;
            ___WindowHTMLDatalistElementPrototype.___IsPrototype = true;
            ___WindowHTMLDatalistElementPrototype.setParentNode(___HTMLElementPrototype);
            ___HTMLElementPrototype.___childNodes.Add(___WindowHTMLDatalistElementPrototype);
            rootPrototypeNode.___HTMLDataListPrototypeWeakReference = new WeakReference(___WindowHTMLDatalistElementPrototype, false);

            // HTMLPictureElement
            CHtmlElement ___WindowHTMLPictureElementPrototype = new CHtmlElement();
            ___WindowHTMLPictureElementPrototype.___multiversalClassType = IMutilversalObjectType.HTMLPictureElement;
            ___WindowHTMLPictureElementPrototype.___SetTagNameOnly("PICTURE");
            ___WindowHTMLPictureElementPrototype.___elementTagType = CHtmlElementType.PICTURE;
            ___WindowHTMLPictureElementPrototype.___IsPrototype = true;
            ___WindowHTMLPictureElementPrototype.setParentNode(___HTMLElementPrototype);
            ___HTMLElementPrototype.___childNodes.Add(___WindowHTMLPictureElementPrototype);
            rootPrototypeNode.___HTMLPictureElementPrototypeWeakReference = new WeakReference(___WindowHTMLPictureElementPrototype, false);

            ___WindowEventPrototype = new CHtmlWindowEvent();
            ___WindowEventPrototype.___multiversalClassType = IMutilversalObjectType.Event;
            ___WindowEventPrototype.___eventSourceType = CHtmlWindowEvent.CHtmlWindowEventEventType.prototype;
            ___WindowEventPrototype.___IsPrototype = true;
            rootPrototypeNode.___childNodes.Add(___WindowEventPrototype);
            rootPrototypeNode.___EventPrototypeWeakReference = new WeakReference(___WindowEventPrototype, false);

            ___WindowMouseEventPrototype = new CHtmlWindowEvent();
            ___WindowMouseEventPrototype.___multiversalClassType = IMutilversalObjectType.MouseEvent;
            ___WindowMouseEventPrototype.___eventSourceType = CHtmlWindowEvent.CHtmlWindowEventEventType.prototypeMouseEvent;
            ___WindowMouseEventPrototype.___IsPrototype = true;
            rootPrototypeNode.___childNodes.Add(___WindowMouseEventPrototype);
            rootPrototypeNode.___MouseEventPrototypeWeakReference = new WeakReference(___WindowMouseEventPrototype, false);


            ___WindowStylePrototype = new CHtmlCSSStyleSheet(CHtmlElementStyleType.Prototype);
            ___WindowStyleElementPrototype.___multiversalClassType = IMutilversalObjectType.CSSStyleSheet;

            ___WindowStylePrototype.___IsPrototype = true;
            rootPrototypeNode.___childNodes.Add(___WindowStylePrototype);
            rootPrototypeNode.___StyleSheetPrototypeWeakReference = new WeakReference(___WindowStylePrototype, false);


            ___WindowCanvasContextPrototype = new CHtmlCanvasContext2D(true);
            ___WindowCanvasContextPrototype.___multiversalClassType = IMutilversalObjectType.CanvasRenderingContext2D;

            ___WindowCanvasContextPrototype.___IsPrototype = true;

            rootPrototypeNode.___childNodes.Add(___WindowCanvasContextPrototype);
            rootPrototypeNode.___CanvasContextPrototypeWeakReference = new WeakReference(___WindowCanvasContextPrototype, false);



            ___WindowCanvasExtenstionPrototype = new CHtmlCanvasContextExtenstionObject(CanvasExtentionObjectType.UNKNOWN);
            ___WindowCanvasExtenstionPrototype.___IsPrototype = true;
            rootPrototypeNode.___childNodes.Add(___WindowCanvasExtenstionPrototype);
            ___WindowCSSRulePrototype = new CHtmlCSSRule(CHtmlElementStyleType.Prototype);
            ___WindowCSSRulePrototype.___IsPrototype = true;

            ___WindowCSSStyleSheetPrototype = new CHtmlCSSStyleSheet(CHtmlElementStyleType.Prototype);
            ___WindowCSSStyleSheetPrototype.___IsPrototype = true;
            rootPrototypeNode.___childNodes.Add(___WindowCSSStyleSheetPrototype);
            rootPrototypeNode.___CSSStyleSheetPrototypeWeakReference = new WeakReference(___WindowCSSRulePrototype, false);

            CHtmlNativeArray ___arrayBufferPrototype = new CHtmlNativeArray(CHtmlNumericArrayType.ArrayBuffer, true);
            ___arrayBufferPrototype.___IsPrototype = true;
            rootPrototypeNode.___childNodes.Add(___arrayBufferPrototype);
            rootPrototypeNode.___ArrayBufferPrototypeWeakReference = new WeakReference(___arrayBufferPrototype, false);

            CHtmlNativeArray ___typedArrayPrototype = new CHtmlNativeArray(CHtmlNumericArrayType.TypedArray, true);
            ___typedArrayPrototype.___IsPrototype = true;
            rootPrototypeNode.___childNodes.Add(___typedArrayPrototype);
            rootPrototypeNode.___TypedArrayPrototypeWeakReference = new WeakReference(___typedArrayPrototype, false);

            CHtmlNativeArray ___float32ArrayPrototype = new CHtmlNativeArray(CHtmlNumericArrayType.Float32Array, true);
            ___float32ArrayPrototype.___IsPrototype = true;
            rootPrototypeNode.___childNodes.Add(___float32ArrayPrototype);
            rootPrototypeNode.___Float32ArrayPrototypeWeakReference = new WeakReference(___float32ArrayPrototype, false);

            CHtmlNativeArray ___float64ArrayPrototype = new CHtmlNativeArray(CHtmlNumericArrayType.Float64Array, true);
            ___float64ArrayPrototype.___IsPrototype = true;
            rootPrototypeNode.___childNodes.Add(___float64ArrayPrototype);
            rootPrototypeNode.___Float64ArrayPrototypeWeakReference = new WeakReference(___float64ArrayPrototype, false);

            CHtmlNativeArray ___int8ArrayPrototype = new CHtmlNativeArray(CHtmlNumericArrayType.Int8Array, true);
            ___int8ArrayPrototype.___IsPrototype = true;
            rootPrototypeNode.___childNodes.Add(___int8ArrayPrototype);
            rootPrototypeNode.___Int8ArrayPrototypeWeakReference = new WeakReference(___int8ArrayPrototype, false);

            CHtmlNativeArray ___int16ArrayPrototype = new CHtmlNativeArray(CHtmlNumericArrayType.Int16Array, true);
            ___int16ArrayPrototype.___IsPrototype = true;
            rootPrototypeNode.___childNodes.Add(___int16ArrayPrototype);
            rootPrototypeNode.___Int16ArrayPrototypeWeakReference = new WeakReference(___int16ArrayPrototype, false);

            CHtmlNativeArray ___int32ArrayPrototype = new CHtmlNativeArray(CHtmlNumericArrayType.Int32Array, true);
            ___int32ArrayPrototype.___IsPrototype = true;
            rootPrototypeNode.___childNodes.Add(___int32ArrayPrototype);
            rootPrototypeNode.___Int32ArrayPrototypeWeakReference = new WeakReference(___int32ArrayPrototype, false);

            CHtmlNativeArray ___uint8ArrayPrototype = new CHtmlNativeArray(CHtmlNumericArrayType.Uint8Array, true);
            ___uint8ArrayPrototype.___IsPrototype = true;
            rootPrototypeNode.___childNodes.Add(___uint8ArrayPrototype);
            rootPrototypeNode.___Uint8ArrayPrototypeWeakReference = new WeakReference(___uint8ArrayPrototype, false);

            CHtmlNativeArray ___uint16ArrayPrototype = new CHtmlNativeArray(CHtmlNumericArrayType.Uint16Array, true);
            ___uint16ArrayPrototype.___IsPrototype = true;
            rootPrototypeNode.___childNodes.Add(___uint16ArrayPrototype);
            rootPrototypeNode.___Uint16ArrayPrototypeWeakReference = new WeakReference(___uint16ArrayPrototype, false);

            #region WebSpeechAPI
            CHtmlNativeArray ___uint32ArrayPrototype = new CHtmlNativeArray(CHtmlNumericArrayType.Uint32Array, true);
            ___uint32ArrayPrototype.___IsPrototype = true;
            rootPrototypeNode.___childNodes.Add(___uint32ArrayPrototype);
            rootPrototypeNode.___Uint32ArrayPrototypeWeakReference = new WeakReference(___uint32ArrayPrototype, false);

            CHtmlWebSpeechSynthesisUtterance ___speechSynthesisUtterance = new CHtmlWebSpeechSynthesisUtterance();
            ___speechSynthesisUtterance.___IsPrototype = true;
            rootPrototypeNode.___childNodes.Add(___speechSynthesisUtterance);
            rootPrototypeNode.___WebSpeechSynthesisUtterranceWeakReference = new WeakReference(___speechSynthesisUtterance, false);

            CHtmlWebSpeechRecognition ___speechRecognition = new CHtmlWebSpeechRecognition();
            ___speechRecognition.___IsPrototype = true;
            rootPrototypeNode.___childNodes.Add(___speechRecognition);
            rootPrototypeNode.___WebSpeechRecognitionWeakReference = new WeakReference(___speechRecognition, false);

            CHtmlWebSpeechRecognitionEvent ___speechRecognitionEvent = new CHtmlWebSpeechRecognitionEvent();
            ___speechRecognitionEvent.___IsPrototype = true;
            rootPrototypeNode.___childNodes.Add(___speechRecognitionEvent);
            rootPrototypeNode.___WebSpeechRecognitionEventWeakReference = new WeakReference(___speechRecognitionEvent, false);

            CHtmlWebSpeechGrammar ___speechGrammar = new CHtmlWebSpeechGrammar();
            ___speechGrammar.___IsPrototype = true;
            rootPrototypeNode.___childNodes.Add(___speechGrammar);
            rootPrototypeNode.___WebSpeechGrammarWeakReference = new WeakReference(___speechGrammar, false);

            CHtmlWebSpeechGrammarList ___speechGrammarList = new CHtmlWebSpeechGrammarList();
            ___speechGrammar.___IsPrototype = true;
            rootPrototypeNode.___childNodes.Add(___speechGrammar);
            rootPrototypeNode.___WebSpeechGrammarWeakReference = new WeakReference(___speechGrammar, false);

            #endregion





            CHtmlMultiversalLightweightPrototypeContainer ___windowPrototype = new CHtmlMultiversalLightweightPrototypeContainer();
            ___windowPrototype.___prototypeName = "Window";
            ___windowPrototype.___multiversalClassType = IMutilversalObjectType.Window;
            ___windowPrototype.___IsPrototype = true;
            rootPrototypeNode.___childNodes.Add(___windowPrototype);
            rootPrototypeNode.___WindowPrototypeWeakReference = new WeakReference(___windowPrototype, false);

            CHtmlMultiversalLightweightPrototypeContainer ___windowDomStringMapPrototype = new CHtmlMultiversalLightweightPrototypeContainer();
            ___windowDomStringMapPrototype.___prototypeName = "DOMStringMap";
            ___windowDomStringMapPrototype.___multiversalClassType = IMutilversalObjectType.DOMStringMap;
            ___windowDomStringMapPrototype.___IsPrototype = true;
            rootPrototypeNode.___childNodes.Add(___windowDomStringMapPrototype);
            rootPrototypeNode.___DOMStringMapWeakReference = new WeakReference(___windowDomStringMapPrototype, false);

            CHtmlDocument ___documentPrototype = new CHtmlDocument(CHtmlDomModeType.HTMLDOM_NoGUI);
            ___documentPrototype.___IsPrototype = true;
            ___documentPrototype.___multiversalClassType = IMutilversalObjectType.Document;
            rootPrototypeNode.___childNodes.Add(___documentPrototype);
            rootPrototypeNode.___DocumentPrototypeWeakReference = new WeakReference(___documentPrototype, false);


            CHtmlMultiversalLightweightPrototypeContainer ___workerPrototype = new CHtmlMultiversalLightweightPrototypeContainer();
            ___workerPrototype.___prototypeName = "Worker";
            ___workerPrototype.___multiversalClassType = IMutilversalObjectType.Worker;
            ___workerPrototype.___IsPrototype = true;
            rootPrototypeNode.___childNodes.Add(___workerPrototype);
            rootPrototypeNode.___WorkerPrototypeWeakReference = new WeakReference(___workerPrototype, false);

            CHtmlMultiversalLightweightPrototypeContainer ___sharedWorkerPrototype = new CHtmlMultiversalLightweightPrototypeContainer();
            ___sharedWorkerPrototype.___prototypeName = "SharedWorker";
            ___sharedWorkerPrototype.___multiversalClassType = IMutilversalObjectType.SharedWorker;
            ___sharedWorkerPrototype.___IsPrototype = true;
            rootPrototypeNode.___childNodes.Add(___sharedWorkerPrototype);
            rootPrototypeNode.___SharedWorkerPrototypeWeakReference = new WeakReference(___sharedWorkerPrototype, false);

            CHtmlDomTokenList ___domtokenListPrototype = new CHtmlDomTokenList();
            ___domtokenListPrototype.___IsPrototype = true;
            ___domtokenListPrototype.___multiversalClassType = IMutilversalObjectType.DOMTokenList;
            rootPrototypeNode.___childNodes.Add(___domtokenListPrototype);
            rootPrototypeNode.___DOMTokenListWeakReference = new WeakReference(___domtokenListPrototype, false);

            CHtmlElement ___activeXObjectPrototype = new CHtmlElement();
            ___activeXObjectPrototype.___SetTagNameOnly("Object");
            ___activeXObjectPrototype.___elementTagType = CHtmlElementType.OBJECT;
            ___activeXObjectPrototype.___multiversalClassType = IMutilversalObjectType.HTMLObjectElement;
            ___activeXObjectPrototype.___IsPrototype = true;
            rootPrototypeNode.___childNodes.Add(___activeXObjectPrototype);
            rootPrototypeNode.___ActiveXObjectPrototypeWeakReference = new WeakReference(___activeXObjectPrototype, false);

            CHtmlWebFile ___filePrototype = new CHtmlWebFile();

            ___filePrototype.___IsPrototype = true;
            ___filePrototype.___multiversalClassType = IMutilversalObjectType.File;
            rootPrototypeNode.___childNodes.Add(___filePrototype);
            rootPrototypeNode.___FilePrototypeWeakReference = new WeakReference(___filePrototype, false);

            CHtmlFileReader ___fileReaderPrototype = new CHtmlFileReader();
            ___fileReaderPrototype.___IsPrototype = true;
            ___fileReaderPrototype.___multiversalClassType = IMutilversalObjectType.FileReader;
            rootPrototypeNode.___childNodes.Add(___fileReaderPrototype);
            rootPrototypeNode.___FileReaderPrototypeWeakReference = new WeakReference(___fileReaderPrototype, false);

            CHtmlMultiversalLightweightPrototypeContainer timeRangesPrototype = new CHtmlMultiversalLightweightPrototypeContainer();
            timeRangesPrototype.___multiversalClassType = IMutilversalObjectType.TimeRanges;
            timeRangesPrototype.___IsPrototype = true;
            rootPrototypeNode.___childNodes.Add(timeRangesPrototype);
            rootPrototypeNode.___TimeRangesPrototypeWeakReference = new WeakReference(timeRangesPrototype, false);
            CHtmlFileList ___fileListPrototype = new CHtmlFileList();
            ___filePrototype.___IsPrototype = true;
            rootPrototypeNode.___childNodes.Add(___filePrototype);
            rootPrototypeNode.___FileListProtoTypeWeakReference = new WeakReference(___filePrototype, false);

            CHtmlBlob ___blobPrototype = new CHtmlBlob();
            ___blobPrototype.___multiversalClassType = IMutilversalObjectType.Blob;
            ___blobPrototype.___IsPrototype = true;
            rootPrototypeNode.___childNodes.Add(___blobPrototype);
            rootPrototypeNode.___BlobPrototypeWeakReference = new WeakReference(___blobPrototype, false);

            return rootPrototypeNode;
        }
        internal void ___assignElementPrototype(CHtmlElement ___element)
        {
            try
            {
                switch (___element.___elementTagType)
                {

                    case CHtmlElementType.AUDIO:
                        ___element.___prototypeWeakReference = this.___WindowPrototypeRootNode.___HTMLAudioElementPrototypeWeakReference;
                        break;
                    case CHtmlElementType.VIDEO:
                        ___element.___prototypeWeakReference = this.___WindowPrototypeRootNode.___HTMLVideoElementPrototypeWeakReference;
                        break;
                    case CHtmlElementType.CANVAS:
                        ___element.___prototypeWeakReference = this.___WindowPrototypeRootNode.___HTMLCanvasElementPrototypeWeakReference;
                        break;
                    case CHtmlElementType.IMG:
                        ___element.___prototypeWeakReference = this.___WindowPrototypeRootNode.___HTMLImageElementPrototypeWeakReference;
                        break;
                    case CHtmlElementType.TABLE:
                        ___element.___prototypeWeakReference = this.___WindowPrototypeRootNode.___HTMLTableElementPrototypeWeakReference;
                        break;
                    case CHtmlElementType.TR:
                        ___element.___prototypeWeakReference = this.___WindowPrototypeRootNode.___HTMLTableRowElementPrototypeWeakReference;
                        break;
                    case CHtmlElementType.TD:
                        ___element.___prototypeWeakReference = this.___WindowPrototypeRootNode.___HTMLTableCellElementPrototypeWeakReference;
                        break;
                    case CHtmlElementType.HTML:
                        ___element.___prototypeWeakReference = this.___WindowPrototypeRootNode.___HTMLHtmlElementPrototypeWeakReference;
                        break;
                    case CHtmlElementType.BODY:
                        ___element.___prototypeWeakReference = this.___WindowPrototypeRootNode.___HTMLBodyElementPrototypeWeakReference;
                        break;
                    case CHtmlElementType.HEAD:
                        ___element.___prototypeWeakReference = this.___WindowPrototypeRootNode.___HTMLHeadElementPrototypeWeakReference;
                        break;
                    case CHtmlElementType.LINK:
                        ___element.___prototypeWeakReference = this.___WindowPrototypeRootNode.___HTMLLinkElementPrototypeWeakReference;
                        break;
                    case CHtmlElementType.A:
                        ___element.___prototypeWeakReference = this.___WindowPrototypeRootNode.___HTMLAnchorElementPrototypeWeakReference;
                        break;
                    case CHtmlElementType.SCRIPT:
                        ___element.___prototypeWeakReference = this.___WindowPrototypeRootNode.___HTMLScriptElementPrototypeWeakReference;
                        break;
                    case CHtmlElementType.IFRAME:
                        ___element.___prototypeWeakReference = this.___WindowPrototypeRootNode.___HTMLIFrameElementPrototypeWeakReference;
                        break;
                    case CHtmlElementType.FORM:
                        ___element.___prototypeWeakReference = this.___WindowPrototypeRootNode.___HTMLFormElementPrototypeWeakReference;
                        break;
                    case CHtmlElementType.DIV:
                        ___element.___prototypeWeakReference = this.___WindowPrototypeRootNode.___HTMLDivElementPrototypeWeakReference;
                        break;
                    case CHtmlElementType.SPAN:
                        ___element.___prototypeWeakReference = this.___WindowPrototypeRootNode.___HTMLSpanElementPrototypeWeakReference;
                        break;
                    case CHtmlElementType.TEXTAREA:
                        ___element.___prototypeWeakReference = this.___WindowPrototypeRootNode.___HTMLTextAreaElementPrototypeWeakReference;
                        break;
                    case CHtmlElementType.INPUT:
                        ___element.___prototypeWeakReference = this.___WindowPrototypeRootNode.___HTMLInputElementPrototypeWeakReference;
                        break;
                    case CHtmlElementType.OPTION:
                        ___element.___prototypeWeakReference = this.___WindowPrototypeRootNode.___HTMLOptionElementPrototypeWeakReference;
                        break;
                    case CHtmlElementType.STYLE:
                        ___element.___prototypeWeakReference = this.___WindowPrototypeRootNode.___HTMLStyleElementPrototypeWeakReference;
                        break;
                }
            }
            catch
            {
                if (commonLog.LoggingEnabled)
                {
                    commonLog.LogEntry("BUGBUG! Can not assign prototoype {0}", ___element.___elementTagType);
                }
            }
            if (___element.___prototypeWeakReference == null)
            {
                ___element.___prototypeWeakReference = this.___WindowPrototypeRootNode.___HTMLElementPrototypeWeakReference;
            }
        }


        public CHtmlMultiversalScriptsHost MultiversalScriptsHost
        {
            get
            {
                if (___multiversalScriptsHost == null)
                {
                    ___multiversalScriptsHost = new CHtmlMultiversalScriptsHost();
                }
                return ___multiversalScriptsHost;
            }
        }

#if DEBUG
        private Stopwatch ___multiversalWindowTimerExuecuteTimeStopwatch = new Stopwatch();
        private Stopwatch ___multiversalWindowTimerElapsedTimeStopwatch = new Stopwatch();
#endif 
        public void CHtmlMultiversaWindowlTimer_Elapsed(object _o)
        {
          
            if (!System.Threading.Monitor.TryEnter(this.___multiHtmlCraftWindowTimerLockingObject))
            {
                return;
            }
            else
            {
                try
                {
                    if (System.Threading.Monitor.TryEnter(this.___multiHtmlCraftWindowTimerLockingObject, ___MultiversalLockTimeout))
                    {
                        try
                        {
                           
                            this.___multiHtmlCraftWindowTimer.Change(System.Threading.Timeout.Infinite, System.Threading.Timeout.Infinite);


                        }
                        finally
                        {
                            System.Threading.Monitor.Exit(this.___multiHtmlCraftWindowTimerLockingObject);
                        }
                    }
                }
                catch (Exception ex)
                {
                    if (commonLog.LoggingEnabled && commonLog.LogLevel >= 7)
                    {
                        commonLog.LogEntry("___pauseMultiHtmlCraftWindowTimer Error: {0}. but it is ok.", ex.Message);
                    }
                }
            }

#if DEBUG
            ___multiversalWindowTimerExuecuteTimeStopwatch.Start();
            if(commonLog.LoggingEnabled && commonLog.LogLevel >= 10)
            {
                ___multiversalWindowTimerElapsedTimeStopwatch.Stop();
                if (___multiversalWindowTimerElapsedTimeStopwatch.ElapsedMilliseconds > 0)
                {
                    commonLog.LogEntry("MultiversalTimer Elapsed From Last Time Time: {0} ms", ___multiversalWindowTimerElapsedTimeStopwatch.ElapsedMilliseconds);
                }
            }
#endif

                bool ___isAnyCanvasDrawn = false;
            uint ___nonPaintActivityPoint = 0;

            int ValidScriptCount = 0;
            DateTime ___dtStart = DateTime.Now;

            try
            {
                if (this.___document == null || this.___document.___Disposing)
                {
                    if (this.___multiHtmlCraftWindowTimerLockingObject != null)
                    {
                        System.Threading.Monitor.Exit(this.___multiHtmlCraftWindowTimerLockingObject);
                    }

                    this.___multiHtmlCraftWindowTimer.Dispose();
                    this.___multiHtmlCraftWindowTimer = null;
                    return;
                }


                ValidScriptCount = 0;
                ___dtStart = DateTime.Now;
                if (this.___multiHtmlCraftWindowTimer == null)
                {
                    goto TimerProcessDone;
                }
                if (this.___document.___documentTimerTickCount >= int.MaxValue)
                {
                    this.___document.___documentTimerTickCount = 10000;
                }
                this.___document.___documentTimerTickCount++;

                try
                {

                    // it may be enqueued scripts on queue which remains unprocessed status 
                    // only runs if document.readystate = complete
                    if (this.___document.___readyStateType == CHtmlReadytStateType.complete)
                    {
                        if (this.___document.___DeferredEnqueuedScriptCount > 0)
                        {
                            try
                            {

                                if (commonLog.LoggingEnabled && commonLog.LogLevel >= 8)
                                {
                                    commonLog.LogEntry("DocumentTimer ___hasInner found Queued Script Process Now...");
                                }
                                //this.___processDocumentEnqueuedScripts(EnqeueStatus.ProcessQueue);
                            }
                            catch { }
                        }
                    }
                    if (this.___document.___DocumentTimerBrandNewIDList != null && this.___document.___DocumentTimerBrandNewIDList.Count > 0)
                    {
                        this.___document.___DocumentTimerBrandNewIDList.Clear();
                    }

                    // [Do not use property value always use .Count
                    //int __CurrentEventCount =  this.___CHtmlDocumentTimerList.Count;
                    // 
                    CHtmlEventInfo timerEvt = null;
                    TimeSpan timerElapsed;
                    for (int i = this.___document.___CHtmlDocumentTimerList.Count - 1; i >= 0; i--)
                    {
                        if (this == null || this.___document.___Disposing == true || this.___document.___IsThreadAbortOccurred)
                        {
                            try
                            {
                                if (this.___multiHtmlCraftWindowTimer != null)
                                {
                                    this.___multiHtmlCraftWindowTimer = null;
                                }
                            }
                            catch { }


                            goto TimerProcessDone;
                        }
                        int ___timerkey = this.___document.___CHtmlDocumentTimerList.Keys[i];
                        if (this.___document.___DocumentTimerBrandNewIDList.ContainsKey(___timerkey))
                        {
                            // It is new created event list. do not execute one.
                            continue;
                        }

                        this.___document.___CHtmlDocumentTimerList.TryGetValue(___timerkey, out timerEvt);
                        bool ___IsInterval = false;
                        bool ___IsTimeout = false;
                        bool ___IsEventHasBeenFromLiveList = false;
                        if (timerEvt == null || timerEvt.TimerType == -1)
                            continue;
                        else
                        {
                            if (timerEvt.TimerType == 10)
                            {
                                if (timerEvt.IsCompleted == false)
                                {
                                    ___IsTimeout = true;
                                    ValidScriptCount++;
                                }
                            }
                            else if (timerEvt.TimerType == 1)
                            {
                                if (timerEvt.IsCompleted == false)
                                {
                                    ___IsInterval = true;
                                    ValidScriptCount++;
                                }
                            }
                            else
                            {
                                continue;
                            }
                        }
                        if (___IsTimeout == true && timerEvt.IsCompleted == false)
                        {
                            timerElapsed = DateTime.Now.Subtract(timerEvt.LastCallTime);
                            if (System.Math.Abs(timerElapsed.TotalMilliseconds) > timerEvt.Timeout)
                            {
                                CHtmlScriptResult scriptResult = null;
                                if (commonHTML.MAX_EVENT_RECORD_COUNT < this.___document.___scriptEventList.Count)
                                {

                                }
                                else
                                {


                                    scriptResult = new CHtmlScriptResult();

                                    scriptResult.text = string.Concat(timerEvt.Name, ' ', timerEvt, ' ', timerEvt.GetHashCode());
                                }
                                object objFunction = timerEvt.Function;
                                try
                                {
                                    this.___processTimerEvent(timerEvt);
                                    if (scriptResult != null)
                                    {
                                        scriptResult.result = 200;
                                    }


                                }
                                catch (Exception ex)
                                {
                                    if (scriptResult != null)
                                    {
                                        scriptResult.result = 500;

                                        scriptResult.resultText = "Timer Function Error " + timerEvt.ToString() + " Compile Error " + ex.Message.ToString();
                                        scriptResult.errorDetail = commonData.GetExceptionAsString(ex);

                                    }
                                }
                                if (scriptResult != null)
                                {
                                    if (commonHTML.MAX_EVENT_RECORD_COUNT > this.___document.___scriptEventList.Count)
                                    {
                                        this.___document.___scriptEventList.Add(scriptResult);
                                    }
                                }
                                else
                                {

                                }

                                timerEvt.LastCallTime = DateTime.Now;
                                timerEvt.IsCompleted = true;
                                while (this.___document.___DocumentTimerCompleteList.Count > commonHTML.MAX_TIMER_COPLETE_RECORD_COUNT)
                                {
                                    this.___document.___DocumentTimerCompleteList.RemoveAt(0);
                                }
                                this.___document.___DocumentTimerCompleteList.Add(timerEvt);
                                if (___IsTimeout == true)
                                {
                                    if (___IsEventHasBeenFromLiveList == false)
                                    {
                                        if (commonLog.LoggingEnabled && commonLog.LogLevel >= 1000)
                                        {
                                            commonLog.LogEntry("DocumentTimerLiveList Removing : {0}", ___timerkey);
                                        }

                                        this.___document.___CHtmlDocumentTimerList.Remove(___timerkey);

                                    }
                                }

                            }
                            continue;
                        }
                        if (___IsInterval == true && timerEvt.IsCompleted == false)
                        {
                            timerElapsed = DateTime.Now.Subtract(timerEvt.LastCallTime);
                            if (System.Math.Abs(timerElapsed.TotalMilliseconds) > timerEvt.Timeout)
                            {
                                bool __IntervalSuccess = false;
                                CHtmlScriptResult scriptResult = null;
                                if (commonHTML.MAX_EVENT_RECORD_COUNT < this.___document.___scriptEventList.Count)
                                {

                                }
                                else
                                {
                                    scriptResult = new CHtmlScriptResult();
                                    scriptResult.text = string.Concat(timerEvt.Name, ' ', timerEvt, ' ', timerEvt.GetHashCode());
                                    scriptResult.Url = this.___document.___URL;
                                }
#if DEBUG
                                Stopwatch? ___MultiversalFunctionExecuteTimerStopwatch = null;
                                ___MultiversalFunctionExecuteTimerStopwatch  = new Stopwatch();
                                ___MultiversalFunctionExecuteTimerStopwatch.Start();
#endif
                                object objFunction = timerEvt.Function;

                                try
                                {
                                    if (objFunction != null)
                                    {
                                        switch (objFunction)
                                        {
                                            case Microsoft.ClearScript.ScriptObject jsV8Func:
                                                {
                                                    IMultiversalScriptScope multiversalScriptScope = this.MultiversalScriptsHost.defaultScriptScope;
                                                    if(multiversalScriptScope != null)
                                                    {
                                                        IMultiversalScriptProcessor scriptProcessor = multiversalScriptScope.getMultiversalScriptProcessor();
                                                        if(scriptProcessor != null)
                                                        {
                                                            // V8Function With no arguments
                                                            scriptProcessor.callfunction(jsV8Func, null);
                                                        }
                                                        else
                                                        {
                                                            if (commonLog.LoggingEnabled && commonLog.LogLevel >= 5)
                                                            {
                                                                commonLog.LogEntry("MultiversalScriptProcessor is null for ScriptObject {0} {1} {2}", timerEvt.Name, timerEvt.TimerType, timerEvt.GetHashCode());
                                                            }
                                                        }

                                                    }

                                                    __IntervalSuccess = true;
                                                }
                                                break;
                                            case System.String objStringFunction:
                        
                                                {
                                                    // It is string function
                                                    if (commonLog.LoggingEnabled && commonLog.LogLevel >= 5)
                                                    {
                                                        commonLog.LogEntry("TODO: Processing Timer Event as string {0} {1} {2}", timerEvt.Name, timerEvt.TimerType, timerEvt.GetHashCode());
                                                    }
                                                }
                                                break;
                                            default:
                                                {
                                                    ___processFunctionObject(objFunction.GetType().FullName, objFunction);
                                                    __IntervalSuccess = true;
                                                }
                                                break;
                                        }
                                        scriptResult.result = 200;



                                    }
                                    else
                                    {
                                        scriptResult.result = 500;
                                        scriptResult.resultText = "Timer Function is null";
                                    }
                                }
                                catch (Exception ex)
                                {
                                    __IntervalSuccess = false;
                                    if (scriptResult != null)
                                    {
                                        scriptResult.result = 500;


                                        scriptResult.resultText = string.Format("Script Onload Segment '{0}' Compile Error {1}", timerEvt, ex.Message);

                                    }
                                }
#if DEBUG
                                ___MultiversalFunctionExecuteTimerStopwatch.Stop();
                                if (commonLog.LoggingEnabled && commonLog.LogLevel >= 10)
                                {
                                    commonLog.LogEntry("MultiversalTimer Function Execute Elapsed Time: {0} ms", ___MultiversalFunctionExecuteTimerStopwatch.ElapsedMilliseconds);
                                }
#endif
                                if (scriptResult != null)
                                {
                                    if (commonHTML.MAX_EVENT_RECORD_COUNT > this.___document.___scriptEventList.Count)
                                    {
                                        this.___document.___scriptEventList.Add(scriptResult);
                                    }
                                }

                                if (__IntervalSuccess == true)
                                {
                                    timerEvt.LastCallTime = DateTime.Now;
                                    // Do not set is Complete here because timer may cleared during script
                                    //timerEvt.IsCompleted = false;
                                }
                                else
                                {
                                    // If it is unsuccessfull , it complete to true no more exection
                                    timerEvt.LastCallTime = DateTime.Now;
                                    timerEvt.IsCompleted = true;
                                    while (this.___document.___DocumentTimerCompleteList.Count > commonHTML.MAX_TIMER_COPLETE_RECORD_COUNT)
                                    {
                                        this.___document.___DocumentTimerCompleteList.RemoveAt(0);
                                    }
                                    this.___document.___DocumentTimerCompleteList.Add(timerEvt);
                                    if (commonLog.LoggingEnabled && commonLog.LogLevel >= 1000)
                                    {
                                        commonLog.LogEntry("DocumentTimerLiveList Removing : {0}", ___timerkey);
                                    }

                                    this.___document.___CHtmlDocumentTimerList.Remove(___timerkey);
                                }
                            }
                            continue;
                        }

                    }
                }
                catch (Exception ex)
                {
                    if (commonLog.LoggingEnabled && commonLog.LogLevel >= 5)
                    {
                        commonLog.LogEntry("DocumentTimer_Elapsed Error. ", ex);
                    }
                }

                if (this.___document.___CanvasContextElement2DDrawingPendingList != null && this.___document.___CanvasContextElement2DDrawingPendingList.Count > 0)
                {

                    this.___drawCanvasCreatedElements(this.___document);
                    ___isAnyCanvasDrawn = true;
                    ___nonPaintActivityPoint++;
                }


                if (ValidScriptCount == 0)
                {
                    if (this.___document.___documentTimerTickCount >= 5)
                    {
                        if (this.___document.___CHtmlDocumentTimerList != null && this.___document.___CHtmlDocumentTimerList.Count > 0)
                        {
                            goto TimerProcessDone;
                        }
                        if (commonLog.LoggingEnabled && commonLog.LogLevel >= 3)
                        {
                            commonLog.LogEntry("No Event DocumentTimer should process...");
                        }
                        if (this.___multiHtmlCraftWindowTimer != null)
                        {
                            this.___multiHtmlCraftWindowTimer.Dispose();
                            this.___multiHtmlCraftWindowTimer = null;
                        }
                        this.___document.StoreCookieListIfUpdated();
                        goto TimerProcessDone;
                    }

                }
                else
                {
                    TimeSpan tpSpan = DateTime.Now.Subtract(___dtStart);
                    if (tpSpan.TotalSeconds >= commonHTML.MAX_DOCUMENT_TIMER_TIMEOUT_SECONDS)
                    {
                        if (commonLog.LoggingEnabled && commonLog.LogLevel >= 10)
                        {
                            commonLog.LogEntry("DocumentTimer tooks long to complete. Disable Doucument Timer From now on...");
                        }

                        try
                        {

                            if (this.___multiHtmlCraftWindowTimer != null)
                            {
                                this.___multiHtmlCraftWindowTimer.Dispose();
                                this.___multiHtmlCraftWindowTimer = null;
                            }
                            this.___document.StoreCookieListIfUpdated();
                        }
                        catch { }

                        goto TimerProcessDone;
                    }
                    else
                    {
                        // There is timer to process

                    }
                }
                //WaitForNextLoop:
                if (this == null || this.___IsDispoing == true || this.___document == null || this.___multiHtmlCraftWindowTimer == null)
                {
                    goto TimerProcessDone;
                }




            TimerProcessDone:
                if (false) {; }
            }
            catch (System.Threading.ThreadAbortException)
            {
                // just cont

            }
            catch (Exception ex)
            {
                if (ex is System.Threading.ThreadAbortException)
                {
                    if (commonLog.LoggingEnabled && commonLog.LogLevel >= 30)
                    {
                        commonLog.LogEntry("DocumentTimerThread_Elapsed Thread Abort. It is ok!");
                    }

                }
                else if (commonLog.LoggingEnabled && commonLog.LogLevel >= 5)
                {
                    commonLog.LogEntry("DocumentTimerThread_Elapsed", ex);
                }
            }
            finally
            {


                System.Threading.Monitor.Exit(this.___multiHtmlCraftWindowTimerLockingObject);
                if (this.___multiHtmlCraftWindowTimer != null)
                {
                    try
                    {
                        this.___multiHtmlCraftWindowTimer.Change(16, 16);
                    }
                    catch (Exception ex)
                    {
                        if (commonLog.LoggingEnabled && commonLog.LogLevel >= 5)
                        {
                            commonLog.LogEntry("Error Changing Timer Interval", ex);
                        }
                    }
                }

#if DEBUG
                if (commonLog.LoggingEnabled && commonLog.LogLevel >= 10)
                {
                    ___multiversalWindowTimerExuecuteTimeStopwatch.Stop();
     
                    if (___isAnyCanvasDrawn == true)
                    {
                        commonLog.LogEntry("MultiversalTimer Function Elapsed Execute With CanvasDrawn: Canvas Drawn {0} ms", ___multiversalWindowTimerExuecuteTimeStopwatch.ElapsedMilliseconds);
                    }
                    else
                    {
                        commonLog.LogEntry("MultiversalTimer Function Execute Elapsed Time: {0} ms", ___multiversalWindowTimerExuecuteTimeStopwatch.ElapsedMilliseconds);
                    }
                }
                this.___multiversalWindowTimerElapsedTimeStopwatch.Reset();
                this.___multiversalWindowTimerElapsedTimeStopwatch.Start();
#endif
            }
        }
        private void ___processFunctionObject(string funcTimerObjectFullName, object funcObject)
        {
            bool ___isFunctionInvoked = false;
            switch (funcTimerObjectFullName)
            {

                case "Microsoft.ClearScript.V8.V8ScriptItem+V8ScriptObject":
                    {
                        Microsoft.ClearScript.ScriptObject __scriptObjct = funcObject as Microsoft.ClearScript.ScriptObject;
                        if (__scriptObjct != null)
                        {
                            if (commonLog.LoggingEnabled)
                            {
                                commonLog.LogEntry($"V8ScriptObject is exists as {__scriptObjct}");
                            }
                            __scriptObjct.Invoke(false);
                            break;
                        }
                        else
                        { 
                        dynamic jsV8Func = funcObject;
                    }
                        try
                        {
                            // V8Function With no arguments
                        
                            ___isFunctionInvoked = true;
                            // Incase of V8ScriptObject, you can pass arguments like this:
                            // jsV8Func(arg1, arg2, ...);
                        }
                        catch (Exception ex)
                        {
                            
                            if (commonLog.LoggingEnabled)
                                commonLog.LogEntry("V8ScriptObject invoke error: " + ex.Message);
                        }
                    }

                    break;
                case "NiL.JS.Core.Functions.SimpleFunction":
                case "NiL.JS.Core.Functions.Function":
                case "NiL.JS.Core.Functions.MethodGroup":
                    {
                        try
                        {
                          
                            IMultiversalScriptScope multiversalScriptScope = this.MultiversalScriptsHost.defaultScriptScope;
                            if (multiversalScriptScope != null)
                            {
                                IMultiversalScriptProcessor scriptProcessor = multiversalScriptScope.getMultiversalScriptProcessor();
                                if (scriptProcessor != null)
                                {
                                    
                                    scriptProcessor.callfunction(funcObject, new object[0]);
                                    ___isFunctionInvoked = true;
                                }
                                else
                                {
                                    if (commonLog.LoggingEnabled && commonLog.LogLevel >= 5)
                                    {
                                        commonLog.LogEntry("MultiversalScriptProcessor is null for NiL.JS function {0}", funcObject);
                                    }
                                }
                            }
                            else
                            {
                                if (commonLog.LoggingEnabled && commonLog.LogLevel >= 5)
                                {
                                    commonLog.LogEntry("MultiversalScriptScope is null for NiL.JS function {0}", funcObject);
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            if (commonLog.LoggingEnabled && commonLog.LogLevel >= 5)
                            {
                                commonLog.LogEntry("NiL.JS function invoke error: {0}", ex.Message);
                            }
                        }
                        break;
                    }
                case "NiL.JS.Core.JSValue":
                    {
                        try
                        {
                            NiL.JS.Core.JSValue jsValue = funcObject as NiL.JS.Core.JSValue;
                            object objValue = jsValue.Value;
                            string strValueFunc = funcObject.ToString();
                      
                            IMultiversalScriptScope multiversalScriptScope = this.MultiversalScriptsHost.defaultScriptScope;
                            if (multiversalScriptScope != null)
                            {
                                IMultiversalScriptProcessor scriptProcessor = multiversalScriptScope.getMultiversalScriptProcessor();
                                if (scriptProcessor != null)
                                {
                                    if(objValue != null)
                                    {
                                        switch (objValue.GetType().FullName)
                                        {
                                            case "NiL.JS.Core.Functions.SimpleFunction":
                                            case "NiL.JS.Core.Functions.Function":
                                            case "NiL.JS.Core.Functions.MethodGroup":
                                                scriptProcessor.callfunction(objValue);
                                                ___isFunctionInvoked = true;
                                                break;
                                        }
                                     }
                                    if(___isFunctionInvoked == false)
                                    {
                                        // try to invoke as string function name
                                        scriptProcessor.callfunction(strValueFunc, new object[0]);
                                        ___isFunctionInvoked = true;
                                    }

                                }
                                else
                                {
                                    if (commonLog.LoggingEnabled && commonLog.LogLevel >= 5)
                                    {
                                        commonLog.LogEntry("MultiversalScriptProcessor is null for NiL.JS Value {0}", funcObject);
                                    }
                                }
                            }
                            else
                            {
                                if (commonLog.LoggingEnabled && commonLog.LogLevel >= 5)
                                {
                                    commonLog.LogEntry("MultiversalScriptScope is null for NiL.JS Value {0}", funcObject);
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            if (commonLog.LoggingEnabled && commonLog.LogLevel >= 5)
                            {
                                commonLog.LogEntry("NiL.JS JSValue invoke error: {0}", ex.Message);
                            }
                        }
                    }
                    break;

            }
        }

        private void ___processTimerEvent(CHtmlEventInfo timerEvt)
        {
            if (commonLog.LoggingEnabled && commonLog.LogLevel >= 10)
            {
                commonLog.LogEntry("entering Processing Timer Event {0} hash : {1}  ManagedThreadID : {2}", timerEvt.Name, timerEvt.GetHashCode(), System.Threading.Thread.CurrentThread.ManagedThreadId);
            }
            try
            {

                if (timerEvt == null || timerEvt.Function == null)
                {
                    if (commonLog.LoggingEnabled && commonLog.LogLevel >= 5)
                    {
                        commonLog.LogEntry("Timer Event is null or Function is null. {0} hash : {1}", timerEvt.Name, timerEvt.GetHashCode());
                    }
                    return;
                }
                else
                {
                    var funcTimerObjectFullName = timerEvt.Function.GetType().FullName;
                    if (timerEvt.Function is string)
                    {
                        if (commonLog.LoggingEnabled && commonLog.LogLevel >= 5)
                        {
                            commonLog.LogEntry("TODO: Processing Timer Event as string {0} {1} {2}", timerEvt.Name, timerEvt.TimerType, timerEvt.GetHashCode());
                        }
                    }
                    else {

                        ___processFunctionObject(funcTimerObjectFullName, timerEvt.Function);
                    }
                }
            
            }

                
            




            catch (Exception ex)
            {
                if (commonLog.LoggingEnabled && commonLog.LogLevel >= 5)
                {
                    commonLog.LogEntry($"____processTimerEvent processing exception: {commonHTML.getExceptionAsString(ex)}");
                }
                throw ex;

            }
        }

        /// <summary>
        /// Set true to support ActiveXObject for IE.
        /// default: false
        /// </summary>
        /// <param name="___enabled"></param>
        public static void ___enableActiveXObjectSupportAsGlobal(bool ___enabled)
        {
            ___isActiveXObjectSupportedGlobal = ___enabled;
        }
        public void ___enableActiveXObjectSupportThisWindow(bool ___enabled)
        {
            this.___isActiveXObjectSupportedThisWindow = ___enabled;
        }
        /*
        private void ___MultiversalTimerParentChildCreation_Tick(object ___object)
        {
            if (this.___multiHtmlCraftWindowTimer == null)
            {
                return;
            }
            bool ___IsDocumentStatusNotReadyYet = false;
            bool ___IsOperationOnlyCreateControl = true;
            bool ___NeedsDiposeTimerAndExit = false;
            int ___SuccessControlCreateCount = 0;
            if (System.Threading.Monitor.TryEnter(this.___multiHtmlCraftWindowTimerLockingObject, 500) == true)
            {
                try
                {

                    this.___multiHtmlCraftWindowTimer.Change(System.Threading.Timeout.Infinite, System.Threading.Timeout.Infinite);


                    if (this.___IsDispoing == true)
                    {
                        ___NeedsDiposeTimerAndExit = true;
                    }
                    System.Windows.Forms.Control ___currentRenderingManagedControl = null;
                    if (this.___renderingTargetManagedControlWeakReference != null)
                    {
                        ___currentRenderingManagedControl = this.___renderingTargetManagedControlWeakReference.Target as System.Windows.Forms.Control;
                        if (___currentRenderingManagedControl != null)
                        {
                            if (___currentRenderingManagedControl.Disposing == true)
                            {
                                ___NeedsDiposeTimerAndExit = true;
                            }
                        }
                    }
                    try
                    {
                        if (___NeedsDiposeTimerAndExit == true)
                        {
                            if (this.___multiHtmlCraftWindowTimer != null)
                            {
                                this.___multiHtmlCraftWindowTimer.Dispose();
                                this.___multiHtmlCraftWindowTimer = null;
                            }
                            return;
                        }

                    }
                    catch (Exception ex)
                    {
                        if (commonLog.LoggingEnabled)
                        {
                           commonLog.LogEntry("CHtmlMultiversalWinow Timer Dispose", ex);
                        }
                    }
                    int ___pendingCount = 0;

                    try
                    {
                        if (this.___ChildWindowControlCreationPendingList != null)
                        {
                            ___TimerControlCreatingPendingCount++;
                            if (commonLog.LoggingEnabled && commonLog.LogLevel >= 10)
                            {
                                commonLog.LogEntry("There are {0} multiversal windows needs to be created", this.___ChildWindowControlCreationPendingList.Count);
                            }
                            Multiversal.IMultiversalHostingControlInterface ___targetRenderer = this.___renderingTargetManagedRendererStrongReference;
                            if (___targetRenderer == null && this.___renderingTargetManagedControlWeakReference != null)
                            {
                                ___targetRenderer = this.___renderingTargetManagedControlWeakReference.Target as Multiversal.IMultiversalHostingControlInterface;
                            }
                            if (___targetRenderer != null)
                            {
                                if (System.Threading.Monitor.TryEnter(this.___ChildWindowControlCreationPendingList_LockingObject, 5000))
                                {
                                    try
                                    {
                                        ___pendingCount = this.___ChildWindowControlCreationPendingList.Count;

                                        for (int i = ___pendingCount - 1; i >= 0; i--)
                                        {
                                            try
                                            {
                                                System.WeakReference ___chidWindowWeakRef = this.___ChildWindowControlCreationPendingList[i];
                                                if (___chidWindowWeakRef != null)
                                                {
                                                    CHtmlMultiversalWindow ___childMultiversalWindow = ___chidWindowWeakRef.Target as CHtmlMultiversalWindow;
                                                    if (___childMultiversalWindow != null)
                                                    {
                                                        if (___childMultiversalWindow.___ownerElementWeakReference != null)
                                                        {
                                                            CHtmlElement ___iframeElement = ___childMultiversalWindow.___ownerElementWeakReference.Target as CHtmlElement;
                                                            
                                                            if (___iframeElement != null)
                                                            {
                                                                if (___iframeElement.___IsDisposing == true)
                                                                {
                                                                    if (commonLog.LoggingEnabled && commonLog.LogLevel >= 5)
                                                                    {
                                                                        commonLog.LogEntry("child element is disposing {0}. skipping now.", ___iframeElement);
                                                                    }
                                                                    this.___ChildWindowControlCreationPendingList.RemoveAt(i);
                                                                    continue;
                                                                }
                                                                if (___iframeElement.___Document != null && ___iframeElement.___Document.___readyStateType != CHtmlReadytStateType.complete && ___iframeElement.___Document.___DocumentPaintedCount < 1)
                                                                {
                                                                    ___IsDocumentStatusNotReadyYet = true;
                                                                    break;
                                                                }

                                                                Multiversal.createControlOnMultiversalWindowRendererDelegate createDelegate = new createControlOnMultiversalWindowRendererDelegate(___targetRenderer.createControl);
                                                                System.IAsyncResult __asyncResult = ((System.Windows.Forms.Control)___targetRenderer).BeginInvoke(createDelegate, new object[] { typeof(CHtmlMultiversalRenderer), "", (int)___iframeElement.offsetWidth, (int)___iframeElement.offsetHeight, ___iframeElement.___style.___BackgroundSysColor, ___iframeElement.___style.___ForegroundSysColor, true, true, false == ___iframeElement.___IsElementVisible, false });

                                                                object ___controlResult = ((System.Windows.Forms.Control)___targetRenderer).EndInvoke(__asyncResult);
                                                                if (___controlResult != null)
                                                                {
                                                                    ___SuccessControlCreateCount++;

                                                                    this.___ChildWindowControlCreationPendingList.RemoveAt(i);
                                                                    ___childMultiversalWindow.___renderingTargetManagedRendererStrongReference = ___controlResult as CHtmlMultiversalRenderer;
                                                                    ___childMultiversalWindow.___renderingTargetManagedControlWeakReference = new WeakReference(___controlResult, false);
                                                                    ___iframeElement.___ManagedControlWeakReference = new WeakReference(___controlResult, false);

                                                                    if (___childMultiversalWindow.___renderingTargetManagedRendererStrongReference != null)
                                                                    {
                                                                        ___childMultiversalWindow.___renderingTargetManagedRendererStrongReference.setMultiversalWindow(___childMultiversalWindow);
                                                                    }
                                                                    if (___controlResult is CHtmlMultiversalRenderer)
                                                                    {
                                                                        CHtmlMultiversalRenderer ___renderer = ___controlResult as CHtmlMultiversalRenderer;
                                                                        // ==============================================
                                                                        // Now Target Child Renderer (Iframe is created)
                                                                        // If document is complete. Create Child Control
                                                                        // ==============================================
                                                                        if (___renderer != null)
                                                                        {
                                                                            if (___childMultiversalWindow.___document != null)
                                                                            {
                                                                                CHtmlDocument ___doc = ___childMultiversalWindow.___document;
                                                                                if (___doc.___IsThreadAbortOccurred == false && ___doc.___Disposing == false && ___doc.___IsOnLoadWindowDocumentCompletedCalled == true)
                                                                                {
                                                                                    if (___doc.___ManagedControlPendingElementList != null && ___doc.___ManagedControlPendingElementList.Count > 0)
                                                                                    {
                                                                                        if (commonLog.LoggingEnabled && commonLog.LogLevel >= 5)
                                                                                        {
                                                                                            commonLog.LogEntry("IFrame Window is created for {0} contains document {1} needs to create sub controls {2}", ___childMultiversalWindow, ___doc, ___doc.___ManagedControlPendingElementList.Count);
                                                                                        }
                                                                                        CHtmlMultiversalRenderer.CreateControlWithDocumentDelegate ___createControlInvoker = new CHtmlMultiversalRenderer.CreateControlWithDocumentDelegate(___renderer.createControlFromDocument);
                                                                                        ___renderer.BeginInvoke(___createControlInvoker, new object[] { ___doc });
                                                                                        // ___renderer.EndInvoke(___controlAsync);
                                                                                    }
                                                                                }

                                                                            }
                                                                        }
                                                                    }

                                                                }
                                                            }
                                                        }
                                                    }
                                                }

                                            }
                                            catch (Exception exControlAdd)
                                            {
                                                if (commonLog.LoggingEnabled && commonLog.LogLevel >= 8)
                                                {
                                                    commonLog.LogEntry("MultiversalTimer_Tick Control Add Operation Exception", exControlAdd);
                                                    // it may failed to next operation. so remove it from list
                                                 
                                                 
                                                }
                                                this.___ChildWindowControlCreationPendingList.RemoveAt(i);
                                                continue;

                                            }


                                        }
                                    }

                                    catch (Exception exLoop)
                                    {
                                        if (commonLog.LoggingEnabled && commonLog.LogLevel >= 8)
                                        {
                                            commonLog.LogEntry("MultiversalTimer_Tick Control Add Loop Exception", exLoop);
                                            // it may failed to next operation. so remove it from list

                                        }
                                    }
                                    finally
                                    {
                                        System.Threading.Monitor.Exit(this.___ChildWindowControlCreationPendingList_LockingObject);
                                    }
                                }
                            }
                            if (___SuccessControlCreateCount == ___pendingCount)
                            {
                                this.___ChildWindowControlCreationPendingList = null;
                                ___NeedsDiposeTimerAndExit = true;
                            }
                        }

                        if (___currentRenderingManagedControl != null)
                        {

                        }

                    }

                    catch
                    { }
                    finally
                    {
                        if (this.___multiHtmlCraftWindowTimer != null)
                        {
                            if (___NeedsDiposeTimerAndExit == true)
                            {
                                this.___multiHtmlCraftWindowTimer.Dispose();
                                this.___multiHtmlCraftWindowTimer = null;
                            }
                            if (this.___multiHtmlCraftWindowTimer != null)
                            {

                                if (___TimerControlCreatingPendingCount > CHtmlMultiversalWindow.___MultiversalTimerControlIntervalArray.Length - 1)
                                {

                                    if (commonLog.LoggingEnabled && commonLog.LogLevel >= 8)
                                    {
                                        commonLog.LogEntry("Multiversal Control Create Timer ___hasInner been expired. Dispose Timer...");
                                        // it may failed to next operation. so remove it from list

                                    }
                                    this.___multiHtmlCraftWindowTimer.Dispose();
                                    this.___multiHtmlCraftWindowTimer = null;

                                }
                                else
                                {
                                    if (___IsDocumentStatusNotReadyYet == true)
                                    {
                                        this.___multiHtmlCraftWindowTimer.Change(1000, 1000);
                                    }
                                    else
                                    {
                                        if (___IsOperationOnlyCreateControl == true)
                                        {
                                            this.___multiHtmlCraftWindowTimer.Change(250, CHtmlMultiversalWindow.___MultiversalTimerControlIntervalArray[___TimerControlCreatingPendingCount]);
                                        }
                                        else
                                        {
                                            this.___multiHtmlCraftWindowTimer.Change(250, 250);
                                        }
                                    }
                                }
                            }
                        }
                    }
                }

                catch (Exception exFinal)
                {
                    if (commonLog.LoggingEnabled && commonLog.LogLevel >= 8)
                    {
                        commonLog.LogEntry("Multiversal Control Create Timer final exception. ", exFinal);
                        // it may failed to next operation. so remove it from list

                    }
                }
                finally
                {
                    System.Threading.Monitor.Exit(this.___multiHtmlCraftWindowTimerLockingObject);
                }
            }
        }
         */



        public void ___resetParentMultiversalWindow(Interfaces.IMultiversalWindow ___parentWindow)
        {

            if (this.___parentMultiversalWindowWeakReference != null)
            {
                CHtmlMultiversalWindow __oldWindow = this.___parentMultiversalWindowWeakReference.Target as CHtmlMultiversalWindow;
                if (__oldWindow != null)
                {
                    if (__oldWindow.childMultiversalWindows.ContainsKey(this.GetHashCode()) == true)
                    {
                        __oldWindow.childMultiversalWindows.Remove(this.GetHashCode());
                    }
                }
                this.___parentMultiversalWindowWeakReference = null;
            }
            if (___parentWindow != null)
            {
                this.___parentMultiversalWindowWeakReference = new WeakReference(___parentWindow, false);
                ___parentWindow.___setChildMultiversalWindow(this);
                this.___WindowLevel = ___parentWindow.MultiverseWindowLevel + 1;
            }
            this.___TopMultiversalWindowWeakReference = null;
            CHtmlMultiversalWindow topWidnow = this.___getTopMultiversalWindow();
            if (topWidnow != null)
            {
                this.___TopMultiversalWindowWeakReference = new WeakReference(topWidnow, false);
            }
        }
        public CHtmlMultiversalWindow getTopMultiversalWindow()
        {
            if (this.___TopMultiversalWindowWeakReference != null)
            {
                return this.___TopMultiversalWindowWeakReference.Target as CHtmlMultiversalWindow;
            }
            else
            {
                CHtmlMultiversalWindow topWidnow = this.___getTopMultiversalWindow();
                if (topWidnow != null)
                {
                    this.___TopMultiversalWindowWeakReference = new WeakReference(topWidnow, false);
                    return this.___TopMultiversalWindowWeakReference.Target as CHtmlMultiversalWindow;
                }
            }
            return this;
        }
        /// <summary>
        /// Recalucutate Top Multiversal Window based upon parentMultiversal Winow
        /// </summary>
        /// <returns>Top Multiversal Widnow (may be this)</returns>
        private CHtmlMultiversalWindow ___getTopMultiversalWindow()
        {
            if (this.___parentMultiversalWindowWeakReference != null)
            {
                CHtmlMultiversalWindow ___parentWindow = this.___parentMultiversalWindowWeakReference.Target as CHtmlMultiversalWindow;
                if (___parentWindow == null)
                {
                    return this;
                }
                else
                {
                    int ___LookupCount = 0;
                    while (___parentWindow != null)
                    {
                        ___LookupCount++;
                        if (___LookupCount > 16)
                        {
                            if (commonLog.LoggingEnabled && commonLog.LogLevel > 0)
                            {
                                commonLog.LogEntry("there is top Multiversal Widnow may be too deep. returns {0}", ___parentWindow);
                            }
                            return ___parentWindow;
                        }
                        if (___parentWindow.___parentMultiversalWindowWeakReference != null)
                        {
                            ___parentWindow = ___parentWindow.___parentMultiversalWindowWeakReference.Target as CHtmlMultiversalWindow;
                            continue;
                        }
                        else
                        {
                            // Top Window is normally does not change.
                            // We should create weak reference for next search.

                            return ___parentWindow;
                        }
                    }
                }
            }
            return null;
        }
#if use_rhino
        /// <summary>
        /// This function is copy interpreted function property 
        /// specially used for setting 'caller' in Jquery 1.7.2 StorageManager
        /// </summary>
        /// <param name="___originProperty"></param>
        /// <param name="___targetProperty"></param>
        /// <param name="___interpretedFunction"></param>
        private void ___copyCallerToFunctionInstanceSpecial(string ___originProperty, string ___targetProperty, org.mozilla.javascript.Function ___interpretedFunction)
        {
            try
            {
                object objCaller = ___interpretedFunction.get(___targetProperty, ___interpretedFunction);
                object objGetInstance = ___interpretedFunction.get(___originProperty, ___interpretedFunction);
                if (objCaller == org.mozilla.javascript.UniqueTag.NOT_FOUND && objGetInstance is org.mozilla.javascript.Function)
                {
                    ___interpretedFunction.put(___targetProperty, ___interpretedFunction, objGetInstance);
                    if (commonLog.LoggingEnabled &&commonLog.LogLevel >= 10)
                    {
                       commonLog.LogEntry("performed ___copyCallerToFunctionInstanceSpecial({0}, {1}, {2})  ", ___originProperty, ___targetProperty, objGetInstance);
                    }
                }
            }
            catch (Exception ex)
            {
                if (commonLog.LoggingEnabled &&commonLog.LogLevel >= 10)
                {
                   commonLog.LogEntry("___copyCallerToFunctionInstanceSpecial() Exception.  ", ex);
                }
            }
        }
#endif
        public object get(params object[] ___nameArgs)
        {
            return this.____get_Inner(___nameArgs);
        }

        internal object ____get_Inner(params object[] ___nameArgs)
        {

            object __objectInList;
            string ___name = "";
            if (___nameArgs != null && ___nameArgs.Length > 0)
            {
                if (___nameArgs[0] != null)
                {
                    ___name = ___nameArgs[0].ToString();
                }
            };
            if(___name == "[undefined]" || ___name == "undefined" || string.IsNullOrEmpty(___name))
            {
                // it maybe binder bug to get object with underfinged, just ignore currently.
                 return null;
            }

#if DEBUG
            if (commonLog.LoggingEnabled && commonLog.LogLevel >= 5)
            {
                commonLog.LogEntry($"{this} CHtmlMultiversalWindow entering ___get_Inner('{___name} args: {string.Join(", ", ___nameArgs)}')");

            }
#endif
            try
            {
                switch (___name)
                {
                    case "cordova":
                    case "ejecta":
                    case "requestFileSystem":
                        return null; 

                    case "devicePixelRatio":
                        return 1.0;
                    case "screen":
                        return this.___screen;

                    case "CanvasRenderingContext2D":
                        return new CHtmlCanvasContext2D();

                    case "WebGLRenderingContext":
                        return new CHtmlWebGLRenderingContext();

                    case "FileList":
                        return new CHtmlFileList();

                    default:
                        
                        break;
                }
            } catch (Exception ex)
            {
                if (commonLog.LoggingEnabled && commonLog.LogLevel >= 3)
                {
                    commonLog.LogEntry("CHtmlMultiversalWindow ___getInner switch error ", ex);
                }
            }
            try
            {
                if (this.___WindowsPropertiesList != null && this.___WindowsPropertiesList.TryGetValue(___name, out __objectInList) == true)
                {

                    /*
                        if (commonLog.LoggingEnabled &&commonLog.LogLevel >= 1000)
                        {
                           commonLog.LogEntry("{0}.___getInner(\'{1}\') found {2}", this, ___name, __objectInList);
                        }
                        if (___name.Length == 14 && string.Equals(___name, "StorageManager", StringComparison.Ordinal) == true)
                        {
                            if ((__objectInList is org.mozilla.javascript.Undefined) == false)
                            {
                                ___copyCallerToFunctionInstanceSpecial("getInstance", "caller", __objectInList as org.mozilla.javascript.Function);
                            }
                        }
                    */
                    return __objectInList;
                }

            }
            catch (Exception ex)
            {
                if (commonLog.LoggingEnabled && commonLog.LogLevel >= 3)
                {
                    commonLog.LogEntry("CHtmlMultiversalWindow ___getInner error ", ex);
                }
            }


            // CHtmlMultiversalRenderer ___currentRenderer = null;

            // ============================
            // final values check.
            // ============================

            switch (___name)
            {
                case "id":
                    if (string.IsNullOrEmpty(this.___id) == false)
                    {
                        return this.___id;
                    }
                    else
                    {
                        return "";
                    }
                case "execScript": // IE11 depriciated window.execScript(). IE Only old feature
                case "nodeType":
                    return MultiversalUniqueTag.UniqueType.Undefined;
                case "name":
                    if (string.IsNullOrEmpty(this.___name) == false)
                    {
                        return this.___name;
                    }
                    else
                    {
                        return "";
                    }


                //   case "History":
                //         return this.___WindowPrototypeRootNode.___HistoryPrototypeWeakReference.Target;
                // case "Event":
                //    return this.___WindowPrototypeRootNode.___EventPrototypeWeakReference.Target;
                //case "Screen":
                //   return this.___WindowPrototypeRootNode.___ScreenPrototypeWeakReference.Target;
                // case "Element":
                //    return this.___WindowPrototypeRootNode.___ElementPrototypeWeakReference.Target;
                //   case "Navigator":
                //        return this.___WindowPrototypeRootNode.___NavigatorPrototypeWeakReference.Target;

                //   case "Clipboard":
                //       return this.___WindowPrototypeRootNode.___ClipboardWeakReference.Target;
                //  case "Node":
                //     return this.___WindowPrototypeRootNode;
                case "XPathResult":
                    return this.___WindowPrototypeRootNode.___XPathResultPrototypeWeakReference.Target;
                case "StyleSheet":
                    return this.___WindowPrototypeRootNode.___StyleSheetPrototypeWeakReference.Target;
                case "CSSStyleSheet":
                    return this.___WindowPrototypeRootNode.___CSSStyleSheetPrototypeWeakReference.Target;
                case "clipboardData":
                    return null;
                case "devicePixelRatio":
                    return (double)0.85;
                case "status":
                case "defaultStatus":
                    return this.___WindowStatusString;
                case "top":
                    if (this.___TopMultiversalWindowWeakReference != null)
                    {
                        return this.___TopMultiversalWindowWeakReference.Target as CHtmlMultiversalWindow;
                    }
                    else
                    {
                        if (commonLog.LoggingEnabled && commonLog.LogLevel > 1000)
                        {
                            commonLog.LogEntry("BUGBUG! there is no top Multiversal Widnow. Return this as ad hoc.");
                        }
                        return this;
                    }
                case "document":
                    return this.___document;
                case "location":
                    return this.___locationBase;

                case "length":
                    if (this.___document != null)
                    {
                        return ___document.___get_window_length_count_viaWidow();
                    }
                    return 0;
                case "frames":
                    if (this.___document != null)
                    {
                        return this.___document.___get_window_frames_viaWindow();
                    }
                    return MultiversalUniqueTag.UniqueType.Undefined;
                case "screen":
                    return null;
                case "speechSynthesis":
                    return this.___speechSynthehesis;
                case "navigator":
                case "clientInformation":
                    return this.___navigator;
                case "external":
                    return this.___external;
                case "console":
                    return this.___console;
                case "crypto":
                    return this.___crypto;
                case "closed":
                    return this.___IsWindowClosed;
                case "history":
                    return this.___history;
                case "applicationCache":
                    return null;
                case "offscreenBuffering":
                    return true;
                case "parent":
                case "parentWindow":
                    if (this.___parentMultiversalWindowWeakReference != null)
                    {
                        return this.___parentMultiversalWindowWeakReference.Target;
                    }
                    // if there is no parent explicitly set. returns current Window.
                    return this;
                case "statusbars":
                    return null;
                case "localStorage":
                    if (this.___document != null)
                    {
                        return this.___document.___get_localStorage_viaWindow();
                    }
                    return MultiversalUniqueTag.UniqueType.Undefined;
                case "sessionStorage":
                    if (this.___document != null)
                    {
                        return this.___document.___get_sessionStorage_viaWindow();
                    }
                    return MultiversalUniqueTag.UniqueType.Undefined;
                case "screenX":
                case "screenY":
                case "screenLeft":
                case "screenTop":
                    return (double)0;
                case "scrollX":
                    {
                        return 0;
                    }
                case "scrollY":
                    {
                        return 0;
                    }
                case "pageYOffset":
                    {
                        return 0;
                    }
                //break;
                case "pageXOffset":
                    {
                        return 0;
                    }
                //break;
                case "outerHeight":
                    return this.___innerHeight;

                case "outerWidth":
                    return this.___innerWidth;



                case "innerHeight":
                    return this.___innerHeight;



                case "innerWidth":
                    return this.___innerWidth;

                case "opener":
                    if (this.___parentMultiversalWindowWeakReference != null)
                    {
                        return 0;
                    }
                    return MultiversalUniqueTag.UniqueType.Undefined;
                case "frameElement":
                    if (this.___parentMultiversalWindowWeakReference != null)
                    {
                        return 0;
                    }
                    return null;
                case "personalbar":
                case "statusbar":
                case "toolbar":
                    if (commonLog.LoggingEnabled && commonLog.LogLevel >= 10)
                    {
                        commonLog.LogEntry("TODO: CHtmlMutiversalWindow {0}.___getInner(\'{1}\') returns null", this, ___name);
                    }
                    return MultiversalUniqueTag.UniqueType.Undefined;
                case commonHTML.ENGINE_SHUTDOWN_STRING:
                    return this.___IsDispoing;
                case "event":
                    return this.___event;
                case "URL":
                    return this.___WindowURLObjectInstance;
                case "performance":
                case "mozPerformance":
                case "msPerformance":
                case "webkitPerformance":
                case "oPerformance":
                    return this.___performance;
                case "exports":
                    if (this.___WindowsPropertiesList.ContainsKey("exports") == true)
                    {
                        return this.___WindowsPropertiesList["exports"];
                    }
                    else
                    {
                        return MultiversalUniqueTag.UniqueType.Undefined;
                    }
                /*
                case "orientation":
                    return Multiversal.UniqueTag.Undefined;
                 */
                case "animationStartTime":
                case "mozAnimationStartTime":
                case "msAnimationStartTime":
                case "webKitAnimationStartTime":
                    return this.___windowAnimationStartTime;
                case "undefined":
                    return MultiversalUniqueTag.UniqueType.Undefined;
            }
            if (this.___document != null)
            {
                CHtmlElement ___elementInDocID = null;
                if (this.___document.___DocumentElementIDList != null && this.___document.___DocumentElementIDList.Count > 0 && this.___document.___DocumentElementIDList.TryGetValue(___name, out ___elementInDocID) == true)
                {

                    if (commonLog.LoggingEnabled && commonLog.LogLevel >= 10)
                    {
                        commonLog.LogEntry("window {0}.___getInner(\'{1}\') found {2} in document", this, ___name, ___elementInDocID);
                    }
                    return ___elementInDocID;
                }
            }
            if(this.___multiversalScriptsHost != null && this.___multiversalScriptsHost.Count > 0)
            {
                int scriptScopeCount = this.___multiversalScriptsHost.Count;
                Interfaces.IMultiversalScriptScope? scriptScope = null;
                for (int i = 0; i < scriptScopeCount; i++)
                {
                    
                    scriptScope = this.___multiversalScriptsHost[i];
                    if(scriptScope !=null)
                    {
                        object _objValue =  getScopeValue(scriptScope, ___name);
                        if (_objValue != null)
                        {
                            return _objValue;
                            break;
                        }
                    }
                }



                /*
                var defaultScope =this.___multiversalScriptsHost.___defaultScriptScope;
                var scopeValue = getScopeValue(defaultScope, ___name);
                return scopeValue;
                */
                return null; 
            }

            if (commonLog.LoggingEnabled && commonLog.LogLevel >= 10)
            {
                commonLog.LogEntry("called {0}.___getInner(\'{1}\') returns null...", this, ___name);
            }
            return MultiversalUniqueTag.UniqueType.Not_Found;
        }
        internal static object getScopeValue(Interfaces.IMultiversalScriptScope scope, string name)
        {
              return scope.ScopeGet(name);
        }
        /*
        public object get(int ___index)
        {
            if (___index >= 0 && this.___WindowsPropertiesList.Count > ___index)
            {
                return this.___WindowsPropertiesList.Values[___index];
            }

            return MultiversalUniqueTag.UniqueType.Not_Found;
        }
        */
        public void Dispose()
        {
            this.___IsDispoing = true;
            this.___CleanUp();
            GC.SuppressFinalize(this);
        }
        public void delete(string ___name)
        {
            try
            {
                if (this.___WindowsPropertiesList != null)
                {
                    this.___WindowsPropertiesList.Remove(___name);
                }
                else
                {
                    if (commonLog.LoggingEnabled && commonLog.LogLevel >= 10)
                    {
                        commonLog.LogEntry("CHtmlMultiversalWindow.delete({0}) skip because there is no container.", ___name);
                    }
                }
            }
            catch (Exception exDelete)
            {
                if (commonLog.LoggingEnabled && commonLog.LogLevel >= 10)
                {
                    commonLog.LogEntry("CHtmlMultiversalWindow.delete() exception", exDelete);
                }
            }

        }
        public void delete(int ___index)
        {
            bool ___isDeleteByIndexSuccess = false;
            try
            {
                if (this.___WindowsPropertiesList != null)
                {
                    if (___index >= 0 && this.___WindowsPropertiesList.Count > ___index)
                    {
                        this.___WindowsPropertiesList.RemoveAt(___index);
                        ___isDeleteByIndexSuccess = true;
                    }
                }
            }
            catch (Exception exDelete)
            {
                if (commonLog.LoggingEnabled && commonLog.LogLevel >= 10)
                {
                    commonLog.LogEntry("CHtmlMultiversalWindow.delete() exception", exDelete);
                }
            }
            if (___isDeleteByIndexSuccess == false)
            {
                if (commonLog.LoggingEnabled && commonLog.LogLevel >= 10)
                {
                    commonLog.LogEntry("CHtmlMultiversalWindow.delete({0}) skipped.", ___index);
                }
            }
        }
        public object hasOwnProperty(object[] args)
        {
            int argsLen = 0;
            if (args != null)
            {
                argsLen = args.Length;
            }
            if (commonLog.LoggingEnabled && commonLog.LogLevel >= 10)
            {
                commonLog.LogEntry("CHtmlMultiversalWindow.hasOwnProperty({0}:len:{1}) called", args, argsLen);
            }

            return (object)this.has(___name);
        }
        public void set(params object[] args)
        {
            if (commonLog.LoggingEnabled && commonLog.LogLevel >= 5)
            {
                commonLog.LogEntry($"{this} CHtmlMultiversalWindow.set({0}) called", args);
            }
            
        }
        public void put(params object[] args)
        {
            if (commonLog.LoggingEnabled && commonLog.LogLevel >= 5)
            {
                commonLog.LogEntry($"{this} CHtmlMultiversalWindow.put({0}) called", args);
            }

        }
        public void setPrototype(object ___prototype)
        {
            if (commonLog.LoggingEnabled && commonLog.LogLevel >= 5)
            {
                commonLog.LogEntry("CHtmlMultiversalWindow.setPrototype({0}) called", ___prototype);
            }
        }   
        public bool has(string ___name)
        {   if(commonLog.LoggingEnabled && commonLog.LogLevel >= 10)
          
           {
                commonLog.LogEntry("CHtmlMultiversalWindow.has(\'{0}\') called", ___name);
            }
            switch (___name)
            {
                case "window":
                case "event":
                case "console":
                case "external":
                case "screen":
                case "parent":
                case "top":
                case "closed":
                case "defaultStatus":
                case "document":
                case "frames":
                case "frameElement":
                case "history":
                case "length":
                case "location":
                case "name":
                case "navigator":
                case "opener":
                case "innerHeight":
                case "innerWidth":
                case "outerHeight":
                case "outerWidth":
                case "pageXOffset":
                case "pageYOffset":
                case "screenX":
                case "screenY":
                case "status":
                case "offscreenBuffering":
                case "statusbar":
                case "toolbar":
                case "scrollbars":
                case "screenLeft":
                case "screenTop":
                case "scrollX":
                case "scrollY":
                case "clientInformation":
                case "localStorage":
                case "sessionStorage":
                case "locationbar":
                case "performance":
                case "mozPerformance":
                case "msPerformance":
                case "webkitPerformance":
                case "oPerformance":
                case "parentWindow":
                case "URL":
                case "devicePixelRatio":
                case "clipboadData":
                case "animationStartTime":
                case "mozAnimationStartTime":
                case "msAnimationStartTime":
                case "webKitAnimationStartTime":
                case "StyleSheet":
                case "CSSStyleSheet":
                case "CanvasRenderingContext2D":
                case "applicationCache":
                case "XPathResult":
                case "crypto":
                    return true;
                default:
                    break;
            }
            if (this.___WindowsPropertiesList != null)
            {
                return this.___WindowsPropertiesList.ContainsKey(___name);
            }
            else
            {
                return false;
            }
        }
        public bool has(int ___index)
        {
            if (___index >= 0 && this.___WindowsPropertiesList != null && this.___WindowsPropertiesList.Count > ___index)
            {
                return true;
            }
            return false;
        }

        public bool isRenderingMultiversalRendererControlSet()
        {
            if (this.___renderingTargetManagedControlWeakReference != null)
            {
                return true;
            }
            return false;

        }
        public object[] getIds()
        {
            string[] propNames = new string[this.___WindowsPropertiesList.Count];
            this.___WindowsPropertiesList.Keys.CopyTo(propNames, 0);
            return propNames;
        }
        public List<string> getPropertyListKeys()
        {
            string[] strKeys = new string[this.___WindowsPropertiesList.Count];
            List<string> listStr = new List<string>();
            foreach (string strKey in this.___WindowsPropertiesList.Keys)
            {
                listStr.Add(strKey);
            }
            return listStr;
        }
        public void put(string ___name, Object ___val)
        {
            switch (___name)
            {
                case "defaultStatus":
                case "status":
                    this.___WindowStatusString = commonHTML.GetStringValue(___val);
                    return;
                case "name":
                    this.___windowName = commonHTML.GetStringValue(___val);
                    return;
                case "location":
                    if (commonHTML.IsObjectStringType(___val))
                    {
                        this.___locationBase.href = commonHTML.GetStringValue(___val);
                    }
                    return;
                case "closed":
                case "console":
                case "navigator":
                case "screen":
                case "document":
                case "external":
                case "screenX":
                case "screenY":
                case "pageYOffset":
                case "pageXOffset":
                case "opener":
                case "parent":
                case "window":
                case "top":
                case "event":
                case "history":
                    if (commonLog.LoggingEnabled && commonLog.LogLevel >= 10)
                    {
                        commonLog.LogEntry("stange. trying {0}.put(\'{1}\') = {2}", this, ___name, ___val);
                    }
                    return;
                default:
                    break;

            }
            if (commonLog.LoggingEnabled && commonLog.LogLevel >= 10)
            {
                commonLog.LogEntry("{0}.put(\'{1}\') = {2}", this, ___name, ___val);
            }
            /*
            if (___val is org.mozilla.javascript.IdFunctionObject)
            {
                // ==================================================
                // Following code is to avoid put Rhino Native Object into Multiversal properties
                // They should be stored in Rhino base scope. not in multiveral properties.
                // ==================================================
                switch (___name)
                {
                    case "RegExp":
                    case "ArrayBuffer":
                    case "Float32Array":
                    case "Float64Array":
                    case "Int8Array":
                    case "Int16Array":
                    case "Int32Array":
                    case "Uint8Array":
                    case "Uint16Array":
                    case "Uint32Array":
                    case "Uint8ClampedArray":
                         IMultiversalScriptProcessor processor =  this.getMultiversalScriptProcessorByScriptObjectType("");
                         processor.put(___name, ___val);
                         return;
                }
            }
             */

            try
            {
                if (this.___WindowsPropertiesList != null)
                {
                    if (System.Threading.Monitor.TryEnter(this.___WindowPropertiesLockingObject, ___MultiversalLockTimeout))
                    {
                        try
                        {

                            this.___WindowsPropertiesList[___name] = ___val;
                        }
                        catch (Exception ex)
                        {
                            if (commonLog.LoggingEnabled && commonLog.LogLevel >= 1)
                            {
                                commonLog.LogEntry("___WindowsPropertiesList{0}.put(\'{1}\') = {2} error", ex);
                            }
                        }
                        finally
                        {
                            System.Threading.Monitor.Exit(___WindowPropertiesLockingObject);
                        }
                    }
                    else
                    {

                        this.___WindowsPropertiesList[___name] = ___val;
                        if (commonLog.LoggingEnabled && commonLog.LogLevel >= 1)
                        {
                            commonLog.LogEntry("___WindowsPropertiesList{0}.put(\'{1}\') = {2} lock failed", this, ___name, ___val);
                        }
                    }
                }
                else
                {
                    if (commonLog.LoggingEnabled && commonLog.LogLevel >= 1)
                    {
                        commonLog.LogEntry("___WindowsPropertiesList{0}.put(\'{1}\') = {2} sored object not found", this, ___name, ___val);
                    }

                }

            }
            catch (Exception exPut)
            {
                if (commonLog.LoggingEnabled && commonLog.LogLevel >= 1)
                {
                    commonLog.LogEntry("put() Excpetion", exPut);
                }
                try
                {
                    this.___WindowsPropertiesList[___name] = ___val;
                }
                catch { }
            }
        }
        public void put(int ___index, Object ___val)
        {
            try
            {
                if (this.___WindowsPropertiesList != null)
                {
                    if (System.Threading.Monitor.TryEnter(this.___WindowPropertiesLockingObject, ___MultiversalLockTimeout))
                    {
                        try
                        {
                            this.___WindowsPropertiesList.Values[___index] = ___val;
                        }
                        finally
                        {
                            System.Threading.Monitor.Exit(___WindowPropertiesLockingObject);
                        }
                    }
                    else
                    {

                        this.___WindowsPropertiesList.Values[___index] = ___val;
                        if (commonLog.LoggingEnabled && commonLog.LogLevel >= 1)
                        {
                            commonLog.LogEntry("___WindowsPropertiesList{0}.put(\'{1}\') = {2} lock failed", this, ___index, ___val);
                        }
                    }
                }
                else
                {
                    if (commonLog.LoggingEnabled && commonLog.LogLevel >= 1)
                    {
                        commonLog.LogEntry("___WindowsPropertiesList{0}.put(\'{1}\') = {2} sored object not found", this, ___index, ___val);
                    }
                }
            }
            catch (Exception exPut)
            {
                try
                {
                    this.___WindowsPropertiesList.Values[___index] = ___val;
                }
                catch (Exception ex2)
                {
                    if (commonLog.LoggingEnabled && commonLog.LogLevel >= 1)
                    {
                        commonLog.LogEntry("put() Excpetion", ex2);
                    }
                }
                if (commonLog.LoggingEnabled && commonLog.LogLevel >= 1)
                {
                    commonLog.LogEntry("put() Excpetion", exPut);
                }
            }
        }

        public static void registerMultiversalScope(Type type)
        {
            ___MultivarsalScopeTypes[type.TypeHandle] = null;
        }
        public static void removeMultiversalScope(Type type)
        {
            ___MultivarsalScopeTypes.Remove(type.TypeHandle);
        }

        public void initializeMultiversalScopes(bool isCreateStandardObjects)
        {
            int iTypeCont = ___MultivarsalScopeTypes.Count;
            for (int i = 0; i < iTypeCont; i++)
            {
                System.RuntimeTypeHandle typehandle = ___MultivarsalScopeTypes.Keys[i];
                Type type = Type.GetTypeFromHandle(typehandle);
                delegateCreateMultiversalScope ___constructor = null;
                object ___constructorObject = ___MultivarsalScopeTypes[typehandle];
                ___constructor = ___constructorObject as delegateCreateMultiversalScope;
                if (___constructor == null)
                {

                    System.Reflection.MethodInfo constructorMethod = type.GetMethod("___constructorMultiversalScope", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.Public);
                    if (constructorMethod == null)
                    {
                        //Console.WriteLine("MethodInfo {0} is found", constructorMethod);
                        ___MultivarsalScopeTypes[typehandle] = "none";
                    }
                    else
                    {
                        ___constructor = Delegate.CreateDelegate(typeof(delegateCreateMultiversalScope), null, constructorMethod) as delegateCreateMultiversalScope;
                        if (___constructor != null)
                        {
                            // Console.WriteLine("delegate {0} is created", ___constructor);
                            ___MultivarsalScopeTypes[typehandle] = ___constructor;
                        }
                    }
                }
                IMultiversalScriptScope iscope = null;
                if (___constructor != null)
                {
                    iscope = ___constructor.Invoke(this);
                }
                else
                {
                    iscope = Activator.CreateInstance(type) as IMultiversalScriptScope;
                }




                if (iscope.isDefaultMultiversalProcessor() == true)
                {
                    if (this.___MultiversalScriptScopeDefaultLanguage == null)
                    {
                        this.___MultiversalScriptScopeDefaultLanguage = iscope;
                    }
                }
                string[] strCallingNames = iscope.getMultiversalInvokeScriptNames();
                iscope.setMutilversalWindowType(this.___multiversalWindowType);
                if (commonLog.LoggingEnabled == true)
                {
                    //  iprosessor.___enableLogging(true);
                    //  iprosessor.___setLoggingLevel(commonLog.LogLevel);
                }
                if (strCallingNames != null)
                {
                    int strCallingNamesLength = strCallingNames.Length;
                    for (int s = 0; s < strCallingNamesLength; s++)
                    {
                        if (strCallingNames[s].Length > 0)
                        {
                            if (this.___MultiversalCallingNameList.ContainsKey(strCallingNames[s]) == false)
                            {
                                this.___MultiversalCallingNameList[strCallingNames[s]] = new System.WeakReference(iscope, false);
                            }
                            else
                            {

                            }
                        }
                    }
                }

                if (isCreateStandardObjects)
                {
                    iscope.initScriptEngine();
                }

            }
        }
        public IMultiversalScriptScope getMultiversalScopeByScriptType(string ___type)
        {
            if (string.IsNullOrEmpty(___type) && this.___MultiversalScriptScopeDefaultLanguage != null)
            {
                return this.___MultiversalScriptScopeDefaultLanguage;
            }
            else
            {

                System.WeakReference __ref;
                if (this.___multiversalScriptsHost.GetMultiversalScriptProcessor(___type) != null)
                {
                    if (this.___MultiversalCallingNameList.TryGetValue(___type, out __ref) == true)
                    {
                        IMultiversalScriptScope __scope = __ref.Target as IMultiversalScriptScope;
                        if (__scope != null)
                        {
                            return __scope;
                        }
                    }

                }

            }
            return null;
        }
        public IMultiversalScriptProcessor getMultiversalScriptProcessorByScriptObjectType(Type ___type)
        {
            IMultiversalScriptProcessor  ___processor = this.___multiversalScriptsHost.GetMultiversalScriptProcessor("text/javacript");
            if (___processor != null)
            {
                return ___processor;
            }
            return null;
        }
        public IMultiversalScriptScope getMultiversalScopeByName(string scopename)
        {
            IMultiversalScriptScope iscope;
            if (this.___MultiversalScopeList.TryGetValue(scopename, out iscope) == true) {
                return iscope;
            }
            throw new NullReferenceException($"Multiversal Scope Interpretor {scopename} is not supported/registered");
        }
        public int ___getMultiversalWindowLevel()
        {
            return this.___WindowLevel;
        }
        /// <summary>
        /// Register Prototpe constuctor function into Multipversal
        /// </summary>
        /// <param name="___protoFunction">IPrototypeFuctioin object</param>
        public void registerPrototypeObject(IPrototypeFunction ___protoFunction)
        {
            //Console.WriteLine("registerPrototypeFunction {0}", ___protoFunction);
            if (___protoFunction == null)
                return;
            try
            {
                switch (___protoFunction.multiversalClassType)
                {
                    case IMutilversalObjectType.Window:
                        ___protoFunction.multiversal_prototype_object = this.___WindowPrototypeRootNode.___WindowPrototypeWeakReference.Target;
                        return;
                    case IMutilversalObjectType.Document:
                        ___protoFunction.multiversal_prototype_object = this.___WindowPrototypeRootNode.___DocumentPrototypeWeakReference.Target;
                        return;
                    case IMutilversalObjectType.Worker:
                        ___protoFunction.multiversal_prototype_object = this.___WindowPrototypeRootNode.___WorkerPrototypeWeakReference.Target;
                        return;
                    case IMutilversalObjectType.SharedWorker:
                        ___protoFunction.multiversal_prototype_object = this.___WindowPrototypeRootNode.___SharedWorkerPrototypeWeakReference.Target;
                        return;
                    case IMutilversalObjectType.Image:
                        ___protoFunction.multiversal_prototype_object = this.___WindowPrototypeRootNode.___HTMLImageElementPrototypeWeakReference.Target;
                        return;
                    case IMutilversalObjectType.ActiveXObject:
                        ___protoFunction.multiversal_prototype_object = this.___WindowPrototypeRootNode.___ActiveXObjectPrototypeWeakReference.Target;
                        return;

                    case IMutilversalObjectType.DOMTokenList:
                        ___protoFunction.multiversal_prototype_object = this.___WindowPrototypeRootNode.___DOMTokenListWeakReference.Target;
                        return;

                    case IMutilversalObjectType.XMLHttpRequest:
                    case IMutilversalObjectType.DOMParser:
                        ___protoFunction.multiversal_prototype_object = null;
                        return;
                    case IMutilversalObjectType.HTMLAudioElement:
                        ___protoFunction.multiversal_prototype_object = this.___WindowPrototypeRootNode.___HTMLAudioElementPrototypeWeakReference.Target;
                        return;

                    case IMutilversalObjectType.HTMLVideoElement:
                        ___protoFunction.multiversal_prototype_object = this.___WindowPrototypeRootNode.___HTMLVideoElementPrototypeWeakReference.Target;
                        return;
                    /*
                    case IMutilversalObjectType.Screen:
                        ___protoFunction.multiversal_prototype_object = this.___WindowPrototypeRootNode.___ScreenPrototypeWeakReference.Target;
                        return;
                    */
                    case IMutilversalObjectType.Event:
                        ___protoFunction.multiversal_prototype_object = this.___WindowPrototypeRootNode.___EventPrototypeWeakReference.Target;
                        return;
                    case IMutilversalObjectType.MouseEvent:
                        ___protoFunction.multiversal_prototype_object = this.___WindowPrototypeRootNode.___MouseEventPrototypeWeakReference.Target;
                        return;

                    case IMutilversalObjectType.History:
                        ___protoFunction.multiversal_prototype_object = this.___WindowPrototypeRootNode.___HistoryPrototypeWeakReference.Target;
                        return;
                    case IMutilversalObjectType.Attr:
                        ___protoFunction.multiversal_prototype_object = this.___WindowPrototypeRootNode.___AttrProtoTypeWeakReference.Target;
                        return;
                    case IMutilversalObjectType.Navigator:
                        ___protoFunction.multiversal_prototype_object = this.___WindowPrototypeRootNode.___NavigatorPrototypeWeakReference.Target;
                        return;
                    case IMutilversalObjectType.CanvasRenderingContext2D:
                        ___protoFunction.multiversal_prototype_object = this.___WindowPrototypeRootNode.___CanvasContextPrototypeWeakReference.Target;
                        return;
                    case IMutilversalObjectType.WebGLRenderingContext:
                        ___protoFunction.multiversal_prototype_object = this.___WindowPrototypeRootNode.___CanvasWebGLRenderingContextPrototypeWeakReference.Target;
                        return;
                    case IMutilversalObjectType.AudioContext:

                        ___protoFunction.multiversal_prototype_object = this.___WindowPrototypeRootNode.___AudioContextPrototypeWeakReference.Target;
                        return;
                    case IMutilversalObjectType.AudioBufferSourceNode:
                        ___protoFunction.multiversal_prototype_object = this.___WindowPrototypeRootNode.___AudioBuuferSourceNodeWeakReference.Target;
                        return;
                    case IMutilversalObjectType.OscillatorNode:
                        ___protoFunction.multiversal_prototype_object = this.___WindowPrototypeRootNode.___AudioOscillatorNodeWeakReference.Target;
                        return;

                    case IMutilversalObjectType.Console:
                        ___protoFunction.multiversal_prototype_object = this.___WindowPrototypeRootNode.___ConsolePrototypeWeakReference.Target;
                        return;
                    case IMutilversalObjectType.KeyboardEvent:
                        ___protoFunction.multiversal_prototype_object = this.___WindowPrototypeRootNode.___KeyboardEventWeakReference.Target;
                        return;
                    /*
                    case IMutilversalObjectType.Clipboard:
                        ___protoFunction.multiversal_prototype_object = this.___WindowPrototypeRootNode.___ClipboardPrototypeWeakReference.Target;
                        return;
                    */
                    case IMutilversalObjectType.Node:
                        ___protoFunction.multiversal_prototype_object = this.___WindowPrototypeRootNode;
                        return;
                    case IMutilversalObjectType.Element:

                        ___protoFunction.multiversal_prototype_object = this.___WindowPrototypeRootNode.___ElementPrototypeWeakReference.Target;
                        return;
                    case IMutilversalObjectType.HTMLElement:
                    case IMutilversalObjectType.HTMLTextElement:
                        ___protoFunction.multiversal_prototype_object = this.___WindowPrototypeRootNode.___HTMLElementPrototypeWeakReference.Target;
                        return;
                    case IMutilversalObjectType.HTMLCollection:
                        ___protoFunction.multiversal_prototype_object = this.___WindowPrototypeRootNode.___HTMLCollectionPrototypeWeakReference.Target;
                        return;
                    case IMutilversalObjectType.NodeList:
                        ___protoFunction.multiversal_prototype_object = this.___WindowPrototypeRootNode.___NodeListPrototypeWeakReference.Target;
                        return;

                    case IMutilversalObjectType.HTMLHtmlElement:
                        ___protoFunction.multiversal_prototype_object = this.___WindowPrototypeRootNode.___HTMLHtmlElementPrototypeWeakReference.Target;
                        return;
                    case IMutilversalObjectType.HTMLBodyElement:
                        ___protoFunction.multiversal_prototype_object = this.___WindowPrototypeRootNode.___HTMLBodyElementPrototypeWeakReference.Target;
                        return;
                    case IMutilversalObjectType.HTMLImageElement:
                        ___protoFunction.multiversal_prototype_object = this.___WindowPrototypeRootNode.___HTMLImageElementPrototypeWeakReference.Target;
                        return;

                    case IMutilversalObjectType.HTMLFormElement:
                        ___protoFunction.multiversal_prototype_object = this.___WindowPrototypeRootNode.___HTMLFormElementPrototypeWeakReference.Target;
                        return;
                    case IMutilversalObjectType.HTMLDivElement:
                        ___protoFunction.multiversal_prototype_object = this.___WindowPrototypeRootNode.___HTMLDivElementPrototypeWeakReference.Target;
                        return;
                    case IMutilversalObjectType.HTMLSpanElement:
                        ___protoFunction.multiversal_prototype_object = this.___WindowPrototypeRootNode.___HTMLSpanElementPrototypeWeakReference.Target;
                        return;
                    case IMutilversalObjectType.HTMLLinkElement:
                        ___protoFunction.multiversal_prototype_object = this.___WindowPrototypeRootNode.___HTMLLinkElementPrototypeWeakReference.Target;
                        return;
                    case IMutilversalObjectType.HTMLScriptElement:
                        ___protoFunction.multiversal_prototype_object = this.___WindowPrototypeRootNode.___HTMLScriptElementPrototypeWeakReference.Target;
                        return;
                    case IMutilversalObjectType.HTMLButtonElement:
                        ___protoFunction.multiversal_prototype_object = this.___WindowPrototypeRootNode.___HTMLButtonElementPrototypeWeakReference.Target;
                        return;

                    case IMutilversalObjectType.HTMLInputElement:
                        ___protoFunction.multiversal_prototype_object = this.___WindowPrototypeRootNode.___HTMLInputElementPrototypeWeakReference.Target;
                        return;
                    case IMutilversalObjectType.HTMLOptionElement:
                        ___protoFunction.multiversal_prototype_object = this.___WindowPrototypeRootNode.___HTMLOptionElementPrototypeWeakReference.Target;
                        return;
                    case IMutilversalObjectType.HTMLOptGroupElement:
                        ___protoFunction.multiversal_prototype_object = this.___WindowPrototypeRootNode.___HTMLOptGroupElementPrototypeWeakReference.Target;
                        return;
                    case IMutilversalObjectType.HTMLSourceElement:
                        ___protoFunction.multiversal_prototype_object = this.___WindowPrototypeRootNode.___HTMLSourceElementPrototypeWeakReference.Target;
                        return;
                    case IMutilversalObjectType.HTMLSelectElement:
                        ___protoFunction.multiversal_prototype_object = this.___WindowPrototypeRootNode.___HTMLSelectElementPrototypeWeakReference.Target;
                        return;
                    case IMutilversalObjectType.HTMLCanvasElement:
                        ___protoFunction.multiversal_prototype_object = this.___WindowPrototypeRootNode.___HTMLCanvasElementPrototypeWeakReference.Target;
                        return;
                    case IMutilversalObjectType.HTMLIFrameElement:
                        ___protoFunction.multiversal_prototype_object = this.___WindowPrototypeRootNode.___HTMLIFrameElementPrototypeWeakReference.Target;
                        return;
                    case IMutilversalObjectType.HTMLBaseElement:
                        ___protoFunction.multiversal_prototype_object = this.___WindowPrototypeRootNode.___HTMLBaseElementPrototypeWeakReference.Target;
                        return;
                    case IMutilversalObjectType.HTMLFrameElement:
                        ___protoFunction.multiversal_prototype_object = this.___WindowPrototypeRootNode.___HTMLFrameElementPrototypeWeakReference.Target;
                        return;
                    case IMutilversalObjectType.HTMLAnchorElement:
                        ___protoFunction.multiversal_prototype_object = this.___WindowPrototypeRootNode.___HTMLAnchorElementPrototypeWeakReference.Target;
                        return;
                    case IMutilversalObjectType.HTMLTemplateElement:
                        ___protoFunction.multiversal_prototype_object = this.___WindowPrototypeRootNode.___HTMLTemplateElementPrototypeWeakReference.Target;
                        return;
                    case IMutilversalObjectType.HTMLUnknownElement:
                        ___protoFunction.multiversal_prototype_object = this.___WindowPrototypeRootNode.___HTMLElementPrototypeWeakReference.Target;
                        return;
                    case IMutilversalObjectType.HTMLTableElement:
                        ___protoFunction.multiversal_prototype_object = this.___WindowPrototypeRootNode.___HTMLTableElementPrototypeWeakReference.Target;
                        return;
                    case IMutilversalObjectType.HTMLTableSectionElement:
                        ___protoFunction.multiversal_prototype_object = this.___WindowPrototypeRootNode.___HTMLTableSectionElementPrototypeWeakReference.Target;
                        return;
                    case IMutilversalObjectType.HTMLTableRowElement:
                        ___protoFunction.multiversal_prototype_object = this.___WindowPrototypeRootNode.___HTMLTableRowElementPrototypeWeakReference.Target;
                        return;
                    case IMutilversalObjectType.HTMLTableCellElement:
                        ___protoFunction.multiversal_prototype_object = this.___WindowPrototypeRootNode.___HTMLTableCellElementPrototypeWeakReference.Target;
                        return;
                    case IMutilversalObjectType.HTMLTableColElement:
                        ___protoFunction.multiversal_prototype_object = this.___WindowPrototypeRootNode.___HTMLTableColElementPrototypeWeakReference.Target;
                        return;
                    case IMutilversalObjectType.HTMLObjectElement:
                        ___protoFunction.multiversal_prototype_object = this.___WindowPrototypeRootNode.___HTMLObjectElementPrototypeWeakReference.Target;
                        return;
                    case IMutilversalObjectType.HTMLTextAreaElement:
                        ___protoFunction.multiversal_prototype_object = this.___WindowPrototypeRootNode.___HTMLTextAreaElementPrototypeWeakReference.Target;
                        return;
                    case IMutilversalObjectType.HTMLAreaElement:
                        ___protoFunction.multiversal_prototype_object = this.___WindowPrototypeRootNode.___HTMLAreaElementPrototypeWeakReference.Target;
                        return;
                    case IMutilversalObjectType.HTMLHeadElement:
                        ___protoFunction.multiversal_prototype_object = this.___WindowPrototypeRootNode.___HTMLHeadElementPrototypeWeakReference.Target;
                        return;
                    case IMutilversalObjectType.HTMLUListElement:
                        ___protoFunction.multiversal_prototype_object = this.___WindowPrototypeRootNode.___HTMLUListElementPrototypeWeakReference.Target;
                        return;
                    case IMutilversalObjectType.HTMLLIElement:
                        ___protoFunction.multiversal_prototype_object = this.___WindowPrototypeRootNode.___HTMLIElementPrototypeWeakReference.Target;
                        return;
                    case IMutilversalObjectType.SVGElement:
                        ___protoFunction.multiversal_prototype_object = this.___WindowPrototypeRootNode.___SVGElementPrototypeWeakReference.Target;
                        return;
                    case IMutilversalObjectType.HTMLDataListElement:
                        ___protoFunction.multiversal_prototype_object = this.___WindowPrototypeRootNode.___HTMLDataListPrototypeWeakReference.Target;
                        return;
                    case IMutilversalObjectType.HTMLPictureElement:
                        ___protoFunction.multiversal_prototype_object = this.___WindowPrototypeRootNode.___HTMLPictureElementPrototypeWeakReference.Target;
                        return;

                    case IMutilversalObjectType.File:
                        ___protoFunction.multiversal_prototype_object = this.___WindowPrototypeRootNode.___FilePrototypeWeakReference.Target;
                        return;
                    case IMutilversalObjectType.FileReader:
                        ___protoFunction.multiversal_prototype_object = this.___WindowPrototypeRootNode.___FileReaderPrototypeWeakReference.Target;
                        return;
                    case IMutilversalObjectType.FileList:
                        ___protoFunction.multiversal_prototype_object = this.___WindowPrototypeRootNode.___FileListProtoTypeWeakReference.Target;
                        return;



                    case IMutilversalObjectType.ArrayBuffer:
                        ___protoFunction.multiversal_prototype_object = this.___WindowPrototypeRootNode.___ArrayBufferPrototypeWeakReference.Target;

                        return;
                    case IMutilversalObjectType.TypedArray:
                        ___protoFunction.multiversal_prototype_object = this.___WindowPrototypeRootNode.___TypedArrayPrototypeWeakReference.Target;
                        return;
                    case IMutilversalObjectType.Float32Array:
                        ___protoFunction.multiversal_prototype_object = this.___WindowPrototypeRootNode.___Float32ArrayPrototypeWeakReference.Target;
                        return;
                    case IMutilversalObjectType.Float64Array:
                        ___protoFunction.multiversal_prototype_object = this.___WindowPrototypeRootNode.___Float64ArrayPrototypeWeakReference.Target;
                        return;
                    case IMutilversalObjectType.Int8Array:
                        ___protoFunction.multiversal_prototype_object = this.___WindowPrototypeRootNode.___Int8ArrayPrototypeWeakReference.Target;
                        return;
                    case IMutilversalObjectType.Int16Array:
                        ___protoFunction.multiversal_prototype_object = this.___WindowPrototypeRootNode.___Int8ArrayPrototypeWeakReference.Target;
                        return;
                    case IMutilversalObjectType.Int32Array:
                    case IMutilversalObjectType.Int64Array:
                        ___protoFunction.multiversal_prototype_object = this.___WindowPrototypeRootNode.___Int32ArrayPrototypeWeakReference.Target;
                        return;
                    case IMutilversalObjectType.Uint8Array:
                        ___protoFunction.multiversal_prototype_object = this.___WindowPrototypeRootNode.___Uint8ArrayPrototypeWeakReference.Target;
                        return;
                    case IMutilversalObjectType.Uint16Array:
                        ___protoFunction.multiversal_prototype_object = this.___WindowPrototypeRootNode.___Uint16ArrayPrototypeWeakReference.Target;
                        return;
                    case IMutilversalObjectType.Uint32Array:
                        ___protoFunction.multiversal_prototype_object = this.___WindowPrototypeRootNode.___Uint32ArrayPrototypeWeakReference.Target;
                        return;
                    case IMutilversalObjectType.HTMLStyleElement:
                        ___protoFunction.multiversal_prototype_object = this.___WindowPrototypeRootNode.___HTMLStyleElementPrototypeWeakReference.Target;
                        return;
                    case IMutilversalObjectType.Blob:
                        ___protoFunction.multiversal_prototype_object = this.___WindowPrototypeRootNode.___BlobPrototypeWeakReference.Target;
                        return;

                }
            }
            catch
            {
                if (commonLog.LoggingEnabled)
                {
                    commonLog.LogEntry("BUGUBG !!!" + ___protoFunction.name + " prototype is not property assigned");
                }
                return;
            }

            if (commonLog.LoggingEnabled && commonLog.LogLevel >= 1)
            {
                commonLog.LogEntry("registerPrototypeObject(" + ___protoFunction.name + ") prototype is not assigned");
            }

        }


        /*
        public CHtmlLocationBase location
        {
            ___getInner { return this.___locationBase; }
            set
            {
                string ___strValue = commonHTML.GetStringValue(value);
                if (___strValue.Length != 0)
                {
                    this.___locationBase.assign(___strValue);
                }
            }
        }
        */
        public void ___navigateUrl(string __url, string __referer)
        {
            this.___navigateUrl(__url, __referer, null, null, false);
        }

        public void ___navigateUrl(string __url, string __referer, string __method, string __postData, bool ___asRedirect)
        {
            if (commonLog.LoggingEnabled)
            {
                commonLog.LogEntry("entering {0}.___navigateUrl({1}, {2},  {3})", this, __url, __referer, __method);
            }
            ___URL_Request_Current = __url;
            if (MAX_WINDOW_LEVEL_PERFORM_NAVIGATE < this.___WindowLevel)
            {
                if (commonLog.LoggingEnabled && commonLog.LogLevel >= 5)
                {
                    commonLog.LogEntry("CHtmlMultiversalWindow.navigate(" + __url + ") cancelled due to  this window level" + this.___WindowLevel.ToString());

                }
                return;
            }
            if (this.___Disposing)
                return;
            if (__url == null || __url.Length == 0)
                return;
            if (string.IsNullOrEmpty(this.___URL_WIP) == false)
            {
                if (string.Equals(this.___URL_WIP, __url, StringComparison.Ordinal) == true)
                {
                    if (commonLog.LoggingEnabled && commonLog.LogLevel >= 5)
                    {
                        commonLog.LogEntry("CHtmlMultiversalWindow.navigate(" + __url + ") is called multiple times for WIP URL. cancell");

                    }
                    return;
                }

            }

            if (this.___parentDocumentWeakReference != null)
            {
                CHtmlDocument __parentDocument = this.___parentDocumentWeakReference.Target as CHtmlDocument;
                if (__parentDocument != null)
                {
                    if (__parentDocument.___IsDisposing == true)
                    {
                        if (commonLog.LoggingEnabled && commonLog.LogLevel >= 8)
                        {
                            commonLog.LogEntry("Navigation will be cancelled due to owner Document is disposing...");
                        }
                        return;
                    }
                    else
                    {
                        if (string.Equals(__parentDocument.___URL, __url, StringComparison.Ordinal) == true)
                        {
                            if (commonLog.LoggingEnabled && commonLog.LogLevel >= 8)
                            {
                                commonLog.LogEntry("{0}.navigateUrl({1}) is same url of parentDocument URL. Abort!", this, __url);
                            }
                            throw new System.InvalidOperationException("Request URL is same orgin for Parent Document");
                        }
                        else
                        {
                            if (__parentDocument.___URL.Length - __url.Length <= 3)
                            {
                                string diffUrl = null;
                                if (__parentDocument.___URL.Length <= __url.Length)
                                {
                                    diffUrl = __parentDocument.___URL.Replace(__url, "");
                                }
                                else
                                {
                                    diffUrl = __url.Replace(__parentDocument.___URL, "");
                                }
                                if (string.IsNullOrEmpty(diffUrl) == false && diffUrl.Length < 3)
                                {
                                    if (commonLog.LoggingEnabled && commonLog.LogLevel >= 8)
                                    {
                                        commonLog.LogEntry("=============[Akin URL]===================== ");
                                        commonLog.LogEntry("Owner Document URL : {0} ", __parentDocument.___URL);
                                        commonLog.LogEntry("Chlild  Requested URL : {0} ", __url);
                                        commonLog.LogEntry("URL Diff                     : {0} ", diffUrl);
                                        commonLog.LogEntry("======================================== ");
                                    }
                                }
                            }
                        }
                    }
                }
            }
            this.___isWindowNavigating = true;
            if (this.___childMultiversalWindows.Count > 0)
            {
                this.___setChildMultiversalWindowNavigatingStatus();

            }

            if (this.___NavigateMethodCallCount >= int.MaxValue)
            {
                this.___NavigateMethodCallCount = 1;
            }
            else
            {
                this.___NavigateMethodCallCount++;
            }
            CHtmlUri ___uriObject = new CHtmlUri(__url);
            if (___uriObject.ProtocolType == CHtmlUriProtocolType.javascript)
            {
                if (commonLog.LoggingEnabled && commonLog.LogLevel >= 8)
                {

                    commonLog.LogEntry("Navigation will be cancelled due : " + __url);
                }
                return;
            }
            if (string.IsNullOrEmpty(___uriObject.Port) == true && ___uriObject.___IsUrlActuallyContainsPortNumberInString == true)
            {

                __url = string.Concat(___uriObject.Protocol, "//", ___uriObject.Hostname, ___uriObject.Pathname);
                if (commonLog.LoggingEnabled && commonLog.LogLevel >= 8)
                {

                    commonLog.LogEntry("RequestedUrl Contains Port 80. removed one : {0}", __url);
                }
            }

            if (___asRedirect == false)
            {
                this.___URL_Request_Current = __url;
                if (this.UrlChanged != null)
                {
                    if (this.___WindowLevel == 1)
                    {
                        this.UrlChanged(this, __url);
                    }
                }
            }



        }
        public string ___getCurrentUrl()

        {
            string? ___url = this.___URL_Request_Current;
            if (this.___URL_WIP != null && this.___URL_WIP.Length > 0)
            {
                return this.___URL_WIP;
            }

            if (commonLog.LoggingEnabled && commonLog.LogLevel >= 8)
                commonLog.LogEntry("CHtmlMultiversalWindow.___getCurrentUrl() called. returning : {0}", ___url);
        
            return ___url;
        }

        private void ___setChildMultiversalWindowNavigatingStatus()
        {
            try
            {

            }
            catch (Exception exNavigationg)
            {
                if (commonLog.LoggingEnabled && commonLog.LogLevel >= 10)
                {

                    commonLog.LogEntry("___setChildMultiversalWindowNavigatingStatus() ___hasInner exception. but cont...", exNavigationg);
                }
            }
            finally
            {
                this.___isWindowNavigating = false;
            }
        }
    



    /// <summary>
    /// If this window is navigation url is provided this flag is set TRUE
    /// After queue process complete, it this flag is FALSE.
    /// </summary>
    public bool isWindowNavigating
        {
            get
            {
                return this.___isWindowNavigating;
            }
        }

        private static string getCallingShortName(string ___language)
        {
            int pos = ___language.IndexOf('/');
            if (pos > -1)
            {
                ___language = ___language.Substring(pos);
            }
            return commonHTML.FasterToLower(___language);
        }
        public void execute(string strScript, string ___languate)
        {
            IMultiversalScriptProcessor ___processor = null;
            System.WeakReference ___weakref = null;
            if (string.IsNullOrEmpty(___languate))
            {
                ___processor = this.___MultiversalScriptScopeDefaultLanguage.getMultiversalScriptProcessor(); ;
                goto ProcessorObtained;
            }
            this.___MultiversalCallingNameList.TryGetValue(getCallingShortName(___languate), out ___weakref);
            if (___weakref != null)
            {
                IMultiversalScriptScope iscope = ___weakref.Target as IMultiversalScriptScope;
                ___processor = iscope.getMultiversalScriptProcessor();
            }
            ProcessorObtained:
            if (___processor != null)
            {
                if (___processor.multiversalscope.isInitCompleted() == false)
                {
                    ___processor.multiversalscope.initScriptEngine();
                }
                ___processor.execute(strScript);
            }
            else
            {
                throw new System.NotSupportedException(___languate + " is handler not reigstered");
            }
        }
        public void ___updateMultiversalWindowSize(double w, double  h)
        {
            this.___innerWidth = w;
            this.___innerHeight = h;
        }
        #region Function Execution Section
        public void ___executeElementEventFunction(string __eventName, CHtmlElement ___element, object ___objFunction, object[] ___args)
        {

            this.___executeEventFunction(__eventName, ___element, ___objFunction, ___args, 1);
        }
        public void ___executeDocumentEventFunction(string __eventName, object ___objFunction, object[] ___args)
        {
            this.___executeEventFunction(__eventName, null, ___objFunction, ___args, 10);
        }

        internal void ___setEventSrcElement(CHtmlWindowEvent ___eventWindow, object ___srcElement, object ___toElement)
        {
            if (___srcElement != null)
            {
                ___event.___srcElementWeakReference = new System.WeakReference(___srcElement, false);
                ___event.___currentTargetWeakReference = new WeakReference(___srcElement, false);
                if (___eventWindow != null)
                {
                    ___eventWindow.___srcElementWeakReference = new WeakReference(___srcElement, false);
                    ___eventWindow.___currentTargetWeakReference = new WeakReference(___srcElement, false);
                }
            }
            else
            {
                ___event.___srcElementWeakReference = null;
                ___event.___currentTargetWeakReference = null;
                if (___eventWindow != null)
                {
                    ___eventWindow.___currentTargetWeakReference = null;
                    ___eventWindow.___srcElementWeakReference = null;
                }
            }
            if (___toElement != null)
            {
                ___event.___toElementWeakReference = new WeakReference(___toElement, false);
                if (___eventWindow != null)
                {
                    ___eventWindow.___toElementWeakReference = new WeakReference(___toElement, false);
                }
            }
            else
            {
                ___event.___toElementWeakReference = null;
                if (___eventWindow != null)
                {
                    ___eventWindow.___toElementWeakReference = null;
                }
            }

        }
    

        public void ___executeEventFunction(string __eventName, CHtmlElement ___element, object ___objFunction, object[] ___args, int ___souceType)
        {
            CHtmlMultiversalKeyboardEventArgsSpec? ___keyboardEventArgs = null;
            CHtmlMultiversalMouseEventArgsSpec? ___mouseEventArgs = null;
            if (this.___IsDispoing == true)
            {
                return;
            }
            if (this.isWindowNavigating == true)
            {
                return;
            }
            if(___args != null && ___args.Length > 0)
            {
                switch(___args[0])
                {
                    case CHtmlMultiversalMouseEventArgsSpec mouseEventArgsSpec:
                        {     this.___event.___initMouseEventArgs(mouseEventArgsSpec); }
                        break;

                    case CHtmlMultiversalKeyboardEventArgsSpec keyboardEventArgsSpec:
                        {  
                            if(keyboardEventArgsSpec.KeyCode == 40 || keyboardEventArgsSpec.KeyCode == 38 || keyboardEventArgsSpec.KeyCode == 39 || keyboardEventArgsSpec.KeyCode == 37)
                            {
                                if(commonLog.LoggingEnabled && commonLog.LogLevel >= 8)
                                {
                                    commonLog.LogEntry($"__executeEventFunction is called with Keyboard Event Args Spec KeyCode : {keyboardEventArgsSpec.KeyCode} detected for event {__eventName}");
                                }
                            }
                            this.___event.___initKeyboardEventArgs(keyboardEventArgsSpec);
                        }

                        break;
                }
            }
            ___setEventSrcElement(this.___event, ___element, ___element);
            if (___objFunction == null)
            {
                if (commonLog.LoggingEnabled &&commonLog.LogLevel > 8)
                {
                   commonLog.LogEntry("strange... executeEventFunction() is entered, but function is null. {0} escaping.... ", ___objFunction);
                }
                return;
            }
            CHtmlScriptResult ___scriptResult = null;
            try
            {
                if (this.___document != null && this.___document.___scriptEventList != null)
                {
                    ___scriptResult = new CHtmlScriptResult();
                    ___scriptResult.Url = __eventName + " : " + ___objFunction.ToString();
                    this.___document.___scriptEventList.Add(___scriptResult);
                }
                if (commonHTML.IsObjectStringType(___objFunction) == true)
                {
                    string ___strFunction = commonHTML.GetStringValue(___objFunction);
                    int posColon = ___strFunction.IndexOf(':');
                    bool ___HasScriptName = false;
                    if (___HasScriptName) {; }
                    string ___strScriptTypeName = null;
                    if (posColon > -1)
                    {
                        ___strScriptTypeName = ___strFunction.Substring(0, posColon).Trim();
                        int ___strScriptTypeNameLength = ___strScriptTypeName.Length;
                        if (string.IsNullOrEmpty(___strScriptTypeName) == false)
                        {
                            for (int i = 0; i < ___strScriptTypeNameLength; i++)
                            {
                                if (char.IsLetterOrDigit(___strScriptTypeName[i]) == false)
                                {
                                    ___HasScriptName = false;
                                    ___strScriptTypeName = null;
                                    goto ExecuteStringFunction;
                                }
                            }
                        }
                        ___HasScriptName = true;
                        ___strFunction = ___strFunction.Substring(posColon + 1);

                    }
                ExecuteStringFunction:
                    if (string.IsNullOrEmpty(___strFunction) == false)
                    {
                        if (commonLog.LoggingEnabled && commonLog.LogLevel > 8)
                        {
                            commonLog.LogEntry(" executeEventFunction() is executing {0} {1}  for {2}", ___strFunction, ___strScriptTypeName, ___element);
                        }
                        /*
                        this.___multiversalWindow.execute(___strFunction, ___strScriptTypeName);
                        */
                        IMultiversalScriptProcessor ___processor = this.___multiversalScriptsHost.defaultScriptScope.getMultiversalScriptProcessor();
                        if (___processor != null)
                        {
                            if (commonLog.LoggingEnabled && commonLog.LogLevel > 8)
                            {
                                commonLog.LogEntry(" executeEventFunction() is executing {0} {1}  for {2}", ___objFunction, ___args, ___element);
                            }
                            ___processor.execute(___objFunction.ToString());

                        }

                    }




                }
                else
                {
                    IMultiversalScriptProcessor ___processor = this.___multiversalScriptsHost.GetMultiversalScriptProcessor("javascript");
                    if (___processor != null)
                    {
                        if (commonLog.LoggingEnabled && commonLog.LogLevel > 8)
                        {
                            commonLog.LogEntry(" executeEventFunction() is executing {0} {1}  for {2}", ___objFunction, ___args, ___element);
                        }
                        
                        if (___args == null && ___element == null)
                        {
                            ___processor.callfunction(___objFunction);
                        }else if (___args != null)
                        {
                                ___processor.callfunction(___objFunction, new Object[] { this.___event });
                        }
                        else
                        {
                            ___processor.callfunction(___objFunction, ___processor.multiversalscope, ___element, new Object[] { this.___event });
                        }
                        
                    
                 
                    }
                }
            }
            catch (Exception ex)
            {
                if (___scriptResult != null)
                {
                    ___scriptResult.resultText = __eventName + " execution error";
                    ___scriptResult.result = 500;
                    ___scriptResult.errorDetail =commonData.GetExceptionAsString(ex);
                }
                if (commonLog.LoggingEnabled)
                {
                    if (commonLog.LogLevel <= 3)
                    {
                       commonLog.LogEntry("executeEventFunction()  ___hasInner an exception : " + ex.Message);
                    }
                    else
                    {
                        if (___scriptResult == null)
                        {
                           commonLog.LogEntry(string.Format("calling executeEventFunction({0}, {1}, {2}, {3}, {4}) Exception", __eventName, ___element, ___objFunction, ___args, ___souceType), ex);
                        }
                        else
                        {
                           commonLog.LogEntry(___scriptResult.errorDetail);
                        }
                    }
                }
            }
            this.___event.___resetToDefaults();
        }
        /// <summary>
        /// Execute Function object raw
        /// </summary>
        /// <param name="___functionName"></param>
        /// <param name="___function_object"></param>
        internal void ___execute___functionObject(string ___functionName, object ___function_object, object[] __args)
        {

            CHtmlMultiversalWindow ___multiWindow = null;
           IMultiversalScriptProcessor ___processor = null;
            CHtmlScriptResult _scriptElement = null;


            bool ___IsMultiversalContainsDocument = false;

            if (___function_object != null)
            {
                ___multiWindow = this;
                if (___multiWindow != null)
                {
                    if (___multiWindow.___document != null)
                    {
                        ___IsMultiversalContainsDocument = true;
                        if (___multiWindow.___document != null && ___multiWindow.___document.___scriptEventList != null)
                        {
                            _scriptElement = new CHtmlScriptResult();
                            _scriptElement.text = "XHR load function " + ___function_object.ToString();
                            _scriptElement.IsCompiled = true;
                            ___multiWindow.___document.___scriptEventList.Add(_scriptElement);
                        }
                    }
                }
                try
                {
                    if (commonHTML.IsObjectStringType(___function_object) == true)
                    {
                        if (___multiWindow != null)
                        {
                            ___processor = ___multiWindow.___multiversalScriptsHost.GetMultiversalScriptProcessor("javasript");
                            object ___objFunction = ___processor.compile(___function_object.ToString());
                            ___processor.callfunction(___function_object, ___processor.multiversalscope, this, __args);
                            if (_scriptElement != null)
                            {
                                _scriptElement.result = 200;
                                _scriptElement.resultText = "XHR string function " + ___functionName + " processed successfully";
                            }
                        }
                    }
                    else
                    {

                    }
                }
                catch (Exception ex)
                {
                    if (_scriptElement != null)
                    {

                        if (___IsMultiversalContainsDocument == true)
                        {
                            _scriptElement.result = 500;
                            _scriptElement.resultText = "Execute " + ___functionName + " processed error : " + ex.Message;
                            _scriptElement.errorDetail =commonData.GetExceptionAsString(ex);

                        }
                    }
                    if (commonLog.LoggingEnabled &&commonLog.LogLevel >= 8)
                    {
                       commonLog.LogEntry("___execute___functionObject exception", ex);
                    }
                }
                finally
                {

                }


            }
        }
        /// <summary>
        /// Execute Function object raw
        /// </summary>
        /// <param name="___functionName"></param>
        /// <param name="___function_object"></param>
        internal void ___execute___functionObject(string ___functionName, object ___function_object)
        {

            CHtmlMultiversalWindow ___multiWindow = null;
            IMultiversalScriptProcessor ___processor = null;
            CHtmlScriptResult _scriptElement = null;


                bool ___IsMultiversalContainsDocument = false;

                if (___function_object != null)
                {
                    ___multiWindow = this;
                    if (___multiWindow != null)
                    {
                        if (___multiWindow.___document != null)
                        {
                            ___IsMultiversalContainsDocument = true;
                            if (___multiWindow.___document != null && ___multiWindow.___document.___scriptEventList != null)
                            {
                                _scriptElement = new CHtmlScriptResult();
                                _scriptElement.text = "XHR load function " + ___function_object.ToString();
                                _scriptElement.IsCompiled = true;
                                ___multiWindow.___document.___scriptEventList.Add(_scriptElement);
                            }
                        }
                    }
                    try
                    {
                        if (commonHTML.IsObjectStringType(___function_object) == true)
                        {
                            if (___multiWindow != null)
                            {
                                ___processor = ___multiWindow.___multiversalScriptsHost.GetMultiversalScriptProcessor("javasript");
                                object ___objFunction = ___processor.compile(___function_object.ToString());
                                ___processor.callfunction(___function_object, ___processor.multiversalscope, this, null);
                                if (_scriptElement != null)
                                {
                                    _scriptElement.result = 200;
                                    _scriptElement.resultText = "XHR string function " + ___functionName + " processed successfully";
                                }
                            }
                        }
                        else
                        {

                        }
                    }
                    catch (Exception ex)
                    {
                        if (_scriptElement != null)
                        {

                            if (___IsMultiversalContainsDocument == true)
                            {
                                _scriptElement.result = 500;
                                _scriptElement.resultText = "Execute " + ___functionName + " processed error : " + ex.Message;
                                _scriptElement.errorDetail =commonData.GetExceptionAsString(ex);

                            }
                        }
                        if (commonLog.LoggingEnabled &&commonLog.LogLevel >= 8)
                        {
                           commonLog.LogEntry("___execute___functionObject exception", ex);
                        }
                    }
                    finally
                    {

                    }

                
            }
        }

        #endregion

        public void setDocumentGlobalMultiversalWindow(CHtmlDocument ___doc)
        {

            this.___document = ___doc;
            this.___WindowsPropertiesList = ___doc.___WindowPropertiesList;
            if (commonLog.LoggingEnabled && commonLog.LogLevel >= 8)
            {

                commonLog.LogEntry("{0} obtained {1} as main document using proprylist {2}", this, ___doc, this.___WindowsPropertiesList);
            }
        }
#if false
        private void ___onmultiversalWindowNavigateCompleted(object sender,Threading.PoolRequestEventArgs e)
        {
           Threading.ThreadSCQL ___queueWork = sender as Threading.ThreadSCQL;
            bool ___willDisponseAll = false;
            if (e.Aborted == true || this.___IsDispoing)
            {
                ___willDisponseAll = true;
                goto CleanUpPhase;
            }



            if (___queueWork.WorkObject.WebStatusCode == System.Net.HttpStatusCode.Redirect || ___queueWork.WorkObject.WebStatusCode == System.Net.HttpStatusCode.Moved || ___queueWork.WorkObject.WebStatusCode == System.Net.HttpStatusCode.MovedPermanently)
            {
                string ___strOriginalUrl = ___queueWork.WorkObject.Text;

                if (string.Equals(this.___URL_Request_Original, ___queueWork.WorkObject.HttpRedirectedLocation, StringComparison.Ordinal) == false)
                {
                    this.___RedirectCount++;
                    if (this.___multiversalRedirectURLList == null)
                    {
                        this.___multiversalRedirectURLList = new Dictionary<string, DateTime>();
                    }
                    if (this.___multiversalRedirectURLList.ContainsKey(___queueWork.WorkObject.HttpRedirectedLocation) == true)
                    {
                        if (commonLog.LoggingEnabled && commonLog.LogLevel >= 8)
                        {
                            commonLog.LogEntry("RedirectURL has been on the redirect list:  {0}", this.___document.___HttpResponseRedierctLocationURL);
                        }

                        this.___URL_WIP = null;
                        goto RedirectCheckDone;
                    }
                    if (this.___RedirectCount >= HTTP_REDIRECT_LIMIT)
                    {
                        if (commonLog.LoggingEnabled && commonLog.LogLevel >= 8)
                        {

                            commonLog.LogEntry("{0} will be redirect to {1}, but it is over rediect limit. abort.", this, ___queueWork.WorkObject.HttpRedirectedLocation);
                        }
                        this.___URL_WIP = null;
                        goto RedirectCheckDone;
                    }
                    else
                    {

                    }

                    //this.___document.StoreCookieListIfUpdated();


                    string strNewUrl = string.Copy(___queueWork.WorkObject.HttpRedirectedLocation);
                    this.___multiversalRedirectURLList[strNewUrl] = DateTime.Now;

                    MultiversalWindowNavigateDelegate5 redirectDelegate5 = new MultiversalWindowNavigateDelegate5(this.___navigateUrl);
                    this.___URL_WIP = null;

                    if (commonLog.LoggingEnabled && commonLog.LogLevel >= 8)
                    {

                        commonLog.LogEntry("{0} will be redirect from \'{1}\'  to \'{2}\'", this, ___strOriginalUrl, strNewUrl);
                    }
                    this.___navigateUrl(strNewUrl, ___strOriginalUrl);
                    goto CleanUpPhase;
                }
                return;
            }
            RedirectCheckDone:

            if (object.ReferenceEquals(this.___document, ___queueWork.ResultObject) == false)
            {
                if (___queueWork.ResultObject is CHtmlDocument)
                {
                    this.___document = ___queueWork.ResultObject as CHtmlDocument;
                }
            }
            // It is not redirect. Reset Redirect count to zero.
            this.___multiversalRedirectURLList = new Dictionary<string, DateTime>();
            this.___RedirectCount = 0;
            try
            {
                if (string.IsNullOrEmpty(this.___URL_WIP) == false)
                {
                    if (___queueWork != null && ___queueWork.WorkObject != null)
                    {
                        if (string.Equals(this.___URL_WIP, ___queueWork.WorkObject.Text, StringComparison.Ordinal) == true)
                        {
                            this.___URL_WIP = null;
                        }
                    }
                }
s               else
                {
                    if (this.___WindowLevel >= 2)
                    {
                        if (this.___document.___IsDocumentMultiversalCompleteProcessDoneAndReadyToPaint == false)
                        {
                            this.___document.___IsDocumentMultiversalCompleteProcessDoneAndReadyToPaint = true;
                        }
                        if (this.___parentMultiversalWindowWeakReference != null)
                        {
                            CHtmlMultiversalWindow ___parentWindow = this.___parentMultiversalWindowWeakReference.Target as CHtmlMultiversalWindow;
                            CHtmlElement __owner = null;
                            if (this.___ownerElementWeakReference != null)
                            {
                                __owner = this.___ownerElementWeakReference.Target as CHtmlElement;
                                if (__owner != null && __owner.___IsDisposing == true)
                                {
                                    if (commonLog.LoggingEnabled && commonLog.LogLevel >= 8)
                                    {
                                        commonLog.LogEntry("{0}.OnNavigateRequestCompleted but control is  not created for {1}. skipping ___addChildMultiversalWindowToCreateControl(), because owner seems de disposed", this, __owner);
                                    }
                                    goto CleanUpPhase;
                                }
                            }
                            if (___parentWindow != null && ___parentWindow.___document != null)
                            {
                                if (___parentWindow.___document.___ManagedControlPendingElementList != null)
                                {
                                    if (___parentWindow.___document.___ManagedControlPendingElementList.ContainsKey(__owner.___elementOID) == false)
                                    {
                                        if (___parentWindow.___document.___ManagedControlJobDoneList != null && ___parentWindow.___document.___ManagedControlJobDoneList.ContainsKey(__owner.___elementOID) == false)
                                        {
                                            ___parentWindow.___document.___ManagedControlPendingElementList[__owner.___elementOID] = __owner;
                                            goto CleanUpPhase;
                                        }
                                    }
                                }
                                // ___parentWindow.___addChildMultiversalWindowToCreateControl(this);
                            }
                            else
                            {
                                if (commonLog.LoggingEnabled && commonLog.LogLevel >= 8)
                                {
                                    commonLog.LogEntry("{0}.OnNavigateRequestCompleted but control is not created yet for {1}. skipping ___addChildMultiversalWindowToCreateControl()", this, this.___document);
                                }
                            }
                        }
                    }
                    else if (this.___WindowLevel <= 1)
                    {
                        if (commonLog.LoggingEnabled && commonLog.LogLevel >= 8)
                        {
                            commonLog.LogEntry("{0}.OnNavigateRequestCompleted but control windowLevel is less than 2 for {1}", this, this.___document);
                        }
                    }

                }
            }
            catch (Exception ex)
            {
                if (commonLog.LoggingEnabled && commonLog.LogLevel >= 10)
                {
                    commonLog.LogEntry("OnNavigateRequestCompleted Draw Process Exception", ex);
                }
            }
            CleanUpPhase:
            if (this.___document != null)
            {
                this.___document.___IsOnLoadWindowDocumentCompletedCalled = true;
                if (this.___document.___cookieList != null && this.___document.___cookieList.Count > 0)
                {
                    try
                    {
                        this.___document.___storeDocumentDataIntoMCS();
                    }
                    catch (Exception ex)
                    {
                        if (commonLog.LoggingEnabled && commonLog.LogLevel >= 10)
                        {
                            commonLog.LogEntry("___document.___storeDocumentDataIntoMCS() Process Exception", ex);
                        }
                    }
                }
            }

            if (___queueWork != null)
            {
                if (___willDisponseAll)
                {
                    ___queueWork.Dispose();
                }
                else
                {
                    ___queueWork.ResultObject = null;
                    ___queueWork.ResultImage = null;
                    ___queueWork.Dispose();
                }
                ___queueWork = null;
            }
            // Finally Window Navigation Flag is set off.
            this.___isWindowNavigating = false;
        }
#endif
#region General Methods
        public object unescape(Object[] args)
        {
            if (args == null || args.Length == 0)
            {
                return "";
            }
            return commonURL.unescape(commonHTML.GetStringValue(args[0]));
        }
        public object atob(Object[] args)
        {
            if (args == null || args.Length == 0)
            {
                return "";
            }
            byte[] byteArray;
 byteArray = System.Convert.FromBase64String(commonHTML.GetStringValue(args[0]));
            

            string result = System.Text.Encoding.UTF8.GetString(byteArray);

            return result;
        }
        public object btoa(Object[] args)
        {
            if (args == null || args.Length == 0)
            {
                return "";
            }
            byte[] bytesD;

                bytesD = System.Text.Encoding.UTF8.GetBytes(commonHTML.GetStringValue(args[0]));
            

            string result;
            result = System.Convert.ToBase64String(bytesD);

            return result;

        }
        public object escape(Object[] args)
        {
            if (args == null || args.Length == 0)
            {
                return "";
            }
            return commonURL.escape(commonHTML.GetStringValue(args[0]));
        }
        public object decodeURI(Object[] args)
        {
            if (args == null || args.Length == 0)
            {
                return "";
            }
            return commonURL.decodeURI(commonHTML.GetStringValue(args[0]));
        }
        public object encodeURI(Object[] args)
        {
            if (args == null || args.Length == 0)
            {
                return "";
            }
            return commonURL.encodeURI(commonHTML.GetStringValue(args[0]));
        }
        public object encodeURIComponent(Object[] args)
        {
            if (args == null || args.Length == 0)
            {
                return "";
            }
            return commonURL.encodeURIComponent(commonHTML.GetStringValue(args[0]));
        }
        public object decodeURIComponent(Object[] args)
        {
            if (args == null || args.Length == 0)
            {
                return "";
            }
            return commonURL.decodeURIComponent(commonHTML.GetStringValue(args[0]));
        }
        public object scroll(Object[] args)
        {
            return null;
        }
        public object scrollTo(Object[] args)
        {
            if (args == null || args.Length < 2)
            {
                return null;
            }
            else
            {
                return null;
            }
        }
        public object scrollBy(Object[] args)
        {
            if (args == null || args.Length < 2)
            {
                return null;
            }else
            {
                return null;
            }
        }
        public object moveTo(Object[] args)
        {
            return null;
        }
        public object moveBy(Object[] args)
        {
            return null;
        }
        public object resizeBy(Object[] args)
        {
            return null;
        }
        public object resizeTo(Object[] args)
        {
            return null;
        }
        public object stop(Object[] args)
        {
            return null;
        }
        public object requestFileSystem(Object[] args)
        {
            if (commonLog.LoggingEnabled && commonLog.LogLevel >= 5)
            {
                commonLog.LogEntry("TODO: {0}.requestFileSystem() needs to be processed", this);
            }
            return null;
        }
        public object navigate(Object[] args)
        {
            if (args == null || args.Length == 0)
            {
                return null;
            }
            string strURL = commonHTML.GetStringValue(args[0]);
            if (strURL.Length != 0)
            {
                if (commonLog.LoggingEnabled && commonLog.LogLevel >= 5)
                {
                    commonLog.LogEntry("TODO: CHtmlMultiversalWindow.navigate(" + strURL + ") needs to be processed");

                }
            }

            return null;
        }

        public object open(Object[] args)
        {
            bool ___isgoodstaus = this.___checkWindowOperationAllowdAtCurrentStatus();

            if (___isgoodstaus == false)
            {
                throw new System.NotSupportedException("window.open() is not allowed for current window status");
            }
            else
            {
                if (commonLog.LoggingEnabled && commonLog.LogLevel >= 5)
                {
                    commonLog.LogEntry("TODO: CHtmlMultiversalWindow.open(" + string.Concat(args) + ") needs to be processed");

                }
                return null;
            }
        }
        private bool ___checkWindowOperationAllowdAtCurrentStatus()
        {
            if (this.___IsDispoing == true)
            {
                return false;
            }

            if (this.___document == null)
            {
                return false;
            }
            else if (this.___document.___Disposing == true)
            {
                return false;
            }
            else if (this.___document.___readyStateType != CHtmlReadytStateType.complete)
            {
                return false;
            }

            return true;
        }

        public object alert(Object[] args)
        {
            bool ___isgoodstaus = this.___checkWindowOperationAllowdAtCurrentStatus();
            if (___isgoodstaus == false)
            {
                throw new System.NotSupportedException("window.alert() is not allowed for current window status");
            }
            else
            {
                if (commonLog.LoggingEnabled && commonLog.LogLevel >= 5)
                {
                    commonLog.LogEntry("TODO: CHtmlMultiversalWindow.alert(" + string.Concat(args) + ") needs to be processed");

                }
                return null;
            }
        }
        public object blur(Object[] args)
        {
            return null;
        }
        public object focus(Object[] args)
        {
            return null;
        }
        public object print(Object[] args)
        {
            return null;
        }
        public object find(Object[] args)
        {
            return null;
        }
        public object dispatchEvent(Object[] args)
        {
            return null;
        }
        public object releaseEvents(Object[] args)
        {
            return null;
        }

        public object setTimeout(object setTimeoutParam1)
        {
            return ___setTimeoutInner(new object[] { setTimeoutParam1 , 1000});
        }
        public object setTimeout(object setTimeoutParam1, object setTimeoutParam2)
        {
            return ___setTimeoutInner(new object[] { setTimeoutParam1, setTimeoutParam2 });
        }
        public object setTimeout(object setTimeoutParam1, object setTimeoutParam2, object setTimeoutParam3)
        {
            return ___setTimeoutInner(new object[] { setTimeoutParam1, setTimeoutParam2, setTimeoutParam3 });
        }
        private object setTimeout(Object[] args)
        {
            return ___setTimeoutInner(args);
        }
        private object setInterval(Object[] args)
        {
            return ___setTimeoutInner(args);
        }
        private  object ___setTimeoutInner(Object[] args)
        {
            if (this.___document != null && args != null)
            {
                switch (args.Length)
                {
                    case 3:
                        return this.___document.setTimeout_viaWindow(args[0], args[1], args[2]);

                    case 2:
                        return this.___document.setTimeout_viaWindow(args[0], args[1]);

                    case 1:

                        return this.___document.setTimeout_viaWindow(args[0], null);


                }
            }
            return 0;
        }






        /*
        public object setInterval(object setIntervalParam1, object setIntervalParam2)
     
            return ___setIntervalInner(new object[] { setIntervalParam1, setIntervalParam2 });
        }
        */

        public object clearTimeout(object timerid)
        {
            if (this.___document != null)
            {

                this.___document.clearTimeout_viaWindow(timerid);

            }
            return null;
        }
        public object clearTimeout(double timerid)
        {
            if (this.___document != null )
            {

               this.___document.clearTimeout_viaWindow(timerid);
                
            }
            return null;
        }
        public object clearInterval(object clearIntervalParam1, object clearIntervalParam2, object clearIntervalParam3)
        {
            return clearInterval(new object[] { clearIntervalParam1, clearIntervalParam2, clearIntervalParam3 });
        }
        public object clearInterval(object clearIntervalParam1, object clearIntervalParam2)
        {
            return clearInterval(new object[] { clearIntervalParam1, clearIntervalParam2 });
        }
        public object clearInterval(object args)
        {
            if (args == null)
            {
                return null;
            }
            if(args.GetType().IsArray)
            {
                Object[] argsArray = args as Object[];
                if (argsArray.Length > 0)
                {
                    double clearInterval = commonHTML.GetDoubleFromObject(argsArray[0], 1000);
                    return ___clearIntervalInner(clearInterval); 
                }
                }
                else
            {
                return ___clearIntervalInner(commonHTML.GetDoubleFromObject( args, 1000 ));
            }

            return null;
           
        }
        internal object ___setIntervalInner(Object[] args)
        {
            if (this.___document != null && args != null)
            {
                switch (args.Length)
                {
                    case 3:
                        return this.___document.setInterval_viaWindow(args[0], args[1], args[2]);

                    case 2:
                        return this.___document.setInterval_viaWindow(args[0], args[1]);

                    case 1:

                        return this.___document.setInterval_viaWindow(args[0], null);


                }
            }
            return -1;
        }
        internal object ___clearIntervalInner(double timerID)
        {
            if (this.___document != null)
            {

                this.___document.clearInterval_viaWindow(timerID);
                
            }
            return -1;
        }
        public object matchMedia(Object[] args)
        {
            if (args != null && args.Length > 0)
            {
                return new CHtmlMatchMedia(commonHTML.GetStringValue(args[0]));
            }
            else
            {
                return new CHtmlMatchMedia("");
            }
        }
        public object showModalDialog(Object[] args)
        {
            bool ___isgoodstaus = this.___checkWindowOperationAllowdAtCurrentStatus();
            if (___isgoodstaus == false)
            {
                throw new System.NotSupportedException("window.showModalDialog() is not allowed for current window status");
            }
            else
            {
                if (commonLog.LoggingEnabled && commonLog.LogLevel >= 5)
                {
                    commonLog.LogEntry("TODO: CHtmlMultiversalWindow.showModalDialog(" + string.Concat(args) + ") needs to be processed");

                }
                return null;
            }
        }
        public object close(Object[] args)
        {
            return null;
        }
        public object prompt(Object[] args)
        {
            bool ___isgoodstaus = this.___checkWindowOperationAllowdAtCurrentStatus();
            if (___isgoodstaus == false)
            {
                throw new System.NotSupportedException("window.prompt() is not allowed for current window status");
            }
            else
            {
                if (commonLog.LoggingEnabled && commonLog.LogLevel >= 5)
                {
                    commonLog.LogEntry("TODO: CHtmlMultiversalWindow.prompt(" + string.Concat(args) + ") needs to be processed");

                }
                return null;
            }
        }
        public object confirm(Object[] args)
        {
            bool ___isgoodstaus = this.___checkWindowOperationAllowdAtCurrentStatus();
            if (___isgoodstaus == false)
            {
                throw new System.NotSupportedException("window.confirm() is not allowed for current window status");
            }
            else
            {
                if (commonLog.LoggingEnabled && commonLog.LogLevel >= 5)
                {
                    commonLog.LogEntry("TODO: CHtmlMultiversalWindow.confirm(" + string.Concat(args) + ") needs to be processed");

                }
                return null;
            }
        }

        public object capture(Object[] args)
        {
            return null;
        }
        public object getSelection(object[] args)
        {
            return null;
        }
        public object captureEvents(Object[] args)
        {
            return null;
        }
        public object addEventListener(string name, object args, object useCapture)
        {
            return addEventListenerInner(new object[] { name, args, useCapture });
        }
        public object addEventListener(string name, object args)
        {
            return addEventListenerInner(new object[] { name, args });
        }
        public object addEventListener(Object[] args)
        {
            return this.addEventListenerInner(args);
        }
        private object addEventListenerInner(Object[] args)
        {
            if (args != null)
            {
                switch (this.___multiversalWindowType)
                {
                    case IMultiversalWindowType.Generic:
                    case IMultiversalWindowType.NormalWindow:
                        {
                            if (this.___document != null)
                            {
                                if (args.Length >= 3)
                                {
                                    this.___document.addEventListener_viaWindow(args[0], args[1], args[2]);
                                }
                                else if (args.Length == 2)
                                {
                                    this.___document.addEventListener_viaWindow(args[0], args[1], null);
                                }
                                else if (args.Length == 1)
                                {
                                    this.___document.addEventListener_viaWindow(args[0], null, null);
                                }
                            }

                        }
                        break;
                    case IMultiversalWindowType.WorkerWindow:
                    case IMultiversalWindowType.SharedWorkerWindow:
                        {
                        }
                        break;
                }

            }
            return null;
        }
        public object removeEventListener(string ___str, object ___obj)
        {
            this.___document.removeEventListener_viaWindow(___str, ___obj);
            return null;
        }

        public object removeEventListener(string ___str, object ___obj, object __bool)
        {
            this.___document.removeEventListener_viaWindow(___str, ___obj , __bool);
            return null;
        }
            public object removeEventListener(Object[] args)
        {
            if (args != null)
            {
                switch (this.___multiversalWindowType)
                {
                    case IMultiversalWindowType.Generic:
                    case IMultiversalWindowType.NormalWindow:
                        {
                            if (this.___document != null)
                            {
                                if (args.Length >= 3)
                                {
                                    this.___document.removeEventListener_viaWindow(args[0], args[1], args[2]);
                                }
                                else if (args.Length == 2)
                                {
                                    this.___document.removeEventListener_viaWindow(args[0], args[1], null);
                                }
                                else if (args.Length == 1)
                                {
                                    this.___document.removeEventListener_viaWindow(args[0], null, null);
                                }
                            }
                        }
                        break;
                }
            }


            return null;
        }
        public object cancelAnimationFrame(Object[] args)
        {
            if (this.___document != null && args != null && args.Length > 0)
            {
                this.___document.___cancelAnimationFrame_viaWindow(args[0]);
            }
            return null;
        }


        public object requestAnimationFrame(object arg1)
        {
            object[] args = new object[] { arg1 };
            return requestAnimationFrame(args);
        }
        public object requestAnimationFrame(Object[] args)
        {
            if (commonLog.LoggingEnabled && commonLog.LogLevel >= 15)
            {
                commonLog.LogEntry("Window requestAnimationFrame is called {0}..",  args);
            }
            if (this.___document != null && args != null && args.Length > 0)
            {
                return this.___document.___requestAnimationFrame_viaWindow(args[0]);
            }
            return null;
        }
        public object getComputedStyle(Object[] args)
        {
            if(commonLog.LoggingEnabled && commonLog.LogLevel >= 5)
            {
                commonLog.LogEntry("Window getComputedStyle is called {0}..", args);
            }
            CHtmlCSSStyleDeclaration? cHtmlCSSStyleDeclarationResult = null;
            if (this.___document != null)
            {
                if (args != null)
                {
                    switch (args.Length)
                    {
                        case 1:
                            cHtmlCSSStyleDeclarationResult = CHtmlDocument.___getComputedStyle_viaWindow(args[0], null) as CHtmlCSSStyleDeclaration;
                            break;
                        case 0:
                            break;
                        case 2:
                        default:
                            cHtmlCSSStyleDeclarationResult = CHtmlDocument.___getComputedStyle_viaWindow(args[0], args[1]) as CHtmlCSSStyleDeclaration;
                            break;

                    }
                }
            }
            CHtmlCSSStyleDeclaration newcHtmlCSSStyleDeclaration = new CHtmlCSSStyleDeclaration();
            newcHtmlCSSStyleDeclaration.____parentStyleSheet = cHtmlCSSStyleDeclarationResult;
            cHtmlCSSStyleDeclarationResult = newcHtmlCSSStyleDeclaration as CHtmlCSSStyleDeclaration;
            if (commonLog.LoggingEnabled && commonLog.LogLevel >= 7)
            {
                //commonLog.LogEntry($"{this}.getComputedStyle({string.Join(", ", args)}) returns {cHtmlCSSStyleDeclarationResult}");
                commonLog.LogEntry($"{this}.getComputedStyle({string.Join(", ", args)}) ressult: {cHtmlCSSStyleDeclarationResult.GetType().Name}");
            }
            return cHtmlCSSStyleDeclarationResult;
        }

        public object postMessage(params Object[] args)
        {
            if (commonLog.LoggingEnabled && commonLog.LogLevel >= 7)
            {
                if (args != null)
                {
                    if (args.Length > 2)
                    {
                        commonLog.LogEntry("calling {0}.postMessage({1}, {2}, {3})", this, args[0], args[1], args[2]);
                    }
                    else if (args.Length > 1)
                    {
                        commonLog.LogEntry("calling {0}.postMessage({1}, {2})", this, args[0], args[1]);
                    }
                    else if (args.Length > 0)
                    {
                        commonLog.LogEntry("calling {0}.postMessage({1})", this, args[0]);
                    }
                }
            }
            object ___onMessageFunction = null;
            Interfaces.IMultiversalWindow ___senderWindow = null;
            string ___sendData = "";
            string ___originStr = "";
            if (args != null && args.Length > 0)
            {
                if (args[0] is Interfaces.IMultiversalWindow)
                {
                    ___senderWindow = args[0] as Interfaces.IMultiversalWindow;
                    if (args.Length > 1)
                    {
                        ___sendData = commonHTML.GetStringValue(args[1]);
                        if (args.Length > 2)
                        {
                            ___originStr = commonHTML.GetStringValue(args[2]);
                        }
                    }
                }
                else
                {
                    ___sendData = commonHTML.GetStringValue(args[0]);
                    if (args.Length > 1)
                    {
                        ___originStr = commonHTML.GetStringValue(args[1]);
                    }
                }
            }
            switch (this.___multiversalWindowType)
            {
                case IMultiversalWindowType.NormalWindow:
                case IMultiversalWindowType.Generic:
                    if (this.___document != null)
                    {
                        if (this.___document.___WindowMessageFunctionWeakReference != null)
                        {
                            ___onMessageFunction = this.___document.___WindowMessageFunctionWeakReference.Target;

                        }
                    }
                    break;
                case IMultiversalWindowType.WorkerWindow:
                case IMultiversalWindowType.SharedWorkerWindow:
                    ___onMessageFunction = this.___get_onfunction_property("onmessage");
                    break;
            }
            if (___onMessageFunction != null)
            {
                CHtmlWindowEvent ___messageArgumentEvent = new CHtmlWindowEvent();
                ___messageArgumentEvent.___eventSourceType = CHtmlWindowEvent.CHtmlWindowEventEventType.onmessage;

                ___messageArgumentEvent.___eventData = ___sendData;
                ___messageArgumentEvent.origin = ___originStr;
                ___messageArgumentEvent.___sourceObjectWeakReference = new WeakReference(___senderWindow, false);
                switch (___onMessageFunction)
                {
                    case Microsoft.ClearScript.ScriptObject:
                        Microsoft.ClearScript.ScriptObject scriptObject = ___onMessageFunction as Microsoft.ClearScript.ScriptObject;
                        scriptObject.Invoke(false, ___messageArgumentEvent);
                        break;
                }

                ___messageArgumentEvent = null;
            }
            return null;
        }
        #endregion
        #region Instance Creaator
        public object ___createAsActiveXObject(object[] __args)
        {
            string strTypeId = null;

            ActiveXTObjectType activeType = ActiveXTObjectType.none;

            if (__args == null || __args.Length == 0)
            {
                activeType = ActiveXTObjectType.none;
            }
            else
            {
                strTypeId = commonHTML.FasterToLower(commonHTML.GetStringValue(__args[0]));

                switch (strTypeId)
                {
                    case "msxml.xmldom":
                    case "msxml2.xmldom":
                    case "msxml3.xmldom":
                    case "microsoft.xmldom":
                        activeType = ActiveXTObjectType.XMLDOM;
                        break;
                    case "microsoft.xmlhttp":
                    case "msxml.xmlhttp":
                    case "msxml2.xmlhttp.10.0":
                    case "msxml2.xmlhttp.9.0":
                    case "msxml2.xmlhttp.8.0":
                    case "msxml2.xmlhttp.7.0":
                    case "msxml2.xmlhttp.6.0":
                    case "msxml2.xmlhttp.5.0":
                    case "msxml2.xmlhttp.4.0":
                    case "msxml2.xmlhttp.3.0":
                    case "msxml2.xmlhttp.2.0":
                    case "msxml2.xmlhttp.1.0":
                    case "msxml2.xmlhttp.10":
                    case "msxml2.xmlhttp.9":
                    case "msxml2.xmlhttp.8":
                    case "msxml2.xmlhttp.7":
                    case "msxml2.xmlhttp.6":
                    case "msxml2.xmlhttp.5":
                    case "msxml2.xmlhttp.4":
                    case "msxml2.xmlhttp.3":
                    case "msxml2.xmlhttp.2":
                    case "msxml2.xmlhttp.1":
                        activeType = ActiveXTObjectType.XMLHttp;
                        break;
                    case "shockwave.flash":
                    case "shockwaveflash":
                    case "shockwaveflash.flash":
                    case "shockwaveflash.shockwaveflash":
                    case "shockwaveflash.shockwaveflash.20":
                    case "shockwaveflash.shockwaveflash.19":
                    case "shockwaveflash.shockwaveflash.18":
                    case "shockwaveflash.shockwaveflash.17":
                    case "shockwaveflash.shockwaveflash.16":
                    case "shockwaveflash.shockwaveflash.15":
                    case "shockwaveflash.shockwaveflash.14":
                    case "shockwaveflash.shockwaveflash.13":
                    case "shockwaveflash.shockwaveflash.12":
                    case "shockwaveflash.shockwaveflash.11":
                    case "shockwaveflash.shockwaveflash.10":
                    case "shockwaveflash.shockwaveflash.9":
                    case "shockwaveflash.shockwaveflash.8":
                    case "shockwaveflash.shockwaveflash.7":
                    case "shockwaveflash.shockwaveflash.6":
                    case "shockwaveflash.shockwaveflash.5":
                    case "shockwaveflash.shockwaveflash.4":
                    case "shockwaveflash.shockwaveflash.3":
                    case "shockwaveflash.shockwaveflash.2":
                    case "shockwaveflash.shockwaveflash.1":
                        activeType = ActiveXTObjectType.ShockwaveFlash;
                        break;
                    default:
                        activeType = ActiveXTObjectType.Unkown;
                        break;
                }
            }
            if (commonLog.LoggingEnabled && commonLog.LogLevel >= 5)
            {
                commonLog.LogEntry("calling Multiverasal.___createAsActiveXObject({0}) = {1}", strTypeId, activeType);
            }
            if (activeType == ActiveXTObjectType.Unkown || activeType == ActiveXTObjectType.none)
            {
                throw new Exception(string.Format("new ActiveXObject('{0}') is not supported : {1}", strTypeId, activeType));
            }
            switch (activeType)
            {
                case ActiveXTObjectType.XMLHttp:
                    CHtmlXMLHttpRequest ___httpreq = new CHtmlXMLHttpRequest();
                    ___httpreq.___MultiversalWindowWeakReference = new WeakReference(this, false);
                    ___httpreq.___baseThreadURL = string.Copy(this.___locationBase.href);
                    return ___httpreq;
                case ActiveXTObjectType.XMLDOM:
                    // when xmldom is selected it shoud create Object which as Load or LoadXML Methods
                    // which load XML into document.
                    CHtmlDOMParserMSXML ___xmldom = new CHtmlDOMParserMSXML();
                    ___xmldom.___threadBaseURL = string.Copy(this.___locationBase.href);
                    return ___xmldom;
                case ActiveXTObjectType.ShockwaveFlash:

                        CHtmlElement ___objectElement = new CHtmlElement();
                        ___objectElement.tagName = "OBJECT";
                        ___objectElement.___IsDynamicElement = true;
                        ___objectElement.___IsElementAsShockwaveFlashActiveXObject = true;
                        return ___objectElement;
    
                   
                default:
                    throw new Exception(string.Format("ActiveXObject('{0}') is not supported : {1}", strTypeId, activeType));
            }


        }
        public object ___createObject(string ___instanceName, params object[] __args)
        {
            if (commonLog.LoggingEnabled && commonLog.LogLevel >= 5)
            {
                if (__args != null && __args.Length > 0)
                {
                    int argslen = __args.Length;

                    StringBuilder sbArgs = new StringBuilder();
                    if (__args is IEnumerable)
                    {
                        int i = 0;
                        foreach (var arg in __args as IEnumerable)
                        {
                            if (arg is dynamic)
                            {
                                dynamic dynamicArg = arg;
                                Microsoft.ClearScript.ScriptObject scriptObjectArg = arg as Microsoft.ClearScript.ScriptObject;

                                foreach (var item in dynamicArg)
                                {
                                    commonLog.LogEntry($"item: {item}");
                                }
                            }
                            else
                            {
                                sbArgs.AppendFormat($"Args arg{i} arg{arg} \r\n");
                            }
                            i++;
                        }
                    }
                    else
                    {
                        for (int i = 0; i < argslen; i++)
                        {
                            sbArgs.AppendFormat("Args arg{0}:{1} \r\n", i, __args[i]);
                        }
                    }
                    commonLog.LogEntry($"calliing {this}.___createObject('{___instanceName}', {sbArgs.ToString()})");

                }
                else
                {
                    commonLog.LogEntry($"calliing {this}.___createObject('{___instanceName}')");
                }
            }
            switch (___instanceName)
            {
                // ___instanceName is Case Sensitive

                case "Image":
                    CHtmlElement imageElement = new CHtmlElement();
                    imageElement.tagName = "IMG";
                    imageElement.___IsDynamicElement = true;

                    if (this.___document != null)
                    {
                        this.___document.___ElementDynamicallyCreatedList.Add(imageElement);
                        if (this.___document.___ElementImgAudioVideoDynamicallyCreatedWorkingQueueList != null)
                        {
                            this.___document.___ElementImgAudioVideoDynamicallyCreatedWorkingQueueList.Add(new WeakReference(imageElement, false));
                        }
                        imageElement.___documentWeakRef = new WeakReference(this.___document, false);
                    }

                    imageElement.___MultiversalWindowWeakReference = new WeakReference(this, false);
                    if (__args != null)
                    {
                        if (__args.Length > 0)
                        {
                            try
                            {
                                double dblWidth = 0;
                                double dblHeight = 0;
                                if (__args.Length >= 2)
                                {
                                    dblWidth = commonData.GetDoubleFromObject(__args[0], 0);
                                    dblHeight = commonData.GetDoubleFromObject(__args[1], 0);
                                }
                                else if (__args.Length == 1)
                                {
                                    dblWidth = commonData.GetDoubleFromObject(__args[0], 0);
                                    dblHeight = dblWidth;
                                }
                                imageElement.___style.Width = dblWidth.ToString() + "px";
                                imageElement.___style.Height = dblHeight.ToString() + "px";

                            }
                            catch (Exception exImage)
                            {
                                if (commonLog.LoggingEnabled && commonLog.LogLevel >= 5)
                                {
                                    commonLog.LogEntry("createObject Image Size Error. ", exImage);
                                }
                            }
                        }
                    }
                    this.___assignElementPrototype(imageElement);
                    return imageElement;
                case "Video":
                case "Audio":
                    CHtmlMediaElement mediaElement = new CHtmlMediaElement();
                    if (string.Equals(___instanceName, "Video", StringComparison.Ordinal) == true)
                    {
                        mediaElement.tagName = "VIDEO";
                    }
                    else if (string.Equals(___instanceName, "Audio", StringComparison.Ordinal) == true)
                    {
                        mediaElement.tagName = "AUDIO";
                    }
                    mediaElement.___IsDynamicElement = true;
                    mediaElement.___MultiversalWindowWeakReference = new WeakReference(this, false);
                    if (this.___document != null)
                    {
                        this.___document.___ElementDynamicallyCreatedList.Add(mediaElement);
                        if (this.___document.___ElementImgAudioVideoDynamicallyCreatedWorkingQueueList != null)
                        {
                            this.___document.___ElementImgAudioVideoDynamicallyCreatedWorkingQueueList.Add(new WeakReference(mediaElement, false));
                        }
                        mediaElement.___documentWeakRef = new WeakReference(this.___document, false);
                    }

                    if (__args != null)
                    {
                        if (__args.Length > 0)
                        {
                            if (commonHTML.IsObjectStringType(__args[0]) == true)
                            {
                                string strMediaSrc = commonHTML.GetStringValue(__args[0]);
                                if (strMediaSrc.Length > 0)
                                {
                                    mediaElement.src = strMediaSrc;
                                }
                            }
                        }
                    }
                    this.___assignElementPrototype(mediaElement);
                    return mediaElement;
                case "XMLHttpRequest":
                case "XMLHTTPRequest":
                    CHtmlXMLHttpRequest ___xmlhttpRequest = new CHtmlXMLHttpRequest();

                    if (this.___locationBase != null && this.___locationBase.href.Length != 0)
                    {
                        ___xmlhttpRequest.___baseThreadURL = string.Copy(this.___locationBase.href);
                    }
                    ___xmlhttpRequest.___MultiversalWindowWeakReference = new WeakReference(this, false);
                    return ___xmlhttpRequest;
                case "XDomainRequest":
                case "XDOMAINRequest":
                    // XDomainRequest is abondoned. 
                    return null;

                case "DOMParser":
                    CHtmlDOMParser ___domparser = new CHtmlDOMParser();
                    ___domparser.___MultiversalWindowWeakReference = new WeakReference(this, false);
                    return ___domparser;
                case "AudioContext":
                case "webkitAudioContext":
                    CHtmlAudioContext ___audioContext = new CHtmlAudioContext();
                    ___audioContext.___CanvasContextModeType = CanvasContextModeType.AudioContext;
                    ___audioContext.___MultiversalWindowWeakReference = new WeakReference(this, false);
                    ___audioContext.___audioDestinationNode = new CHtmlAudioDestinationNode();
                    ___audioContext.___audioDestinationNode.___ownerContextWeakReference = new WeakReference(___audioContext, false);
                    return ___audioContext;
                case "Worder":
                case "SharedWorker":
                    break;
                case "Float32Array":
                    return this.___createNumericArray(CHtmlNumericArrayType.Float32Array, __args);
                case "Float64Array":
                    return this.___createNumericArray(CHtmlNumericArrayType.Float64Array, __args);
                case "Int64Array":
                    return this.___createNumericArray(CHtmlNumericArrayType.Int64Array, __args);
                case "Int32Array":
                    return this.___createNumericArray(CHtmlNumericArrayType.Int32Array, __args);
                case "Int16Array":
                    return this.___createNumericArray(CHtmlNumericArrayType.Int16Array, __args);
                case "Int8Array":
                    return this.___createNumericArray(CHtmlNumericArrayType.Int8Array, __args);
                case "Uint32Array":
                    return this.___createNumericArray(CHtmlNumericArrayType.Uint32Array, __args);
                case "Uint16Array":
                    return this.___createNumericArray(CHtmlNumericArrayType.Uint16Array, __args);
                case "Uint8Array":
                    return this.___createNumericArray(CHtmlNumericArrayType.Uint8Array, __args);
                case "ArrayBuffer":
                    return this.___createNumericArray(CHtmlNumericArrayType.ArrayBuffer, __args);
                case "TypedArray":
                    return this.___createNumericArray(CHtmlNumericArrayType.TypedArray, __args);
                case "FileReader":
                    CHtmlFileReader ___fileReader = new CHtmlFileReader();

                    ___fileReader.___prototypeWeakReference = this.___WindowPrototypeRootNode.___FileReaderPrototypeWeakReference;
                    return ___fileReader;
                case "Blob":
                    CHtmlBlob ___newBlob = new CHtmlBlob(__args);
                    ___newBlob.___prototypeWeakReference = this.___WindowPrototypeRootNode.___BlobPrototypeWeakReference;
                    return ___newBlob;
                case "File":
                    CHtmlFile ___newFile = new CHtmlFile(__args);
                    ___newFile.___prototypeWeakReference = this.___WindowPrototypeRootNode.___FilePrototypeWeakReference;
                    return ___newFile;
                case "MessageChannel":

                    CHtmlMessageChannel ___channel = new CHtmlMessageChannel(__args);
                    return ___channel;



                case "Element":
                case "HTMLElement":
                    CHtmlElement ___newElem = new CHtmlElement();
                    ___newElem.___IsDynamicElement = true;
                    ___newElem.___IsPrototype = false;
                    ___newElem.___SetTagNameOnly("div");
                    ___newElem.___elementTagType = CHtmlElementType.DIV;
                    // =============================================
                    // Since, "new Element()" needs to have appropriate prototype element
                    // for each objects, assin now.
                    // =============================================
                    switch (___instanceName)
                    {
                        case "Element":
                            ___newElem.___prototypeWeakReference = this.___WindowPrototypeRootNode.___ElementPrototypeWeakReference;
                            break;
                        case "HTMLElement":
                            ___newElem.___prototypeWeakReference = this.___WindowPrototypeRootNode.___HTMLElementPrototypeWeakReference;
                            break;
                    }

                    if (this.___document != null)
                    {
                        ___newElem.___documentWeakRef = new WeakReference(this.___document);
                        this.___document.___ElementDynamicallyCreatedList.Add(___newElem);
                    }
                    if (commonLog.LoggingEnabled && commonLog.LogLevel >= 5)
                    {
                        commonLog.LogEntry("MultiversalWindow.___createObject({0}) will create Element as \"{1}\"", ___instanceName, ___newElem);
                    }
                    return ___newElem;
                case "URL":
                    CHtmlUri cHtmlUri = null;
                    string ___url = null;
                    if(__args != null && __args.Length > 0)
                    {
                        var arg0 = __args[0];
                        switch(arg0)
                        {
                            case string strUrl:
                                ___url = strUrl;
                                break;
                            case Microsoft.ClearScript.ScriptObject scriptObjectArg:
                                ___url = commonHTML.GetStringValue(scriptObjectArg);
                                break;
                            default:
                                ___url = commonHTML.GetStringValue(__args[0]);
                                break;
                        }
                        cHtmlUri = new CHtmlUri(___url);
                    }
                    if (commonLog.LoggingEnabled && commonLog.LogLevel >= 5)
                    {
                        commonLog.LogEntry("MultiversalWindow.___createObject({0}) will create URL as \"{1}\"", ___instanceName, cHtmlUri);
                    }
                    return cHtmlUri;
                #region Web Speech API set
                case "SpeechGrammar":
                    CHtmlWebSpeechGrammar ___speechgrammer = new CHtmlWebSpeechGrammar();
                    ___speechgrammer.___IsPrototype = true;
                    if(this.___document != null)
                    {
                        ___speechgrammer.___ownerDocumentWeakReference = new WeakReference(this.___document);
                        
                    }
                    if (commonLog.LoggingEnabled && commonLog.LogLevel >= 5)
                    {
                        commonLog.LogEntry("MultiversalWindow.___createObject({0}) will create Element as \"{1}\"", ___instanceName, ___speechgrammer);
                    }
                    return ___speechgrammer;
                case "SpeechGrammarList":
                    CHtmlWebSpeechGrammarList ___speechgrammerlist = new CHtmlWebSpeechGrammarList();
                    ___speechgrammerlist.___IsPrototype = true;
                    if (this.___document != null)
                    {
                        ___speechgrammerlist.___ownerDocumentWeakReference = new WeakReference(this.___document);

                    }
                    if (commonLog.LoggingEnabled && commonLog.LogLevel >= 5)
                    {
                        commonLog.LogEntry("MultiversalWindow.___createObject({0}) will create Element as \"{1}\"", ___instanceName, ___speechgrammerlist);
                    }
                    return ___speechgrammerlist;


                case "SpeechRecognition":
                    CHtmlWebSpeechRecognition ___speechRecognition = new CHtmlWebSpeechRecognition();
                    if (this.___document != null)
                    {
                        ___speechRecognition.___ownerDocumentWeakReference = new WeakReference(this.___document);

                    }
                    if (commonLog.LoggingEnabled && commonLog.LogLevel >= 5)
                    {
                        commonLog.LogEntry("MultiversalWindow.___createObject({0}) will create Element as \"{1}\"", ___instanceName, ___speechRecognition);
                    }
                    return ___speechRecognition;


                case "SpeechRecognitionAlternative":
                    CHtmlWebSpeechRecognitionAlternative ___speechRecognitionAlternative = new CHtmlWebSpeechRecognitionAlternative();
                    if (this.___document != null)
                    {
                        ___speechRecognitionAlternative.___ownerDocumentWeakReference = new WeakReference(this.___document);

                    }
                    if (commonLog.LoggingEnabled && commonLog.LogLevel >= 5)
                    {
                        commonLog.LogEntry("MultiversalWindow.___createObject({0}) will create Element as \"{1}\"", ___instanceName, ___speechRecognitionAlternative);
                    }
                    return ___speechRecognitionAlternative;


                case "SpeechRecognitionError":
                    CHtmlWebSpeechRecognitionError ___speechRecognitionError = new CHtmlWebSpeechRecognitionError();
                    if (this.___document != null)
                    {
                        ___speechRecognitionError.___ownerDocumentWeakReference = new WeakReference(this.___document);

                    }
                    if (commonLog.LoggingEnabled && commonLog.LogLevel >= 5)
                    {
                        commonLog.LogEntry("MultiversalWindow.___createObject({0}) will create Element as \"{1}\"", ___instanceName, ___speechRecognitionError);
                    }
                    return ___speechRecognitionError;


                case "SpeechRecognitionEvent":
                    CHtmlWebSpeechRecognitionEvent ___speechRecognitionEvent = new CHtmlWebSpeechRecognitionEvent();
                    if (this.___document != null)
                    {
                        ___speechRecognitionEvent.___ownerDocumentWeakReference = new WeakReference(this.___document);

                    }
                    if (commonLog.LoggingEnabled && commonLog.LogLevel >= 5)
                    {
                        commonLog.LogEntry("MultiversalWindow.___createObject({0}) will create Element as \"{1}\"", ___instanceName, ___speechRecognitionEvent);
                    }
                    return ___speechRecognitionEvent;
                case "SpeechRecognitionResult":
                    CHtmlWebSpeechRecognitionResult ___speechRecognitionResult = new CHtmlWebSpeechRecognitionResult();
                    if (this.___document != null)
                    {
                        ___speechRecognitionResult.___ownerDocumentWeakReference = new WeakReference(this.___document);

                    }
                    if (commonLog.LoggingEnabled && commonLog.LogLevel >= 5)
                    {
                        commonLog.LogEntry("MultiversalWindow.___createObject({0}) will create Element as \"{1}\"", ___instanceName, ___speechRecognitionResult);
                    }
                    return ___speechRecognitionResult;
                case "SpeechRecognitionResultList":
                    CHtmlWebSpeechRecognitionResultList ___speechRecognitionResultList = new CHtmlWebSpeechRecognitionResultList();
                    ___speechRecognitionResultList.___IsPrototype = false;
                    if (this.___document != null)
                    {
                        ___speechRecognitionResultList.___ownerDocumentWeakReference = new WeakReference(this.___document);

                    }
                    if (commonLog.LoggingEnabled && commonLog.LogLevel >= 5)
                    {
                        commonLog.LogEntry("MultiversalWindow.___createObject({0}) will create Element as \"{1}\"", ___instanceName, ___speechRecognitionResultList);
                    }
                    return ___speechRecognitionResultList;
                case "SpeechSynthesis":
                    CHtmlWebSpeechSynthehesis ___speechSynthehesis = new CHtmlWebSpeechSynthehesis();
                    ___speechSynthehesis.___IsPrototype = false;
                    if (this.___document != null)
                    {
                        ___speechSynthehesis.___ownerDocumentWeakReference = new WeakReference(this.___document);

                    }
                    if (commonLog.LoggingEnabled && commonLog.LogLevel >= 5)
                    {
                        commonLog.LogEntry("MultiversalWindow.___createObject({0}) will create Element as \"{1}\"", ___instanceName, ___speechSynthehesis);
                    }
                    return ___speechSynthehesis;
                case "SpeechSynthesisErrorEvent":
                    CHtmlWebSpeechSynthesisErrorEvent  ___speechSynthehesisErrorEvent = new CHtmlWebSpeechSynthesisErrorEvent();
                    ___speechSynthehesisErrorEvent.___IsPrototype = false;
                    if (this.___document != null)
                    {
                        ___speechSynthehesisErrorEvent.___ownerDocumentWeakReference = new WeakReference(this.___document);

                    }
                    if (commonLog.LoggingEnabled && commonLog.LogLevel >= 5)
                    {
                        commonLog.LogEntry("MultiversalWindow.___createObject({0}) will create Element as \"{1}\"", ___instanceName, ___speechSynthehesisErrorEvent);
                    }
                    return ___speechSynthehesisErrorEvent;
                    
                case "SpeechSynthesisEvent":
                    CHtmlWebSpeechSynthesisEvent ___speechSynthehesisEvent = new CHtmlWebSpeechSynthesisEvent();
                    ___speechSynthehesisEvent.___IsPrototype = false;
                    if (this.___document != null)
                    {
                        ___speechSynthehesisEvent.___ownerDocumentWeakReference = new WeakReference(this.___document);

                    }
                    if (commonLog.LoggingEnabled && commonLog.LogLevel >= 5)
                    {
                        commonLog.LogEntry("MultiversalWindow.___createObject({0}) will create Element as \"{1}\"", ___instanceName, ___speechSynthehesisEvent);
                    }
                    return ___speechSynthehesisEvent;
                    
                case "SpeechSynthesisUtterance":
                    CHtmlWebSpeechSynthesisUtterance ___sppechUtterrance = new CHtmlWebSpeechSynthesisUtterance();
                    ___sppechUtterrance.___IsPrototype = false;
                    if (this.___document != null)
                    {
                        ___sppechUtterrance.___ownerDocumentWeakReference = new WeakReference(this.___document);

                    }
                    if (commonLog.LoggingEnabled && commonLog.LogLevel >= 5)
                    {
                        commonLog.LogEntry("MultiversalWindow.___createObject({0}) will create Element as \"{1}\"", ___instanceName, ___sppechUtterrance );
                    }
                    return ___sppechUtterrance;

                case "SpeechSynthehesisVoice":
                    CHtmlWebSpeechSynthesisVoice ___speechSynthehesisVoice = new CHtmlWebSpeechSynthesisVoice();
                    ___speechSynthehesisVoice.___IsPrototype = false;
                    if (this.___document != null)
                    {
                        ___speechSynthehesisVoice.___ownerDocumentWeakReference = new WeakReference(this.___document);

                    }
                    if (commonLog.LoggingEnabled && commonLog.LogLevel >= 5)
                    {
                        commonLog.LogEntry("MultiversalWindow.___createObject({0}) will create Element as \"{1}\"", ___instanceName, ___speechSynthehesisVoice);
                    }

                    return ___speechSynthehesisVoice;
                case "MutationObserver":
                    CHtmlMutationObserver ___mutationObserver = new CHtmlMutationObserver();
                    ___mutationObserver.___IsPrototype = false;
                    if (this.___document != null)
                    {
                        ___mutationObserver.___ownerDocumentWeakReference = new WeakReference(this.___document);
                    }
                    if (commonLog.LoggingEnabled && commonLog.LogLevel >= 5)
                    {
                        commonLog.LogEntry("MultiversalWindow.___createObject({0}) will create MutationObserver as \"{1}\"", ___instanceName, ___mutationObserver);
                    }
                    return ___mutationObserver;
                #endregion
            }


            if (this.___WindowsPropertiesList.ContainsKey(___instanceName))
            {
                object __winprop;
                if (this.___WindowsPropertiesList.TryGetValue(___instanceName, out __winprop))
                {

                    /*
                    if (__winprop is org.mozilla.javascript.BaseFunction)
                    {
                        try
                        {
                            org.mozilla.javascript.BaseFunction __funcObject = __winprop as org.mozilla.javascript.BaseFunction;
                            if (__funcObject != null)
                            {
                                if (commonLog.LoggingEnabled && commonLog.LogLevel >= 5)
                                {
                                    commonLog.LogEntry("CHtmlMutilversalWindow found function which seems to be constructor. invoking : {0} {1}", ___instanceName, __funcObject);
                                }
                                org.mozilla.javascript.Context contxt = org.mozilla.javascript.Context.getCurrentContext();
                                return __funcObject.construct(contxt, this.getMultiversalScopeByName("Rhino.Net") as org.mozilla.javascript.Scriptable, __args);
                            }
                        }
                        catch (Exception ex)
                        {
                            if (commonLog.LoggingEnabled && commonLog.LogLevel >= 5)
                            {
                                commonLog.LogEntry("___createObject constuctor failed.", ex);
                            }
                        }
                    }
                    */

                }
            }
            if (commonLog.LoggingEnabled && commonLog.LogLevel >= 5)
            {
                commonLog.LogEntry("TODO: {0}.___createObject({1}) created nothing", this, ___instanceName);
            }
            return null;
        }
        private CHtmlNativeArray ___createNumericArray(CHtmlNumericArrayType numType, object[] args)
        {
            CHtmlNativeArray __arrayBase = null;
            if (args == null || args.Length == 0)
            {
                __arrayBase = new CHtmlNativeArray(numType);
            }
            else
            {
                if (commonHTML.isClrNumeric(args[0]))
                {
                    __arrayBase = new CHtmlNativeArray(numType, (int)args[0]);
                }
                else
                {
                    int ___arrayLength = 0;
                    if (args[0] is System.Array)
                    {
                        System.Array __argArray = args[0] as System.Array;
                        ___arrayLength = __argArray.Length;
                        if (commonLog.LoggingEnabled &&commonLog.LogLevel >= 10)
                        {
                           commonLog.LogEntry("TODO: System.Array Convertion to float is required " + numType.ToString() + " : ");
                        }
                        __arrayBase = new CHtmlNativeArray(numType, (int)___arrayLength);
                    }

                    else if (args[0] is CHtmlNativeArray)
                    {
                        CHtmlNativeArray ___numericArrayBase = args[0] as CHtmlNativeArray;
                        if (___numericArrayBase != null)
                        {
                            ___arrayLength = (int)___numericArrayBase.length;
                            __arrayBase = new CHtmlNativeArray(numType, (int)___arrayLength);
                            __arrayBase.___copyArrayFromSourceArray(___numericArrayBase);
                        }
                    }
                    else if (commonHTML.isClrNumeric(args[0]))
                    {
                        __arrayBase = new CHtmlNativeArray(numType, (int)args[0]);
                    }
                    /*
                    else if (args[0] is RhinoNetProcessor.MultiversalWrapperObject)
                    {
                        RhinoNetProcessor.MultiversalWrapperObject nativeObject = args[0] as RhinoNetProcessor.MultiversalWrapperObject;
                        object unwrappedobject = nativeObject.unwrap();
                        if (unwrappedobject != null)
                        {
                            if (unwrappedobject is CHtmlNativeArray)
                            {
                                CHtmlNativeArray ___numericArrayBase = unwrappedobject as CHtmlNativeArray;
                                ___arrayLength = (int)___numericArrayBase.length;
                                __arrayBase = new CHtmlNativeArray(numType, (int)___arrayLength);
                                __arrayBase.___copyArrayFromSourceArray(___numericArrayBase);

                            }
                        }
                    }
                    */
                }
            }
            if (__arrayBase == null)
            {
                if (commonLog.LoggingEnabled &&commonLog.LogLevel >= 10)
                {
                   commonLog.LogEntry("TODO: createNumericArray needs to process " + numType.ToString() + " : ");
                }
                __arrayBase = new CHtmlNativeArray(numType);
            }

            return __arrayBase;
        }
        #endregion
        #region StandardProperties
        /// <summary>
        /// set window.onXYZ function by name
        /// </summary>
        /// <param name="___name">name of function</param>
        /// <param name="___func">function object</param>
        public void ___set_onfunction_property(string ___name, object ___func)
        {
            switch(this)
            {
                case CHtmlWorkerWindow ___workerWindow:
                    this.___properties[___name] = ___func;

                    return;
                case CHtmlSharedWorkerWindow  ___workerWindow:
                    this.___properties[___name] = ___func;

                    return;
                case CHtmlMultiversalWindow ___multiversalWindow:
                    if (___multiversalWindow.___document == null)
                    {
                        throw new Exception("CHtmlMultiversalWindow.___set_onfunction_property called but ___document is null.");
                    }
                    break;
                default:
                    throw new Exception("Unknown window type for ___set_onfunction_property");
            }
            if (this.___document != null)
            {
                this.___document.___set_onfunction_viaWindow(___name, ___func);
            }
        }
        /// <summary>
        /// ___getInner window.onXYZ function object by name
        /// </summary>
        /// <param name="___name">name of on function</param>
        /// <returns>function</returns>
        public object ___get_onfunction_property(string ___name)
        {
            switch(this)
            {
                case CHtmlWorkerWindow cHtmlWorkerWindow:
                    return this.___properties[___name];
                case CHtmlSharedWorkerWindow cHtmlSharedWorkerWindow:
                    return this.___properties[___name];
                    break;
            }
            if (this.___document != null)
            {
                return this.___document.___get_onfunction_viaWindow(___name);
            }
            return null;
        }

        public void registerTypeConvertDelegate(Type ___convertingType, Type ___returnType, Delegate ___delegate)
        {
            throw new NotImplementedException();
        }

        public object onload
        {
            get
            {
                return this.___document.onload_viaWindow;
            }
            set
            {
                this.___document.onload_viaWindow = value;
            }
        }
        public object onunload
        {
            get
            {
                return this.___document.onunload_viaWindow;
            }
            set
            {
                this.___document.onunload_viaWindow = value;
            }
        }
        public object onresize
        {
            get
            {
                return this.___document.onresize_viaWindow;
            }
            set
            {
                this.___document.onresize_viaWindow = value;
            }
        }
        public object onkeypress
        {
            get
            {
                return this.___document.onkeypress_viaWindow;
            }
            set
            {
                this.___document.onkeypress_viaWindow = value;
            }
        }
        public object onkeydown
        {
            get
            {
                return this.___document.onkeydown_viaWindow;
            }
            set
            {
                this.___document.onkeydown_viaWindow = value;
            }
        }
        public object onkeyup
        {
            get
            {
                return this.___document.onkeyup_viaWindow;
            }
            set
            {
                this.___document.onkeyup_viaWindow = value;
            }
        }
        public object onerror
        {
            get
            {
                return this.___document.onerror_viaWindow;
            }
            set
            {
                this.___document.onerror_viaWindow = value;
            }
        }
        public object onfocus
        {
            get
            {
                return this.___document.onfocus_viaWindow;
            }
            set
            {
                this.___document.onfocus_viaWindow = value;
            }
        }
        public object onmousemove
        {
            get
            {
                return this.___document.onmousemove_viaWindow;
            }
            set
            {
                this.___document.onmousemove_viaWindow = value;
            }
        }
        public object onmousedown
        {
            get
            {
                return this.___document.onmousedown_viaWindow;
            }
            set
            {
                this.___document.onmousedown_viaWindow = value;
            }
        }
        public object onmouseenter
        {
            get
            {
                return this.___document.onmouseenter_viaWindow;
            }
            set
            {
                this.___document.onmouseenter_viaWindow = value;
            }
        }
        public object onmouseover
        {
            get
            {
                return this.___document.onmouseover_viaWindow;
            }
            set
            {
                this.___document.onmouseover_viaWindow = value;
            }
        }
        public object onmouseleave
        {
            get
            {
                return this.___document.onmouseleave_viaWindow;
            }
            set
            {
                this.___document.onmouseleave_viaWindow = value;
            }
        }
        public object onmouseout
        {
            get
            {
                return this.___document.onmouseout_viaWindow;
            }
            set
            {
                this.___document.onmouseout_viaWindow = value;
            }
        }
        public object onmouseup
        {
            get
            {
                return this.___document.onmouseup_viaWindow;
            }
            set
            {
                this.___document.onmouseup_viaWindow = value;
            }
        }

        public object onwheel
        {
            get
            {
                return this.___document.onmousewheel_viaWindow;
            }
            set
            {
                this.___document.onmousewheel_viaWindow = value;
            }
        }
        public object onmousewheel
        {
            get
            {
                return this.___document.onmousewheel_viaWindow;
            }
            set
            {
                this.___document.onmousewheel_viaWindow = value;
            }
        }
        public object onscroll
        {
            get
            {
                return this.___document.onscroll_viaWindow;
            }
            set
            {
                this.___document.onscroll_viaWindow = value;
            }
        }
        public object oncanplay
        {
            get
            {
                return this.___document.oncanplay_viaWindow;
            }
            set
            {
                this.___document.oncanplay_viaWindow = value;
            }
        }
        public object onwebkittransitione
        {
            get
            {
                return this.___document.onwebkittransitione_viaWindow;
            }
            set
            {
                this.___document.onwebkittransitione_viaWindow = value;
            }
        }
        public object onwebkitanimationstart
        {
            get
            {
                return this.___document.onwebkitanimationstart_viaWindow;
            }
            set
            {
                this.___document.onwebkitanimationstart_viaWindow = value;
            }
        }
        public object onwebkitanimationend
        {
            get
            {
                return this.___document.onwebkitanimationend_viaWindow;
            }
            set
            {
                this.___document.onwebkitanimationend_viaWindow = value;
            }
        }
        public object onwebkitanimationiteration
        {
            get
            {
                return this.___document.onwebkitanimationiteration_viaWindow;
            }
            set
            {
                this.___document.onwebkitanimationiteration_viaWindow = value;
            }
        }
        public object onwaiting
        {
            get
            {
                return this.___document.onwaiting_viaWindow;
            }
            set
            {
                this.___document.onwaiting_viaWindow = value;
            }
        }
        public object onvolumechange
        {
            get
            {
                return this.___document.onvolumechange_viaWindow;
            }
            set
            {
                this.___document.onvolumechange_viaWindow = value;
            }
        }
        public object onuserproximity
        {
            get
            {
                return this.___document.onuserproximity_viaWindow;
            }
            set
            {
                this.___document.onuserproximity_viaWindow = value;
            }
        }
        public object ontransitionend
        {
            get
            {
                return this.___document.ontransitionend_viaWindow;
            }
            set
            {
                this.___document.ontransitionend_viaWindow = value;
            }
        }
        public object ontransitionstart
        {
            get
            {
                return this.___document.ontransitionstart_viaWindow;
            }
            set
            {
                this.___document.ontransitionstart_viaWindow = value;
            }
        }
        public object ontimeupdate
        {
            get
            {
                return this.___document.ontimeupdate_viaWindow;
            }
            set
            {
                this.___document.ontimeupdate_viaWindow = value;
            }
        }
        public object onsuspend
        {
            get
            {
                return this.___document.onsuspend_viaWindow;
            }
            set
            {
                this.___document.onsuspend_viaWindow = value;
            }
        }
        public object onprint
        {
            get
            {
                return this.___document.onprint_viaWindow;
            }
            set
            {
                this.___document.onprint_viaWindow = value;
            }
        }
        public object onsubmit
        {
            get
            {
                return this.___document.onsubmit_viaWindow;
            }
            set
            {
                this.___document.onsubmit_viaWindow = value;
            }
        }
        public object onstorage
        {
            get
            {
                return this.___document.onstorage_viaWindow;
            }
            set
            {
                this.___document.onstorage_viaWindow = value;
            }
        }
        public object onstalled
        {
            get
            {
                return this.___document.onstalled_viaWindow;
            }
            set
            {
                this.___document.onstalled_viaWindow = value;
            }
        }
        public object onshow
        {
            get
            {
                return this.___document.onshow_viaWindow;
            }
            set
            {
                this.___document.onshow_viaWindow = value;
            }
        }
        public object onselect
        {
            get
            {
                return this.___document.onselect_viaWindow;
            }
            set
            {
                this.___document.onselect_viaWindow = value;
            }
        }
        public object onseeking
        {
            get
            {
                return this.___document.onseeking_viaWindow;
            }
            set
            {
                this.___document.onseeking_viaWindow = value;
            }
        }
        public object onseeked
        {
            get
            {
                return this.___document.onseeked_viaWindow;
            }
            set
            {
                this.___document.onseeked_viaWindow = value;
            }
        }
        public object onsearch
        {
            get
            {
                return this.___document.onsearch_viaWindow;
            }
            set
            {
                this.___document.onsearch_viaWindow = value;
            }
        }
        public object onreset
        {
            get
            {
                return this.___document.onreset_viaWindow;
            }
            set
            {
                this.___document.onreset_viaWindow = value;
            }
        }
        public object onabort
        {
            get
            {
                return this.___document.onabort_viaWindow;
            }
            set
            {
                this.___document.onabort_viaWindow = value;
            }
        }
        public object onbeforeunload
        {
            get
            {
                return this.___document.onbeforeunload_viaWindow;
            }
            set
            {
                this.___document.onbeforeunload_viaWindow = value;
            }
        }
        public object onbeforescriptexecute
        {
            get
            {
                return this.___document.onbeforescriptexecute_viaWindow;
            }
            set
            {
                this.___document.onbeforescriptexecute_viaWindow = value;
            }
        }
        public object onafterscriptexecute
        {
            get
            {
                return this.___document.onafterscriptexecute_viaWindow;
            }
            set
            {
                this.___document.onafterscriptexecute_viaWindow = value;
            }
        }
        public object onratechange
        {
            get
            {
                return this.___document.onratechange_viaWindow;
            }
            set
            {
                this.___document.onratechange_viaWindow = value;
            }
        }
        public object onprogress
        {
            get
            {
                return this.___document.onprogress_viaWindow;
            }
            set
            {
                this.___document.onprogress_viaWindow = value;
            }
        }
        public object onpopstate
        {
            get
            {
                return this.___document.onpopstate_viaWindow;
            }
            set
            {
                this.___document.onpopstate_viaWindow = value;
            }
        }
        public object onpointerup
        {
            get
            {
                return this.___document.onpointerup_viaWindow;
            }
            set
            {
                if (value != null)
                {
                    this.___document.onpointerup_viaWindow = value;
                }
                else {                     
                    if (commonLog.LoggingEnabled && commonLog.LogLevel >= 5)
                    {
                        commonLog.LogEntry("CHtmlMultiversalWindow.onpointerup set to null, this is not allowed.");
                    }
                }

            }
        }
        public object onpointerover
        {
            get
            {
                return this.___document.onpointerover_viaWindow;
            }
            set
            {
                if (value != null)
                {
                    this.___document.onpointerover_viaWindow = value;
                }
                else {                     
                    if (commonLog.LoggingEnabled && commonLog.LogLevel >= 5)
                    {
                        commonLog.LogEntry("CHtmlMultiversalWindow.onpointerover set to null, this is not allowed.");
                    }
                }

            }
        }
        public object onpointerout
        {
            get
            {
                return this.___document.onpointerout_viaWindow;
            }
            set
            {
                if (value != null)
                {
                    this.___document.onpointerout_viaWindow = value;
                }
                else {                     
                    if (commonLog.LoggingEnabled && commonLog.LogLevel >= 5)
                    {
                        commonLog.LogEntry("CHtmlMultiversalWindow.onpointerout set to null, this is not allowed.");
                    }
                }
       
            }
        }
        public object onpointermove
        {
            get
            {
                return this.___document.onpointermove_viaWindow;
            }
            set
            {
                if (value != null)
                {
                    this.___document.onpointermove_viaWindow = value;
                }
                else {                     if (commonLog.LoggingEnabled && commonLog.LogLevel >= 5)
                    {
                        commonLog.LogEntry("CHtmlMultiversalWindow.onpointermove set to null, this is not allowed.");
                    }
                }
            }
        }
        public object onpointerleave
        {
            get
            {
                return this.___document.onpointerleave_viaWindow;
            }
            set
            {
                if (value != null)
                {
                    this.___document.onpointerleave_viaWindow = value;
                }
                else {                     
                    if (commonLog.LoggingEnabled && commonLog.LogLevel >= 5)
                    {
                        commonLog.LogEntry("CHtmlMultiversalWindow.onpointerleave set to null, this is not allowed.");
                    }
                }
   
            }
        }
        public object onpointerenter
        {
            get
            {
                return this.___document.onpointerenter_viaWindow;
            }
            set
            {
                if (value != null)
                {
                    this.___document.onpointerenter_viaWindow = value;
                }
                else {                     
                    if (commonLog.LoggingEnabled && commonLog.LogLevel >= 5)
                    {
                        commonLog.LogEntry("CHtmlMultiversalWindow.onpointerenter set to null, this is not allowed.");
                    }
                }
                            }
        }
        public object onpointerdown
        {
            get
            {
                return this.___document.onpointerdown_viaWindow;
            }
            set
            {
                if (value != null)
                {
                    this.___document.onpointerdown_viaWindow = value;
                }
            }
        }
        public object onpointercancel
        {
            get
            {
                return this.___document.onpointercancel_viaWindow;
            }
            set
            {
                if(value != null)
                {
                    this.___document.onpointercancel_viaWindow = value;
                }
                else {                     
                    if (commonLog.LoggingEnabled && commonLog.LogLevel >= 5)
                    {
                        commonLog.LogEntry("CHtmlMultiversalWindow.onpointercancel set to null, this is not allowed.");
                    }
                }
  
            }
        }
        public object onblur
        {
            get
            {
                return this.___document.onblur_viaWindow;
            }
            set
            {
                this.___document.onblur_viaWindow = value;
            }
        }
        public object oncancel
        {
            get
            {
                return this.___document.oncancel_viaWindow;
            }
            set
            {
                this.___document.oncancel_viaWindow = value;
            }
        }
        public object onchange
        {
            get
            {
                return this.___document.onchange_viaWindow;
            }
            set
            {
                this.___document.onchange_viaWindow = value;
            }
        }
        public object onclick
        {
            get { return this.___document.onclick_viaWindow; }
            set { this.___document.onclick_viaWindow = value; }
        }
        public object ondblclick
        {
            get
            {
                return this.___document.ondblclick_viaWindow;
            }
            set
            {
                this.___document.ondblclick_viaWindow = value;
            }
        }
        public object ondevicelight
        {
            get
            {
                return this.___document.ondevicelight_viaWindow;
            }
            set
            {
                this.___document.ondevicelight_viaWindow = value;
            }
        }
        public object oncuechange
        {
            get
            {
                return this.___document.oncuechange_viaWindow;
            }
            set
            {
                this.___document.oncuechange_viaWindow = value;
            }
        }
        public object oncontextmenu
        {
            get
            {
                return this.___document.oncontextmenu_viaWindow;
            }
            set
            {
                this.___document.oncontextmenu_viaWindow = value;
            }
        }
        public object onclose
        {
            get
            {
                return this.___document.onclose_viaWindow;
            }
            set
            {
                this.___document.onclose_viaWindow = value;
            }
        }
        public object onplaying
        {
            get
            {
                return this.___document.onplaying_viaWindow;
            }
            set
            {
                this.___document.onplaying_viaWindow = value;
            }
        }
        public object onpause
        {
            get
            {
                return this.___document.onpause_viaWindow;
            }
            set
            {
                this.___document.onpause_viaWindow = value;
            }
        }
        public object oncanplaythrough
        {
            get
            {
                return this.___document.oncanplaythrough_viaWindow;
            }
            set
            {
                this.___document.oncanplaythrough_viaWindow = value;
            }
        }
        public object onplay
        {
            get
            {
                return this.___document.onplay_viaWindow;
            }
            set
            {
                this.___document.onplay_viaWindow = value;
            }
        }
        public object onpageshow
        {
            get
            {
                return this.___document.onpageshow_viaWindow;
            }
            set
            {
                this.___document.onpageshow_viaWindow = value;
            }
        }
        public object onpagehide
        {
            get
            {
                return this.___document.onpagehide_viaWindow;
            }
            set
            {
                this.___document.onpagehide_viaWindow = value;
            }
        }
        public object ononline
        {
            get
            {
                return this.___document.ononline_viaWindow;
            }
            set
            {
                this.___document.ononline_viaWindow = value;
            }
        }
        public object onoffline
        {
            get
            {
                return this.___document.onoffline_viaWindow;
            }
            set
            {
                this.___document.onoffline_viaWindow = value;
            }
        }
        public object onmspointerup
        {
            get
            {
                return this.___document.onpointerup_viaWindow;
            }
            set
            {
                this.___document.onpointerup_viaWindow = value;
            }
        }
        public object onmspointerdown
        {
            get
            {
                return this.___document.onpointerdown_viaWindow;
            }
            set
            {
                this.___document.onpointerdown_viaWindow = value;
            }
        }
        public object onmspointerout
        {
            get
            {
                return this.___document.onpointerout_viaWindow;
            }
            set
            {
                this.___document.onpointerout_viaWindow = value;
            }
        }
        public object onmspointerleave
        {
            get
            {
                return this.___document.onpointerleave_viaWindow;
            }
            set
            {
                this.___document.onpointerleave_viaWindow = value;
            }
        }
        public object onmspointerenter
        {
            get
            {
                return this.___document.onpointerenter_viaWindow;
            }
            set
            {
                this.___document.onpointerenter_viaWindow = value;
            }
        }
        public object onmspointermove
        {
            get
            {
                return this.___document.onpointermove_viaWindow;
            }
            set
            {
                this.___document.onpointermove_viaWindow = value;
            }
        }
        public object onmspointerover
        {
            get
            {
                return this.___document.onpointerover_viaWindow;
            }
            set
            {
                this.___document.onpointerover_viaWindow = value;
            }
        }
        public object onmspointercancel
        {
            get
            {
                return this.___document.onpointercancel_viaWindow;
            }
            set
            {
                this.___document.onpointercancel_viaWindow = value;
            }
        }
        public object ondevicemotion
        {
            get
            {
                return this.___document.ondevicemotion_viaWindow;
            }
            set
            {
                this.___document.ondevicemotion_viaWindow = value;
            }
        }
        public object ondeviceproximity
        {
            get
            {
                return this.___document.ondeviceproximity_viaWindow;
            }
            set
            {
                this.___document.ondeviceproximity_viaWindow = value;
            }
        }
        public object ondeviceorientation
        {
            get
            {
                return this.___document.ondeviceorientation_viaWindow;
            }
            set
            {
                this.___document.ondeviceorientation_viaWindow = value;
            }
        }
        public object ondragend
        {
            get
            {
                return this.___document.ondrag_viaWindow;
            }
            set
            {
                this.___document.ondrag_viaWindow = value;
            }
        }
        public object ondragleave
        {
            get
            {
                return this.___document.ondragleave_viaWindow;
            }
            set
            {
                this.___document.ondragleave_viaWindow = value;
            }
        }
        public object ondragover
        {
            get
            {
                return this.___document.ondragover_viaWindow;
            }
            set
            {
                this.___document.ondragover_viaWindow = value;
            }
        }
        public object ondragenter
        {
            get
            {
                return this.___document.ondragenter_viaWindow;
            }
            set
            {
                this.___document.ondragenter_viaWindow = value;
            }
        }
        public object ondragstart
        {
            get
            {
                return this.___document.ondragstart_viaWindow;
            }
            set
            {
                this.___document.ondragstart_viaWindow = value;
            }
        }
        public object ondrag
        {
            get
            {
                return this.___document.ondrag_viaWindow;
            }
            set
            {
                this.___document.ondrag_viaWindow = value;
            }
        }
        public object ondrop
        {
            get
            {
                return this.___document.ondrop_viaWindow;
            }
            set
            {
                this.___document.ondrop_viaWindow = value;
            }
        }

        public object onfocusin
        {
            get
            {
                return this.___document.onfocusin_viaWindow;
            }
            set
            {
                this.___document.onfocusin_viaWindow = value;
            }
        }
        public object onfocusout
        {
            get
            {
                return this.___document.onfocusout_viaWindow;
            }
            set
            {
                this.___document.onfocusout_viaWindow = value;
            }
        }
        public object onhashchange
        {
            get
            {
                return this.___document.onhashchange_viaWindow;
            }
            set
            {
                this.___document.onhashchange_viaWindow = value;
            }
        }
        public object onhelp
        {
            get
            {
                return this.___document.onhelp_viaWindow;
            }
            set
            {
                this.___document.onhelp_viaWindow = value;
            }
        }
        public object oninput
        {
            get
            {
                return this.___document.oninput_viaWindow;
            }
            set
            {
                this.___document.oninput_viaWindow = value;
            }
        }
        public object oninvalid
        {
            get
            {
                return this.___document.oninvalid_viaWindow;
            }
            set
            {
                this.___document.oninvalid_viaWindow = value;
            }
        }
        public object onended
        {
            get
            {
                return this.___document.onended_viaWindow;
            }
            set
            {
                this.___document.onended_viaWindow = value;
            }
        }
        public object onemptied
        {
            get
            {
                return this.___document.onemptied_viaWindow;
            }
            set
            {
                this.___document.onemptied_viaWindow = value;
            }
        }
        public object ondurationchange
        {
            get
            {
                return this.___document.ondurationchange_viaWindow;
            }
            set
            {
                this.___document.ondurationchange_viaWindow = value;
            }
        }
        public object onmessage
        {
            get
            {
                switch(___multiversalWindowType)
                {
                    case IMultiversalWindowType.NormalWindow:
                        return this.___document.onmessage_viaWindow;
                    case IMultiversalWindowType.WorkerWindow:
                    case IMultiversalWindowType.SharedWorkerWindow:
                        return this.___get_onfunction_property("onmessage");
                    default:
                        return null;
                }

       
            }
            set
            {
                switch (___multiversalWindowType)
                {
                    case IMultiversalWindowType.NormalWindow:
                        if (commonLog.LoggingEnabled && commonLog.LogLevel >= 5)
                        {
                            commonLog.LogEntry("setting onmessage  {0}", value);
                        }
                        this.___document.onmessage_viaWindow = value;
                        break;

                    case IMultiversalWindowType.WorkerWindow:
                    case IMultiversalWindowType.SharedWorkerWindow:
                        if(commonLog.LoggingEnabled && commonLog.LogLevel >= 5)
                        {
                            commonLog.LogEntry("setting onmessage from WorkerWindow {0}", value);
                        }
                        this.___set_onfunction_property("onmessage",  value);
                        break;
                    default:
                        break;
                }
            }
        }
        
        public object fetch(params object[] args)
        {
            IMultiversalScriptProcessor iprosessor = this.MultiversalScriptsHost.GetMultiversalScriptProcessor("text/javascript");

           
            Task<CHtmlFetchResponse?> task = ___fetch_Aysnc_Inner(args);


            if (iprosessor is ClearScriptProcessor.ClearScriptProcessor)
            {
                ClearScriptProcessor.ClearScriptProcessor clearScriptProcessor = iprosessor as ClearScriptProcessor.ClearScriptProcessor;
                ScriptEngine? engine = null;

                engine = clearScriptProcessor.engine;

                return task.ToPromise(engine);
            }
                
            

            // engine が取れない場合のフォールバック
            return task;


        }
        
        //  public async Task<CHtmlFetchResponse?> fetch(params object[] args)  << Original
        private async Task<CHtmlFetchResponse?> ___fetch_Aysnc_Inner(params object[] args)
        {
            IMultiversalScriptProcessor iprosessor = this.MultiversalScriptsHost.GetMultiversalScriptProcessor("text/javascript");
            ScriptEngine? clearScriptEngine = null;
            if (iprosessor is ClearScriptProcessor.ClearScriptProcessor)
            {
                ClearScriptProcessor.ClearScriptProcessor clearScriptProcessor = iprosessor as ClearScriptProcessor.ClearScriptProcessor;
                ScriptEngine? engine = null;

                clearScriptEngine = clearScriptProcessor.engine;

                
            }
            bool isJsonPrameterExists = false;
            string? ___fetchMethod = "GET";
            try
            {
                if (commonLog.LoggingEnabled && commonLog.LogLevel >= 5)
                {
                    StringBuilder sbsBuilder = new StringBuilder();
                    foreach (var arg in args)
                    {
                        sbsBuilder.AppendFormat("{0}, ", arg);
                    }
                    commonLog.LogEntry("window.fetch is called with {0}", sbsBuilder.ToString());
                }
                string ___fetchUrl = string.Empty;
                string ___fetchOptionJsonString = string.Empty;

                int argPos = 0;
                foreach (object argobj in args)
                {
                    if (argPos <= args.Length)
                    {
                        if (argPos == 0)
                        {
                            switch (argobj)
                            {
                                case string str:
                                    ___fetchUrl = str;
                                    break;
                                case CHtmlRequest cHtmlrequest:
                                    ___fetchUrl = cHtmlrequest.Url.ToString();
                                    break;
                                default:
                                    ___fetchUrl = commonHTML.GetStringValue(argobj);
                                    break;
                            }

                        }
                        else if (argPos == 1)
                        {
                            string stringJsonArg = commonHTML.GetStringValue(argobj);
                            if (string.IsNullOrEmpty(stringJsonArg) || stringJsonArg == "null" || stringJsonArg == "[undefined]" || stringJsonArg == "undefined" || stringJsonArg.StartsWith("{") == false)
                            {
                                isJsonPrameterExists = false;
                                goto fetchParseCompleted;



                                ___fetchOptionJsonString = commonTypeConverter.convertScriptingObjectToJsonString(argobj, CHtmlJSonType.FetchData);
                                isJsonPrameterExists = true;


                            }
                        }
                        else
                        {
                            break;
                        }
                        argPos++;
                    }
                }

            fetchParseCompleted:
                if(!commonHTML.isFetchSupportedScheme(___fetchUrl))
                {
                    if(commonLog.LoggingEnabled && commonLog.LogLevel > 7)
                    {
                        commonLog.LogEntry($"current this.fetch url :{___fetchUrl}: is not valid Url Scheme  for fetch method, try converting from base url");
                    }
                    if(this.___locationBase != null)
                    {
                        ___fetchUrl = commonHTML.GetAbsoluteUri(this.___locationBase.ToString(), "", ___fetchUrl);
                    }
                    if (commonLog.LoggingEnabled && commonLog.LogLevel > 7)
                    {
                        commonLog.LogEntry($"current this.fetch url :{___fetchUrl}");
                    }
                }

                if (!isJsonPrameterExists)
                {
                    try
                    {
                        Uri fetchUriObj = new Uri(___fetchUrl);
                        Dictionary<string, object> requestHeaders = new Dictionary<string, object>();
                        CHtmlFetch fetchClient =
    new CHtmlFetch(fetchUriObj);

                        fetchClient.v8ScriptEngine = clearScriptEngine;
                        
                        CHtmlFetchResponse fetchResponse =
            await fetchClient.____fetchExecuteAsync(
                ___fetchMethod ?? "GET", requestHeaders
                      );
                        if (fetchResponse != null)
                        {
                            fetchResponse.v8ScriptEngine = clearScriptEngine;
                            

                            return fetchResponse;

                        }
                    }
                    catch (Exception ex)
                    {
                        if (commonLog.LoggingEnabled && commonLog.LogLevel > 7)
                        {
                            commonLog.LogEntry($"fetch GET error : Message: {ex.Message}");
                        }
                    };



                }

                else
                {
                    try
                    {
                        Uri fetchUriObj = new Uri(___fetchUrl);
                        JsonElement jsonElement = JsonSerializer.Deserialize<JsonElement>(___fetchOptionJsonString);
                        // JSon Element
                        CHtmlFetch fetchClient =
    new CHtmlFetch(fetchUriObj);
                        if (iprosessor != null)
                        {
                            if (iprosessor is ClearScriptProcessor.ClearScriptProcessor)
                            {
                                ClearScriptProcessor.ClearScriptProcessor clearScriptProcessor = iprosessor as ClearScriptProcessor.ClearScriptProcessor;
                                ScriptEngine? engine = null;

                                engine = clearScriptProcessor.engine;
                                fetchClient.v8ScriptEngine = engine;
                            }
                        }
                        CHtmlFetchResponse response =
                            await fetchClient.____fetchExecuteAsync(
                                ___fetchMethod ?? "GET",
                                jsonElement);
                        
                    ExecuteFetchActionGet:

                        commonLog.LogEntry(
                            $"fetch status = {response.status}");

                        commonLog.LogEntry(
                            $"fetch ok = {response.ok}");

                        return response;
                    }
                    catch (Exception ex)
                    {
                        if (commonLog.LoggingEnabled && commonLog.LogLevel > 7)
                        {
                            commonLog.LogEntry($"fetch json error :{___fetchOptionJsonString} Message: {ex.Message}");
                        }
                    }
                }               
            }
            catch (Exception ex)
            {
                if (commonLog.LoggingEnabled && commonLog.LogLevel > 7)
                {
                    commonLog.LogEntry($"fetch json error final Message: {ex.Message}");
                }
            }
            return null;
                 
                            

        }
        public object onmsinertiastart
        {
            get;
            set;
        }
        public object onmsgesturechange
        {
            get;
            set;
        }
        public object onmsgesturedoubletap
        {
            get;
            set;
        }
        public object onmsgestureend
        {
            get;
            set;
        }
        public object onmsgesturehold
        {
            get;
            set;
        }
        public object onmsgesturestart
        {
            get;
            set;
        }
        public object onmsgesturetap
        {
            get;
            set;
        }
        public object onmozpointerlockerror
        {
            get;
            set;
        }
        public object onmozpointerlockchange
        {
            get;
            set;
        }
        public object onmozfullscreenerror
        {
            get;
            set;
        }
        public object onmozfullscreenchange
        {
            get
            {
                return this.___document.onfullscreenchange_viaWindow;
            }
            set
            {
                this.___document.onfullscreenchange_viaWindow = value;
            }
        }
        public object onmozfullscreencapture
        {
            get;
            set;
        }
        public object onloadstart
        {
            get
            {
                return this.___document.onloadstart_viaWindow;
            }
            set
            {
                this.___document.onloadstart_viaWindow = value;
            }
        }
        public object onlostpointercapture
        {
            get
            {
                return this.___document.onlostpointercapture_viaWindow;
            }
            set
            {
                this.___document.onlostpointercapture_viaWindow = value;
            }
        }
        public object onloadeddata
        {
            get
            {
                return this.___document.onloadeddata_viaWindow;
            }
            set
            {
                this.___document.onloadeddata_viaWindow = value;
            }
        }
        public object onloadedmetadata
        {
            get
            {
                return this.___document.onloadedmetadata_viaWindow;
            }
            set
            {
                this.___document.onloadedmetadata_viaWindow = value;
            }
        }
        public object ongotpointercapture
        {
            get;
            set;
        }
        int Interfaces.IMultiversalWindow.MultiverseWindowLevel { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        Interfaces.IMultiversalWindow Interfaces.IMultiversalWindow.MultiversalOwnerWindow
        {
           get
            {
                return null;
            }
        }

        object IMultiversalWindow.console
        {
            get {
                return this.___console;
            }
        }

        object IMultiversalWindow.navigator => throw new NotImplementedException();

        object IMultiversalWindow.location
        {
            get
            {
                if (this.___document != null)
                {
                    return this.___document.___locationBase;
                }
                return string.Empty;
            }
        }

        object IMultiversalWindow.history => throw new NotImplementedException();

        object IMultiversalWindow.document => throw new NotImplementedException();

        private IMultiversalScriptScriptEngineType ___muultiversalScriptScriptEngineTypeInner = IMultiversalScriptScriptEngineType.Unknown;
        public IMultiversalScriptScriptEngineType ___multiversalScriptScriptEngine
        {
            get
            {
                return ___muultiversalScriptScriptEngineTypeInner;
                    }
            set
            {
                ___muultiversalScriptScriptEngineTypeInner = value;
            }
        }
        internal double ___getinnerHeight()
        {



            return this.___innerHeight;
        }
        internal double ___getinnerWidth()
        {

            return this.___innerWidth;
        }

        int Interfaces.IMultiversalWindow.___getMultiversalWindowLevel()
        {
            throw new NotImplementedException();
        }

        bool Interfaces.IMultiversalWindow.has(string ___name)
        {
            return this.___WindowsPropertiesList.ContainsKey(___name);
        }

        bool Interfaces.IMultiversalWindow.has(int ___index)
        {
            throw new NotImplementedException();
        }

        object Interfaces.IMultiversalWindow.get(string ___name)
        {
            object? objValue = null;
            if(this.___WindowsPropertiesList.TryGetValue(___name, out objValue))
            {
                return objValue;
            }
            return null;
        }

        object Interfaces.IMultiversalWindow.get(int ___index)
        {
            throw new NotImplementedException();
        }

        void Interfaces.IMultiversalWindow.put(string ___name, object ___val)
        {
            throw new NotImplementedException();
        }
        object IMultiversalWindow.fetch(params object[] args)
        {
            return this.___fetch_Aysnc_Inner(args);
        }

        internal void ___drawCanvasCreatedElements(CHtmlDocument ___activeDocument)
        {
            if (this.___Disposing == true)
            {
                return;
            }
            if (commonLog.LoggingEnabled && commonLog.LogLevel >= 5)
            {
                commonLog.LogEntry("enter ___drawCanvasCreatedElements()");
            }
            //bool ___NoUseBltBlt = false;
            ICHtmlMultiversalControlInterface cHtmlMultiversalControl = this.___multiversalControl;
            try
            {
                if (___activeDocument.___IsDocumentPaintProgress == false && ___activeDocument.___CanvasContextElement2DDrawingPendingList != null)
                {
                    int ___ReferenceCount = ___activeDocument.___CanvasContextElement2DDrawingPendingList.Count;






                    CHtmlElement canvasElement = null;

                    foreach (CHtmlCanvasContext2D __canvasContext in ___activeDocument.___CanvasContextElement2DDrawingPendingList.Keys)
                    {
                        if (__canvasContext == null || __canvasContext.___parentElementWeakReference == null)
                        {
                            continue;
                        }
                        canvasElement = __canvasContext.___parentElementWeakReference.Target as CHtmlElement;
#if WINDOWS
                        if (canvasElement == null || canvasElement.___parentWeakRef == null || canvasElement.___IsElementVisible == false || canvasElement.___CanvasGdiImage == null)
                            {
                                // 2019/12/10
                                // following is added to avoid to draw dynamically createad, but not parent not assigned canvas element. - hideoyon
                                //canvasElement.___parentWeakRef == null
                                __canvasContext.___needAvoidToCallCanvasActivityIntoDocument = true;

                                continue;
                            }
#else
                        if (canvasElement == null || canvasElement.___parentWeakRef == null || canvasElement.___IsElementVisible == false || canvasElement.___CanvasSkiaBitmap == null)
                        {
                            // 2019/12/10
                            // following is added to avoid to draw dynamically createad, but not parent not assigned canvas element. - hideoyon
                            //canvasElement.___parentWeakRef == null
                            __canvasContext.___needAvoidToCallCanvasActivityIntoDocument = true;

                            continue;
                        }

#endif


                        try
                            {
                            /*
                            if (canvasElement.___ElementCanvasContextType == CanvasContextModeType.Canvas2D && canvasElement.___canvasContextActiveWeakReference != null)
                            {
                                ___C2DContext = canvasElement.___canvasContextActiveWeakReference.Target as CHtmlCanvasContext2D;
                                if (___C2DContext != null)
                                {
                                    ___C2DContext.___disposeC2DBitmapContext();
                                }
                            }
                            */
#if WINDOWS
if (cHtmlMultiversalControl != null)
                                {

                                    if (commonLog.LoggingEnabled && commonLog.LogLevel >= 5)
                                    {
                                        commonLog.LogEntry("___drawCanvasCreatedElements Paint() {0} {1}", canvasElement.___ScreenRectangle, canvasElement.___CanvasGdiImage);
                                    }
                                   cHtmlMultiversalControl.DrawImage(canvasElement.___CanvasGdiImage,canvasElement.___ScreenRectangle);
                                }
#else
                            if (commonLog.LoggingEnabled && commonLog.LogLevel >= 5)
                            {
                                commonLog.LogEntry("___drawCanvasCreatedElements Paint() {0} {1}", canvasElement.___ScreenRectangle, canvasElement.___CanvasSkiaBitmap);
                            }
                            switch (commonHTML.GraphicApiType)
                            {
                                case CHtmlGraphicAPIType.Avalonia:
                                case CHtmlGraphicAPIType.SkiaSharp:
                                    cHtmlMultiversalControl.DrawImage(canvasElement.___CanvasSkiaBitmap, canvasElement.___ScreenRectangle);

                                    break;
                            }
#endif




                        }
                            catch (Exception exImage)
                            {
                                if (commonLog.LoggingEnabled && commonLog.LogLevel >= 5)
                                {
                                    commonLog.LogEntry("___drawCanvasCreatedElements Paint()", exImage.Message);
                                }
                            }




                        }
                    }
                
            }
            catch (Exception ex)
            {
                if (commonLog.LoggingEnabled && commonLog.LogLevel >= 5)
                {
                    commonLog.LogEntry("___drawCanvasCreatedElements()", ex);
                }
            }
            finally
            {
                if (___activeDocument.___CanvasContextElement2DDrawingPendingList != null)
                {
                    ___activeDocument.___CanvasContextElement2DDrawingPendingList.Clear();
                }
    
                ___activeDocument.___IsDocumentPaintProgress = false;
            }

        }


        void Interfaces.IMultiversalWindow.put(int ___index, object ___val)
        {
            throw new NotImplementedException();
        }

        object[] Interfaces.IMultiversalWindow.getIds()
        {
            throw new NotImplementedException();
        }

        void Interfaces.IMultiversalWindow.delete(string ___name)
        {
            throw new NotImplementedException();
        }

        void Interfaces.IMultiversalWindow.delete(int ___index)
        {
            throw new NotImplementedException();
        }

        IMultiversalScriptScope Interfaces.IMultiversalWindow.getMultiversalScopeByName(string __name)
        {
            throw new NotImplementedException();
        }

        IMultiversalScriptScope Interfaces.IMultiversalWindow.getMultiversalScopeByScriptType(string ___type)
        {
            throw new NotImplementedException();
        }

        void Interfaces.IMultiversalWindow.registerTypeConvertDelegate(Type ___convertingType, Type ___returnType, Delegate ___delegate)
        {
            throw new NotImplementedException();
        }

        void Interfaces.IMultiversalWindow.initializeMultiversalScopes(bool createStandardObjects)
        {
            throw new NotImplementedException();
        }

        void Interfaces.IMultiversalWindow.registerPrototypeObject(IPrototypeFunction protofunction)
        {
            throw new NotImplementedException();
        }





        object Interfaces.IMultiversalWindow.setTimeout(object[] args)
        {
            return this.setTimeout(args);
        }








        object Interfaces.IMultiversalWindow.requestAnimationFrame(params object[] args)
        {
            double _result = -1;
            if (commonLog.LoggingEnabled && commonLog.LogLevel >= 5)
            {
                commonLog.LogEntry("IMultiversalWindow.requestAnimationFrame called");

            }

            if (args != null && args.Length >= 1)
            {
                var callback = args[0];

                switch (callback)
                {

                    case Microsoft.ClearScript.ScriptObject scriptObject:

                        _result = this.___document.___requestAnimationFrame_viaWindow(scriptObject);
                        break;
                    case NiL.JS.Core.JSValue jsValue1:

                        // JSValue が実際に Function 型か、あるいは undefined でないことを確認
                        if (jsValue1.ValueType == NiL.JS.Core.JSValueType.Function)
                        {
                            _result = this.___document.___requestAnimationFrame_viaWindow(jsValue1);
                        }
                        else
                        {
                            // undefined または他の型のJSValueの場合は何もしない
                            if (commonLog.LoggingEnabled && commonLog.LogLevel >= 5)
                            {
                                commonLog.LogEntry("requestAnimationFrame received a JSValue that is not a function. Value: {0}", jsValue1);
                            }
                        }
                        break;
                }
                    

                


            }
            return _result;
        }


        object Interfaces.IMultiversalWindow.cancelAnimationFrame(params object[] args)
        {
            return this.cancelAnimationFrame(args);
        }

        object Interfaces.IMultiversalWindow.captureEvents(params object[] args)
        {
            return this.captureEvents(args);
        }

        object Interfaces.IMultiversalWindow.releaseEvents(params object[] args)
        {
            return this.releaseEvents(args);
        }

        object Interfaces.IMultiversalWindow.dispatchEvent(params object[] args)
        {
            return this.dispatchEvent(args);
        }

        object Interfaces.IMultiversalWindow.alert(params object[] args)
        {
            return this.alert(args);
        }



        object Interfaces.IMultiversalWindow.confirm(params object[] args)
        {
            return this.confirm(args);
        }



        object Interfaces.IMultiversalWindow.open(params object[] args)
        {
            return this.open(args);
        }





        object Interfaces.IMultiversalWindow.owns(string param)
        {
            throw new NotImplementedException();
        }

        object Interfaces.IMultiversalWindow.owns(object param)
        {
            throw new NotImplementedException();
        }

        object Interfaces.IMultiversalWindow.navigate(params object[] args)
        {
            return this.navigate(args);
        }



        object Interfaces.IMultiversalWindow.showModalDialog(params object[] args)
        {
            return this.showModalDialog(args);
        }


        object Interfaces.IMultiversalWindow.moveBy(object[] args)
        {
            return this.moveBy(args);
        }

        object Interfaces.IMultiversalWindow.moveTo(object[] args)
        {
            return this.moveTo(args);
        }

        object Interfaces.IMultiversalWindow.resizeBy(object[] args)
        {
           return this.resizeBy(args);
        }

        object Interfaces.IMultiversalWindow.resizeTo(object[] args)
        {
            return this.resizeTo(args);
        }

        object Interfaces.IMultiversalWindow.scroll(object[] args)
        {
            return this.scroll(args);
        }

        object Interfaces.IMultiversalWindow.scrollTo(object[] args)
        {
            return this.scrollTo(args);
        }

        object Interfaces.IMultiversalWindow.scrollBy(object[] args)
        {
            return this.scrollBy(args);
        }

        object Interfaces.IMultiversalWindow.close(object[] args)
        {
            return this.close(args);
        }

        object Interfaces.IMultiversalWindow.find(params object[] args)
        {
            return this.find(args);
        }



        object Interfaces.IMultiversalWindow.focus(params object[] args)
        {
            return this.focus(args);
        }



        object Interfaces.IMultiversalWindow.blur(object[] args)
        {
            return this.blur(args);
        }

        object Interfaces.IMultiversalWindow.print(params object[] args)
        {
            return this.print(args);
        }



        object Interfaces.IMultiversalWindow.prompt(params object[] args)
        {
            return this.prompt(args);
        }



        object Interfaces.IMultiversalWindow.stop(params object[] args)
        {
            return this.stop(args);
        }





        object Interfaces.IMultiversalWindow.unescape(params object[] args)
        {
            return this.unescape(args);
        }

        object Interfaces.IMultiversalWindow.encodeURIComponent(params object[] args)
        {
            return this.decodeURIComponent(args);
        }

        object Interfaces.IMultiversalWindow.decodeURIComponent(params object[] args)
        {
            return this.decodeURIComponent(args);
        }

        object Interfaces.IMultiversalWindow.decodeURI(params object[] args)
        {
            return this.decodeURI(args);
        }

        object Interfaces.IMultiversalWindow.encodeURI(params object[] args)
        {
            return this.encodeURI(args);
        }

        object Interfaces.IMultiversalWindow.atob(params object[] args)
        {
            return this.atob(args);
        }



        object Interfaces.IMultiversalWindow.btoa(params object[] args)
        {
            return this.btoa(args);
        }



        void Interfaces.IMultiversalWindow.___set_onfunction_property(string ___name, object ___func)
        {
            this.___set_onfunction_property(___name, ___func);
        }

        object Interfaces.IMultiversalWindow.___get_onfunction_property(string ___name)
        {
            return this.___get_onfunction_property(___name);
        }

        object Interfaces.IMultiversalWindow.___createObject(string ___instanceName, params object[] args)
        {
           return this.___createObject(___instanceName, args);
        }

        int Interfaces.IMultiversalWindow.___getScriptProcessorCount()
        {
            throw new NotImplementedException();
        }

        object Interfaces.IMultiversalWindow.getComputedStyle(params object[] args)
        {
            System.Diagnostics.Debug.WriteLine(
    $"IMultiversalWindow.getComputedStyle called. args.Length={args?.Length ?? 0}");

            var result = this.getComputedStyle(args);

            System.Diagnostics.Debug.WriteLine(
                $"IMultiversalWindow.getComputedStyle result={result?.GetType().FullName ?? "null"}");

            return result;
        }

        object Interfaces.IMultiversalWindow.matchMedia(params object[] args)
        {
            return this.matchMedia(args);
        }



        object Interfaces.IMultiversalWindow.requestFileSystem(params object[] args)
        {
            return this.requestFileSystem(args);
        }

        object Interfaces.IMultiversalWindow.getSelection(params object[] args)
        {
            return this.getSelection(args);
        }

        IMultiversalWindow IMultiversalWindow.___getChildMultiversalWindow(int ___index)
        {
            throw new NotImplementedException();
        }

        IMultiversalWindow IMultiversalWindow.___getChildMultiversalWindow(string ___name)
        {
            throw new NotImplementedException();
        }
        private List<IMultiversalWindow> ___childMultiversalWindows = new List<IMultiversalWindow>();
        void IMultiversalWindow.___setChildMultiversalWindow(IMultiversalWindow ___childWindow)
        {
           ___childMultiversalWindows.Add(___childWindow);
        }


        IMultiversalWindow ___getChildMultiversalWindow(int ___index)
        {
            foreach(IMultiversalWindow ___childWindow in ___childMultiversalWindows)
            {
                if (___childWindow.GetHashCode()== ___index)
                {
                    return ___childWindow;
                }
            }
            return null;
        }
        
        IMultiversalWindow IMultiversalWindow.___getOwnerMultiversalWindow()
        {
            throw new NotImplementedException();
        }

        IMultiversalWindow IMultiversalWindow.___getParentMultiversalWindow()
        {
            throw new NotImplementedException();
        }

        public void ___setParentMultiversalWindow(IMultiversalWindow ___childWindow)
        {
            throw new NotImplementedException();
        }

        void IMultiversalWindow.___setParentMultiversalWindow(IMultiversalWindow ___childWindow)
        {
            throw new NotImplementedException();
        }

        object IMultiversalWindow.cancelAnimationFrame(object arg)
        {
            throw new NotImplementedException();
        }





        object IMultiversalWindow.setTimeout(object setTimeoutParam1, object setTimeoutParam2)
        {
            return this.___setTimeoutInner(new object[] { setTimeoutParam1, setTimeoutParam2});
        }





        object IMultiversalWindow.clearInterval(double timerID)
        {
            if (this.___document != null)
            {

                    try
                    {
                        this.___document.clearInterval_viaWindow(timerID);

                        if (commonLog.LoggingEnabled && commonLog.LogLevel >= 8)
                        {
                            commonLog.LogEntry("clearInterval called with id: {0}", timerID);
                        }
                    }
                    catch (Exception ex)
                    {
                        if (commonLog.LoggingEnabled && commonLog.LogLevel >= 3)
                        {
                            commonLog.LogEntry("clearInterval error: {0}", ex.Message);
                        }
                    }
                
            }
            return null;
        }

        object IMultiversalWindow.clearTimeout(double timerid)
        {
            if (this.___document != null)
            {

                    try
                    {
                        this.___document.clearTimeout_viaWindow(timerid);

                        if (commonLog.LoggingEnabled && commonLog.LogLevel >= 8)
                        {
                            commonLog.LogEntry("clearInterval called with id: {0}", timerid);
                        }
                    }
                    catch (Exception ex)
                    {
                        if (commonLog.LoggingEnabled && commonLog.LogLevel >= 3)
                        {
                            commonLog.LogEntry("clearInterval error: {0}", ex.Message);
                        }
                    }
                
            }
            return null;
        }

        object IMultiversalWindow.postMessage(params object[] args)
        {
            throw new NotImplementedException();
        }
        private bool ___skipWebAuthorityCheck;
        /// <summary>
        /// SkipWebAuthorityCheck is used to skip web authority check for XMLHttpRequest or scripts in case of local file access or other special cases. This is not a standard property and should be used with caution as it may have security implications.
        /// </summary>
        public bool skipWebAuthorityCheck
        {
            get
            {
                return this.___skipWebAuthorityCheck;
            }
            set
            {
                this.___skipWebAuthorityCheck = value;
            }
        }

        dynamic IMultiversalWindow.setInterval(params object[] args)
        {
            var result = -1;
            double intervalValue = -1;

            if (commonLog.LoggingEnabled && commonLog.LogLevel >= 5)
            {
                commonLog.LogEntry("setInterval called with args {0}", args);
            }


            if (args != null && args.Length > 0)
            {
                intervalValue = commonHTML.GetDoubleFromObject(args[1], -1);
                if (commonLog.LoggingEnabled && commonLog.LogLevel >= 5)
                {

                    if (args != null && args.Length > 0)
                    {
                        var arg = args[0];
                  
                        ; var argType = arg?.GetType().FullName ?? "null";
                        var argValue = arg?.ToString() ?? "null";
                        commonLog.LogEntry($"setInterval called with  Function Type='{argType}', Value='{intervalValue}'");
                    }
                    else
                    {
                        commonLog.LogEntry("setInterval called with no or empty arguments.");
                        return result;
                    }
                }

                var callback = args[0];
     

                    if (___document != null)
                    {
                        return ___document.setInterval_viaWindow(args[0], intervalValue);
                    }

                
    

                
            }else
            {
                 
            }

            //return this.___setIntervalInner(args);
            return result;
        }

        public static bool HasFetchSupportedScheme(ReadOnlySpan<char> fetchUrl)
        {
            // 長さが最低4文字（"wsl:" / "http:" は5文字）未満なら即 false
            if (fetchUrl.Length < 4)
                return false;

            // 先頭5文字・4文字を切り出して比較（アロケーションなし）
            if (fetchUrl.Length >= 5)
            {
                ReadOnlySpan<char> prefix5 = fetchUrl[..5];
                if (prefix5.Equals("http:", StringComparison.OrdinalIgnoreCase) ||
                    prefix5.Equals("wss:", StringComparison.OrdinalIgnoreCase) ||
                    prefix5.Equals("wsl:", StringComparison.OrdinalIgnoreCase)) // ws: の場合は "ws:" に変更
                {
                    return true;
                }
            }

            if (fetchUrl.Length >= 6)
            {
                ReadOnlySpan<char> prefix6 = fetchUrl[..6];
                if (prefix6.Equals("https:", StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }


        public void addEventListener(object name, object arg)
        {
            this.addEventListenerInner(new object[] { name, arg });
        }

        public void addEventListener(object name)
        {
            this.addEventListenerInner(new object[] { name });
        }

        public void addEventListener(object name, object arg, object useCapture)
        {
            this.addEventListenerInner(new object[] { name, arg, useCapture });
        }

        void IMultiversalWindow.removeEventListener(params object[] args)
        {
            this.___removeEventListenerInner(args);
        }

        public void removeEventListener(object name)
        {
            this.___removeEventListenerInner(new object[] { name });
        }

        public void ___removeEventListenerInner
          (object[] ___args)
        {
           throw new NotImplementedException();
        }


#endregion
        #region ___convertScriptObjectToString
        public object ___convertScriptObjectToString(params object[] args)
        {
            StringBuilder sbResult = new StringBuilder();

            try
            {
                object arg = args != null && args.Length > 0 ? args[0] : null;
             
                if (arg == null)
                {
                    sbResult.Append("null");
                }
                else
                {
         
                    if (arg is Microsoft.ClearScript.ScriptObject so)
                    {
                        try
                        {
                            var t = so.GetType();
                            var typeName = t.FullName ?? t.Name;
                            if (!string.IsNullOrEmpty(typeName) && typeName.IndexOf("Function", StringComparison.OrdinalIgnoreCase) >= 0)
                            {
                                sbResult.Append("[JS Function]");
                            }
                            else
                            {
                                sbResult.Append($"[ScriptObject:{typeName}]");
                            }
                        }
                        catch
                        {
                            sbResult.Append("[ScriptObject]");
                        }
                    }
                    else if (arg is string s)
                    {
                        sbResult.Append(s);
                    }
                    else if (arg is int i)
                    {
                        sbResult.Append(i.ToString());
                    }
                    else if (arg is double d)
                    {
                        sbResult.Append(d.ToString());
                    }
                    else if (arg is bool b)
                    {
                        sbResult.Append(b.ToString());
                    }
                    else if (arg is DateTime dt)
                    {
                        sbResult.Append(dt.ToString("o"));
                    }
                    else if (arg is System.Collections.IEnumerable ie && !(arg is string))
                    {
                        try
                        {
                            var parts = new List<string>();
                            foreach (var o in ie)
                            {
                                try { parts.Add(o?.ToString() ?? "null"); } catch { parts.Add("?"); }
                            }
                            sbResult.Append(string.Join(", ", parts));
                        }
                        catch { try { sbResult.Append(arg.ToString()); } catch { sbResult.Append("[Object]"); } }
                    }
                    else
                    {
                        try { sbResult.Append(arg.ToString()); } catch { sbResult.Append("[Object]"); }
                    }
                }

                if (commonLog.LoggingEnabled && commonLog.LogLevel >= 16)
                {
                    commonLog.LogEntry("___convertScriptObjectToString returns: {0}", sbResult.ToString() ?? "(null)");
                }
                return sbResult.ToString();
            }
            catch (System.Reflection.AmbiguousMatchException ame)
            {
                try { if (commonLog.LoggingEnabled && commonLog.LogLevel >= 3) commonLog.LogEntry("___convertScriptObjectToString AmbiguousMatchException: {0}", ame.Message); } catch { }
                return "[ScriptObject:AmbiguousMatch]";
            }
            catch (Exception ex)
            {
                try { if (commonLog.LoggingEnabled && commonLog.LogLevel >= 3) commonLog.LogEntry("___convertScriptObjectToString Exception: {0}", ex.Message); } catch { }
                return "[ScriptObject:Error]";
            }
        }
        #endregion
        internal void OnInstanceCreated(object? sender, EventArgs e)
        {
            switch(sender)
            {
                case CHtmlXMLHttpRequest _xhr:
                    if (commonLog.LoggingEnabled && commonLog.LogLevel >= 10)
                    {
                        commonLog.LogEntry("CHtmlXMLHttpRequest OnInstanceCreated...");
                    }
                    _xhr.___baseThreadURL = this.___document.URL;
                    _xhr.___MultiversalWindowWeakReference = new WeakReference(this);
                    return;
                    break;
                case CHtmlWorkerWindow workerWindow:
                

                    if (commonLog.LoggingEnabled && commonLog.LogLevel >= 10)
                    {
                        commonLog.LogEntry("CHtmlWorkerWindow OnInstanceCreated...");
                    }
                    workerWindow.baseUrl = this.___URL_Request_Current;
                    break;
                case CHtmlSharedWorkerWindow sharedWorkerWindow:


                    if (commonLog.LoggingEnabled && commonLog.LogLevel >= 10)
                    {
                        commonLog.LogEntry("CHtmlSharedWorkerWindow OnInstanceCreated...");
                    }
                     sharedWorkerWindow.baseUrl = this.___URL_Request_Current; 
                    break;


            }
            if (commonLog.LoggingEnabled && commonLog.LogLevel >= 10)
            {
                commonLog.LogEntry("OnInstanceCreated is called {0}...", sender);
            }
        }



        #region IDyamicMetaObjectProvider support to get and set properties
        public DynamicMetaObject GetMetaObject(Expression parameter)
        {
            return new CHtmlClearScriptDynamicMetaObject<CHtmlMultiversalWindow>(parameter, this);
        }
        public object GetDynamicMember(string name)
        {
            object objValue = this.get(name);
            if (commonLog.LoggingEnabled && commonLog.LogLevel >= 5)
            {
                commonLog.LogEntry("{0}.GetDynamicMember({1} returns : {2}", this, name, objValue);
            }
            return objValue;
        }
        public void SetDynamicMember(string name, object value)
        {
            if (commonLog.LoggingEnabled && commonLog.LogLevel >= 5)
            {
                commonLog.LogEntry("{0}.SettDynamicMember({1} is called value: {2}", this, name, value);
            }
            this.put(name, value);
        }
        public IEnumerable<string> GetDynamicMemberNames()
        {
            return CHtmlMultiversalWindowProperties.Keys;
        }

        void IMultiversalWindow.addEventListener(params object[] args)
        {
            this.addEventListener(args);
        }

        public void ___updateMousePosition(CHtmlMultiversalMouseEventArgsSpec mouseSpec)
        {
            this.___clearWindowEvent();
            this.___event.x = (int)mouseSpec.X;
            this.___event.y = (int)mouseSpec.Y;
            this.___event.clientX = (int)mouseSpec.X; 
            this.___event.clientY = (int)mouseSpec.Y;

        }

        public void ___updateKeyboardState(string key, bool shiftKey, bool ctrlKey, bool altKey, bool metaKey)
        {
            this.___clearWindowEvent();
            this.___event.altKey = altKey;
            this.___event.ctrlKey = ctrlKey;
            this.___event.shiftKey = shiftKey;
            this.___event.metakey = metaKey;
            this.___event.key = key;
            this.___event.code = key;

        }




        #endregion

    }


}