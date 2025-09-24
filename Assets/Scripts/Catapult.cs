using System.Collections;
using UnityEngine;

public class Catapult : MonoBehaviour
{
    [SerializeField] private UserInput _userInput;
    [SerializeField] private ProjectileSpawner _projectileSpawner;
    [SerializeField] private float _spawnDelay;
    [SerializeField] private Transform _target;
    [SerializeField] private Vector3 _targetLocalOffset;

    private Vector3 _startLocalPoint;

    private void Start()
    {
        _startLocalPoint = _target.localPosition;
    }

    private void OnEnable()
    {
        _userInput.LeftMouseClicked += OnLeftMouseClicked;
        _userInput.RightMouseClicked += OnRightMouseClicked;
    }

    private void OnDisable()
    {
        _userInput.LeftMouseClicked -= OnLeftMouseClicked;
        _userInput.RightMouseClicked -= OnRightMouseClicked;
    }

    private void OnLeftMouseClicked()
    {
        _target.localPosition = _targetLocalOffset;
    }

    private void OnRightMouseClicked()
    {
        _target.localPosition = _startLocalPoint;
        StartCoroutine(RunSpawning());
    }

    private IEnumerator RunSpawning()
    {
        yield return new WaitForSeconds(_spawnDelay);
        _projectileSpawner.Spawn();
    }
}
