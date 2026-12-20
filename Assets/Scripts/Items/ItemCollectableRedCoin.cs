// Segundo tipo de coletavel: a moeda vermelha, com contador proprio
public class ItemCollectableRedCoin : ItemCollectableBase
{
    protected override void OnCollect()
    {
        ItemManager.Instance.AddRedCoins();
    }
}
