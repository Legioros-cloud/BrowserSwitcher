using System;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;
using Microsoft.Win32;

namespace BrowserSwitcher
{
    internal static class Program
    {
        private const string AppId = "BrowserSwitcher";
        private const string ProgId = "BrowserSwitcherHTML";

        private static string StateDir
        {
            get { return Path.GetDirectoryName(Application.ExecutablePath); }
        }

        private static string CurrentFile
        {
            get { return Path.Combine(StateDir, "current.txt"); }
        }

        [STAThread]
        private static void Main(string[] args)
        {
            RegisterAsDefaultBrowserCandidate();

            string target = GetFirstTargetArgument(args);

            if (target != null)
            {
                LaunchTargetInCurrentBrowser(target);
                return;
            }

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new SwitcherForm());
        }

        private static string GetFirstTargetArgument(string[] args)
        {
            if (args == null) return null;
            foreach (string a in args)
            {
                if (string.IsNullOrWhiteSpace(a)) continue;
                string s = a.Trim();
                if (s.StartsWith("/", StringComparison.OrdinalIgnoreCase)) continue;
                if (s.StartsWith("-", StringComparison.OrdinalIgnoreCase)) continue;

                Uri uri;
                if (Uri.TryCreate(s, UriKind.Absolute, out uri))
                {
                    if (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps)
                    {
                        string safeUrl = uri.AbsoluteUri;
                        if (string.IsNullOrEmpty(safeUrl)) continue;
                        if (safeUrl.IndexOf('"') >= 0 || safeUrl.IndexOf('\r') >= 0 ||
                            safeUrl.IndexOf('\n') >= 0 || safeUrl.IndexOf('\0') >= 0)
                            continue;

                        if (safeUrl.IndexOf(' ') >= 0)
                            safeUrl = safeUrl.Replace(" ", "%20");

                        return safeUrl;
                    }

                    string rawLocal = TryGetSafeLocalHtmlPath(s);
                    if (rawLocal != null) return rawLocal;

                    if (uri.IsFile)
                    {
                        string uriLocal = TryGetSafeLocalHtmlPath(uri.LocalPath);
                        if (uriLocal != null) return uriLocal;
                    }
                    continue;
                }

                string directLocal = TryGetSafeLocalHtmlPath(s);
                if (directLocal != null) return directLocal;
            }
            return null;
        }

        private static string TryGetSafeLocalHtmlPath(string candidate)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(candidate)) return null;
                string full = Path.GetFullPath(candidate);
                if (full.Length < 4 || !char.IsLetter(full[0]) || full[1] != ':' || full[2] != '\\')
                    return null;
                if (full.IndexOf('"') >= 0 || full.IndexOf('\r') >= 0 ||
                    full.IndexOf('\n') >= 0 || full.IndexOf('\0') >= 0)
                    return null;

                string ext = Path.GetExtension(full);
                if (!string.Equals(ext, ".html", StringComparison.OrdinalIgnoreCase) &&
                    !string.Equals(ext, ".htm", StringComparison.OrdinalIgnoreCase))
                    return null;

                if (!File.Exists(full)) return null;
                return full;
            }
            catch
            {
                return null;
            }
        }

        internal static string ReadCurrentBrowser()
        {
            try
            {
                if (File.Exists(CurrentFile))
                {
                    string s = File.ReadAllText(CurrentFile).Trim().ToLowerInvariant();
                    if (s == "brave" || s == "edge" || s == "chrome")
                        return s;
                }
            }
            catch { }
            return "brave";
        }

        internal static void WriteCurrentBrowser(string name)
        {
            try { File.WriteAllText(CurrentFile, name, System.Text.Encoding.UTF8); }
            catch { }
        }

        private static void LaunchTargetInCurrentBrowser(string target)
        {
            string browser = ReadCurrentBrowser();
            string exe = FindBrowserExecutable(browser);

            if (exe != null)
            {
                try
                {
                    var psi = new ProcessStartInfo(exe)
                    {
                        UseShellExecute = false,
                        Arguments = "--single-argument " + target
                    };
                    Process.Start(psi);
                    return;
                }
                catch { }
            }

            MessageBox.Show("Browser not found: " + browser,
                "BrowserSwitcher", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private static string FindBrowserExecutable(string browser)
        {
            string lower = browser.ToLowerInvariant();
            string relPath;

            if (lower == "brave")
                relPath = @"BraveSoftware\Brave-Browser\Application\brave.exe";
            else if (lower == "edge")
                relPath = @"Microsoft\Edge\Application\msedge.exe";
            else if (lower == "chrome")
                relPath = @"Google\Chrome\Application\chrome.exe";
            else
                return null;

            string[] roots = new[]
            {
                Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),
                Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86),
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData)
            };

            foreach (string root in roots)
            {
                if (string.IsNullOrEmpty(root)) continue;
                string full = Path.Combine(root, relPath);
                try { if (File.Exists(full)) return full; }
                catch { }
            }

            return null;
        }

        private static void RegisterAsDefaultBrowserCandidate()
        {
            try
            {
                string exe = Application.ExecutablePath;
                string quotedExe = "\"" + exe + "\"";
                string iconPath = quotedExe + ",0";
                string clientPath = @"Software\Clients\StartMenuInternet\" + AppId;
                string capPath = clientPath + @"\Capabilities";

                using (RegistryKey cls = Registry.CurrentUser.CreateSubKey(@"Software\Classes\" + ProgId))
                {
                    if (cls != null)
                    {
                        cls.SetValue("", "BrowserSwitcher URL", RegistryValueKind.String);
                        cls.SetValue("FriendlyTypeName", "BrowserSwitcher", RegistryValueKind.String);
                        cls.SetValue("URL Protocol", "", RegistryValueKind.String);
                    }
                }
                using (RegistryKey clsIcon = Registry.CurrentUser.CreateSubKey(@"Software\Classes\" + ProgId + @"\DefaultIcon"))
                {
                    if (clsIcon != null) clsIcon.SetValue("", iconPath, RegistryValueKind.String);
                }
                using (RegistryKey clsCmd = Registry.CurrentUser.CreateSubKey(@"Software\Classes\" + ProgId + @"\shell\open\command"))
                {
                    if (clsCmd != null) clsCmd.SetValue("", quotedExe + " \"%1\"", RegistryValueKind.String);
                }

                using (RegistryKey htmOpen = Registry.CurrentUser.CreateSubKey(@"Software\Classes\.htm\OpenWithProgids"))
                {
                    if (htmOpen != null) htmOpen.SetValue(ProgId, "", RegistryValueKind.String);
                }
                using (RegistryKey htmlOpen = Registry.CurrentUser.CreateSubKey(@"Software\Classes\.html\OpenWithProgids"))
                {
                    if (htmlOpen != null) htmlOpen.SetValue(ProgId, "", RegistryValueKind.String);
                }

                using (RegistryKey smi = Registry.CurrentUser.CreateSubKey(clientPath))
                {
                    if (smi != null) smi.SetValue("", "BrowserSwitcher", RegistryValueKind.String);
                }
                using (RegistryKey smiIcon = Registry.CurrentUser.CreateSubKey(clientPath + @"\DefaultIcon"))
                {
                    if (smiIcon != null) smiIcon.SetValue("", iconPath, RegistryValueKind.String);
                }
                using (RegistryKey smiCmd = Registry.CurrentUser.CreateSubKey(clientPath + @"\shell\open\command"))
                {
                    if (smiCmd != null) smiCmd.SetValue("", quotedExe, RegistryValueKind.String);
                }
                using (RegistryKey cap = Registry.CurrentUser.CreateSubKey(capPath))
                {
                    if (cap != null)
                    {
                        cap.SetValue("ApplicationName", "BrowserSwitcher", RegistryValueKind.String);
                        cap.SetValue("ApplicationDescription", "Default Browser Switcher", RegistryValueKind.String);
                    }
                }
                using (RegistryKey sm = Registry.CurrentUser.CreateSubKey(capPath + @"\Startmenu"))
                {
                    if (sm != null) sm.SetValue("StartMenuInternet", AppId, RegistryValueKind.String);
                }
                using (RegistryKey assoc = Registry.CurrentUser.CreateSubKey(capPath + @"\URLAssociations"))
                {
                    if (assoc != null)
                    {
                        assoc.SetValue("http", ProgId, RegistryValueKind.String);
                        assoc.SetValue("https", ProgId, RegistryValueKind.String);
                    }
                }
                using (RegistryKey fileAssoc = Registry.CurrentUser.CreateSubKey(capPath + @"\FileAssociations"))
                {
                    if (fileAssoc != null)
                    {
                        fileAssoc.SetValue(".htm", ProgId, RegistryValueKind.String);
                        fileAssoc.SetValue(".html", ProgId, RegistryValueKind.String);
                    }
                }

                using (RegistryKey apps = Registry.CurrentUser.CreateSubKey(@"Software\RegisteredApplications"))
                {
                    if (apps != null) apps.SetValue(AppId, capPath, RegistryValueKind.String);
                }
            }
            catch { }
        }
    }

    internal class SwitcherForm : Form
    {
        private readonly Button btnBrave;
        private readonly Button btnEdge;
        private readonly Button btnChrome;

        public SwitcherForm()
        {
            Text            = "BrowserSwitcher";
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox     = false;
            MinimizeBox     = true;
            StartPosition   = FormStartPosition.CenterScreen;
            ClientSize      = new System.Drawing.Size(320, 110);
            BackColor       = System.Drawing.Color.White;
            Font            = new System.Drawing.Font("Segoe UI", 9F);

            int pad  = 12;
            int gap  = 10;
            int btnW = (320 - pad * 2 - gap * 2) / 3;
            int btnH = 40;
            int btnY = 35;

            btnBrave  = MakeButton("Brave",  pad,                    btnY, btnW, btnH);
            btnEdge   = MakeButton("Edge",   pad + btnW + gap,       btnY, btnW, btnH);
            btnChrome = MakeButton("Chrome", pad + (btnW + gap) * 2, btnY, btnW, btnH);

            btnBrave.Click  += (s, e) => Select("brave");
            btnEdge.Click   += (s, e) => Select("edge");
            btnChrome.Click += (s, e) => Select("chrome");

            Controls.Add(btnBrave);
            Controls.Add(btnEdge);
            Controls.Add(btnChrome);

            ApplyHighlight(Program.ReadCurrentBrowser());
        }

        private static Button MakeButton(string text, int x, int y, int w, int h)
        {
            var b = new Button
            {
                Text      = text,
                Location  = new System.Drawing.Point(x, y),
                Size      = new System.Drawing.Size(w, h),
                FlatStyle = FlatStyle.Flat,
                BackColor = System.Drawing.Color.White,
                ForeColor = System.Drawing.Color.FromArgb(30, 30, 30),
                Cursor    = Cursors.Hand,
                Font      = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold)
            };
            b.FlatAppearance.BorderSize  = 1;
            b.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            return b;
        }

        private void Select(string browser)
        {
            Program.WriteCurrentBrowser(browser);
            ApplyHighlight(browser);
        }

        private void ApplyHighlight(string active)
        {
            Style(btnBrave,  active == "brave");
            Style(btnEdge,   active == "edge");
            Style(btnChrome, active == "chrome");
        }

        private static void Style(Button b, bool active)
        {
            if (active)
            {
                b.BackColor                   = System.Drawing.Color.FromArgb(0, 120, 215);
                b.ForeColor                   = System.Drawing.Color.White;
                b.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(0, 100, 180);
            }
            else
            {
                b.BackColor                   = System.Drawing.Color.White;
                b.ForeColor                   = System.Drawing.Color.FromArgb(30, 30, 30);
                b.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            }
        }
    }
}