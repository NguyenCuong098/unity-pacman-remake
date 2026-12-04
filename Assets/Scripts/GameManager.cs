using System;
using UnityEngine;
using UnityEngine.Tilemaps;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    public event EventHandler<OnGhostStateChangedEventArgs> OnGhostStateChanged;
    public class OnGhostStateChangedEventArgs : EventArgs
    {
        public Ghost.GhostState ghostStateEventArgs;
    }
    public event EventHandler<OnGameStateChangedEventArgs> OnGameStateChanged;
    public class OnGameStateChangedEventArgs : EventArgs
    {
        public GameState gameState;
    }
    public enum GameState
    {
        WaitingToStart,
        Playing,
        GameWon,
        GameOver,
    }

    [SerializeField] private Tilemap wallTilemap;
    [SerializeField] private Tilemap pelletTilemap;
    [SerializeField] private Ghost[] ghosts;
    [SerializeField] private Transform rightTunnelWarpPosition;
    [SerializeField] private Transform leftTunnelWarpPosition;

    private StateDuration[] stateDurations;
    private float timer = 0f;
    private float frightenTimer = 6f;
    private int index = 0;
    private Ghost.GhostState ghostState;
    private Ghost.GhostState currentNormalGhostState;
    private GameState gameState = GameState.WaitingToStart;
    private int remainingPellets;


    private void Awake()
    {
        Instance = this;
        InitializeStateDurantionList();
        remainingPellets = pelletTilemap.transform.childCount;
    }

    private void Start()
    {
        Pacman.Instance.OnPowerPelletEaten += Pacman_OnPowerPelletEaten;
        Pacman.Instance.OnPelletEaten += Pacman_OnPelletEaten;
        Pacman.Instance.OnFirstInput += Pacman_OnFirstInput;
        Pacman.Instance.OnPacmanDies += Pacman_OnPacmanDies;
    }

    private void Pacman_OnPacmanDies(object sender, EventArgs e)
    {
        gameState = GameState.GameOver;
        OnGameStateChanged?.Invoke(this, new OnGameStateChangedEventArgs
        {
            gameState = gameState
        });
    }

    private void Pacman_OnPelletEaten(object sender, Pacman.OnPelletEatenEventArgs e)
    {
        remainingPellets--;
        if (remainingPellets <= 0)
        {
            gameState = GameState.GameWon;
            OnGameStateChanged?.Invoke(this, new OnGameStateChangedEventArgs
            {
                gameState = gameState
            });
        }

        Debug.Log(remainingPellets);
    }

    private void Pacman_OnFirstInput(object sender, EventArgs e)
    {
        gameState = GameState.Playing;
        OnGameStateChanged?.Invoke(this, new OnGameStateChangedEventArgs
        {
            gameState = gameState
        });
    }

    private void Pacman_OnPowerPelletEaten(object sender, EventArgs e)
    {
        ghostState = Ghost.GhostState.Frighten;
        OnGhostStateChanged?.Invoke(this, new OnGhostStateChangedEventArgs
        {
            ghostStateEventArgs = ghostState
        });
        frightenTimer = 6f;
    }

    private void Update()
    {
        if (gameState != GameState.Playing) { return; }

        if (ghostState == Ghost.GhostState.Frighten)
        {
            HandleFrighterTimer();
        }
        else
        {
            HandleNormalStateTimer();
        }
    }

    public Tilemap GetWallTileMap()
    {
        return wallTilemap;
    }

    public Ghost[] GetGhosts()
    {
        return ghosts;
    }

    public Ghost.GhostState GetCurrentGhostState()
    {
        return currentNormalGhostState;
    }

    public GameState GetGameState()
    {
        return gameState;
    }

    public int GetRightTunnelWarpIntPosition()
    {
        return (int)rightTunnelWarpPosition.position.x;
    }
    public int GetLeftTunnelWarpIntPosition()
    {
        return (int)leftTunnelWarpPosition.position.x;
    }


    private void HandleFrighterTimer()
    {
        frightenTimer -= Time.deltaTime;

        if (frightenTimer <= 0)
        {
            ghostState = currentNormalGhostState;

            OnGhostStateChanged?.Invoke(this, new OnGhostStateChangedEventArgs
            {
                ghostStateEventArgs = ghostState
            });

            frightenTimer = 6f;
        }
        return;
    }

    private void HandleNormalStateTimer()
    {
        if (timer <= 0f)
        {
            timer = stateDurations[index].duration;

            ghostState = stateDurations[index].ghostState;
            currentNormalGhostState = ghostState;

            OnGhostStateChanged?.Invoke(this, new OnGhostStateChangedEventArgs
            {
                ghostStateEventArgs = ghostState
            });

            if (index < stateDurations.Length - 1)
            {
                index++;
            }
        }
        timer -= Time.deltaTime;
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

    private void OnDestroy()
    {
        if (Pacman.Instance != null)
        {
            Pacman.Instance.OnPowerPelletEaten -= Pacman_OnPowerPelletEaten;
            Pacman.Instance.OnPelletEaten -= Pacman_OnPelletEaten;
            Pacman.Instance.OnFirstInput -= Pacman_OnFirstInput;
            Pacman.Instance.OnPacmanDies -= Pacman_OnPacmanDies;
        }
    }

    private class StateDuration
    {
        public Ghost.GhostState ghostState;
        public float duration;
    }
}
