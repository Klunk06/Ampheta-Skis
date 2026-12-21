using UnityEngine;

public class InformationPanels : MonoBehaviour
{
    public GameObject whyPanel;
    public GameObject inspirationPanel;


    void Start()
    {
        whyPanel.SetActive(false);
        
        inspirationPanel.SetActive(false);
    }


    public void InfoButtonClicked(){
        if(!inspirationPanel.activeInHierarchy && !whyPanel.activeInHierarchy){
            inspirationPanel.SetActive(true);
            whyPanel.SetActive(false);
        }
        else if(inspirationPanel.activeInHierarchy || whyPanel.activeInHierarchy){
            inspirationPanel.SetActive(false);
            whyPanel.SetActive(false);
        }
    }

    public void WhyMoreClicked(){
        inspirationPanel.SetActive(true);
        whyPanel.SetActive(false);
    }

    public void InspirationMoreClicked(){
        inspirationPanel.SetActive(false);
        whyPanel.SetActive(true);
    }
}
