using System.Numerics;
using Synesthesia.Engine.Platform.Render;
using Synesthesia.Engine.Util.Future;
using Synesthesia.Engine.Util.StateManagement;
using Synesthesia.Utils.Events;

namespace Synesthesia.Engine.Platform.Host;

public interface IWindowHost : IDisposable
{
    const int DEFAULT_WIDTH = 1366;
    const int DEFAULT_HEIGHT = 768;

    EventDispatcher<bool> ExitRequested { get; }
    EventDispatcher<Vector2> OnWindowResized { get; }
    EventDispatcher<Nothing> OnDeviceLowMemory { get; }
    EventDispatcher<SystemTheme> OnSystemThemeChanged { get; }
    EventDispatcher<Vector4> OnSafeAreaChanged { get; }
    State<bool> CursorInWindow { get; }
    State<WindowState> WindowState { get; }
    State<bool> WindowActive { get; }

    string Title { get; set; }

    void Flash(bool flashUntilFocused);

    void CancelFlash();

    OpenGLSurface Surface { get; }

    GraphicsDevice GraphicsDevice { get; }

    bool WindowExists { get; }

    void Initialize();

    void RunWindow();

    bool CapsLockPressed { get; }

    bool AltPressed { get; }

    bool HasKeyboard { get; }

    void Schedule(Action action);

    void Show();

    void Hide();

    void SetMouseCaptured(bool captured);

    IClipboard Clipboard { get; }

}
