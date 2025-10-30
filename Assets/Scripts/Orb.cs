using System.Threading.Tasks;
using UnityEngine;

public class Orb : MonoBehaviour {
	private const string AnimDestroyProp = "destroy";
	[SerializeField] private Animator _animator;
	[SerializeField] private float _delayDestroy;

	public bool IsNotNull { get; private set; } = true;
	public void Awake() {
		tag = "orb";
	}

	public async Task Collect() {
		IsNotNull = false;
		_animator.SetTrigger(AnimDestroyProp);
		foreach (var i in GetComponentsInChildren<Collider>()) {
			i.enabled = false;
		}
		await Task.Delay((int)(_delayDestroy * 1000));
		Destroy(gameObject);
	}
}
