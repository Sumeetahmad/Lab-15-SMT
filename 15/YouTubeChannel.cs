using System;
using System.Collections.Generic;
using System.Text;

namespace Observer_Design_Pattern_Lab15
{
    internal class YouTubeChannel
    {
        private List<IObserver> subscribers = new();

        public void Subscribe(IObserver observer)
        {
            subscribers.Add(observer);
        }
        public void UploadVideo(string video)
        {
            Console.WriteLine("\nNew Video: " + video);
            foreach (var subscriber in subscribers)
            {
                subscriber.Update(video);
            }
        }

    }
}
