using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MorpinosDexSC : MonoBehaviour
{
    [SerializeField] List<GameObject> morpinosButtonShadowList = new List<GameObject>();
    [SerializeField] List<Sprite> morpinosSprite = new List<Sprite>();
    [SerializeField] Text morpinosNameTxt, morpinosDesTxt;
    [SerializeField] Image morpinosImageToShow;
    [SerializeField] GameObject lockedItemNotifyPnl;
    [HideInInspector] DataSC dataCtr;
    string creatureName;
    string creatureDes;
    string urlToMainDesArticle;
    int morpinosIDToShow;
    void Start()
    {
        dataCtr = GameObject.Find("GenMN").GetComponent<DataSC>();
        lockedItemNotifyPnl.gameObject.SetActive(false);
        OnResetInfors();
        OnCheckVeil();
    }
    public void OnToMainWikiArticle() { Application.OpenURL(urlToMainDesArticle); }
    private void OnCheckVeil()
    {
        for (int i = 0; i < morpinosButtonShadowList.Count; i++)
        {
            morpinosIDToShow = i;
            if (OnCheckMorpinosUnlocked() == true) morpinosButtonShadowList[i].gameObject.SetActive(false);
            else if (OnCheckMorpinosUnlocked() == false) break;
        }
    }
    public void OnResetInfors()
    {
        creatureName = "";
        creatureDes = "";
        urlToMainDesArticle = "";
        morpinosIDToShow = -1;
    }
    public void OnClickWiki(int order)
    {
        if(OnCheckMorpinosUnlocked() == true)
        {
            morpinosIDToShow = order;
            switch (order) 
            {
                case 0:
                    OnShowCreepling();
                    morpinosNameTxt.text = creatureName;
                    morpinosDesTxt.text = creatureDes;
                    break;
                case 1:
                    OnShowAra();
                    morpinosNameTxt.text = creatureName;
                    morpinosDesTxt.text = creatureDes;
                    break;
                case 2:
                    OnShowTerror();
                    morpinosNameTxt.text = creatureName;
                    morpinosDesTxt.text = creatureDes;
                    break;
                case 3:
                    OnShowDrakinos();
                    morpinosNameTxt.text = creatureName;
                    morpinosDesTxt.text = creatureDes;
                    break;
                case 4:
                    OnShowMega();
                    morpinosNameTxt.text = creatureName;
                    morpinosDesTxt.text = creatureDes;
                    break;
                case 5:
                    OnShowPrima();
                    morpinosNameTxt.text = creatureName;
                    morpinosDesTxt.text = creatureDes;
                    break;
                case 6:
                    OnShowGigant();
                    morpinosNameTxt.text = creatureName;
                    morpinosDesTxt.text = creatureDes;
                    break;
                case 7:
                    OnShowTerra();
                    morpinosNameTxt.text = creatureName;
                    morpinosDesTxt.text = creatureDes;
                    break;
                case 8:
                    OnShowDefCreatures(0);
                    morpinosNameTxt.text = creatureName;
                    morpinosDesTxt.text = creatureDes;
                    break;
                case 9:
                    OnShowDefCreatures(1);
                    morpinosNameTxt.text = creatureName;
                    morpinosDesTxt.text = creatureDes;
                    break;
                case 10:
                    OnShowStructs(0);
                    morpinosNameTxt.text = creatureName;
                    morpinosDesTxt.text = creatureDes;
                    break;
                case 11:
                    OnShowStructs(1);
                    morpinosNameTxt.text = creatureName;
                    morpinosDesTxt.text = creatureDes;
                    break;
                case 12:
                    OnShowStructs(2);
                    morpinosNameTxt.text = creatureName;
                    morpinosDesTxt.text = creatureDes;
                    break;
                case 13:
                    OnShowStructs(3);
                    morpinosNameTxt.text = creatureName;
                    morpinosDesTxt.text = creatureDes;
                    break;
            }
        }
        else
        {
            //Show notify of not unlock
            lockedItemNotifyPnl.gameObject.SetActive(true);
        }
    }
    private bool OnCheckMorpinosUnlocked()
    {
        if (morpinosIDToShow == 0 & dataCtr.pCreep0 > -1) return true;
        else if(morpinosIDToShow == 1 & dataCtr.pAra0 > -1) return true;
        else if(morpinosIDToShow == 2 & dataCtr.pTerror0 > -1) return true;
        else if(morpinosIDToShow == 3 & dataCtr.pDraki0 > -1) return true;
        else if(morpinosIDToShow == 4 & dataCtr.pMega0 > -1) return true;
        else if(morpinosIDToShow == 5 & dataCtr.pPrima0 > -1) return true;
        else if(morpinosIDToShow == 6 & dataCtr.pGigan0 > -1) return true;
        else if(morpinosIDToShow == 7 & dataCtr.pTerra0 > -1) return true;
        else if(morpinosIDToShow == 8 & dataCtr.pProtect > -1) return true;
        else if(morpinosIDToShow == 9 & dataCtr.pProject > -1) return true;
        else if(morpinosIDToShow == 10 & dataCtr.pNuclei > -1) return true;
        else if(morpinosIDToShow == 11 & dataCtr.pGene > -1) return true;
        else if(morpinosIDToShow == 12 & dataCtr.pAbsort > -1) return true;
        else if(morpinosIDToShow == 13 & dataCtr.pOverex > -1) return true;
        else return false;
    }
    #region Morpinos Description
    void OnShowCreepling()
    {
        morpinosImageToShow.GetComponent<Image>().sprite = morpinosSprite[0];
        creatureName = "CREEPLING";
        creatureDes = "";
        urlToMainDesArticle = "https://sadekgame.wordpress.com/2024/08/16/creepling/";
    }
    void OnShowAra()
    {
        morpinosImageToShow.GetComponent<Image>().sprite = morpinosSprite[1];
        creatureName = "ARRACHILING";
        creatureDes = "Morpinos of projection. Creature chase to enemy to attack and defense your base";
        urlToMainDesArticle = "https://sadekgame.wordpress.com/2024/08/16/arachiling/";
    }
    void OnShowTerror()
    {
        morpinosImageToShow.GetComponent<Image>().sprite = morpinosSprite[2];
        creatureName = "TERRORLING";
        creatureDes = "Morpinos of projection. Creature chase to enemy to attack and defense your base";
        urlToMainDesArticle = "https://sadekgame.wordpress.com/2026/01/19/terrorling/";
    }
    void OnShowDrakinos()
    {
        morpinosImageToShow.GetComponent<Image>().sprite = morpinosSprite[3];
        creatureName = "DRAKINOS";
        creatureDes = "Morpinos of projection. Creature chase to enemy to attack and defense your base";
        urlToMainDesArticle = "https://sadekgame.wordpress.com/2024/08/16/drakinos/";
    }
    void OnShowMega()
    {
        morpinosImageToShow.GetComponent<Image>().sprite = morpinosSprite[4];
        creatureName = "MEGARHINOS";
        creatureDes = "Morpinos of projection. Creature chase to enemy to attack and defense your base";
        urlToMainDesArticle = "https://sadekgame.wordpress.com/2024/08/16/megarhino/";
    }
    void OnShowPrima()
    {
        morpinosImageToShow.GetComponent<Image>().sprite = morpinosSprite[5];
        creatureName = "PRIMANOS";
        creatureDes = "Morpinos of projection. Creature chase to enemy to attack and defense your base";
        urlToMainDesArticle = "https://sadekgame.wordpress.com/2024/08/16/primanos/";
    }
    void OnShowGigant()
    {
        morpinosImageToShow.GetComponent<Image>().sprite = morpinosSprite[6];
        creatureName = "GIGANTINOS";
        creatureDes = "Morpinos of projection. Creature chase to enemy to attack and defense your base";
        urlToMainDesArticle = "https://sadekgame.wordpress.com/2026/04/06/gigantinos/";
    }
    void OnShowTerra()
    {
        morpinosImageToShow.GetComponent<Image>().sprite = morpinosSprite[7];
        creatureName = "TERRANOS";
        creatureDes = "Morpinos of projection. Creature chase to enemy to attack and defense your base";
        urlToMainDesArticle = "https://sadekgame.wordpress.com/2026/04/06/terranos/";
    }
    void OnShowDefCreatures(int order)
    {
        if (order == 0)
        {
            morpinosImageToShow.GetComponent<Image>().sprite = morpinosSprite[8];
            creatureName = "PROTECTPINOS";
            creatureDes = "Morpinos of projection. Creature chase to enemy to attack and defense your base";
            urlToMainDesArticle = "";
        }
        else if (order == 1) 
        {
            morpinosImageToShow.GetComponent<Image>().sprite = morpinosSprite[9];
            creatureName = "PROJECTPINOS";
            creatureDes = "Morpinos of projection. Creature focus energy and launch a beam to enemy to defense your base";
            urlToMainDesArticle = "";
        }

    }
    void OnShowStructs(int order)
    {
        if (order == 0)
        {
            morpinosImageToShow.GetComponent<Image>().sprite = morpinosSprite[10];
            creatureName = "NUCLEPINOS";
            creatureDes = "Morpinos of energy. Creature which carry a bionic nucle reactor, embrance it with it's 'hand' to provide energy for entier base";
            urlToMainDesArticle = "https://sadekgame.wordpress.com/2026/04/14/morpinos-nuclepinos/";
        }
        else if (order == 1)
        {
            morpinosImageToShow.GetComponent<Image>().sprite = morpinosSprite[11];
            creatureName = "GENEPINOS";
            creatureDes = "Morpinos of gene. Creature carry bubble of gene, storge them and use them for breed creatures";
            urlToMainDesArticle = "https://sadekgame.wordpress.com/2025/10/31/morpinos-genepinos/";
        }
        else if (order == 2)
        {
            morpinosImageToShow.GetComponent<Image>().sprite = morpinosSprite[12];
            creatureName = "ABSORPINOS";
            creatureDes = "Morpinos of nutrient. Creature carry ability of absort nearby every kind nutrient then spit out substance as 'food' for fellow creatures";
            urlToMainDesArticle = "https://sadekgame.wordpress.com/2026/10/18/struct-absorpinos/";
        }
        else if (order == 3)
        {
            morpinosImageToShow.GetComponent<Image>().sprite = morpinosSprite[13];
            creatureName = "OVEREX IMPERATOS";
            creatureDes = "Morpinos of absolute. Creature effectively and practicle commander of your base - YOU";
            urlToMainDesArticle = "https://sadekgame.wordpress.com/2026/01/19/morpinos-overex-imperatos/";
        }
    }
    #endregion
    public void OnClosePanel()
    {
        OnResetInfors();
        gameObject.SetActive(false);
    }
}
