using System;
using System.Collections.Generic;
using System.Text;

namespace Polimorfizm2.Models
{
    public class Synthesizer : SoundSource
    {
        public string WaveType { get; set; }

        public override void Play()
        {
            Console.WriteLine($"{Name}: generuje fale - {WaveType}");
        }

    }
}
