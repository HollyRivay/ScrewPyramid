using System.Collections;
using Audio;
using Sirenix.OdinInspector;
using Storages.Level;
using UnityEngine;
using UnityEngine.UI;
using Zenject;
using Random = UnityEngine.Random;

namespace Game.Balls
{
    public sealed class BallFactory : MonoBehaviour
    {
        [Title("References")]
        [SerializeField] private Image imageOfBallOnCanon;
        [Space]
        [SerializeField] private BallView ballPrefab;
        [Space]
        [SerializeField] private Transform ballSpawnPoint;
        [SerializeField] private Transform ballSpawnParent;
        
        [Title("Settings")]
        [SerializeField] private AnimationCurve spawnRateByLevelIndexCurve;
        [SerializeField] private float spawnForce = 100;
        
        private DiContainer _diContainer;
        private LevelData _levelData;
        private ColorsContainer _colorsContainer;
        private AudioSoundsHolder _audioSoundsHolder;

        [Inject]
        private void Construct(DiContainer diContainer, LevelData levelData, 
            ColorsContainer colorsContainer, AudioSoundsHolder audioSoundsHolder)
        {
            _diContainer = diContainer;
            _levelData = levelData;
            _colorsContainer = colorsContainer;
            _audioSoundsHolder = audioSoundsHolder;
        }
        
        private IEnumerator Start()
        {
            float spawnRate = spawnRateByLevelIndexCurve.Evaluate(_levelData.CurrentLevelIndex);

            while (true)
            {
                ColorsContainer.ColorAssociation colorAssociation = _colorsContainer.AvailableAssociations
                    [Random.Range(0, _colorsContainer.AvailableAssociations.Count)];

                imageOfBallOnCanon.sprite = colorAssociation.BallSprite;
                
                yield return new WaitForSeconds(spawnRate + Random.Range(0, spawnRate * Random.Range(0, 1f)));
                
                ballSpawnPoint.GetPositionAndRotation(out Vector3 spawnPos, out Quaternion spawnRot);
                BallView ballInstance = _diContainer.InstantiatePrefabForComponent<BallView>(ballPrefab,
                    spawnPos, spawnRot, ballSpawnParent);
                ballInstance.Sprite = colorAssociation.BallSprite;
                
                ballInstance.GetComponent<Rigidbody2D>().AddForce(ballInstance.transform.up * 
                                                                  spawnForce, ForceMode2D.Impulse);
                _audioSoundsHolder.PlaySound(_audioSoundsHolder.ShotSound);
            }
        }
    }
}