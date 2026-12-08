using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HeartsVisual : MonoBehaviour
{
    [SerializeField] private Sprite heart1Sprite;
    [SerializeField] private Sprite heart2Sprite;
    [SerializeField] private Sprite heart3Sprite;
    [SerializeField] private Sprite heart4Sprite;
    [SerializeField] private Sprite heart5Sprite;

    private List<HeartImage> heartImageList;

    private void Awake()
    {
        heartImageList = new List<HeartImage>();
    }
    private HeartImage CreateHeartImage(Vector2 anchoredPosition)
    {
        GameObject heartGameObject = new GameObject("Heart", typeof(Image));
        heartGameObject.transform.SetParent(transform, false);
        heartGameObject.transform.localPosition = Vector3.zero;

        heartGameObject.GetComponent<RectTransform>().anchoredPosition = anchoredPosition;
        heartGameObject.GetComponent<RectTransform>().sizeDelta = new Vector2(20, 20);

        Image heartImageUI = heartGameObject.GetComponent<Image>(); 
        heartImageUI.sprite = heart1Sprite;

        HeartImage heartImage = new HeartImage(this, heartImageUI);
        heartImageList.Add(heartImage);
        return heartImage;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        CreateHeartImage(new Vector2(0, 0)).SetHeartFragments(4);
        CreateHeartImage(new Vector2(20, 0)).SetHeartFragments(1);
        CreateHeartImage(new Vector2(40, 0)).SetHeartFragments(2);
    }

    // Update is called once per frame
    public class HeartImage
    {
        private Image heartImage;
        private HeartsVisual heartsVisual;

        public HeartImage(HeartsVisual heartsVisual, Image heartImage)
        {
            this.heartsVisual = heartsVisual;
            this.heartImage = heartImage;
        }

        public void SetHeartFragments(int fragments)
        {
            switch (fragments)
            {
                case 0: heartImage.sprite = heartsVisual.heart1Sprite; break;
                case 1: heartImage.sprite = heartsVisual.heart2Sprite; break;
                case 2: heartImage.sprite = heartsVisual.heart3Sprite; break;
                case 3: heartImage.sprite = heartsVisual.heart4Sprite; break;
                case 4: heartImage.sprite = heartsVisual.heart5Sprite; break;
            }
        }
    }
}
