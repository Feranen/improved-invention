using System;
using System.Collections.Generic;
using System.Text;

namespace Polimorfizm2.Models
{
    public class Sampler : SoundSource
    {
        public string SamplePath { get; set; }

        public override void Play()
        {
            Console.WriteLine($"{Name}: odtwarze próbke {SamplePath}");
        }
    }
}
