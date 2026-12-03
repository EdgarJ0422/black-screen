// Black Screen: covers every monitor in pure black and keeps the PC awake.
// Exit: Esc, double-click, or Alt+F4. T toggles stay-on-top (off by default, so a windowed game
// can sit above it). Written for the C# 5 compiler that ships with Windows.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;

[assembly: AssemblyTitle("Black Screen")]
[assembly: AssemblyProduct("Black Screen")]
[assembly: AssemblyVersion("1.0.0.0")]

static class Native
{
    public const uint ES_SYSTEM_REQUIRED = 0x00000001;
    public const uint ES_DISPLAY_REQUIRED = 0x00000002;
    public const uint ES_CONTINUOUS = 0x80000000;

    public static readonly IntPtr HWND_TOPMOST = new IntPtr(-1);
    public static readonly IntPtr HWND_NOTOPMOST = new IntPtr(-2);
    public const uint SWP_NOACTIVATE = 0x0010;
    public const uint SWP_SHOWWINDOW = 0x0040;

    [DllImport("kernel32.dll")]
    public static extern uint SetThreadExecutionState(uint flags);

    [DllImport("user32.dll", SetLastError = true)]
    public static extern bool SetWindowPos(IntPtr hWnd, IntPtr after, int x, int y, int cx, int cy, uint flags);
}

sealed class BlackForm : Form
{
    const int WM_DPICHANGED = 0x02E0;
    readonly Rectangle target;

    public BlackForm(Rectangle bounds)
    {
        target = bounds;
        Text = "Black Screen";
        AutoScaleMode = AutoScaleMode.None;
        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.Manual;
        BackColor = Color.Black;
        ShowInTaskbar = false;
        KeyPreview = true;
        Bounds = bounds;
    }

    public void Cover(bool onTop)
    {
        Native.SetWindowPos(Handle, onTop ? Native.HWND_TOPMOST : Native.HWND_NOTOPMOST, target.X, target.Y, target.Width, target.Height,
            Native.SWP_NOACTIVATE | Native.SWP_SHOWWINDOW);
    }

    protected override void WndProc(ref Message m)
    {
        if (m.Msg == WM_DPICHANGED) return; // Size is always the full monitor; never rescale it.
        base.WndProc(ref m);
    }
}

sealed class BlackContext : ApplicationContext
{
    const int GraceMs = 500; // Ignore input left over from the double-click that launched the app.

    readonly Stopwatch clock = Stopwatch.StartNew();
    readonly System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer();
    readonly int testSeconds;
    List<BlackForm> forms = new List<BlackForm>();
    string layout = "";
    bool rebuilding;
    bool stayOnTop; // Off: other windows (e.g. a windowed game) can sit above the black screen.

    public BlackContext(int testSeconds)
    {
        this.testSeconds = testSeconds;
        Cursor.Hide();
        Rebuild();
        timer.Interval = testSeconds > 0 ? 250 : 2000;
        timer.Tick += OnTick;
        timer.Start();
    }

    static string CurrentLayout()
    {
        List<string> parts = new List<string>();
        foreach (Screen s in Screen.AllScreens) parts.Add(s.DeviceName + s.Bounds + s.Primary);
        return string.Join("|", parts.ToArray());
    }

    void Rebuild()
    {
        layout = CurrentLayout();
        List<BlackForm> old = forms;
        forms = new List<BlackForm>();
        BlackForm primary = null;

        foreach (Screen s in Screen.AllScreens)
        {
            BlackForm f = new BlackForm(s.Bounds);
            f.KeyDown += OnKey;
            f.MouseDoubleClick += OnDoubleClick;
            f.FormClosed += OnClosed;
            forms.Add(f);
            f.Show();
            f.Cover(true); // Open above everything; NOTOPMOST alone would leave it behind the active window.
            if (!stayOnTop) f.Cover(false); // Then drop to a normal window that stays in front until you switch away.
            if (s.Primary) primary = f;
        }

        rebuilding = true;
        foreach (BlackForm f in old) f.Close();
        rebuilding = false;

        if (primary != null) primary.Activate(); // Esc needs keyboard focus.
    }

    void OnTick(object sender, EventArgs e)
    {
        if (testSeconds > 0 && clock.Elapsed.TotalSeconds >= testSeconds) { ExitThread(); return; }
        if (CurrentLayout() != layout) Rebuild();
        else if (stayOnTop) foreach (BlackForm f in forms) f.Cover(true);
    }

    bool Ready { get { return clock.ElapsedMilliseconds > GraceMs; } }

    void OnKey(object sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Escape && Ready) ExitThread();
        else if (e.KeyCode == Keys.T)
        {
            stayOnTop = !stayOnTop;
            foreach (BlackForm f in forms) f.Cover(stayOnTop); // Apply now: the timer only re-pins, never unpins.
        }
    }

    void OnDoubleClick(object sender, MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left && Ready) ExitThread();
    }

    void OnClosed(object sender, FormClosedEventArgs e)
    {
        if (!rebuilding) ExitThread();
    }
}

public static class Program // Public so BlackScreen.ps1 can call Main.
{
    // Exit codes: 0 normal, 2 already running, 3 keep-awake request refused.
    [STAThread]
    public static int Main(string[] args)
    {
        int testSeconds = 0;
        if (args.Length == 2 && args[0] == "--test-seconds") int.TryParse(args[1], out testSeconds);

        bool first;
        using (Mutex mutex = new Mutex(true, "Local\\BlackScreen.SingleInstance", out first))
        {
            if (!first) return 2;

            uint previous = Native.SetThreadExecutionState(
                Native.ES_CONTINUOUS | Native.ES_SYSTEM_REQUIRED | Native.ES_DISPLAY_REQUIRED);
            try
            {
                Application.EnableVisualStyles();
                Application.Run(new BlackContext(testSeconds));
            }
            finally
            {
                Native.SetThreadExecutionState(Native.ES_CONTINUOUS);
            }
            GC.KeepAlive(mutex);
            return previous == 0 ? 3 : 0;
        }
    }
}
