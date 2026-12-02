using UnityEngine;

public class FogManager : MonoBehaviour
{

    public static FogManager Instance;
    //---------
    [SerializeField] private GameObject fogWallInvisibleV1;
    [SerializeField] private GameObject fogWallInvisibleV2;

    //---------
    [SerializeField] private GameObject fog_DeadForest;
    [SerializeField] private GameObject fog_Minigame;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        fogWallInvisibleV1.SetActive(true);
        fogWallInvisibleV2.SetActive(true);
        fog_DeadForest.SetActive(true);
        fog_Minigame.SetActive(true);
    }

    public void RemoveFogOfGoblinV1()
    {
        fogWallInvisibleV1.SetActive(false);
        fog_DeadForest.SetActive(false);
    }
    public void RemoveFogOfGoblinV2()
    {
        fogWallInvisibleV2.SetActive(false);
        fog_Minigame.SetActive(false);
    }

}
