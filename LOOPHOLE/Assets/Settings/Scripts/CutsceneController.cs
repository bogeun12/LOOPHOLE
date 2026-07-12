using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class CutsceneController : MonoBehaviour
{
    [Header("--- 배우 및 소품 설정 ---")]
    public GameObject police;
    public GameObject player;
    public GameObject key;
    public GameObject prisonDoor;

    [Header("--- 대화창 UI 설정 ---")]
    public GameObject dialogBox;
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI dialogText;

    [Header("--- 목적지 포인트 ---")]
    public Transform point1_PoliceStop;
    public Transform point2_PoliceExit;
    public Transform point3_PlayerKey;
    public Transform point4_PlayerExit;

    public float walkSpeed = 3f;

    void Start()
    {
     
        key.SetActive(false);
        police.SetActive(true);
        if (dialogBox != null) dialogBox.SetActive(false);

        StartCoroutine(JailbreakSequence());
    }

    IEnumerator JailbreakSequence()
    {
        yield return new WaitForSeconds(1f);

        yield return StartCoroutine(MoveSmoothly(police, point1_PoliceStop));

       
        yield return StartCoroutine(ShowSpeech("교도관", "지금부터 방 검사를 시작한다.동작 그만.", 2.5f));
        yield return new WaitForSeconds(0.5f);

       
        key.SetActive(true);
        yield return new WaitForSeconds(0.5f);

        yield return StartCoroutine(ShowSpeech("교도관", "검사 끝났다. 허튼수작 부리지 말고 자라.", 2.5f));

     
        yield return StartCoroutine(MoveSmoothly(police, point2_PoliceExit));
        police.SetActive(false);
        yield return new WaitForSeconds(0.5f);

      
        yield return StartCoroutine(ShowSpeech("제로", "오, 보안 포탈 키다!", 2.0f));

     
        yield return StartCoroutine(ShowSpeech("제로", "얼른 키를 주워야겠어!", 2.0f));

      
        yield return StartCoroutine(MoveSmoothly(player, point3_PlayerKey));

  
        key.SetActive(false);
        yield return StartCoroutine(ShowSpeech("제로", "좋아, 교도관의 키를 주웠어!", 2.0f));
        yield return new WaitForSeconds(0.3f);

       
        prisonDoor.SetActive(false);

     
        yield return StartCoroutine(ShowSpeech("제로", "지금이 기회야! 어서 감옥을 탈출해야겠어!", 2.5f));
        yield return new WaitForSeconds(0.5f);

        
        yield return StartCoroutine(MoveSmoothly(player, point4_PlayerExit));

        SceneManager.LoadScene("Chapter2");
    }


    IEnumerator ShowSpeech(string speakerName, string message, float duration)
    {
        if (dialogBox != null && dialogText != null && nameText != null)
        {
            dialogBox.SetActive(true);
            nameText.text = speakerName;
            dialogText.text = "";

            foreach (char c in message)
            {
                dialogText.text += c;
                yield return new WaitForSeconds(0.04f);
            }

            yield return new WaitForSeconds(duration);
            dialogBox.SetActive(false);
        }
    }

  
    IEnumerator MoveSmoothly(GameObject actor, Transform target)
    {
        if (actor == null || target == null) yield break;

        Animator anim = actor.GetComponent<Animator>();
        if (anim != null) anim.SetBool("isRun", true);

        float directionX = target.position.x - actor.transform.position.x;
        if (directionX != 0)
        {
            Vector3 scale = actor.transform.localScale;

            if (actor == player)
            {
                if (directionX > 0) scale.x = -Mathf.Abs(scale.x);
                else if (directionX < 0) scale.x = Mathf.Abs(scale.x);
            }
            else
            {
                if (directionX > 0) scale.x = Mathf.Abs(scale.x);
                else if (directionX < 0) scale.x = -Mathf.Abs(scale.x);
            }
            actor.transform.localScale = scale;
        }

        float timeout = 5f;
        float timer = 0f;

        while (Vector2.Distance(actor.transform.position, target.position) > 0.05f)
        {
            actor.transform.position = Vector2.MoveTowards(
                actor.transform.position,
                target.position,
                walkSpeed * Time.deltaTime
            );

            timer += Time.deltaTime;
            if (timer > timeout) break;
            yield return null;
        }

        actor.transform.position = target.position;
        if (anim != null) anim.SetBool("isRun", false);
    }
}