using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class QTEMash : MonoBehaviour
{
    [SerializeField] private GameObject _panel;
    [SerializeField] private Slider _bar;
    [SerializeField] private Image _icon;
    [SerializeField] private Sprite _keyboardSprite;
    [SerializeField] private Sprite _gamepadSprite;
    [SerializeField] private Key _mashKey = Key.E;
    [SerializeField] private float _pressValue = 0.1f;
    [SerializeField] private float _decayPerSecond = 0.25f;
    [SerializeField] private float _startProgress = 0.2f;
    [SerializeField] private float _timeLimit = 5f;
    [SerializeField] private float _failDamage = 40f;

    private PlayerMovement _player;
    private ZombieGrabberLogic _grabber;
    private float _progress;
    private float _timer;
    private bool _active;
    private bool _usingGamepad;

    private void Start()
    {
        _player = FindObjectOfType<PlayerMovement>();
        _panel.SetActive(false);
    }

    public void Begin(ZombieGrabberLogic grabber)
    {
        if (_active) { return; }

        _grabber = grabber;
        _progress = _startProgress;
        _timer = _timeLimit;
        _active = true;
        _panel.SetActive(true);
        UpdateIcon();
    }

    private void Update()
    {
        UpdateDevice();

        if (!_active || Time.timeScale == 0f) { return; }

        if (!_grabber.IsGrabbing)
        {
            Close();
            return;
        }

        UpdateIcon();

        _timer -= Time.deltaTime;
        _progress -= _decayPerSecond * Time.deltaTime;

        if (PressedThisFrame()) { _progress += _pressValue; }

        _progress = Mathf.Clamp01(_progress);
        _bar.value = _progress;

        if (_progress >= 1f) { Finish(true); }
        else if (_timer <= 0f) { Finish(false); }
    }

    private void UpdateDevice()
    {
        Keyboard keyboard = Keyboard.current;
        Gamepad gamepad = Gamepad.current;

        if (keyboard != null && keyboard.anyKey.wasPressedThisFrame) { _usingGamepad = false; }
        if (gamepad != null && GamepadUsed(gamepad)) { _usingGamepad = true; }
    }

    private bool GamepadUsed(Gamepad gamepad)
    {
        return gamepad.leftStick.ReadValue().sqrMagnitude > 0.25f
            || gamepad.buttonWest.wasPressedThisFrame
            || gamepad.buttonSouth.wasPressedThisFrame
            || gamepad.buttonEast.wasPressedThisFrame
            || gamepad.buttonNorth.wasPressedThisFrame;
    }

    private void UpdateIcon()
    {
        _icon.sprite = _usingGamepad ? _gamepadSprite : _keyboardSprite;
    }

    private bool PressedThisFrame()
    {
        Keyboard keyboard = Keyboard.current;
        Gamepad gamepad = Gamepad.current;

        return (keyboard != null && keyboard[_mashKey].wasPressedThisFrame)
            || (gamepad != null && gamepad.buttonWest.wasPressedThisFrame);
    }

    private void Finish(bool success)
    {
        if (!success) { _player.playerClass.Hurt(_failDamage); }

        _grabber.Release();
        Close();
    }

    private void Close()
    {
        _active = false;
        _panel.SetActive(false);
    }
}