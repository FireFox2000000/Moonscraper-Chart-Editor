// Copyright (c) 2016-2020 Alexander Ong
// See LICENSE in project root for license information.

using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using UnityEngine.EventSystems;

// This script is automatically distributed to all input fields via the UiServices script
[RequireComponent(typeof(InputField))]
// It listens for the click as an IPointerClickHandler rather than through an EventTrigger: an EventTrigger takes every pointer
// event, the mouse wheel included, so a scroll view never saw the wheel turn over a text box.
public class InputFieldDoubleClick : MonoBehaviour, IPointerClickHandler
{
    InputField input;
    float lastClickTime;
    const float DOUBLE_CLICK_TIME = 0.3f;

    void Start()
    {
        input = GetComponent<InputField>();

        lastClickTime = Time.realtimeSinceStartup - DOUBLE_CLICK_TIME;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (Time.realtimeSinceStartup - lastClickTime < DOUBLE_CLICK_TIME)
            HighlightInputField();

        lastClickTime = Time.realtimeSinceStartup;
    }

    void HighlightInputField()
    {
        input.DeactivateInputField();
        input.ActivateInputField();
    }
}
