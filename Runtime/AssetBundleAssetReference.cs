using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#if UTILS_UIELEMENTS
using UnityEditor.UIElements;
using UnityEngine.UIElements;
#endif
#endif

namespace raiden.utils
{
    [System.Serializable]
    public class AssetBundleAssetReference : ISerializationCallbackReceiver
    {
        [HideInInspector] public string BundleName;
        [HideInInspector] public string AssetName;

#if UNITY_EDITOR
#pragma warning disable 0414
        [SerializeField] private bool IsDirty;
#pragma warning restore 0414

        public Object Asset;
#endif

        public void OnAfterDeserialize()
        {
#if UNITY_EDITOR
            EditorApplication.update += OnAfterDeserializeHandler;
#endif
        }

        public void OnBeforeSerialize()
        {
#if UNITY_EDITOR
            UpdateReference();
#endif
        }

#if UNITY_EDITOR
        private void OnAfterDeserializeHandler()
        {
            EditorApplication.update -= OnAfterDeserializeHandler;
            UpdateReference();
        }

        private void UpdateReference()
        {
            if (Asset != null)
            {
#if UNITY_6000_3_OR_NEWER
                BundleName = AssetDatabase.GetImplicitAssetBundleName(AssetDatabase.GetAssetPath(Asset.GetEntityId()));
#else
                BundleName = AssetDatabase.GetImplicitAssetBundleName(AssetDatabase.GetAssetPath(Asset.GetInstanceID()));
#endif
                AssetName = Asset.name;
                IsDirty = true;
            }
        }
#endif
    }

#if UNITY_EDITOR && UTILS_UIELEMENTS
    [CustomPropertyDrawer(typeof(AssetBundleAssetReference))]
    [CanEditMultipleObjects]
    public class AssetBundleAssetReferenceUIE : PropertyDrawer
    {
        public override VisualElement CreatePropertyGUI(SerializedProperty property)
        {
            // Create property container element.
            var container = new VisualElement();

            // Create property fields.
            var assetField = new PropertyField(property.FindPropertyRelative("Asset"), property.displayName);

            var isDirtyProperty = property.FindPropertyRelative("IsDirty");
            if (isDirtyProperty.boolValue)
            {
                isDirtyProperty.boolValue = false;
            }

            // Add fields to the container.
            container.Add(assetField);

            return container;
        }
    }
#endif
}