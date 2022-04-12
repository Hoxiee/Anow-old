using UnityEngine;

namespace Game.Scripts._DEBUG_
{
    public abstract class DebugModule : MonoBehaviour
    {
        protected DebugBehaviour DebugBehaviour { get; private set; }

        public bool Enabled;

        public void Init(DebugBehaviour debugBehaviour, bool enable = false)
        {
            DebugBehaviour = debugBehaviour;

            Enabled = enable;

            if (Enabled) Enable();
            else Disable();
        }

        public abstract void Enable();
        public abstract void Disable();

        public virtual void ModuleReload() {}
        public virtual void ModuleUpdate() {}
    }
}