using CefSharp.DevTools.Browser;
using CefSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CefSharp.Handler;

namespace VRTravelExperience
{
    internal class CustomRequestHandler
    {
        protected override bool OnPermissionRequest(IWebBrowser chromiumWebBrowser, IBrowser browser, IFrame frame,
                                                string requestingUrl, PermissionType permissionType,
                                                IPermissionCallback callback)
        {
            if (permissionType == PermissionType.Geolocation)
            {
                if (!callback.IsDisposed)
                    callback.Continue(true); // Allow location permission

                return true; // We handled it
            }

            return false; // Let other permissions behave normally
        }
    }
}
