using Unity.VisualScripting;
using UnityEngine;

public class KeyGet : MonoBehaviour
{
    private GameObject player;
    public float hasKey = 0;
    private PlayerMove playerMove;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameObject.SetActive(true);
        playerMove = GameObject.Find("Player").GetComponent<PlayerMove>();
        player = GameObject.Find("Player");
        hasKey = 0;
    }

    // Update is called once per frame
    void Update()
    {
        playerMove.keyCount = hasKey;
        
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("Stepped on");
        if (collision.CompareTag("Player"))
        {
            hasKey+=0.5f;
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        
    }
}
