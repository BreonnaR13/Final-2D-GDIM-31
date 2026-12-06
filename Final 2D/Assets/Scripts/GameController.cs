using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameController : MonoBehaviour
{
    [SerializeField] private HUD _hud;
    [SerializeField] private StartGameUI _startGameUI;
    [SerializeField] private GameOverUI _gameOverUI;
    [SerializeField] private Player _player;
    [SerializeField] private float _maxTimeSeconds;
    [SerializeField] public List<GameObject> reqObjects;
    [SerializeField] public List<Image> checks;
    [SerializeField] private Sprite doneCheck;

    [SerializeField] public List<GameObject> _common;
    [SerializeField] public List<GameObject> _uncommon;
    [SerializeField] public List<GameObject> _rare;


    // Add a member variable that's a LIST (or ARRAY) of all of the objects
    //      that the player is required to kick.
    // This variable should be editable from the inspector.

    private int _commonPoints;
    private int _uncommonPoints;
    private int _rarePoints;
    private float _timeRemaining;
    private bool _runGame;
    private int endPoints;

    private Rarity rareness;


    // ------------------------------------------------------------------------
    private void Start()
    {
        SetGameEnabled(false);

        _hud.SetRequiredItems (reqObjects);

        // Tell the HUD what the required items are. YAY

    }

    // ------------------------------------------------------------------------
    // You don't need to code in this method :)
    private void Update()
    {
        if (_runGame)
        {
            _timeRemaining -= Time.deltaTime;
            _hud.UpdateTimerText(_timeRemaining);

            if (_timeRemaining <= 0)
            {
                EndGame();
                _gameOverUI.gameObject.SetActive(true);
                _gameOverUI.Activate(_commonPoints, _uncommonPoints, _rarePoints, endPoints);
            }
        }

//Added this 
        for (int i = 0; i < reqObjects.Count; i++)
        {
            if (reqObjects[i].tag.Equals("hasbeenkicked"))
            {
                checks[i].GetComponent<Image>().sprite = doneCheck;
            }
        }

    }

    // ------------------------------------------------------------------------
    // You don't need to code in this method :)
    public void StartGame()
    {
        _startGameUI.gameObject.SetActive(false);
        _gameOverUI.gameObject.SetActive(false);

        SetGameEnabled(true);

        _commonPoints = 0;
        _uncommonPoints = 0;
        _rarePoints = 0;
        _hud.UpdatePointsText(_commonPoints, _uncommonPoints, _rarePoints);

        _timeRemaining = _maxTimeSeconds;
        _hud.UpdateTimerText(_timeRemaining);
    }

    // ------------------------------------------------------------------------
    // You don't need to code in this method :)
    public void RestartGame()
    {
        SceneManager.LoadScene(0);
    }

    // ------------------------------------------------------------------------
    private void EndGame()
    {
        SetGameEnabled(false);

        // Calculate the player's total points.

        endPoints = (_commonPoints * (int) Rarity.common) + ( _uncommonPoints * (int) Rarity.uncommon) + ( _rarePoints * (int) Rarity.rare);
        Debug.Log(endPoints);

        // Tell the GameOverUI.
    }

    // ------------------------------------------------------------------------
    // You don't need to code in this method :)
    private void SetGameEnabled(bool enabled)
    {
        _player.enabled = enabled;
        _runGame = enabled;
    }

    // ------------------------------------------------------------------------
    // You will need to ADD PARAMETERS to this method to represent the GameObject
    //  kicked and the rarity of that object.
    public void Kicked(GameObject kickedObject) //call this in the player thing maybe???
    {
        // Use a switch statement.
        // Based on the rarity of the object kicked, change the number of points
        //      for that rarity category.

        Debug.Log("THE ITEM HAS BEEN KCIKED YAY");
        Debug.Log(kickedObject);

        for (int i = 0; i < _common.Count; i++)
        {
            if (_common[i] == kickedObject){
                rareness = Rarity.common;
            }
        }

        for (int i = 0; i < _uncommon.Count; i++)
        {
            if (_uncommon[i] == kickedObject){
                rareness = Rarity.uncommon;
            }
        }

        for (int i = 0; i < _rare.Count; i++)
        {
            if (_rare[i] == kickedObject){
                rareness = Rarity.rare;
            }
        }
        
        switch (rareness){
            case Rarity.common:
                Debug.Log(_commonPoints);
                _commonPoints++;
                break;
            case Rarity.uncommon:
                _uncommonPoints++;
                break;
            case Rarity.rare:
                _rarePoints++;
                break;
        }

        _hud.UpdatePointsText(_commonPoints, _uncommonPoints, _rarePoints);


    }
        // Tell the HUD what item was kicked, and how many points we now have.

}