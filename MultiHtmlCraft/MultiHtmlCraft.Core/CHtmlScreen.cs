using MultiHtmlCraft.Interfaces;

using NLog.Common;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq.Expressions;
using System.Runtime.InteropServices;
using System.Text;
#if WINDOWS
using System.Windows.Forms;
#endif
namespace MultiHtmlCraft.Core
{
    public readonly record struct CHtmlScreenSizeInfo(int? Width, int? Height, string Source);
    /// <summary>
    /// HTML5 Screen Class
    /// </summary>
    public sealed class CHtmlScreen : ICommonObjectInterface, IDynamicMetaObjectProvider
    {
        internal static Dictionary<string, object> CHtmlScreenPropertyList= createPropertyList();

        private static Dictionary<string, object> createPropertyList()
        {
            var dict = new Dictionary<string, object>();
            dict["colorDepth"] = 24;
            dict["height"] = 0;
            dict["width"] = 0;
            dict["isExtended"] = false;
            dict["pixelDepth"] = 24;
            dict["screenOrientation"] = 25;
            dict["availableWidth"] = 0;
            dict["availableHeight"] = 0;
            return dict;
        }
        private double ___colorDepth = 24;
        internal double ___height;
        internal double ___width;
        internal bool ___isExtended;
        internal double ___pixelDepth = 24;
        internal CHtmlScreenOrientation ___screenOrientation;
        public double colorDepth { get { return ___colorDepth; } }
        public double height { get
            {
                if(___height == 0)
                {
                    var sizeInfo = GetWindowSizeInfo();
                    ___height = sizeInfo.Height ?? 0;
                    ___width = sizeInfo.Width ?? 0;
                }
                
                return ___height; } 
            }
        public double width {
            
            get { if(___width == 0)
                {
                    var sizeInfo = GetWindowSizeInfo();
                    ___height = sizeInfo.Height ?? 0;
                    ___width = sizeInfo.Width ?? 0;
                }
                return ___width; } 
        
        
        }
        public bool isExtended { get { return ___isExtended; } }
        public double pixelDepth { get { return ___pixelDepth; } }

        public void setScreenSize(double width, double height)
        {
            this.___width = width;
            this.___height = height;
        }

        internal double ___availableWidth;

        internal double ___availableHeight;
        public CHtmlScreenOrientation screenOrientation { get { return ___screenOrientation; } }


        public double availableWidth { get {
                if(___availableWidth == 0)
                {
                    var sizeInfo = GetWindowSizeInfo();
                    ___availableHeight = sizeInfo.Height ?? 0;
                    ___availableWidth = sizeInfo.Width ?? 0;
                }

                return ___availableWidth; } }
        public double availableHeight { get {
                if (___availableHeight == 0)
                {
                    var sizeInfo = GetWindowSizeInfo();
                    ___availableHeight = sizeInfo.Height ?? 0;
                    ___availableWidth = sizeInfo.Width ?? 0;
                }
                return ___availableHeight;
            } }

        public CHtmlScreen()
        {
            ___screenOrientation = new CHtmlScreenOrientation();

        }
        public DynamicMetaObject GetMetaObject(Expression parameter)
        {
            return new CHtmlClearScriptDynamicMetaObject<CHtmlScreen>(parameter, this);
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



        public object ___getPropertyByName(string ___name)
        {
            if (commonLog.LoggingEnabled && commonLog.LogLevel >= 8)
            {
                commonLog.LogEntry("calling GetPropertyValue for {0} {1} '{2}' ", this.GetType(), this, ___name);
            }
            switch (commonHTML.FasterTrimAndToLower(___name))
            {
                case "colordepth":
                    return this.___colorDepth;
                case "height":
                    return this.height;
                case "width":
                    return this.width;
                case "isextended":
                    return this.___isExtended;
                case "pixeldepth":
                    return this.___pixelDepth;
                case "screenorientation":
                    return this.___screenOrientation;


                default:
                    break;
            }
            if (commonLog.LoggingEnabled && commonLog.LogLevel >= 8)
            {
                commonLog.LogEntry("GetPropertyValue for {0} {1} '{2}' failed", this.GetType(), this, ___name);
            }
            return null;
        }


        public void ___setPropertyByName(string ___name, object val)
        {
            string __nameLow = commonHTML.FasterTrimAndToLower(___name);
            switch (__nameLow)
            {

                default:
                    bool ___ValueStored = false;
                    if (commonLog.LoggingEnabled && commonLog.LogLevel >= 8)
                    {
                        commonLog.LogEntry("SetPropertyValue for {0} {1}  '{2}' = {3} Success : {4}", this.GetType(), this, ___name, val, ___ValueStored);
                    }
                    break;
            }
        }

        public void ___setPropertyByIndex(int ___index, object val)
        {
            if (commonLog.LoggingEnabled && commonLog.LogLevel >= 8)
            {
                commonLog.LogEntry("TODO : SetPropertyValueIndex for {0} \'{1}\' {2} = {3} failed", this.GetType(), this, ___index, val);
            }

        }

        public object ___getPropertyByIndex(int ___index)
        {
            if (commonLog.LoggingEnabled && commonLog.LogLevel >= 8)
            {
                commonLog.LogEntry("TODO : ___getPropertyByName by index {0} {1} {2} failed", this.GetType(), this, ___index);
            }
            return null;
        }


        public bool ___hasPropertyByName(string ___name)
        {
            if (this.___getPropertyByName(___name) != null)
            {
                return true;
            }
            else
            {
                return false;
            }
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
        public IMutilversalObjectType multiversalClassType
        {
            get
            {
                return IMutilversalObjectType.Touch;
            }
        }

        #endregion
        internal static CHtmlScreenSizeInfo GetWindowSizeInfo()
        {
            int? width = null;
            int? height = null;
            string source = "unknown";

            switch (commonHTML.GraphicApiType)
            {
#if WINDOWS
        case CHtmlGraphicAPIType.WinformsGDI:
            try
            {
                var winGDIscreen = new CHtmlScreenSizeInfo();
                if (winGDIscreen != null)
                {
                            width = winGDIscreen.Width;
                            height = winGDIscreen.Height;
                    source = "System.Windows.Forms.Screen";
                }
            }
            catch
            {
                width = null;
                height = null;
                source = "unknown";
            }
            break;


            
#else 
                /*
                case CHtmlGraphicAPIType.Avalonia:
                case CHtmlGraphicAPIType.SkiaSharp:
                    try
                    {
                        
                        var screenSize = GetLinuxX11ScreenSize();
                        width = screenSize.Width;
                        height = screenSize.Height;
                        source = screenSize.Source;
                    }
                    catch
                    {
                        width = null;
                        height = null;
                        source = "unknown";
                    }
                    break;
                */
#endif
                default:
                    try
                    {
                        var primary = GetPrimaryScreenSize();
                        width = primary.Width;
                        height = primary.Height;
                        source = primary.Source;
                    }
                    catch
                    {
                        width = null;
                        height = null;
                        source = "unknown";
                    }
                    break;
            }

            return new CHtmlScreenSizeInfo(width, height, source);
        }
        public static CHtmlScreenSizeInfo GetPrimaryScreenSize()
        {
            if (OperatingSystem.IsMacOS())
            {
                return GetMacScreenSize();
            }
            if (OperatingSystem.IsLinux())
            {
                return GetLinuxX11ScreenSize();
            }
            if (OperatingSystem.IsWindows())
            {
                return GetWindowsScreenSize();
            }

            return new CHtmlScreenSizeInfo(null, null, "Unsupported OS");
        }

        private static CHtmlScreenSizeInfo GetMacScreenSize()
        {
            try
            {
                uint mainDisplay = CGMainDisplayID();
                nuint width = CGDisplayPixelsWide(mainDisplay);
                nuint height = CGDisplayPixelsHigh(mainDisplay);
                return new CHtmlScreenSizeInfo((int)width, (int)height, "macOS CoreGraphics");
            }
            catch (Exception ex)
            {
                return new CHtmlScreenSizeInfo(null, null, $"macOS error: {ex.Message}");
            }
        }

        private static CHtmlScreenSizeInfo GetLinuxX11ScreenSize()
        {
            try
            {
                IntPtr display = XOpenDisplay(IntPtr.Zero);
                if (display == IntPtr.Zero)
                {
                    return new CHtmlScreenSizeInfo(null, null, "Linux XOpenDisplay failed (Wayland or headless?)");
                }

                try
                {
                    int screen = XDefaultScreen(display);
                    int width = XDisplayWidth(display, screen);
                    int height = XDisplayHeight(display, screen);
                    return new CHtmlScreenSizeInfo(width, height, "Linux X11");
                }
                finally
                {
                    XCloseDisplay(display);
                }
            }
            catch (Exception ex)
            {
                return new CHtmlScreenSizeInfo(null, null, $"Linux X11 error: {ex.Message}");
            }
        }

        private static CHtmlScreenSizeInfo GetWindowsScreenSize()
        {
            try
            {
                const int SM_CXSCREEN = 0;
                const int SM_CYSCREEN = 1;
                int width = GetSystemMetrics(SM_CXSCREEN);
                int height = GetSystemMetrics(SM_CYSCREEN);
                return new CHtmlScreenSizeInfo(width, height, "Windows GetSystemMetrics");
            }
            catch (Exception ex)
            {
                return new CHtmlScreenSizeInfo(null, null, $"Windows error: {ex.Message}");
            }
        }

        // --- macOS CoreGraphics ---
        [DllImport("/System/Library/Frameworks/CoreGraphics.framework/CoreGraphics")]
        private static extern uint CGMainDisplayID();

        [DllImport("/System/Library/Frameworks/CoreGraphics.framework/CoreGraphics")]
        private static extern nuint CGDisplayPixelsWide(uint display);

        [DllImport("/System/Library/Frameworks/CoreGraphics.framework/CoreGraphics")]
        private static extern nuint CGDisplayPixelsHigh(uint display);

        // --- Linux X11 ---
        [DllImport("libX11.so.6")]
        private static extern IntPtr XOpenDisplay(IntPtr display);

        [DllImport("libX11.so.6")]
        private static extern int XDefaultScreen(IntPtr display);

        [DllImport("libX11.so.6")]
        private static extern int XDisplayWidth(IntPtr display, int screenNumber);

        [DllImport("libX11.so.6")]
        private static extern int XDisplayHeight(IntPtr display, int screenNumber);

        [DllImport("libX11.so.6")]
        private static extern int XCloseDisplay(IntPtr display);

        // --- Windows User32 ---
        [DllImport("user32.dll")]
        private static extern int GetSystemMetrics(int nIndex);
    }



    public class CHtmlScreenOrientation : ICommonObjectInterface, IDynamicMetaObjectProvider
    {
        internal static Dictionary<string, object> CHtmlScreenOrientationPropertyList = createPropertyList();
        internal static Dictionary<string, object> CHtmlScreenOrientationMethodList = createMethodList();
        private static Dictionary<string, object> createMethodList()
        {
            var dict = new Dictionary<string, object>();
            dict["unlock"] = (Action<string>)((string orientation) => { });
            dict["lock"] = (Action<string>)((string orientation) => { });
            dict["onchange"] = (Action)(() => { });
            return dict;
        }

        private static Dictionary<string, object> createPropertyList()
        {
            var dict = new Dictionary<string, object>();
            dict["type"] = "landscape-primary";
            dict["angle"] = 0;
            return dict;
        }
        private string ___type = "landscape-primary";

        internal double ___angle = 0;


        public string type { get { return ___type; } }
        public double angle { get { return ___angle; } }

        public void unlock(string orientation)
        {
            if (commonLog.LoggingEnabled && commonLog.LogLevel >= 5)
            {
                commonLog.LogEntry("unlock({0}) is called", orientation);
            }
        }
        public void @lock(string orientation)
        {
            if (commonLog.LoggingEnabled && commonLog.LogLevel >= 5)
            {
                commonLog.LogEntry("lock({0}) is called", orientation);
            }
        }

        public void onchange(params object[] args)
        {
            if (commonLog.LoggingEnabled && commonLog.LogLevel >= 5)
            {
                commonLog.LogEntry("onchange() is called");
            }
        }



        public CHtmlScreenOrientation()
        {

        }
        public DynamicMetaObject GetMetaObject(Expression parameter)
        {
            return new CHtmlClearScriptDynamicMetaObject<CHtmlScreenOrientation>(parameter, this);
        }
        #region IPropertBox メンバ



        public object ___getPropertyByName(string ___name)
        {
            if (commonLog.LoggingEnabled && commonLog.LogLevel >= 8)
            {
                commonLog.LogEntry("calling GetPropertyValue for {0} {1} '{2}' ", this.GetType(), this, ___name);
            }
            switch (commonHTML.FasterTrimAndToLower(___name))
            {
                case "type":
                    return this.___type;
                case "angle":
                    return this.___angle;


                default:
                    break;
            }
            if (commonLog.LoggingEnabled && commonLog.LogLevel >= 8)
            {
                commonLog.LogEntry("GetPropertyValue for {0} {1} '{2}' failed", this.GetType(), this, ___name);
            }
            return null;
        }


        public void ___setPropertyByName(string ___name, object val)
        {
            string __nameLow = commonHTML.FasterTrimAndToLower(___name);
            switch (__nameLow)
            {

                default:
                    bool ___ValueStored = false;
                    if (commonLog.LoggingEnabled && commonLog.LogLevel >= 8)
                    {
                        commonLog.LogEntry("SetPropertyValue for {0} {1}  '{2}' = {3} Success : {4}", this.GetType(), this, ___name, val, ___ValueStored);
                    }
                    break;
            }
        }

        public void ___setPropertyByIndex(int ___index, object val)
        {
            if (commonLog.LoggingEnabled && commonLog.LogLevel >= 8)
            {
                commonLog.LogEntry("TODO : SetPropertyValueIndex for {0} \'{1}\' {2} = {3} failed", this.GetType(), this, ___index, val);
            }

        }

        public object ___getPropertyByIndex(int ___index)
        {
            if (commonLog.LoggingEnabled && commonLog.LogLevel >= 8)
            {
                commonLog.LogEntry("TODO : ___getPropertyByName by index {0} {1} {2} failed", this.GetType(), this, ___index);
            }
            return null;
        }


        public bool ___hasPropertyByName(string ___name)
        {
            if (this.___getPropertyByName(___name) != null)
            {
                return true;
            }
            else
            {
                return false;
            }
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
        public IMutilversalObjectType multiversalClassType
        {
            get
            {
                return IMutilversalObjectType.Touch;
            }
        }

        #endregion

    }
}
