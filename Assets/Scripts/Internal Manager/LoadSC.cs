using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LoadSC : MonoBehaviour
{
    [SerializeField] SceneSC sceneMN;
    [SerializeField] Slider loadSlide;

    [Header("Variables")]
    private float loadSpd;
    void Start()
    {
        sceneMN = GameObject.Find("GenMN").GetComponent<SceneSC>();
        SetupStart();
        StartCoroutine(RunLoad());
    }
    void SetupStart()
    {
        loadSlide.value = 0;
    }
    IEnumerator RunLoad()
    {
        loadSpd = Random.Range(0.01f, 0.9f);
        if (loadSlide.value >= 1)
        {
            StopCoroutine(RunLoad());
            sceneMN.LoadScene(1);
        }
        yield return new WaitForSeconds(0.1f);
        loadSlide.value += loadSpd * Time.deltaTime * 10;
        StartCoroutine(RunLoad());
    }
      public void OnToWebsite()
  {
      Application.OpenURL("https://sadekgame.wordpress.com/contact-about/");
  }
  private void ONupdateTips()
  {
      switch (loadingState)
      {
          case 0:
              loadingTpdsTxt.text = "Loading";
              break;
          case 1:
              loadingTpdsTxt.text = "Loading.";
              break;
          case 2:
              loadingTpdsTxt.text = "Loading..";
              break;
              case 3:
              loadingTpdsTxt.text = "Loading...";
              break;
          case 4:
              loadingTpdsTxt.text = "Loading...";
              break;
      }
      if (loadingState == 4) loadingState = 0;
      else loadingState++;
  }
}
