using Polimorfizm2.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Polimorfizm2.Services
{
    public class TrackManager
    {
        private List<SoundSource> _instrumental = new List<SoundSource>();

        public void AddInstrument(SoundSource source)
        {
            _instrumental.Add(source);
        }
        public void Play()
        {
            Console.WriteLine($"--- Odtwarzanie ściezki ---");
            foreach (SoundSource instr in _instrumental)
            {
                instr.Play();
            }
        }
    }
}
