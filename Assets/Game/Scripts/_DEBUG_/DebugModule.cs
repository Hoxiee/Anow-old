using UnityEngine;

namespace Game.Scripts._DEBUG_
{
    public abstract class DebugModule : MonoBehaviour
    {
        protected DebugBehaviour DebugBehaviour { get; private set; }
        protected ConsoleBehaviour ConsoleBehaviour { get; private set; }

        public bool Enabled;

        public void Init(DebugBehaviour debugBehaviour, ConsoleBehaviour consoleBehaviour = null, bool enable = false)
        {
            DebugBehaviour = debugBehaviour;
            ConsoleBehaviour = consoleBehaviour;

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