using Polimorfizm2.Services;
using Polimorfizm2.Models;

var track = new TrackManager();

track.AddInstrument(new Sampler() { Name = "Sampler", SamplePath = "worble.wav"});
track.AddInstrument(new Synthesizer() { Name = "Synthesizer", WaveType = "trójkątna"});
track.AddInstrument(new SoundSource() { Name = "Mikrofon"});
track.Play();