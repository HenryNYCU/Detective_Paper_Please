using System;
using UnityEngine;
using UnityEngine.UI;

// Drop-in visual substitute. A VisitData-assigned official portrait ALWAYS takes priority.
// No VisitData or story assets are edited by the installer.
public sealed class CaseV5PortraitBank : MonoBehaviour
{
    [Serializable] public class PortraitEntry { public string npcId; public string displayName; public Sprite temporarySprite; }
    public DialogueManager dialogue;
    public Sprite unknownResident;
    public PortraitEntry[] portraits;
    private string lastId;
    private Sprite lastApplied;
    private SpriteRenderer spriteRenderer;
    private Image uiImage;
    private Vector3 originalScale;
    private float originalSpriteHeight;
    void Awake()
    {
        if(dialogue==null)return;
        GameObject portrait=dialogue.residentPortrait;
        if(portrait==null)return;
        spriteRenderer=portrait.GetComponent<SpriteRenderer>();
        if(spriteRenderer==null)spriteRenderer=portrait.GetComponentInChildren<SpriteRenderer>(true);
        uiImage=portrait.GetComponent<Image>();
        if(uiImage==null)uiImage=portrait.GetComponentInChildren<Image>(true);
        if(spriteRenderer!=null){originalScale=spriteRenderer.transform.localScale;originalSpriteHeight=spriteRenderer.sprite!=null?spriteRenderer.sprite.bounds.size.y:0f;}
    }
    void LateUpdate()
    {
        if(dialogue==null || dialogue.currentVisit==null)return;
        VisitData visit=dialogue.currentVisit;
        if(lastId==visit.visitId)return;
        lastId=visit.visitId;
        if(visit.portrait!=null) {lastApplied=null;return;}
        Sprite selected=null;
        if(portraits!=null)foreach(var entry in portraits)
        {
            if(entry==null || entry.temporarySprite==null)continue;
            if((!string.IsNullOrEmpty(entry.npcId)&&entry.npcId==visit.npcId) ||
                (!string.IsNullOrEmpty(entry.displayName)&&entry.displayName==visit.displayName))
                {selected=entry.temporarySprite;break;}
        }
        if(selected==null)selected=unknownResident;
        if(selected==null)return;
        lastApplied=selected;
        if(spriteRenderer!=null)
        {
            spriteRenderer.sprite=selected;
            if(originalSpriteHeight>.001f && selected.bounds.size.y>.001f)
                spriteRenderer.transform.localScale=originalScale*(originalSpriteHeight/selected.bounds.size.y);
        }
        if(uiImage!=null)uiImage.sprite=selected;
    }
}
