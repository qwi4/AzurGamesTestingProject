using UnityEngine;

namespace Game.Presentation.VFX
{
    public class MergeEffect : MonoBehaviour
    {
        [SerializeField] private ParticleSystem _particles;
        [SerializeField] private float _lifetime = 1f;
        [SerializeField] private Vector3 _offset = new Vector3(0f, 0.5f, 0f);

        public void Play(Vector3 position)
        {
            transform.position = position + _offset;
            _particles.Play();
            Destroy(gameObject, _lifetime);
        }
    }
}