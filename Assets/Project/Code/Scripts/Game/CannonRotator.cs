using Sirenix.OdinInspector;
using UnityEngine;

namespace Game
{
    public sealed class CannonRotator : MonoBehaviour
    {
        [Title("References")]
        [SerializeField] private Transform cannonPivot;
        [Space]
        [SerializeField] private Transform leftCannonPivotPoint;
        [SerializeField] private Transform rightCannonPivotPoint;

        [Title("Settings")]
        [SerializeField] private float rotationSpeed = 1;

        private float _pingPongTimer;
        
        private void Update()
        {
            _pingPongTimer += Time.deltaTime * rotationSpeed;
            
            float pingPong = Mathf.PingPong(_pingPongTimer, 1);
            cannonPivot.rotation = Quaternion.Slerp(leftCannonPivotPoint.rotation, 
                rightCannonPivotPoint.rotation, pingPong);
        }
    }
}