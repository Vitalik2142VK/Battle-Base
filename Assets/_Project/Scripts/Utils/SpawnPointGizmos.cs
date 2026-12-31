using UnityEditor;
using UnityEngine;

namespace BattleBase.Utils
{
    public class SpawnPointGizmos : MonoBehaviour
    {
#if UNITY_EDITOR
        [SerializeField] private bool _isShow = true;
        [SerializeField] private Color _color = Color.green;
        [SerializeField] private Vector3 _sizeDirectionCube = new Vector3(2f, 2f, 2f);
        [SerializeField] private float _offsetCenter = 2f;
        [SerializeField] private float _radius = 2.5f;

        private void OnDrawGizmos()
        {
            if (_isShow == false)
                return;

            Gizmos.color = _color;
            Gizmos.DrawSphere(transform.position, _radius);
            Gizmos.DrawCube(transform.position + transform.forward * _offsetCenter, _sizeDirectionCube);
        }
#endif
    }
}