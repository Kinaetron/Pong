namespace Pong.Messages;

public readonly record struct EndGame(int WinnerIndex);

public readonly record struct PlaySoundMessage(
    int SoundIndex,
    float Volume = 1,
    float Pitch = 0,
    float Pan = 0
);