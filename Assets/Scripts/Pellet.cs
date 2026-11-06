using UnityEngine;

public class Pellet : MonoBehaviour
{
    [SerializeField] private PelletType pelletType;

    public enum PelletType
    {
        Normal_Pellet,
        Power_Pellet,
    }


    public PelletType GetPelletType()
    {
        return pelletType;
    }
}
