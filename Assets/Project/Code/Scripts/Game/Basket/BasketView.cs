using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Basket
{
    public sealed class BasketView : MonoBehaviour
    {
        [Title("References")]
        [SerializeField] private Image image;

        public Sprite Sprite
        {
            get => image.sprite;
            set => image.sprite = value;
        }
    }
}