using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class ButtonController : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    [SerializeField] GameObject targetObject;
    [SerializeField] Image progressFill;
    [SerializeField] float holdTime = 1.5f;

    bool isHolding = false;
    float timer = 0f;

    void Update()
    {
        if (isHolding)
        {
            timer += Time.deltaTime;

            progressFill.fillAmount = timer / holdTime;

            if (timer >= holdTime)
            {
                ToggleTarget();
                ResetProgress();
            }
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            isHolding = true;
            timer = 0f;
        }
        if (Input.GetKeyUp(KeyCode.Space))
        {
            ResetProgress();
        }
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        isHolding = true;
        timer = 0f;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        ResetProgress();
    }

    private void ResetProgress()
    {
        isHolding = false;
        timer = 0f;
        progressFill.fillAmount = 0f;
    }

    private void ToggleTarget()
    {
        bool newState = !targetObject.activeSelf;
        targetObject.SetActive(newState);
    }
}