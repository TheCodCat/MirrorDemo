using Fusion;
using UnityEngine;

public class PlayerSpawner : SimulationBehaviour, IPlayerJoined
{
    [SerializeField] private Vector3 randPos;
    [SerializeField] private NetworkBehaviour playerP;
    public void PlayerJoined(PlayerRef player)
    {
        if(player == Runner.LocalPlayer)
        {
            var posX = Random.Range(-randPos.x, randPos.x);
            var posY = Random.Range(-randPos.y, randPos.y);
            Runner.Spawn(playerP, new Vector3(posX, posY, randPos.z));
        }
    }
}
