using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement; 
using System.Collections;

public class Chapter5Cutscene : MonoBehaviour
{
    [Header("UI 연결")]
    public GameObject dialoguePanel;
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI dialogueText;
    public GameObject exclamationMark;
    public GameObject policeExclamationMark;

    [Header("캐릭터 및 목표 위치")]
    public Transform zeroTransform;
    public Transform policeTransform;
    public Transform zeroTargetPos;
    public Transform policeTargetPos;
    public Transform portalTargetPos;

    private Animator zeroAnimator;
    private Animator policeAnimator;

    [Header("속도 설정")]
    public float zeroWalkSpeed = 2.0f;
    public float policeRunSpeed = 5f;
    public float typingSpeed = 0.05f;

    void Start()
    {
        HideDialogue();
        if (exclamationMark != null) exclamationMark.SetActive(false);
        if (policeExclamationMark != null) policeExclamationMark.SetActive(false);

        if (zeroTransform != null) zeroAnimator = zeroTransform.GetComponent<Animator>();
        if (policeTransform != null) policeAnimator = policeTransform.GetComponent<Animator>();

        StartCoroutine(PlayCutsceneSequence());
    }

    IEnumerator MoveToPosition(Transform obj, Transform target, float speed, Animator anim, string animBool)
    {
        if (obj == null || target == null) yield break;
        if (anim != null) anim.SetBool(animBool, true);

        Vector3 flatTargetPos = new Vector3(target.position.x, obj.position.y, obj.position.z);
        float failSafeTimer = 0f;

        while (Mathf.Abs(obj.position.x - flatTargetPos.x) > 0.05f && failSafeTimer < 5.0f)
        {
            obj.position = Vector3.MoveTowards(obj.position, flatTargetPos, speed * Time.deltaTime);
            failSafeTimer += Time.deltaTime;
            yield return null;
        }

        obj.position = flatTargetPos;
        if (anim != null) anim.SetBool(animBool, false);
    }

    IEnumerator TypeDialogue(string characterName, string text)
    {
        if (dialoguePanel != null) dialoguePanel.SetActive(true);
        if (nameText != null) nameText.text = characterName;
        dialogueText.text = "";

        foreach (char letter in text.ToCharArray())
        {
            dialogueText.text += letter;
            yield return new WaitForSeconds(typingSpeed);
        }
    }

    IEnumerator PlayCutsceneSequence()
    {
       
        Coroutine zeroMove = StartCoroutine(MoveToPosition(zeroTransform, zeroTargetPos, zeroWalkSpeed, zeroAnimator, "isRun"));
        yield return new WaitForSeconds(1.0f);
        yield return StartCoroutine(TypeDialogue("제로", "탈출이다!!"));
        yield return new WaitForSeconds(1.5f);
        HideDialogue();
        yield return zeroMove;
        yield return new WaitForSeconds(0.5f);

        
        if (exclamationMark != null) exclamationMark.SetActive(true);
        FlipCharacter(zeroTransform);
        yield return new WaitForSeconds(1.5f);
        if (exclamationMark != null) exclamationMark.SetActive(false);

       
        yield return StartCoroutine(MoveToPosition(policeTransform, policeTargetPos, policeRunSpeed, policeAnimator, "isRun"));
        yield return new WaitForSeconds(0.5f);
        yield return StartCoroutine(TypeDialogue("교도관", "여기까지다. 멈춰라 제로."));
        yield return new WaitForSeconds(2.0f);
        HideDialogue();
        yield return new WaitForSeconds(0.5f);

    
        yield return StartCoroutine(TypeDialogue("제로", "미안하지만 보안 포탈 키는 내가 가지고 있다."));
        yield return new WaitForSeconds(2.0f);
        HideDialogue();

        if (policeExclamationMark != null) policeExclamationMark.SetActive(true);
        yield return new WaitForSeconds(1.5f);
        if (policeExclamationMark != null) policeExclamationMark.SetActive(false);

        yield return StartCoroutine(TypeDialogue("제로", "그럼 안녕이다."));
        yield return new WaitForSeconds(1.5f);
        HideDialogue();

       
        FlipCharacter(zeroTransform);
        yield return StartCoroutine(MoveToPosition(zeroTransform, portalTargetPos, policeRunSpeed, zeroAnimator, "isRun"));


        SceneManager.LoadScene("end");
    }

    void HideDialogue()
    {
        if (nameText != null) nameText.text = "";
        if (dialogueText != null) dialogueText.text = "";
        if (dialoguePanel != null) dialoguePanel.SetActive(false);
    }

    void FlipCharacter(Transform character)
    {
        if (character != null)
        {
            Vector3 scale = character.localScale;
            scale.x *= -1;
            character.localScale = scale;
        }
    }
}