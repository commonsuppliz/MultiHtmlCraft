using Avalonia.Controls.Documents;
using ClearScriptProcessor;
using Microsoft.ClearScript;
using Microsoft.ClearScript.V8;
using MultiHtmlCraft.Core; // ensure MutationObserver visible
using MultiHtmlCraft.Interfaces;
using NiL.JS.BaseLibrary;
using NilJsProcessor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Schema;
using static System.Formats.Asn1.AsnWriter;

namespace MultiHtmlCraft.Core
{
    public class CHtmlMultiversalScriptsHost : List<IMultiversalScriptScope> , IDisposable
    {
        internal Dictionary<string, IMultiversalScriptProcessor> ___HostScriptProcessors = null;

        internal IMultiversalScriptScope ___defaultScriptScope = null;

        public CHtmlMultiversalScriptsHost()
        {
            ___HostScriptProcessors = new Dictionary<string, IMultiversalScriptProcessor>();
      
        }
        public IMultiversalScriptScope defaultScriptScope
        {
            get
            {
                return ___defaultScriptScope;
            }
        }


        public void Add(IMultiversalScriptScope scriptScope)
        {
            try
            {
                base.Add(scriptScope);

                if(scriptScope.isDefaultMultiversalProcessor())
                {
                    if (___defaultScriptScope != null)
                    {
                        if (commonLog.LoggingEnabled && commonLog.LogLevel >= 8)
                        {
                            commonLog.LogEntry($"MultiversalScriptsHost default script processor already set, replacing with new one : {scriptScope}");
                        }
                    }else
                    {
                        if (commonLog.LoggingEnabled && commonLog.LogLevel >= 8)
                        {
                            commonLog.LogEntry($"MultiversalScriptsHost setting default script processor :{scriptScope}");
                        }
                    }
                    ___defaultScriptScope = scriptScope;
                }
                switch (scriptScope)
                {
                    case ClearScriptProcessorScope v8Scope:
                        {
                            if (commonLog.LoggingEnabled && commonLog.LogLevel >= 8)
                            {
                                commonLog.LogEntry("entering MultiversalScriptsHost register classes {0}", v8Scope.GetType().ToString() );
                            }
                        }
                        try
                        {
                            v8Scope.AddHostType("Node", typeof(CHtmlNode));
                            v8Scope.AddHostType("Document", typeof(CHtmlDocument));
                            v8Scope.AddHostType("HTMLDocument", typeof(CHtmlDocument));
                            v8Scope.AddHostType("Request", typeof(CHtmlRequest));
                            v8Scope.AddHostObject("host", new HostFunctions());
                            v8Scope.AddHostType("Element", typeof(CHtmlElement));
                            v8Scope.AddHostType("HTMLElement", typeof(CHtmlElement));
                            v8Scope.AddHostType("HTMLCanvasElement", typeof(CHtmlElement));
                            v8Scope.AddHostType("HTMLAudioElement", typeof(CHtmlElement));
                            v8Scope.AddHostType("HTMLBodyElement", typeof(CHtmlElement));
                            v8Scope.AddHostType("HTMLIFrameElement", typeof(CHtmlElement));
                            v8Scope.AddHostType("AudioContext", typeof(CHtmlAudioContext));
                            //v8Scope.AddHostType("XMLHttpRequest", typeof(CHtmlXMLHttpRequest)); // Comment out in order to call CHtmlMultiversalWindow.___createObject()
                            //v8Scope.AddHostType("DOMParser", typeof(CHtmlDOMParser));v   // Comment out in order to call CHtmlMultiversalWindow.___createObject()
                            v8Scope.AddHostType("Response", typeof(CHtmlFetchResponse));
                            v8Scope.AddHostType("WebSocket", typeof(CHtmlWebSocket));
                            v8Scope.AddHostType("HTMLVideoElement", typeof(CHtmlVideoElement));
                            v8Scope.AddHostType("HTMLDivElement", typeof(CHtmlElement));
                            v8Scope.AddHostType("HTMLInputElement", typeof(CHtmlInputElement));
                            v8Scope.AddHostType("HTMLButtonElement", typeof(CHtmlElement));
                            v8Scope.AddHostType("SVGElement", typeof(CHtmlSVGElement));
                            v8Scope.AddHostType("Worker", typeof(CHtmlWorkerWindow));
                            v8Scope.AddHostType("SharedWorker", typeof(CHtmlSharedWorkerWindow));
                            v8Scope.AddHostType("CSSStyleSheet", typeof(CHtmlCSSStyleSheet));
                            v8Scope.AddHostType("URLSearchParams", typeof(CHtmlURLSearchParams));
                            v8Scope.AddHostType("MutationObserver", typeof(CHtmlMutationObserver));
                            v8Scope.AddHostType("FontFace", typeof(CHtmlFontFace));
                            #region HTMLVideoElement protype defition
                            try
                            {
                                v8Scope.engine.Execute(@"(function () {
    // 元のホスト型を退避（念のため）
    const NativeHostType = globalThis.HTMLVideoElement;

    // 本物の JavaScript コンストラクタを作る
    function HTMLVideoElement() {
        // new された場合の処理（通常は document.createElement 経由なので空でOK）
    }

    // prototype を明示的に作成
    HTMLVideoElement.prototype = Object.create(Object.prototype);
    HTMLVideoElement.prototype.constructor = HTMLVideoElement;

    // requestVideoFrameCallback を prototype に載せる
    HTMLVideoElement.prototype.requestVideoFrameCallback = function (callback) {
        // 実際のインスタンス（CHtmlVideoElement）にメソッドがある場合に委譲
        if (this && typeof this.requestVideoFrameCallback === 'function') {
            return this.requestVideoFrameCallback(callback);
        }
        console.warn(""requestVideoFrameCallback is not implemented on this instance"");
        return undefined;
    };

    // グローバルを強制的に差し替え
    // 複数の方法を試す
    let success = false;

    // 方法1: 直接代入
    try {
        globalThis.HTMLVideoElement = HTMLVideoElement;
        if (globalThis.HTMLVideoElement === HTMLVideoElement) {
            success = true;
            console.log(""Method 1 (direct assignment) succeeded"");
        }
    } catch (e) {
        console.warn(""Method 1 failed:"", e.message);
    }

    // 方法2: defineProperty
    if (!success) {
        try {
            Object.defineProperty(globalThis, 'HTMLVideoElement', {
                value: HTMLVideoElement,
                writable: true,
                configurable: true,
                enumerable: false
            });
            if (globalThis.HTMLVideoElement === HTMLVideoElement) {
                success = true;
                console.log(""Method 2 (defineProperty) succeeded"");
            }
        } catch (e) {
            console.warn(""Method 2 failed:"", e.message);
        }
    }

    // 方法3: Reflect.set
    if (!success) {
        try {
            Reflect.set(globalThis, 'HTMLVideoElement', HTMLVideoElement);
            if (globalThis.HTMLVideoElement === HTMLVideoElement) {
                success = true;
                console.log(""Method 3 (Reflect.set) succeeded"");
            }
        } catch (e) {
            console.warn(""Method 3 failed:"", e.message);
        }
    }

    // 最終確認
    console.log(""--- Final check ---"");
    console.log(""typeof HTMLVideoElement:"", typeof HTMLVideoElement);
    console.log(""HTMLVideoElement === our wrapper:"", HTMLVideoElement === HTMLVideoElement);
    console.log(""prototype defined:"", typeof HTMLVideoElement.prototype !== 'undefined' && HTMLVideoElement.prototype !== null);
    console.log(""'requestVideoFrameCallback' in prototype:"", 'requestVideoFrameCallback' in HTMLVideoElement.prototype);
    console.log(""typeof prototype.requestVideoFrameCallback:"", typeof HTMLVideoElement.prototype.requestVideoFrameCallback);

    if (!success) {
        console.error(""Failed to replace HTMLVideoElement on globalThis"");
    }
})();");

                            }
                            catch (Exception ex)
                            {
                                if (commonLog.LoggingEnabled && commonLog.LogLevel >= 8)
                                {
                                    commonLog.LogEntry(" MultiversalScriptsHost register classes error for HTMLVideoElement requestVideoFrameCallback ", ex);
                                }
                            }
                            #endregion


                            #region HTMLCanvasElement protype defition
                            try
                            {
                                v8Scope.engine.Execute(@"// 純粋な JavaScript のコンストラクタとして定義
function HTMLCanvasElement() {
    // 必要に応じて skewX# 側のインスタンスを内部で生成・紐付け
    // 例: this._nativeElement = new CInternalCanvasElement();
}

// 標準的なプロトタイプの設定
HTMLCanvasElement.prototype = Object.create(Object.prototype);
HTMLCanvasElement.prototype.constructor = HTMLCanvasElement;

// グローバルに配置
globalThis.HTMLCanvasElement = HTMLCanvasElement;
    
");

                            }
                            catch (Exception ex)
                            {
                                if (commonLog.LoggingEnabled && commonLog.LogLevel >= 8)
                                {
                                    commonLog.LogEntry(" MultiversalScriptsHost register classes error for HTMLCanvasElement prototype definition ", ex);
                                }
                            }
                            #endregion


                            // v8Scope.AddHostType("MessageChannel", typeof(CHtmlMessageChannel)); should use ___createObject instead of constructor to avoid passing ScriptObject to constructor
                            // v8Scope.AddHostType("MessagePort", typeof(CHtmlMessagePort));
                            /*
                            try
                            {
                                v8Scope.engine.Execute("console.log(Object.getPrototypeOf(document.createElement('video')) === HTMLVideoElement.prototype)");
                            }catch (Exception ex)
                            {
                                
                            }
                            */

                            v8Scope.engine.Execute(@"
    Object.defineProperty(SVGElement, Symbol.hasInstance, {
        value: function(instance) {
            return instance != null && host.isType(SVGElement, instance);
        }
    });
");
                            // Register MutationObserver so scripts can use `new MutationObserver()`
                            // v8Scope.AddHostType("MutationObserver", typeof(CHtmlMutationObserver));
                            /*
                              v8Scope.engine.Execute(@"
     console.log('1. start');
     console.log('2. MutationObserver =', MutationObserver);
     console.log('3. new MutationObserver =', new MutationObserver(() => {}));
     console.log('4. instanceof =', new MutationObserver(() => {}) instanceof MutationObserver);
     console.log('5. end');
 ");
                            */
                            // create observer without passing ScriptObject to constructor (safer)
                            v8Scope.AddHostObject("___createMutationObserver", new Func<object>(() =>
                            {
                                return new CHtmlMutationObserver();
                            }));

                            // register function to set ScriptObject callback from the V8 context
                            v8Scope.AddHostObject("___registerMutationObserverCallback", new Action<object, object>((observerObj, callbackObj) =>
                            {
                                try
                                {
                                    if (observerObj != null && callbackObj is Microsoft.ClearScript.ScriptObject so)
                                    {
                                        var obsInstance = observerObj;
                                        var mi = obsInstance.GetType().GetMethod("SetScriptCallback", new Type[] { typeof(Microsoft.ClearScript.ScriptObject) });
                                        if (mi != null)
                                        {
                                            mi.Invoke(obsInstance, new object[] { so });
                                        }
                                        else
                                        {
                                            // fallback: attempt dynamic invocation
                                            try { ((dynamic)obsInstance).SetScriptCallback(so); } catch { }
                                        }
                                    }
                                }
                                catch { }
                            }));

            
                        
                                                  

                            ;



                            HostFunctions host = new HostFunctions();
                            ExtendedHostFunctions exHost = new ExtendedHostFunctions();
                            /*
                            setupHasInstance(host, exHost, v8Scope.engine);
                            setupHasInstance(new Action(() => { }), exHost, v8Scope.engine);
                            setupHasInstance(new PropertyBag(), exHost, v8Scope.engine);
                            */


                            if (commonLog.LoggingEnabled && commonLog.LogLevel >= 8)
                            {
                                commonLog.LogEntry(" MultiversalScriptsHost register classes sucess for ClearScriptProcessorScope ");
                            }
                        } catch (Exception ex)
                        {
                            if (commonLog.LoggingEnabled && commonLog.LogLevel >= 8)
                            {
                                commonLog.LogEntry(" MultiversalScriptsHost register classes error for ClearScriptProcessorScope ", ex);
                            }
                        }
                        break;
                    case NilJsProcessor.NilJsScope niljsscope:
                        {
                            if (commonLog.LoggingEnabled && commonLog.LogLevel >= 8)
                            {
                                commonLog.LogEntry("entering MultiversalScriptsHost register classes {0} for NilJsScope", niljsscope.GetType().ToString());
                            }
                            if (commonLog.LoggingEnabled && commonLog.LogLevel >= 8)
                            {
                                commonLog.LogEntry(" MultiversalScriptsHost register classes sucess for NilJsScope ");
                            }
                        }
                        try
                        {
                            // Register essential constructors so scripts can use e.g. new Image(), new XMLHttpRequest(), etc.
                            niljsscope.defineConstructor(typeof(CHtmlNode), "Node");
                            niljsscope.defineConstructor(typeof(CHtmlDocument), "Document");
                            niljsscope.defineConstructor(typeof(CHtmlImage), "Image");
                            niljsscope.defineConstructor(typeof(CHtmlXMLHttpRequest), "XMLHttpRequest");
                            niljsscope.defineConstructor(typeof(CHtmlRequest), "Request");
                            niljsscope.defineConstructor(typeof(CHtmlWindowURL), "URL");
                            niljsscope.defineConstructor(typeof(CHtmlElement), "Element");
                            niljsscope.defineConstructor(typeof(CHtmlElement), "HTMLElement");
                            niljsscope.defineConstructor(typeof(CHtmlElement), "HTMLIFrameElement");
                            niljsscope.defineConstructor(typeof(CHtmlElement), "HTMLDivElement");
                            niljsscope.defineConstructor(typeof(CHtmlInputElement), "HTMLInputElement");
                            niljsscope.defineConstructor(typeof(CHtmlElement), "HTMLButtonElement");
                            niljsscope.defineConstructor(typeof(CHtmlSVGElement), "SVGElement");
                            niljsscope.defineConstructor(typeof(CHtmlWorkerWindow), "Worker");
                            niljsscope.defineConstructor(typeof(CHtmlSharedWorkerWindow), "SharedWorker");
                            niljsscope.defineConstructor(typeof(CHtmlURLSearchParams), "URLSearchParams");
                            niljsscope.defineConstructor(typeof(CHtmlFontFace), "FontFace");
                            // Register MutationObserver constructor for NilJs
                            niljsscope.defineConstructor(typeof(CHtmlMutationObserver), "MutationObserver");
                            // Do not define MutationObserver here so window.___createObject will be used instead.
                        }
                        catch (Exception ex)
                        {
                            if (commonLog.LoggingEnabled && commonLog.LogLevel >= 8)
                            {
                                commonLog.LogEntry(" MultiversalScriptsHost register classes error for NilJsScope", ex);
                            }
                        }

                        break;
                    default:
                        {
                            string unkownsciptScpope = scriptScope.GetType().ToString();
                            if (commonLog.LoggingEnabled && commonLog.LogLevel >= 8)
                            {
                                commonLog.LogEntry("MultiversalScriptsHost calling unkownsciptScpope : {0}", unkownsciptScpope);
                            }
                            // Add Dynamic Type from Assembly for Custom ScriptScope
                            try
                            {

                                if (commonLog.LoggingEnabled && commonLog.LogLevel >= 8)
                                {
                                    commonLog.LogEntry(" MultiversalScriptsHost register classes sucess for unkownsciptScpope ");
                                }
                            }
                            catch (Exception ex)
                            {
                                if (commonLog.LoggingEnabled && commonLog.LogLevel >= 8)
                                {
                                    commonLog.LogEntry(" MultiversalScriptsHost register classes error for unkownsciptScpope ", ex);
                                }
                            }

                        }
                        break;
                }

                foreach (string s in scriptScope.getMultiversalInvokeScriptNames())
                {

                    ___HostScriptProcessors[s] = scriptScope.getMultiversalScriptProcessor();

                }
            }
            catch (Exception e)
            {
                if (commonLog.LoggingEnabled && commonLog.LogLevel < 10)
                {
                    commonLog.LogEntry("ScriptHost.Add() Error.", this);
                }
            }
        }

  

        public IMultiversalScriptProcessor GetMultiversalScriptProcessor(string scriptName)
        {
            IMultiversalScriptProcessor scriptProcessor = null;
            try
            {
                if (___HostScriptProcessors.TryGetValue(scriptName, out scriptProcessor))
                {

                    return scriptProcessor;
                }

                else return ___defaultScriptScope.getMultiversalScriptProcessor();


            }
            catch (Exception e)
            {
                {
                    return null;
                }

            }
        }

        public IMultiversalScriptProcessor GetMultiversalScriptProcessor(Type scriptType)
        {
            IMultiversalScriptProcessor scriptProcessor = null;
            try
            {
                foreach (var kvp in ___HostScriptProcessors)
                {
                    if (kvp.Value.GetType() == scriptType)
                    {
                        scriptProcessor = kvp.Value;
                        return scriptProcessor;
                    }
                }
                return ___defaultScriptScope.getMultiversalScriptProcessor();
            }
            catch (Exception e)
            {
                {
                    return null;
                }
            }
        }

        public void Dispose()
        {
            try
            {
                foreach (var scriptScope in this)
                {
                    if (commonHTML.isObjectNullOrUndefined(scriptScope) && scriptScope is IDisposable)
                    {
                        IDisposable disposableHost = scriptScope as IDisposable;
                        disposableHost.Dispose();

                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);

            }
        }

        public void Remove(IMultiversalScriptProcessor scriptProcessor)
        {
            this.Remove(scriptProcessor);
        }
        public IMultiversalScriptScope GetScriptScope(string scriptType)
        {
            return this.FirstOrDefault(x => x.GetType().Name == scriptType);
        }

    }
}
