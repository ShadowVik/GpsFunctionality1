using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using TMPro;
using UnityEngine.Android;

public class stepCounter : MonoBehaviour
{
    StepCounter stepcounter;

    [SerializeField]
    TMP_Text step;
    [SerializeField]
    TMP_Text info;

    public static int currentSteps = 0;
    // Start is called before the first frame update
    void Start()
    {
        //step = GetComponent<TMP_Text>();
#if PLATFORM_ANDROID
        Debug.Log("qwe");
        step.text = "qwe";
        Permission.RequestUserPermission("android.permission.ACTIVITY_RECOGNITION");
        if (!Permission.HasUserAuthorizedPermission("android.permission.ACTIVITY_RECOGNITION"))
        {
            Permission.RequestUserPermission("android.permission.ACTIVITY_RECOGNITION");
            Debug.Log("asd");
            step.text = "asd";
        }

        InputSystem.EnableDevice(StepCounter.current);
        info.text = "starting";
        //info.text = StepCounter.current.canRunInBackground.ToString();

#endif
        //step = GetComponent<TMP_Text>();
    }

    // Update is called once per frame
    void Update()
    {
        info.text = StepCounter.current.canRunInBackground.ToString();
        stepcounter = StepCounter.current;
        InputSystem.EnableDevice(stepcounter);
        if (stepcounter.enabled)
        {
            Debug.Log("StepCounter is enabled");
            currentSteps = stepcounter.stepCounter.ReadValue();
        }
        step.text = "Steps: " + currentSteps;
    }
}
