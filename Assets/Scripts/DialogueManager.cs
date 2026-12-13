using UnityEngine;
using TMPro;
using System.Collections;

public class DialogueManager : MonoBehaviour
{
    [SerializeField] private TMP_Text dialogueText;

    void Start()
    {
        StartCoroutine(OpeningDialogue());
    }

    private IEnumerator OpeningDialogue()
    {
        yield return new WaitForSeconds(1f);

        dialogueText.text = "Welcome! I'm glad you're here!";

        yield return new WaitForSeconds(4f);

        dialogueText.text = "They're holding a competition to see if someone can buy the coveted FISH TROPHY";

        yield return new WaitForSeconds(5f);

        dialogueText.text = "You'll find it in the special shop on the left";

        yield return new WaitForSeconds(4f);

        dialogueText.text = "It costs 5 million fish!!";

        yield return new WaitForSeconds(3f);

        dialogueText.text = "I know we can do it, just click on me and I'll start grabbing fish!";

        yield return new WaitForSeconds(5f);

        dialogueText.text = "";

    }

    private IEnumerator TrophyDialogue()
    {
        yield return new WaitForSeconds(1f);

        dialogueText.text = "WOW!!";

        yield return new WaitForSeconds(3f);

        dialogueText.text = "I can't believe we actually got the trophy!!";

        yield return new WaitForSeconds(5f);

        dialogueText.text = "You really pulled your weight in gold, thanks!";

        yield return new WaitForSeconds(4f);

        dialogueText.text = "It looks amazing!";

        yield return new WaitForSeconds(3f);

        dialogueText.text = "I suppose I can retire now but if you want to keep making fish I'll be here!";

        yield return new WaitForSeconds(5f);

        dialogueText.text = "";

    }

    private IEnumerator HatDialogue()
    {
        yield return new WaitForSeconds(1f);

        dialogueText.text = "Ayyyy";

        yield return new WaitForSeconds(3f);

        dialogueText.text = "We should be saving but this hat is so very cool";

        yield return new WaitForSeconds(3f);

        dialogueText.text = "I'm lookin snazzy!";

        yield return new WaitForSeconds(3f);

        dialogueText.text = "";

    }

    public void StartTrophyDialogue()
    {
        StartCoroutine(TrophyDialogue());
    }

    public void StartHatDialogue()
    {
        StartCoroutine(HatDialogue());
    }
}
