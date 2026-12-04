using System;
using System.Collections.Generic;
using System.Text;
using System.Xml;

namespace Polimorfizm2.Models
{
    public class SoundSource
    {
        public string Name { get; set; }

        //public SoundSource(string name) {  Name = name; }

        public virtual void Play()
        {
            Console.WriteLine($"{Name}: Nieznany dżwięk");
        }
    }
}
