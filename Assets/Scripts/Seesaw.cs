using UnityEngine;

public class Seesaw : MonoBehaviour
{
    [SerializeField] private UserInput _userInput;
    [SerializeField] private HingeJoint _hingeJoint;
    [SerializeField, Min(0)] private float _force;

    private Rigidbody _rigidbody;

    private void Awake()
    {
        _rigidbody = _hingeJoint.GetComponent<Rigidbody>();
    }

    private void OnEnable()
    {
        _userInput.SpaceClicked += UserInputOnSpaceClicked;
    }

    private void OnDisable()
    {
        _userInput.SpaceClicked -= UserInputOnSpaceClicked;
    }

    private void UserInputOnSpaceClicked()
    {
        Vector3 force = _rigidbody.transform.up * _force;
        _rigidbody.AddForce(force);
    }
}
