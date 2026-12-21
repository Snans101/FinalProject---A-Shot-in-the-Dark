using UnityEngine;

public class TitleUI : MonoBehaviour
{
    private HowToPlayButton rotate;
    public GameObject title;
    public GameObject htp;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rotate = GameObject.Find("Main Camera").GetComponent<HowToPlayButton>();
    }

    // Update is called once per frame
    void Update()
    {
        if (rotate.rotate == true)
        {
            title.SetActive(false);
            htp.SetActive(true);
        }
        else if (rotate.rotate == false)
        {
            title.SetActive(true);
            htp.SetActive(false);
        }
    }
}
