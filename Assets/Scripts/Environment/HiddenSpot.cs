using System.Collections;
using UnityEngine;
using UnityEngine.Tilemaps;

public class HiddenSpot : MonoBehaviour
{
    [SerializeField]
    private Tilemap sprite;
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        var player = other.gameObject.GetComponent<PlayerControls>();
        if (player != null)
        {
			Show();
        }
    }

    private void Show()
    {
        StartCoroutine("ChangeTransparency");
    }

    private IEnumerator ChangeTransparency()
    {
        while (sprite.color.a > 0.0f || sprite.color.a < 1.0f)
        {
            sprite.color = new Color(sprite.color.r, sprite.color.g, sprite.color.b, sprite.color.a - 0.1f);
            yield return new WaitForSeconds(0.03f);
            if(GlobalFuncs.AroundZero(sprite.color.a))
                gameObject.SetActive(false);
        }
    }
    
}