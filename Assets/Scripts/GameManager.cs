using UnityEngine;

public class GameManager : MonoBehaviour {
	[SerializeField] private int _targetOrbCount;
	[SerializeField] private Character _character;
	[SerializeField] private Hud _hud;

	private int _currentOrbCount;

	private void Awake() {
		_character.OnOrbCollect += OnOrbCollect;
	}


	private void OnOrbCollect() {
		_currentOrbCount++;
		_hud.UpdateOrbCounter(_currentOrbCount, _targetOrbCount);
	}

	private void OnDestroy() {
		_character.OnOrbCollect -= OnOrbCollect;
	}
}
