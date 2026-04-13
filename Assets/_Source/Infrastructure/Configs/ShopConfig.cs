using UnityEngine;

namespace Game.Infrastructure.Configs
{
    [CreateAssetMenu(fileName = "ShopConfig", menuName = "Game/Shop Config")]
    public class ShopConfig : ScriptableObject
    {
        [SerializeField] private int _initialPrice = 15;
        [SerializeField] private int _priceIncrement = 5;
        [SerializeField] private UnitConfig _purchasableUnit;

        public int InitialPrice => _initialPrice;
        public int PriceIncrement => _priceIncrement;
        public UnitConfig PurchasableUnit => _purchasableUnit;
    }
}