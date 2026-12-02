using UnityEngine;
using UnityEngine.UI;

public class ChecklistItemUI : MonoBehaviour
{
    [SerializeField] private Image _itemImage;
    [SerializeField] private Image _checkImage1;
    [SerializeField] private Image _checkImage2;
    [SerializeField] private Image _checkImage3;
    [SerializeField] private Sprite _filledCheckSprite;
    [SerializeField] private GameObject _wineObject;
    [SerializeField] private GameObject _sandwichObject; 


    //public GameObject wineObject = HUD._checklistItems;

    // ------------------------------------------------------------------------
    public void SetItem (GameObject itemObject)
    {
        // Store the required itemObject in _requiredItem.
        gameObject.GetComponent<Image>().sprite = itemObject.GetComponent<SpriteRenderer>().sprite;
        GameObject _requiredItem = itemObject;
        Debug.Log(itemObject);
        gameObject.GetComponent<RectTransform>().sizeDelta = new Vector2 (50, 50);

        // Change our item sprite to the itemObject's SpriteRenderer's sprite. YAY
    }


    // ------------------------------------------------------------------------
    public void FoundItem ()
    {
        _checkImage1.GetComponent<Image>().sprite = _filledCheckSprite;

        //YAY
    }

}