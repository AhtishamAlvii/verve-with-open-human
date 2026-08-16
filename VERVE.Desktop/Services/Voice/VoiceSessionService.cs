namespace VERVE.Desktop.Services.Voice;

public sealed class VoiceSessionService : IVoiceSessionService
{
    private bool _isActive;

    public bool IsActive => _isActive;

    public event EventHandler<bool>? ActiveStateChanged;

    public void Start()
    {
        if (_isActive)
            return;

        _isActive = true;

        ActiveStateChanged?.Invoke(this, true);
    }

    public void Stop()
    {
        if (!_isActive)
            return;

        _isActive = false;

        ActiveStateChanged?.Invoke(this, false);
    }
}