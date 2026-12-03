#if UNITY_EDITOR
using AntreasKouloumis.Libraries.Collections;
using UnityEngine;

namespace AntreasKouloumis.Libraries.Editors.Collections {

    /// <summary>
    /// Custom inspector for CacheIndex assets.
    /// </summary>
    public abstract class CacheIndexEditor<T> : IndexTupleEditor<T> where T : Component, ICacheable {

        protected override string PrimaryLabel => "Active";
        protected override string SecondaryLabel => "Cached";

    }

}
#endif
