using UnityEngine;

namespace GOAP
{
    /// <summary>
    /// Detects distance to a target and updates a state based on the distance.
    /// Can update a GOAPStateFloat (distance value) or GOAPStateBool (is close/far).
    /// </summary>
    [AddComponentMenu("GOAP/Detectors/Vector3 Distance Detector")]
    public class GOAPDetectorVector3Distance : GOAPDetector
    {
        public enum DistanceMode
        {
            FloatDistance,      // Updates float state with actual distance
            BoolInRange,         // Updates bool state based on range
            Vector3Position,    // Updates vector3 state with target position
            IntDistanceRounded  // Updates int state with rounded distance
        }

        [Header("Distance Settings")]
        [Tooltip("Mode of distance detection.")]
        [SerializeField] private DistanceMode mode = DistanceMode.FloatDistance;

        [Tooltip("Target object to measure distance to (null = use this GameObject's position).")]
        [SerializeField] private Transform targetTransform;

        [Tooltip("Range threshold for BoolInRange mode.")]
        [SerializeField] private float range = 5f;

        [Header("Source Settings")]
        [Tooltip("GameObject to measure from (null = use this GameObject).")]
        [SerializeField] private GameObject sourceObject;

        protected override void CheckState()
        {
            var sourcePos = (sourceObject ?? gameObject).transform.position;
            var targetPos = targetTransform != null ? targetTransform.position : sourcePos;
            var distance = Vector3.Distance(sourcePos, targetPos);

            switch (mode)
            {
                case DistanceMode.FloatDistance:
                    SetValue(distance);
                    break;
                case DistanceMode.BoolInRange:
                    SetValue(distance <= range);
                    break;
                case DistanceMode.Vector3Position:
                    SetValue(targetPos);
                    break;
                case DistanceMode.IntDistanceRounded:
                    SetValue((int)distance);
                    break;
            }
        }

        private void OnDrawGizmosSelected()
        {
            if (mode == DistanceMode.BoolInRange && targetTransform != null)
            {
                Gizmos.color = new Color(0, 1, 0, 0.3f);
                Gizmos.DrawWireSphere(targetTransform.position, range);
            }
        }
    }
}
