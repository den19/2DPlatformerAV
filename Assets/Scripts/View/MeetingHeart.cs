using UnityEngine;

namespace Platformer.View
{
    /// <summary>
    /// Tiny heart that floats up from the level-end companion on meeting.
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class MeetingHeart : MonoBehaviour
    {
        const float Life = 1.35f;

        SpriteRenderer _renderer;
        Vector3 _velocity;
        float _spin;
        float _age;
        Color _color;

        public void Launch(Sprite sprite, Vector3 origin, int index, int count)
        {
            _renderer = GetComponent<SpriteRenderer>();
            _renderer.sprite = sprite;
            _renderer.sortingOrder = 8;
            _color = Color.white;
            _renderer.color = _color;

            float u = count <= 1 ? 0.5f : index / (float)(count - 1);
            float spread = Mathf.Lerp(-0.55f, 0.55f, u);
            transform.position = origin + new Vector3(spread * 0.25f, Random.Range(-0.05f, 0.08f), 0f);
            transform.localScale = Vector3.one * Random.Range(0.45f, 0.7f);

            _velocity = new Vector3(spread * 0.55f, Random.Range(1.15f, 1.7f), 0f);
            _spin = Random.Range(-80f, 80f);
        }

        void Update()
        {
            _age += Time.deltaTime;
            float t = Mathf.Clamp01(_age / Life);
            transform.position += _velocity * Time.deltaTime;
            _velocity.y += 0.35f * Time.deltaTime;
            transform.Rotate(0f, 0f, _spin * Time.deltaTime);

            if (_renderer != null)
            {
                _color.a = 1f - t * t;
                _renderer.color = _color;
            }

            if (_age >= Life)
                Destroy(gameObject);
        }
    }
}
