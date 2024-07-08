using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using VRBuilder.XRInteraction;

public class Checklist : MonoBehaviour


{
    public Text m_MyText;
    
    void Start()
    {
        //Text sets your text to say this message
        m_MyText.text = "Checklist\n\n1. Motherboard		☐\n\n2. CPU			☐\n\n3. RAM			☐\n\n4. CPU Cooler		☐\n\n5. Case Fan		☐\n\n6. PSU			☐\n\n7. GPU			☐\n\n8. Cables			☐";
    }

    void Update()
    {
        
    }

}

