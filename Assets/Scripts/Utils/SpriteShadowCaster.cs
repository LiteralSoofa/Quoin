using UnityEngine;

namespace Utils
{
    public class SpriteShadowCaster : MonoBehaviour
    {
        private GameObject shadowObject;
        private SpriteRenderer spriteRenderer;
        [SerializeField] private Material shadowMaterial;
        
        private void Awake()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }
        private void Start()
        {
            CreateShadowObject();
        }
        private void CreateShadowObject()
        {
            shadowObject = GameObject.CreatePrimitive(PrimitiveType.Quad);
            shadowObject.name = "Shadow Caster";
            shadowObject.transform.SetParent(transform, false);
            shadowObject.transform.localPosition = Vector3.zero;
            shadowObject.transform.localRotation = Quaternion.identity;
            shadowObject.transform.localScale = spriteRenderer.sprite.bounds.size;
            Destroy(shadowObject.GetComponent<Collider>());
            var meshRenderer = shadowObject.GetComponent<MeshRenderer>();

            meshRenderer.sharedMaterial = shadowMaterial;
            meshRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
            meshRenderer.receiveShadows = false;
            
            var propertyBlock = new MaterialPropertyBlock();

            propertyBlock.SetTexture("_BaseMap", spriteRenderer.sprite.texture);

            meshRenderer.SetPropertyBlock(propertyBlock);
        }
    }
}