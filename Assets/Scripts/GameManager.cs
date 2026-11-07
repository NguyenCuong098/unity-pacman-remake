using System;
using UnityEngine;
using UnityEngine.Tilemaps;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    public event EventHandler<OnStateChangedEventArgs> OnStateChanged;
    public class OnStateChangedEventArgs : EventArgs
    {
        public Ghost.GhostState ghostState;
    }

    [SerializeField] private Tilemap wallTileMap;

    private StateDuration[] stateDurations;
    private float timer = 0f;
    private int index = 0;


    private void Awake()
    {
        Instance = this;
        InitializeStateDurantionList();
    }

    private void Update()
    {
        if (timer <= 0f)
        {
            timer = stateDurations[index].duration;

            OnStateChanged?.Invoke(this, new OnStateChangedEventArgs
            {
                ghostState = stateDurations[index].ghostState
            });

            if (index < stateDurations.Length - 1)
            {
                index++;
            }
        }
        timer -= Time.deltaTime;
    }

    public Tilemap GetWallTileMap()
    {
        return wallTileMap;
    }

    private void InitializeStateDurantionList()
    {
        stateDurations = new StateDuration[]
        {
            new StateDuration { ghostState = Ghost.GhostState.Scatter, duration = 7f },
            new StateDuration { ghostState = Ghost.GhostState.Chase, duration = 20f },
            new StateDuration { ghostState = Ghost.GhostState.Scatter, duration = 7f },
            new StateDuration { ghostState = Ghost.GhostState.Chase, duration = 20f },
            new StateDuration { ghostState = Ghost.GhostState.Scatter, duration = 5f },
            new StateDuration { ghostState = Ghost.GhostState.Chase, duration = 20f },
            new StateDuration { ghostState = Ghost.GhostState.Scatter, duration = 5f },
            new StateDuration { ghostState = Ghost.GhostState.Chase, duration = float.MaxValue },
        };

    }

    private class StateDuration
    {
        public Ghost.GhostState ghostState;
        public float duration;
    }
}
