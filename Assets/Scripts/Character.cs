using System;
using UnityEngine;

public class Character : MonoBehaviour
{
	private const string AnimSpeedProp = "speed";
	[SerializeField] private float _forceMove;
	[SerializeField] private float _maxSpeed;
	[SerializeField] private Animator _animator;
	private Rigidbody _rigidbody;
	public event Action OnOrbCollect;

	private void Awake()
	{
		_rigidbody = GetComponent<Rigidbody>();
	}

	public void Move(Vector2 direction)
	{
		direction = direction.normalized;
		Vector3 worldDirection = new Vector3(direction.x, 0, direction.y);
		Vector2 velocity = new Vector2(_rigidbody.linearVelocity.x, _rigidbody.linearVelocity.z);
		transform.LookAt(transform.position + worldDirection);
		_rigidbody.maxLinearVelocity = _maxSpeed;
		_rigidbody.AddForce(worldDirection * _forceMove * Time.deltaTime);
		_animator.SetFloat(AnimSpeedProp, velocity.magnitude / _maxSpeed);
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("orb"))
		{
			_ = other.GetComponent<Orb>().Collect();
			OnOrbCollect?.Invoke();
		}
	}
}
