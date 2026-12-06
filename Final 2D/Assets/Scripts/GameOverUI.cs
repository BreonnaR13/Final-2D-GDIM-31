using TMPro;
using UnityEngine;

public class GameOverUI : MonoBehaviour
{
    [SerializeField] private GameController _gameController;
    [SerializeField] private TextMeshProUGUI _comPoints;
    [SerializeField] private TextMeshProUGUI _uncomPoints;
    [SerializeField] private TextMeshProUGUI _rarePoints;
    [SerializeField] private TextMeshProUGUI _totalPoints;

    // Add member variables to store references to the Text Components for the
    //      various points texts.

    private string _itemString = "Final score: ";

    // ------------------------------------------------------------------------
    public void Activate(int commonPoints, int uncommonPoints, int rarePoints, int finalPoints) //When time is up
    {
        gameObject.SetActive(true);
        _comPoints.text = "common: " + commonPoints.ToString();
        _uncomPoints.text = "uncommon: " + uncommonPoints.ToString();
        _rarePoints.text = "rare: " + rarePoints.ToString();
        _totalPoints.text = _itemString + finalPoints.ToString();

        // Update the points text with the final scores.
    }

    // ------------------------------------------------------------------------
    // You don't need to code in this method :)
    public void RestartButton()
    {
        _gameController.RestartGame();
    }
}   
