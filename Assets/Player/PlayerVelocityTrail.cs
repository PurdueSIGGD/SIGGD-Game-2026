using UnityEngine;

namespace PlayerSystem
{
    /// <summary>
    /// Solid-colour ribbon trail behind the jetpack that shows the player's speed state.
    /// Above softVelocity (escape velocity) it is orange; at maxVelocity (terminal velocity) it is blue.
    /// Below softVelocity no trail is emitted. Uses no textures: the ribbon is drawn with the
    /// player's own sprite material tinted to a flat colour.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public class PlayerVelocityTrail : MonoBehaviour
    {
        [SerializeField, Tooltip("Speed thresholds come from softVelocity and maxVelocity.")]
        private PlayerData stats;

        [SerializeField, Tooltip("Where the ribbon starts. Defaults to the Booster child.")]
        private Transform anchor;

        [Header("Escape velocity")]
        [SerializeField] private Color escapeColor = new Color(1f, 0.478f, 0f);
        [SerializeField] private float escapeWidth = 0.8f;
        [SerializeField, Tooltip("Seconds a trail point lives; longer = longer ribbon.")]
        private float escapeLifetime = 0.12f;

        [Header("Terminal velocity")]
        [SerializeField] private Color terminalColor = new Color(0.157f, 0.431f, 1f);
        [SerializeField] private float terminalWidth = 1.1f;
        [SerializeField] private float terminalLifetime = 0.25f;

        [Header("Rendering")]
        [SerializeField, Tooltip("Sorting order of the ribbon; below the body so it trails behind.")]
        private int sortingOrder = -2;

        private enum TrailState { None, Escape, Terminal }

        private Rigidbody2D rb;
        private TrailRenderer trail;
        private TrailState state = TrailState.None;

        void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            if (anchor == null) anchor = transform.Find("Booster");
            if (anchor == null) anchor = transform;

            var go = new GameObject("VelocityTrail");
            go.transform.SetParent(anchor, false);
            trail = go.AddComponent<TrailRenderer>();
            trail.emitting = false;
            trail.minVertexDistance = 0.1f;
            trail.numCapVertices = 2;
            trail.alignment = LineAlignment.View;
            trail.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            trail.receiveShadows = false;
            // Taper to a point; colour stays flat (same start and end colour, full alpha).
            trail.widthCurve = AnimationCurve.Linear(0f, 1f, 1f, 0f);

            var sr = GetComponent<SpriteRenderer>();
            if (sr != null)
            {
                trail.sharedMaterial = sr.sharedMaterial;
                trail.sortingLayerID = sr.sortingLayerID;
            }
            trail.sortingOrder = sortingOrder;
        }

        void Update()
        {
            if (stats == null) return;

            float speed = rb.linearVelocity.magnitude;
            TrailState next =
                stats.IsTerminalVelocity(speed) ? TrailState.Terminal :
                stats.IsEscapeVelocity(speed) ? TrailState.Escape :
                TrailState.None;

            if (next != state) SetState(next);
        }

        void OnDisable()
        {
            if (trail != null) { trail.emitting = false; trail.Clear(); }
            state = TrailState.None;
        }

        private void SetState(TrailState next)
        {
            state = next;
            switch (next)
            {
                case TrailState.Escape:
                    Apply(escapeColor, escapeWidth, escapeLifetime);
                    break;
                case TrailState.Terminal:
                    Apply(terminalColor, terminalWidth, terminalLifetime);
                    break;
                default:
                    trail.emitting = false;
                    break;
            }
        }

        private void Apply(Color color, float width, float lifetime)
        {
            color.a = 1f;
            trail.startColor = color;
            trail.endColor = color;
            trail.widthMultiplier = width;
            trail.time = lifetime;
            trail.emitting = true;
        }
    }
}
