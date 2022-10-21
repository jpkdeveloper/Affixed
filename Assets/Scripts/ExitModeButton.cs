using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ExitModeButton : ButtonEvent, IPointerDownHandler
{
    [SerializeField] private float resetSpeed = 10;
    [SerializeField] private Slider slider;
    float usedTimer;

    private bool isExiting = false;
    private bool previouslyUsed = false;

    public bool IsExiting
    {
        get { return isExiting; }
    }

    private void Awake()
    {
        slider.value = 0;
    }

    // Update is called once per frame
    void Update()
    {
        if (!isExiting)
        {

            if (slider.value > 0.95)
            {
                isExiting = true;
            }

            else if (previouslyUsed == true)
            {
                if (usedTimer < 3)
                {
                    usedTimer += Time.deltaTime;
                }

                else previouslyUsed = false;
            }

            else if (slider.value <= 0.5f)
            { 
                slider.value = Mathf.Lerp(0f, 1f, (Time.deltaTime)); 
            }
            
        }
    }

    public void Refresh()
    {
        slider.value = 0;
        isExiting = false;
    }

    public override void OnPointerClick(PointerEventData eventData) {}

    public void OnPointerDown(PointerEventData eventData)
    {
        previouslyUsed = true;
    }
}
