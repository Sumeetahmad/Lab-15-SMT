
using Observer_Design_Pattern_Lab15;

internal class Program
{
    private static void Main(string[] args)
    {
        {
            YouTubeChannel channel = new YouTubeChannel();
            IObserver user1 = new Subscriber("Umar");
            IObserver user2 = new Subscriber("Ali");
            IObserver user3 = new Subscriber("Ahmed");
            // Subscribe users
            channel.Subscribe(user1);
            channel.Subscribe(user2);
            channel.Subscribe(user3);
            // Upload video
            channel.UploadVideo("Observer Pattern in C#");
        }

    }
} 