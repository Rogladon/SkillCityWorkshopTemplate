using UnityEngine;

public class TestComponent : MonoBehaviour {
	public int _int;
	public float _float;
	public string _string;
	public Transform _transform;

	[SerializeField] private int _intSerialize;

	private int _intPrivate;

	private void Start() {
		int c = Sum(1, 2);
		Debug.Log(c);
	}

	private void Update() {
		Method();
	}

	private void Method() {
		Debug.Log("Method");
	}

	private int Sum(int a, int b) {
		return a + b;
	}
}
