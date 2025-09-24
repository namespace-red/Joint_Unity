using UnityEngine;

public class ProjectileSpawner : MonoBehaviour
{
    [SerializeField] private Projectile _prefab;
    [SerializeField] private Transform _spawnPoint;
    [SerializeField] private Transform _parent;

    public Projectile Spawn()
    {
        return Instantiate(_prefab, _spawnPoint.position, Quaternion.identity, _parent);
    }
}
