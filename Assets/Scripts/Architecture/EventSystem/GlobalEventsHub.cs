using System;

public class GlobalEventsHub : EventHub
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
