using NAudio.Wave;
using SabakaLang.SDK;

namespace SLSLib;

public class SLSoundModule : ISabakaModule
{
    private class AudioInstance
    {
        public WaveOutEvent Output;
        public AudioFileReader Reader;
    }
    
    private readonly Dictionary<string, AudioInstance> sounds = new();

    [SabakaExport("load")]
    public void Load(string name, string path)
    {
        if (sounds.ContainsKey(name)) return;
        
        var reader = new AudioFileReader(path);
        var output = new WaveOutEvent();
        
        output.Init(reader);

        sounds[name] = new AudioInstance
        {
            Output = output,
            Reader = reader
        };
    }

    [SabakaExport("play")]
    public void Play(string name)
    {
        if (!sounds.TryGetValue(name, out var sound)) return;

        sound.Reader.Position = 0;
        sound.Output.Play();
    }

    [SabakaExport("loop")]
    public void Loop(string name)
    {
        if (!sounds.TryGetValue(name, out var sound)) return;

        sound.Output.PlaybackStopped += (s, e) =>
        {
            sound.Reader.Position = 0;
            sound.Output.Play();
        };
        
        sound.Output.Play();
    }

    [SabakaExport("stop")]
    public void Stop(string name)
    {
        if (!sounds.TryGetValue(name, out var sound)) return;
        
        sound.Output.Stop();
    }

    [SabakaExport("volume")]
    public void Volume(string name, double value)
    {
        if (!sounds.TryGetValue(name, out var sound)) return;
        
        sound.Output.Volume = (float) value;
    }
    
    [SabakaExport("unload")]
    public void Unload(string name)
    {
        if (!sounds.TryGetValue(name, out var sound)) return;
     
        sound.Output.Stop();
        sound.Output.Dispose();
        sound.Reader.Dispose();
        sounds.Remove(name);
    }
}