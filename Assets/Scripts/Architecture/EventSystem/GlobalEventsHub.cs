public class GlobalEventsHub : EventPublisher
{
    private static GlobalEventsHub _instance = null;

    public static GlobalEventsHub Instance
    {
        get
        {
            _instance ??= new();
            return _instance;
        }
    }
}
