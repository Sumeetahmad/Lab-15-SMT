using System;
using System.Collections.Generic;
using System.Text;

namespace Observer_Design_Pattern_Lab15
{
    internal class Subscriber : IObserver
    {
        private string name;
        public Subscriber(string name)
        {
            this.name = name;
        }
        public void Update(string video)
        {
            Console.WriteLine(
            name + " received notification: " + video
            );
        }

    }
}
