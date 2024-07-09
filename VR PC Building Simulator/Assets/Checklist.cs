using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using VRBuilder.XRInteraction;
using VRBuilder.XRInteraction.Properties;

public class Checklist : MonoBehaviour


{
    public SnapZoneProperty motherboardSnapZone;
    public SnapZoneProperty processorSnapZone;
    public SnapZoneProperty ramSnapZone;
    public SnapZoneProperty coolingUnitSnapZone;
    public SnapZoneProperty powerSupplySnapZone;
    public SnapZoneProperty hardDiskSnapZone;
    public SnapZoneProperty graphicsCardSnapZone;
    

    public Text m_MyText;
    
    void Start()
    {
        //Text sets your text to say this message
        m_MyText.text = "Checklist\n\n1. Motherboard		☐\n\n2. CPU			☐\n\n3. RAM			☐\n\n4. CPU Cooler		☐\n\n5. Case Fan		☐\n\n6. PSU			☐\n\n7. GPU			☐\n\n8. Cables			☐";
    }

    public void Update()
    {
        if (IsPartInserted(motherboardSnapZone))
        {
            m_MyText.text = m_MyText.text.Replace("1. Motherboard		☐", "1. Motherboard		☑");
        }
        if (IsPartInserted(processorSnapZone))
        {
            m_MyText.text = m_MyText.text.Replace("2. CPU			☐", "2. CPU			☑");
        }
        if (IsPartInserted(ramSnapZone))
        {
            m_MyText.text = m_MyText.text.Replace("3. RAM			☐", "3. RAM			☑");
        }
        if (IsPartInserted(coolingUnitSnapZone))
        {
            m_MyText.text = m_MyText.text.Replace("4. CPU Cooler		☐", "4. CPU Cooler		☑");
        }
        if (IsPartInserted(powerSupplySnapZone))
        {
            m_MyText.text = m_MyText.text.Replace("5. Case Fan		☐", "5. Case Fan		☑");
        }
        if (IsPartInserted(hardDiskSnapZone))
        {
            m_MyText.text = m_MyText.text.Replace("6. PSU			☐", "6. PSU			☑");
        }
        if (IsPartInserted(graphicsCardSnapZone))
        {
            m_MyText.text = m_MyText.text.Replace("7. GPU			☐", "7. GPU			☑");
        }
       
    }

    private bool IsPartInserted(SnapZoneProperty snapZone)
    {
        return snapZone != null && snapZone.SnappedObject != null;
    }
    

}