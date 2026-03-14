using System;
using UnityEngine;

namespace Unity.LiveCapture
{
    /// <summary>
    /// A component that binds a <see cref="PropertyName"/> to a <see cref="UnityEngine.GameObject"/>.
    /// </summary>
    [ExecuteAlways, DisallowMultipleComponent]
    public sealed class SceneBindings : MonoBehaviour
    {
        [SerializeField]
        SerializableDictionary<PropertyName, GameObject> m_Bindings = new SerializableDictionary<PropertyName, GameObject>();

        void OnEnable()
        {
            SceneBindingManager.Instance.Register(this);
        }

        void OnDisable()
        {
            SceneBindingManager.Instance.Unregister(this);
        }

        void OnValidate()
        {
            SceneBindingManager.Instance.Invalidate();
        }

        void OnTransformParentChanged()
        {
            SceneBindingManager.Instance.Invalidate();
        }

        void Reset()
        {
            SceneBindingManager.Instance.Invalidate();
        }

        [ContextMenu("Add Binding")]
        void AddBinding()
        {
            var guid = Guid.NewGuid().ToString("N");

            SetBinding(guid, null);
        }

        public bool ContainsBinding(PropertyName propertyName)
        {
            return m_Bindings.ContainsKey(propertyName);
        }

        public void RemoveBinding(PropertyName propertyName)
        {
            if (m_Bindings.ContainsKey(propertyName))
            {
                m_Bindings.Remove(propertyName);
            }
        }

        public GameObject GetBinding(PropertyName propertyName)
        {
            if (m_Bindings.TryGetValue(propertyName, out var value))
            {
                return value;
            }

            return null;
        }

        public bool TryGetBinding(PropertyName propertyName, out GameObject value)
        {
            return m_Bindings.TryGetValue(propertyName, out value);
        }

        public void SetBinding(PropertyName propertyName, GameObject value)
        {
            m_Bindings[propertyName] = value;

            SceneBindingManager.Instance.Invalidate();
        }

        internal void RegisterBindings(SceneBindingManager bindingManager)
        {
            if (bindingManager == null)
            {
                throw new ArgumentNullException(nameof(bindingManager));
            }

            foreach (var entry in m_Bindings)
            {
                if (entry.Key == default)
                    continue;

                if (IsValidBinding(entry.Value))
                {
                    bindingManager.Register(entry.Key, entry.Value);
                }
            }
        }

        bool IsValidBinding(GameObject value)
        {
            if (value.scene == gameObject.scene)
            {
                return true;
            }

            return false;
        }
    }
}
