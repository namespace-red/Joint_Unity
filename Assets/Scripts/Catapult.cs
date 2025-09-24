using System.Collections;
using UnityEngine;

public class Catapult : MonoBehaviour
{
    [SerializeField] private UserInput _userInput;
    [SerializeField] private ProjectileSpawner _projectileSpawner;
    [SerializeField] private float _spawnDelay;
    [SerializeField] private Transform _spring;
    [SerializeField] private Vector3 _springLocalOffset;

    private Vector3 _startLocalPoint;

    private void Start()
    {
        _startLocalPoint = _spring.localPosition;
    }

    private void OnEnable()
    {
        _userInput.LeftMouseClicked += Shoot;
        _userInput.RightMouseClicked += Load;
    }

    private void OnDisable()
    {
        _userInput.LeftMouseClicked -= Shoot;
        _userInput.RightMouseClicked -= Load;
    }

    private void Shoot()
    {
        _spring.localPosition = _springLocalOffset;
    }

    private void Load()
    {
        _spring.localPosition = _startLocalPoint;
        StartCoroutine(RunSpawning());
    }

    private IEnumerator RunSpawning()
    {
        yield return new WaitForSeconds(_spawnDelay);
        _projectileSpawner.Spawn();
    }
}
