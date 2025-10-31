using CefSharp;
using CefSharp.WinForms;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace VRTravelExperience
{
    internal class VRLocation
    {
        
            public double Latitude { get; set; }
            public double Longitude { get; set; }
            public string PlaceName { get; set; }
            public string VRUrl { get; set; }

            private ChromiumWebBrowser browser;

           

            private void VRLocation_Load(object sender, EventArgs e)
            {
                string htmlPath = Path.Combine(Application.StartupPath, "map.html");
                if (!File.Exists(htmlPath))
                {
                    MessageBox.Show("map.html not found in output directory!");
                    return;
                }
                string localUrl = new Uri(htmlPath).AbsoluteUri;

                browser = new ChromiumWebBrowser(localUrl)
                {
                    Dock = DockStyle.Fill
                };

          

                browser.FrameLoadEnd += Browser_FrameLoadEnd;

                // Optional: open VR video externally
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = VRUrl,
                    UseShellExecute = true
                });
            }

            private void Browser_FrameLoadEnd(object sender, FrameLoadEndEventArgs e)
            {
                if (e.Frame.IsMain)
                {
                    string js = $"goToLocation({Latitude}, {Longitude}, '{PlaceName}');";
                    browser.ExecuteScriptAsync(js);
                }
            }
        }
    }

