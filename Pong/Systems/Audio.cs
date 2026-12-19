using MoonTools.ECS;
using MoonWorks.Audio;
using MoonWorks.Storage;
using Pong.Messages;
namespace Pong.Systems;

public class Audio : MoonTools.ECS.System
{
    private readonly AudioBuffer _goal;
    private readonly AudioBuffer _ballImpact;
    private readonly AudioDevice _audioDevice;

    public Audio(World world, AudioDevice audioDevice, TitleStorage titleStorage)
        :base(world)
    {
        _audioDevice = audioDevice;
        _goal = AudioDataWav.CreateBuffer(_audioDevice, titleStorage, GameUtils.GetSoundPath("goal.wav"));
        _ballImpact = AudioDataWav.CreateBuffer(_audioDevice, titleStorage, GameUtils.GetSoundPath("ball_impact.wav"));
    }

    public override void Update(TimeSpan delta)
    {
        foreach(var soundMessage in ReadMessages<PlaySoundMessage>())
        {
            var sound = soundMessage.SoundIndex == 0 ? _goal : _ballImpact;
            SourceVoice voice = _audioDevice.Obtain<TransientVoice>(sound.Format);
            voice.SetVolume(soundMessage.Volume);
            voice.SetPitch(soundMessage.Pitch);
            voice.SetPan(soundMessage.Pan);
            voice.Submit(sound);
            voice.Play();
        }
    }
}
