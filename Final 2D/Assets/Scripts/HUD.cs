using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HUD : MonoBehaviour
{
    [SerializeField] private Transform _checklistParent;
    [SerializeField] private ChecklistItemUI _checklistItemPrefab;
    [SerializeField] private TextMeshProUGUI timerText; //added
    //private GameController GC; //to get to the required list of objects READ THIS PLEASE
    // Add member variables for all of the Text you'll need to update.
    [SerializeField] private TextMeshProUGUI comText;
    [SerializeField] private TextMeshProUGUI uncomText;
    [SerializeField] private TextMeshProUGUI rareText;

    [SerializeField] private List<ChecklistItemUI> _checklistItems;


    // ------------------------------------------------------------------------
    public void SetRequiredItems (List<GameObject> items)
    {
        // For every entry in 'items',
        //      create a new ChecklistItemUI GameObject.
        // Set its parent to _checklistParent.
        // Use the correct method in ChecklistItemUI to setup its required item.
        
        for (int i = 0; i < items.Count; i++){

            Debug.Log(items[i]);
            ChecklistItemUI itemObject = Instantiate(_checklistItemPrefab, _checklistParent);
            _checklistItems.Add(itemObject);
            _checklistItemPrefab.SetItem(items[i]);
            
            //itemObject.GetComponent<Image>().sprite = items[i].GetComponent<SpriteRenderer>().sprite;

        }
        
    }


    // ------------------------------------------------------------------------
    public void KickedItem(GameObject item) ///chnaged from gameobject to image
    {
        // Find the ChecklistItem in _checklistItems whose required item is the
        //      'item' input for this method.
        // Tell that item we found it!
        
        //item.GetComponent<Image>().sprite = _checklistItemPrefab._filledCheckSprite;
        
    }

    // ------------------------------------------------------------------------
    public void UpdatePointsText (int commonPoints, int uncommonPoints, int rarePoints)
    {
        comText.text = commonPoints.ToString();
        uncomText.text = uncommonPoints.ToString();
        rareText.text = rarePoints.ToString();

    }

    // ------------------------------------------------------------------------
    public void UpdateTimerText (float timeLeft)
    {
        //update timer text

        float timeLeftMod = timeLeft % 0.01f;

        timeLeft -=timeLeftMod;

        timerText.text = timeLeft.ToString();
    }
}