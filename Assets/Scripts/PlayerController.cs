using UnityEngine;

public class PlayerController : MonoBehaviour {
	[SerializeField] private Character _character;
	private void Update() {
		float h = Input.GetAxis("Horizontal");
		float v = Input.GetAxis("Vertical");

		_character.Move(new Vector2(h, v));
	}
}
