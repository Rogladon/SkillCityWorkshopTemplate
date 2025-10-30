using System.Collections.Generic;
using UnityEngine;

public class OrbGenerator : MonoBehaviour {
	[SerializeField] private Vector2 _sizeArea;
	[SerializeField] private float _height;
	[SerializeField] private int _count;
	[SerializeField] private Orb _orbPrefab;

	private List<Orb> _orbs = new();
	private GameObject _orbsSocket;
	private void Start() {
		_orbsSocket = new GameObject("[OrbsSocket]");
	}
	private void Update() {
		if (_orbs.Count < _count)
			_orbs.Add(CreateOrb());
		OptimizeCollection();
	}

	private Orb CreateOrb() {
		var orb = Instantiate(_orbPrefab, _orbsSocket.transform);
		orb.transform.position = new Vector3(
			Random.Range(-_sizeArea.x, _sizeArea.x),
			_height,
			Random.Range(-_sizeArea.y, _sizeArea.y));
		return orb;
	}

	private void OptimizeCollection() {
		foreach (var i in _orbs) {
			if (i == null || !i.IsNotNull) _orbs.Remove(i);
		}
	}
}
