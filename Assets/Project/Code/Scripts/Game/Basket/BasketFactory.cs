using Sirenix.OdinInspector;
using UnityEngine;
using Zenject;

namespace Game.Basket
{
    public sealed class BasketFactory : MonoBehaviour
    {
        [Title("References")]
        [SerializeField] private BasketView basketPrefab;
        [SerializeField] private Transform basketsParent;
        
        private DiContainer _diContainer;
        private ColorsContainer _colorsContainer;

        private const int BasketsAmount = 3;

        [Inject]
        private void Construct(DiContainer diContainer, ColorsContainer colorsContainer)
        {
            _diContainer = diContainer;
            _colorsContainer = colorsContainer;
        }

        private void Start()
        {
            for (int i = 0; i < BasketsAmount; i++)
            {
                BasketView basketInstance =
                    _diContainer.InstantiatePrefabForComponent<BasketView>(basketPrefab, basketsParent);
                basketInstance.Sprite = _colorsContainer.AvailableAssociations[i].BasketSprite;
            }
        }
    }
}