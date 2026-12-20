using UnityEngine;

namespace DougongUI {
	[ExecuteInEditMode]
	public class UISetting : MonoBehaviour {
		public bool enableCloseByDarkBg = true;

		private static UISetting _instance = null;
		public static UISetting instance {
			get {
				if (_instance == null)
					Debug.LogWarning ("====== DougongUI ===> no settings GameObject for ui!");

				return _instance;
			}
		}

		void Awake () {
			_instance = this;
		}
	}
}