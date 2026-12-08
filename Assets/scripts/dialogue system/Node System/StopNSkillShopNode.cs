using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using XNode;
[NodeTint("#F53E07")]

public class StopNSkillShopNode : BaseNode
{
    public SpriteRenderer spriteRenderer;
    public GameObject SceneInteractable;
    public GameObject calendario;

    [Input] public int entry;
    public override string GetString()
    {
        GameObject go = GameObject.Find("Dialogue Sprite");
        if (go != null)
        {
            if (calendario == null)
            {
                calendario = FindObjectOfType<CalendarioUI>(true).gameObject;
            }
            if (calendario != null)
            {
                calendario.SetActive(false);
            }
            SkillShopManager SkillShopManager = FindObjectOfType<SkillShopManager>(true);
            SkillShopManager.Toggle();
            SkillShopManager.open = true;
            spriteRenderer = go.GetComponent<SpriteRenderer>();
            spriteRenderer.sprite = null;
        }
        return "Stop";
    }
}