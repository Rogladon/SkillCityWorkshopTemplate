using UnityEngine;

public class CameraController : MonoBehaviour {
	[SerializeField] private Transform _target;
	[SerializeField] private float _lerpT;

	private void Update() {
		Vector3 targetPosition = new Vector3(_target.position.x, transform.position.y, _target.position.z);
		transform.position = Vector3.Lerp(transform.position, targetPosition, _lerpT);
	}
}
