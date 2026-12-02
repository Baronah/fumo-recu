using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UI_PlayerSkillStatus : MonoBehaviour
{
    [SerializeField] private Image skillSpriteRenderer;
    [SerializeField] private TMP_Text tmpText;
    
    public void SetSkillUI(Sprite skillSprite, Color color, string text)
    {
        gameObject.SetActive(true);
        skillSpriteRenderer.sprite = skillSprite;
        tmpText.text = text;
        skillSpriteRenderer.color = tmpText.color = color;
    }
}