using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class PowerCountSC : MonoBehaviour
{
    [SerializeField] DataSC data;
    [SerializeField] List<Text> creeplingAmountTxt = new List<Text>();
    [SerializeField] List<Text> araAmountTxt = new List<Text>();
    [SerializeField] List<Text> terrorAmountTxt = new List<Text>();
    [SerializeField] List<Text> drakiAmountTxt = new List<Text>();
    [SerializeField] List<Text> megaAmountTxt = new List<Text>();
    [SerializeField] List<Text> primaAmountTxt = new List<Text>();
    [SerializeField] List<Text> gigantAmountTxt = new List<Text>();
    [SerializeField] List<Text> terraAmountTxt = new List<Text>();
    [SerializeField] List<Text> structAmountTxt = new List<Text>(); 
    void Start()
    {
        OnCollectInfors();   
    }
    private void OnEnable()
    {
        OnCollectInfors();
    }
    private void OnCollectInfors()
    {
        creeplingAmountTxt[0].text = data.pCreep0.ToString();
        creeplingAmountTxt[1].text = data.pCreep1.ToString();
        creeplingAmountTxt[2].text = data.pCreep2.ToString();
        creeplingAmountTxt[3].text = data.pCreep3.ToString();
        creeplingAmountTxt[4].text = data.pCreep4.ToString();
        creeplingAmountTxt[5].text = data.pCreep5.ToString();
        creeplingAmountTxt[6].text = data.pCreep6.ToString();
        creeplingAmountTxt[7].text = data.pCreep7.ToString();
        creeplingAmountTxt[8].text = data.pCreep8.ToString();
        creeplingAmountTxt[9].text = data.pCreep9.ToString();

        araAmountTxt[0].text = data.pAra0.ToString();
        araAmountTxt[1].text = data.pAra1.ToString();
        araAmountTxt[2].text = data.pAra2.ToString();
        araAmountTxt[3].text = data.pAra3.ToString();
        araAmountTxt[4].text = data.pAra4.ToString();

        terrorAmountTxt[0].text = data.pTerror0.ToString();
        terrorAmountTxt[1].text = data.pTerror1.ToString();
        terrorAmountTxt[2].text = data.pTerror2.ToString();
        terrorAmountTxt[3].text = data.pTerror3.ToString();
        terrorAmountTxt[4].text = data.pTerror4.ToString();

        drakiAmountTxt[0].text = data.pDraki0.ToString();
        drakiAmountTxt[1].text = data.pDraki1.ToString();
        drakiAmountTxt[2].text = data.pDraki2.ToString();

        megaAmountTxt[0].text = data.pMega0.ToString();
        megaAmountTxt[1].text = data.pMega1.ToString();
        megaAmountTxt[2].text = data.pMega2.ToString();
        megaAmountTxt[3].text = data.pMega3.ToString();

        primaAmountTxt[0].text = data.pPrima0.ToString();
        primaAmountTxt[1].text = data.pPrima2.ToString();
        primaAmountTxt[2].text = data.pPrima3.ToString();
        primaAmountTxt[3].text = data.pPrima3.ToString();

        gigantAmountTxt[0].text = data.pGigan0.ToString();
        gigantAmountTxt[1].text = data.pGigan1.ToString();
        gigantAmountTxt[2].text = data.pGigan2.ToString();

        terraAmountTxt[0].text = data.pTerra0.ToString();
        terraAmountTxt[1].text = data.pTerra1.ToString();
        terraAmountTxt[2].text = data.pTerra2.ToString();

        structAmountTxt[0].text = data.pProtect.ToString();
        structAmountTxt[1].text = data.pProject.ToString();
        structAmountTxt[2].text = data.pNuclei.ToString();
        structAmountTxt[3].text = data.pGene.ToString();
        structAmountTxt[4].text = data.pAbsort.ToString();
        structAmountTxt[5].text = data.pOverex.ToString();
    }
}
