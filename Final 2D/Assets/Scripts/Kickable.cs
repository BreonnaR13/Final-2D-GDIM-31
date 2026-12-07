using UnityEngine;
//THIS FILE IS CONNECTED TO THE ITEMS (tag == "kickable")

// Add an enum to represent an item's rarity.

public enum Rarity{ //Applejack, Fluttershy, Twilight Sparkle, Rainbow Dash, Pinkie Pie
    common = 1,
    uncommon = 2,
    rare = 3,
}

public class Kickable : MonoBehaviour
{
    [SerializeField] private Rigidbody2D _rigidbody;
    [SerializeField] private GameObject _explosionVfxPrefab;
    [SerializeField] private Animator _animator;
    [SerializeField] private AudioSource _explodeSoundPrefab;


    private bool kicked;

    //[SerializeField] private SpriteRenderer _explosionPrefab;
    // Add a member variable to represent this item's rarity.

    private bool _wasKicked;
    private GameController _gameController;

    // ------------------------------------------------------------------------
    // You don't need to code in this method :)
    private void Start ()
    {
        _gameController = GameObject.FindFirstObjectByType<GameController>();
        bool kicked = false;
    }

    // ------------------------------------------------------------------------
    public void Kick(Vector3 force)
    {
        // Set the 'was kicked' flag.

        _wasKicked = true;

        Debug.Log(_wasKicked);
        _rigidbody.AddForce(force, ForceMode2D.Impulse);

        // Add the input force to the rigidbody to make the item fly.

        // Let the GameController know this object was kicked.
                
    }

    // ------------------------------------------------------------------------
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (kicked && !(collision.gameObject.tag.Equals("player")) && !(collision.gameObject.tag.Equals("MainCamera")) && !(collision.gameObject.tag.Equals("leftkick")) && !(collision.gameObject.tag.Equals("rightkick")))
        {
            Explode();
            _gameController.Kicked(gameObject);
            Debug.Log("_________________________________________________");
            Debug.Log(collision.gameObject);
            Debug.Log("_________________________________________________");
        }

        if (collision.gameObject.tag.Equals("leftkick"))
        {
            Kick(new Vector3(-10,10,0));
            gameObject.tag = "hasbeenkicked";
            kicked = true;
        }

        if (collision.gameObject.tag.Equals("rightkick"))
        {
            Kick(new Vector3(10,10,0));
            gameObject.tag = "hasbeenkicked";
            kicked = true;
        }

        // If this object was kicked, explode.
    }

    // ------------------------------------------------------------------------
    private void Explode()
    {
        // Create the explosion VFX.

        GameObject explosion = Instantiate(_explosionVfxPrefab);
        explosion.GetComponent<Transform>().position = gameObject.GetComponent<Transform>().position;
        //Destroy(gameObject.GetComponent<SpriteRenderer>());
        //Destroy(gameObject.GetComponent<CapsuleCollider2D>());

        gameObject.SetActive(false);

        AudioSource explodeSound = Instantiate(_explodeSoundPrefab);
        
        
        //Destroy(explosion);
        // Destroy this item.
    }
}
