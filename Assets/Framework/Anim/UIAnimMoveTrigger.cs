using UnityEngine;

namespace DougongUI {
	public class UIAnimMoveTrigger : MonoBehaviour {
		public bool trigger = false;
		void Update () {
			if (trigger) {
				UIAnimMoveBag.Play (gameObject.GetComponent<RectTransform> ());
				trigger = false;
			}
		}
	}
}