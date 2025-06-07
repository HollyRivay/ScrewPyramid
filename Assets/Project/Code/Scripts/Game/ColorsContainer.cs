using System;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Game
{
    public sealed class ColorsContainer : MonoBehaviour
    {
        [Serializable]
        public class ColorAssociation
        {
            [field: Title("References")]
            [field: SerializeField] public Sprite BallSprite { get; private set; }
            [field: SerializeField] public Sprite BasketSprite { get; private set; }
        }

        [Title("References")]
        [SerializeField] private ColorAssociation[] colorAssociations;

        public readonly List<ColorAssociation> AvailableAssociations = new();

        private const int AssociationsAmount = 3;
        
        private void Awake()
        {
            List<ColorAssociation> tempAssociations = new(colorAssociations.Length);
            tempAssociations.AddRange(colorAssociations);
            
            for (int i = 0; i < AssociationsAmount; i++)
            {
                ColorAssociation association = tempAssociations[Random.Range(0, tempAssociations.Count)];
                AvailableAssociations.Add(association);

                tempAssociations.Remove(association);
            }
        }
    }
}