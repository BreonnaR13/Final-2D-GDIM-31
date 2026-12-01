using UnityEngine;
using UnityEngine.UI;

public class ChecklistItemUI : MonoBehaviour
{
    [SerializeField] private Image _itemImage;
    [SerializeField] private Image _checkImage;
    [SerializeField] private Sprite _filledCheckSprite;
    [SerializeField] private GameObject _wineObject;
    [SerializeField] private GameObject _sandwichObject; 


    //public GameObject wineObject = HUD._checklistItems;

    // ------------------------------------------------------------------------
    public void SetItem (GameObject itemObject)
    {
        // Store the required itemObject in _requiredItem.

        GameObject _requiredItem = itemObject;

        // Change our item sprite to the itemObject's SpriteRenderer's sprite.
        _itemImage.sprite = _requiredObject.GetComponent<SpriteRenderer>().sprite;
    }

    // ------------------------------------------------------------------------
    public void FoundItem ()
    {
        // Change our checkbox sprite to the filled checkbox version.
    }

}