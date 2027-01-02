using Avalonia.Controls;

using Avalonia.Input;
using Avalonia.Threading;
using Avalonia.Markup.Xaml; 
using MultiHtmlCraft.AvaloniaControl_Form_Test;
using MultiHtmlCraft.AvaloniaControl_Form_Test.Controls;
using MultiHtmlCraft.Core;
using System;
using static System.Net.WebRequestMethods;
using System.Runtime.InteropServices;

namespace MultiHtmlCraft.AvaloniaControl_Form_Test.Views
{
    public partial class MainWindow : Window
    {
        private MultiversalAvaroniaView? _multiView;
        private void Control_DocumentLoaded(object? sender, EventArgs e)
        {
            // This event is raised when the document has finished loading in the MultiversalAvaroniaControl
            // You can perform any post-load actions here if needed
            Dispatcher.UIThread.Post(() =>
            {
                try
                {
                    _multiView?.Focus();
                    _multiView?.InvalidateVisual();
                }
                catch { }
            });
        }
        private void InitializeComponent() => AvaloniaXamlLoader.Load(this);

        public MainWindow()
        {
            InitializeComponent();

            _multiView = this.FindControl<MultiversalAvaroniaView>("MultiversalAvaroniaView");
            var txt = this.FindControl<TextBox>("txtUrl");
            var btnGo = this.FindControl<Button>("btnGo");

            // set a default URL into the textbox when the window/control is loaded
            if (txt != null)
            {
                // txt.Text = "http://localhost/html/SimpleHTMLDoc2.html"; // set your desired default URL here
                //txt.Text = "http://localhost/canvas/CanvasDrawLineTest1.html"; // Canvas Draw Lines Test
                // txt.Text = "http://localhost/canvas/CanvasQuadraricCurvetoTest1.html";
                // txt.Text = "http://localhost/canvas/CanvasBezierCavasTest1.html"; // Canvas Bezier Curve Test
                // txt.Text = "http://localhost/canvas/CanvasDrawImageSimpleTest1.html";
                //txt.Text = "http://localhost/html/ImgTest.html";// ___drawImage() OK
                // txt.Text = "http://localhost/canvas/RequestAnimationFrameTest1.html"; // Animation Frame Test
                //txt.Text = "http://localhost/canvas/CanvasFillRectTest2.html"; // Fill Rect Test OK
                // txt.Text = "http://localhost/canvas/CanvasMeasureTextTest.html";


                // txt.Text = "http://localhost/canvas/CanvasImageMove4.html"; // Canvas Image Move Test OK

                // txt.Text = "http://localhost/jstest/SetIntervalTestSimple.html";
                //txt.Text = "http://localhost/canvas/CanvasClipTest1.html";// Canvas Clip Test OK
                //txt.Text = "http://localhost/jstest/SetTimeoutTest1.html";// SetTimeout Test OK
                //  txt.Text= "http://localhost/canvas/RequestAnimationFrameRGBATest1.html";//
                // txt.Text = "http://localhost/phoria.js-master/test3_noGUI.html";
                // txt.Text = "http://localhost/phoria.js-master/test1d_nogui.html";
                // txt.Text ="http://localhost/canvas/jagarikin/angelic_weapon.html";// Angelic Weapon Test by jagarikin HSLA
                //txt.Text ="http://localhost/canvas/jagarikin/angelic_weapon_RGBA.html";// Angelic Weapon Test by jagarikin RGBA
                // txt.Text = "http://localhost/canvas/CanvasBeginPathClosePathMove.html"; // Canvas BeginPath ClosePath MoveTo Test OK

                // txt.Text = "http://localhost/phoria.js-master/test1t_noGUI.html"; // Phoria Textbure
                // txt.Text = "http://localhost/canvas/CanvasClipTest1.html"; // Canvas Clip Test OK
                //txt.Text = "http://localhost/mariohtml5-master/minTest.html"; // Mario HTML5 Test OnProgress
                ///txt.Text = "http://localhost/canvas/CanvasMouseMoveTest1.html"; //
                // txt.Text = "http://localhost/jstest/SimpleMouseMoveTest1.html"; // Simple Mouse Move Test
                // txt.Text = "http://localhost/jstest/SimpleMouseDownTest1.html";// Simple Mouse Down Test
                //  txt.Text = "http://localhost/canvas/SpaceHarrior.html";// Space Harrior Canvas Test 
                // txt.Text = "http://localhost/canvas/DoruagaTower.html";// 
                // txt.Text = "http://localhost/canvas/CrazyClimber.html";// Crazy Climber Canvas Test KeyDown Event Works
                //txt.Text = "http://localhost/jstest/KeyBoardEvent_WithKeyTest1.html";// Keyboard Event with Key Test
                //  txt.Text = "http://localhost/canvas/gradius-master/index.html";// Gradius Test
                //txt.Text = "http://localhost/canvas/CreateImageDataTest1.html";// Canvas createImageData Test, OK
                // txt.Text = "http://localhost/canvas/CanvasGetImageDataSample.html"; // Canvas GetImageData
                //txt.Text = "http://localhost/html/CSSBackgroundImageRepeat.html";// Image Repeat
                // txt.Text = "http://localhost/jstest/jqueryTest/JQuwey4_4_0_0_Test1.html"; // JQuery 4.0.0 Test matches Error
                //txt.Text = "http://localhost/jstest/jqueryTest/SimpleMatchesTest1.html";// elementMatches Test
                //txt.Text = "http://localhost/jstest/WindowDocumentAddEventListenerTesst1.html"; // Window Document AddEventListener Test OK
                //txt.Text = "http://localhost/canvas/CanvasBackBufferTest1.html";// Canvas Back Buffer Test 1 OK
                // txt.Text = "http://localhost/canvas/CanvasBackBufferTest3.html";// Canvas Back Buffer Test 3 OK


                ///txt.Text = "http://localhost/mariohtml5-master/minTest_NonJquery.html"; // Mario HTML5 Test Non JQuery Test 


                //txt.Text = "https://www.joshuakgoldberg.com/FullScreenMario/Source/"; // Canvas Fill Style Test OKE“ï½E
                //txt.Text = "http://localhost/jstest/AudioPlayTest1.html"; // Audio Play Test 1 OK
                //  txt.Text = "http://localhost/html/HtmlControlTest1.html"; // Html Control Test 1 OK
                //txt.Text = "http://localhost/html/QuerySelectorAllTest1.html";// texContent,trim() fail.
                // txt.Text = "http://localhost/canvas/CanvasGradius4.html";// Canvas Gradius 4 Test OK
                //txt.Text = "http://localhost/canvas/WindowOnloadTest1.html"; // Window onload Test
                //txt.Text = "http://localhost/canvas/CanvasBrushTest1.html"; // Canvas Brush Test 1 OK
                //txt.Text = "http://localhost/canvas/CanvasCreatePatternTest1.html";//
                // txt.Text = "http://localhost/html/HtmlControlTest1.html"; // Html Post Test 1
                // txt.Text = "http://localhost/html/HtmlPostTest2.html"; // Html Post Test 2 OK
                // txt.Text = "http://localhost/html/FetchTest1.html"; // HTML Fetch Test
                //txt.Text = "http://localhost/html/FetchTest2NoArrowFunction.html"; // HTML Fetch Test
                // txt.Text = "http://localhost/html/DocumentFunctionTest1.html"; // HTML Fetch Test  
                //txt.Text = "http://localhost/html/DeferScriptTest.html"; Defer Script Test OK
                //txt.Text = "http://localhost/html/AsyncScriptTest.html"; // Async Script Test OK
                //txt.Text = "http://localhost/canvas/tmrDevelop/TheUnderground.html";// The Underground Test by tmrDevelop
                // txt.Text = "http://localhost/canvas/Pacman1.html";// Pacman Test by tmrDevelop
                //txt.Text = "http://localhost/canvas/FillRectWithHsla.html";// OK
                //txt.Text = "http://localhost/canvas/MarksJumpingGame/index.html";
                // txt.Text = "http://localhost/jstest/jqueryTest/JQuwey371Test2.html";// JQuery 3.7.1 Test document.createElement Fail
                //txt.Text = "http://localhost/jstest/jqueryTest/JQuery371Test4.html";// JQuery 3.7.1 Test Version 4
                //txt.Text = "http://localhost/jstest/NodeNameTest1.html"; // NodeNameTest V1
                //txt.Text = "http://localhost/jstest/document_removeEventListerSample1.html"; // document.removeEventListener Sample 1
                //txt.Text = "http://localhost/canvas/CanvasImageMove6.html";//
                //txt.Text = "http://localhost/canvas/CanvasDrawGradiusBitmapStatic.html"; // Canvas Draw Gradius Bitmap Static Test
                // txt.Text = "http://localhost/neon-hexagon-forming-particles/dist/index.html"; // Neon Hexagon Forming Particles Test
                //txt.Text = "http://localhost/canvas/CanvasArcTest.html"; //
                // txt.Text = " http://localhost/canvas/RequestAmimationFrameHSLHATest2.html"; // RequestAnimationFrame HSLHA Test 2 OK
                //txt.Text = "http://localhost/jstest/WindowPropertyNumberCheck.html";// Window Property Number Check Test OK
                //txt.Text = "http://localhost/phoria.js-master/test7.html";// Phoria Test 7 OK
                // txt.Text = "http://localhost/canvas/CanvasToDataURLTest1.html";// Canvas toDataURL Test 1 OK
                //txt.Text = "http://localhost/jstest/CoonoleInfoTest1.html";// Console Info Test 1 OK
                // txt.Text = "http://localhost/jstest/VueJSTest1.html";// Jue.JS looks OK
                // txt.Text = "http://localhost/jstest/SVGInstanceOfCheckTest1.html"; // SVG InstanceOf Check Test OK
                //   txt.Text = "http://localhost/canvas/CanvasTextureBrushTest2.html";// 

                // txt.Text = "http://localhost/jstest/VueJSConsoleTest2.html"; //VueJSConsoleTest 2 Looks OK
                // txt.Text = "http://localhost/jstest/ReactJSTest1.html"; // ReactJS Test 1 Fail
                //txt.Text = "http://localhost/jstest/OwnerDocumentTest1.html"; // ReactJS this[] check Test OK 
                //txt.Text = "http://localhost/jstest/ReactJSTest2.html"; // ReactJS Test 2 Fail

                // txt.Text = "http://localhost/jstest/MessageChannelTest1.html"; // MessageChannel Test 1 
                //txt.Text = "http://localhost/canvas/CanvasRotateTest1.html";//
                //txt.Text = "http://localhost/canvas/phaser/phaserGameText1.html"; // Phaser Game Text Test 
                //  txt.Text = "http://localhost/html/HTMLVideoElementTest1.html"; // HTML Video Element Test 1 Basic ok
                // txt.Text = "http://localhost/canvas/phaser/Gamedev-Phaser-Content-Kit-gh-pages/demos/lesson16.html"; // Phaser Game Text Test 1

                // txt.Text = "http://localhost/canvas/phaser/phaser-games-collection-master/games-master/learn3/index.html"; //Phase Game Collection Test 1
                //
                //
                // txt.Text = "http://localhost/canvas/phaser/phaser-4-planet-defense-main/index.html";
                //txt.Text = "http://localhost/jstest/VideoElementPrototypeCheck.html"; // Video Element Prototype Check Test 1
                // txt.Text = "http://localhost/jstest/VideoElementPrototypeCheck3.html";
                //txt.Text = "http://localhost/canvas/GetComputedStyleTest1.html"; // GetComputedStyle Test 1
                //txt.Text = "http://localhost/canvas/VideoElementRequestVideoFrameCallbackTest1.html"; //VideoFrameCallBackTest 1
                // txt.Text = "http://localhost/jstest/JsfetchTest3.html";
                //txt.Text = "http://localhost/jstest/fetchPostTest1.html"; // Jsfetch Post Test 4
                //txt.Text = "http://localhost/jstest/PerformanceAPITest1.html"; // Performance API Test 1
                //txt.Text = "http://localhost/canvas/CanvasImageMove4.html"; // Canvas Image Move Test 4 

                // txt.Text = "http://localhost/jstest/URLSearchParamsTest1.html"; // URLSearchParams Test 1
                //txt.Text = "http://localhost/jstest/AsyncDeferSyncTest/index.html"; // Async Defer Sync Test 1 OK
                //txt.Text = "http://localhost/jstest/ElementGetBouncingRestTest1.html";// getElementById Bouncing Rest Test 1 OK
                //txt.Text = "http://localhost/jstest/DOMPerserTest1.html";// DomParserTest
                //txt.Text = "http://localhost:18080/jstest/WebSocketTest1.html";
                //txt.Text = "http://localhost/jstest/MutationObserverTest1.html"; // MutationObervertst 1
                //txt.Text = "http://localhost/jstest/MutationObserverTest2.html"; // MutationObervertst 2
                //txt.Text = "http://localhost/jstest/SetTimeoutMicrotaskTest1.html"; // SetTimeout Microtask Test 1 OK
                //txt.Text = "Mario_Game_from_Gemini1.html"; // Mario Game from Gemini Test 1 
                //txt.Text = "http://localhost/jstest/PerformanceClassTest1.html"; // Performance Class Test 1

                //txt.Text = "http://localhost/canvas/Mario_Game_from_Gemini2_Working.html"; // Mario Game from Gemini Test 2 Debug

                //txt.Text = "http://localhost/canvas/Mario_Game_from_Gemini3_with_Fireball.html"; // Mario Game from Gemini Test 2 Debug, not working.
                //txt.Text = "http://localhost/canvas/Mario_Game_from_Gemini3_Working.html"; //
                //txt.Text = "http://localhost/canvas/Xevious_Game_from_GeminiTest1.html" ; // Xevious Test From Gemini Test 1  Fuurefix suggested by Gemini, not working.
                //txt.Text = "http://localhost/canvas/Xevious_Game_from_GeminiTest2.html";// Xevious Test From Gemini Test 2 Fuurefix suggested by Gemini,


                //txt.Text = "http://localhost/canvas/Xevious_Game_from_GeminiTest3.html";// Xevious Test From Gemini Test 3 Fuurefix suggested by Gemini,

                //txt.Text = "http://localhost/canvas/Xevious_Game_from_Gemini_StrokeTest1.html";// Xevious Test From Gemini Stroke Test 1 Fuurefix suggested by Gemini,
                //txt.Text = "http://localhost/canvas/Xevious_Game_from_Gemini_TroidTest1.html"; // Xevious Test From Gemini Troid Test 1 Fuurefix suggested by Gemini, Enemy is working , Generally OK
                //txt.Text = "http://localhost/canvas/Xevious_Game_from_GeminiTest1.html"; // Xevious Test From Gemini Test 1 Fuurefix suggested by Gemini,
                //txt.Text = "http://localhost/jstest/windowScreentest1.html"; // Window Screen Test 1 Fuurefix suggested by Gemini,
                //txt.Text = "http://localhost/jstest/HTMLCSSStyleOverflowTest1.html"; // HTML CSS Style Overflow Test 1 Fuurefix suggested by Gemini,
                //txt.Text = "http://localhost/jstest/GetComputesStyleTest2.html"; // Get Computed Style Test 2 Fuurefix suggested by Gemini,
                //txt.Text = "http://localhost/jstest/XMLHttpRequestTest3.html"; // XMLHttpRequest Test 3 Fuurefix suggested by Gemini,
                // txt.Text = "http://localhost/canvas/Xevious_Game_from_Gemini5.html"; // Xevious Test From Gemini Test 4 Fuurefix suggested by Gemini, Not OK, Ground is Not Plr
                // txt.Text = "http://localhost/canvas/Xevius_Only_GroundDrawingNaskaTest4.html"; // Xevious Only Drawing Background 2
                ///
                ///txt.Text = "http://localhost/canvas/Xevious_Game_from_Gemini5.html"; // Camvas Translate and Scale Test 1


                //txt.Text = "http://localhost/jstest/XMLHttpResponseXMLTest1.html";// 
                //txt.Text = "http://localhost/jstest/ModernizerConsoleTest1.html";// Modernizer Console Test 1
                //txt.Text = "http://localhost/jstest/ModernizerConsoleTest_NonSVGTest5.html"; // Modernizer NonSVGTest 1

                //txt.Text = "http://localhost/jstest/HTMLScriptConsoleTest1.html";
                //txt.Text = "http://localhost/jstest/HTMLScriptConsoleTest1.html"; // OK
                //txt.Text = "http://localhost/jstest/PhaserJSFunctionTest1.html"; // Phaser 421 Test
                //txt.Text = "http://localhost/canvas/CanvasShadowTest1.html";// Canvas.shadow Test
                //txt.Text = "http://localhost/jstest/XMLHttprequestEventTest1.html"; //XHR ProgressEvent Text  1
                //txt.Text = "http://localhost/canvas/CanvasDrawImagewith9params.html";// DrawImage with 9 params
                //txt.Text = "http://localhost/jstest/ZZZ.html"; // ZZZ Test OK
                //txt.Text = "http://localhost/jstest/MediaElementAuidoTest1.html"; // MediaElement Start Stop Test1
                //txt.Text = "http://localhost/canvas/Pixy_JS_Test1.html";// Pixy Js Test 1
                txt.Text = "http://localhost/canvas/Pixy_JS_Test2.html";// Pixy Js legacy script Test 2
                //txt.Text = "http://localhost/canvas/Canvas_setTfansForm_transform_roate_traslateTest1.html"; //setTransform transform raote test
            }



            if (btnGo != null && txt != null && _multiView != null)
            {
                // When the Go button is clicked, await navigation and then ensure the view is focused
                btnGo.Click += async (_, __) =>
                {
                    string? url = txt.Text;
                    if (!string.IsNullOrWhiteSpace(url))
                    {
                        try
                        {
                            await _multiView.Navigate(url);

                            // ensure the view gets focus and is invalidated so it will render updated byteContent
                            Dispatcher.UIThread.Post(() =>
                            {
                                try
                                {
                                    _multiView.Focus();
                                    _multiView.InvalidateVisual();
                                }
                                catch { }
                            });
                        }
                        catch
                        {
                            // errors are logged by the control; keep UI responsive
                        }
                    }
                };

                // handle Enter key on the URL textbox
                txt.KeyDown += TxtUrl_KeyDown;
            }

            // Build the status/title string and log it
            try
            {
                var scriptEngineType = _multiView?.getMultiversalScriptScriptEngineType()?.ToString() ?? "(none)";
                string strMultiHtmlCraftLibraries = $"MultiHtmlCraft .Net: {System.Environment.Version} GraphicAPI: {commonHTML.GraphicApiType} ScriptEngines: {scriptEngineType} Managed Thread ID {System.Threading.Thread.CurrentThread.ManagedThreadId} OS : {RuntimeInformation.OSDescription} OS Architecture: {RuntimeInformation.OSArchitecture}";

                // set the window title
                this.Title = strMultiHtmlCraftLibraries;

                // log application start
                if (commonLog.LoggingEnabled)
                {
                    commonLog.LogEntry($"Application Started : {strMultiHtmlCraftLibraries}");
                }
            }
            catch (Exception ex)
            {
                // avoid throwing during window construction; log if possible
                if (commonLog.LoggingEnabled)
                {
                    commonLog.LogEntry("MainWindow: Error setting title/logging: {0}", ex);
                }
            }
        }

        private async void TxtUrl_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                var txt = sender as TextBox;
                string? url = txt?.Text;
                if (!string.IsNullOrWhiteSpace(url) && _multiView != null)
                {
                    try
                    {
                        await _multiView.Navigate(url);

                        // ensure the view gets focus and is invalidated so it will render updated byteContent
                        Dispatcher.UIThread.Post(() =>
                        {
                            try
                            {
                                _multiView.Focus();
                                _multiView.InvalidateVisual();
                            }
                            catch { }
                        });
                    }
                    catch
                    {
                        // errors are logged by the control; keep UI responsive
                    }

                    e.Handled = true;
                }
            }
        }
    }
}