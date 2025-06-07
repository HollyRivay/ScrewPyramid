using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Basket.Animations
{
    public sealed class Screwdriver : MonoBehaviour
    {
        [field: Title("References")]
        [field: SerializeField] public Image Image { get; private set; }
    }
}