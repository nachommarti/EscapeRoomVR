using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class StartCubeScript : XRSimpleInteractable
{
    public TutorialScript TutorialScript;

    protected override void OnSelectEntered(SelectEnterEventArgs args)
    {
        base.OnSelectEntered(args);

        TutorialScript.StartGame();
    }
}
