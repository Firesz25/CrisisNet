using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace CrisisNet.Main.Input;

public class InputManager
{
    private KeyboardState _currentKeyboard;
    private KeyboardState _previousKeyboard;

    private MouseState _currentMouse;
    private MouseState _previousMouse;

    private GamePadState _currentGamePad;
    private GamePadState _previousGamePad;

    public Point MousePosition => _currentMouse.Position;

    public void Update()
    {
        _previousKeyboard = _currentKeyboard;
        _currentKeyboard = Keyboard.GetState();

        _previousMouse = _currentMouse;
        _currentMouse = Mouse.GetState();

        _previousGamePad = _currentGamePad;
        _currentGamePad = GamePad.GetState(PlayerIndex.One);
    }

    // Call this on screen transitions to swallow any active press events
    public void ConsumeAll()
    {
        _previousKeyboard = _currentKeyboard;
        _previousMouse = _currentMouse;
        _previousGamePad = _currentGamePad;
    }

    // Keyboard
    public bool IsKeyDown(Keys key) => _currentKeyboard.IsKeyDown(key);

    public bool IsKeyPressed(Keys key) =>
        _currentKeyboard.IsKeyDown(key) && _previousKeyboard.IsKeyUp(key);

    public bool IsKeyReleased(Keys key) =>
        _currentKeyboard.IsKeyUp(key) && _previousKeyboard.IsKeyDown(key);

    // Mouse
    public bool IsLeftClickPressed() =>
        _currentMouse.LeftButton == ButtonState.Pressed
        && _previousMouse.LeftButton == ButtonState.Released;

    public bool IsRightClickPressed() =>
        _currentMouse.RightButton == ButtonState.Pressed
        && _previousMouse.RightButton == ButtonState.Released;

    // GamePad
    public bool IsButtonDown(Buttons button) => _currentGamePad.IsButtonDown(button);

    public bool IsButtonPressed(Buttons button) =>
        _currentGamePad.IsButtonDown(button) && _previousGamePad.IsButtonUp(button);
}
