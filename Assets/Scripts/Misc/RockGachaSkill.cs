using System.Collections.Generic;
using UnityEngine;

public class RockGachaSkill : MonoBehaviour
{

    public void SetSkill(SkillTree_Manager.SkillName skillName, Sprite skillSprite)
    {
        SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer.sprite = skillSprite;
    }
}