using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public static class GameEvent
{
    private static Dictionary<GameEventType, UnityAction> gameEvents = new Dictionary<GameEventType, UnityAction>();

    public static void RegisterGameEvent(GameEventType gameEvent, UnityAction callback)
    {
        if (!gameEvents.ContainsKey(gameEvent))
        {
            gameEvents.Add(gameEvent, new UnityAction(callback));
        }
        else
        {
            gameEvents[gameEvent] += callback;
        }
    }
    public static void RemoveGameEvent(GameEventType gameEvent, UnityAction callback)
    {
        if (!gameEvents.ContainsKey(gameEvent))
        {
            return;
        }
        else
        {
            gameEvents[gameEvent] -= callback;
        }
    }

    public static void TriggerGameEvent(GameEventType gameEvent)
    {
        if (gameEvents.ContainsKey(gameEvent))
        {
            gameEvents[gameEvent].Invoke();
        }
    }
}

public enum GameEventType
{
    LoadMap,
    Play,
    Pause,
    Resume,
    Exit,
    Lose,
    Win,
    Score
}
