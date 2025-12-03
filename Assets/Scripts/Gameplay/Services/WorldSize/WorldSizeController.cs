using UnityEngine;

namespace Gameplay.Services.WorldSize
{
    public class WorldSizeController : IWorldSizeController
    {
        private readonly Camera _camera;
        private Bounds _playAreaBounds;
        private readonly float _margin = 1f;
        private readonly float _groundY = 0f;
        
        public Bounds PlayAreaBounds => _playAreaBounds;
        
        public WorldSizeController(Camera camera)
        {
            _camera = camera;
            CalculatePlayAreaBounds();
        }
        
        private void CalculatePlayAreaBounds()
        {
            float distance = Mathf.Abs(_camera.transform.position.y - _groundY);
            
            float halfHeight = distance * Mathf.Tan(_camera.fieldOfView * 0.5f * Mathf.Deg2Rad);
            float halfWidth = halfHeight * _camera.aspect;
            
            Vector3 center = new Vector3(_camera.transform.position.x, _groundY, _camera.transform.position.z);
            Vector3 size = new Vector3(halfWidth * 2f, 2f, halfHeight * 2f);
            
            _playAreaBounds = new Bounds(center, size);
        }
        
        public bool IsOutOfBounds(Vector3 position)
        {
            Vector3 min = _playAreaBounds.min - Vector3.one * _margin;
            Vector3 max = _playAreaBounds.max + Vector3.one * _margin;
            
            return position.x < min.x || position.x > max.x ||
                   position.z < min.z || position.z > max.z;
        }
        
        public Vector3 GetDirectionTowardsCenter(Vector3 position)
        {
            Vector3 center = _playAreaBounds.center;
            center.y = position.y; // Keep same height
            return (center - position).normalized;
        }

        public Vector3 GetRandomSpawnPosition()
        {
            var x = Random.Range(_playAreaBounds.min.x, _playAreaBounds.max.x);
            var z = Random.Range(_playAreaBounds.min.z, _playAreaBounds.max.z);
            
            return new Vector3(x, _groundY, z);
        }
        
        // public Vector3 GetRandomDirection()
        // {
        //     float angle = Random.Range(0f, 360f) * Mathf.Deg2Rad;
        //     return new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
        // }
    }
}
