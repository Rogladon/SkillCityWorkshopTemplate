using TMPro;
using UnityEngine;

public class Hud : MonoBehaviour {
	[SerializeField] private TMP_Text _orbCounter;
	[SerializeField] private GameObject _winObject;

	public void UpdateOrbCounter(int currentCount, int targetCount) {
		_orbCounter.text = $"{currentCount}/{targetCount}";
	}
}
