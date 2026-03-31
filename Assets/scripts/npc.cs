using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
[Serializable]
public class DialogueChoice
{
    public int playerLineIndex;
    public int nextNodeIndex;
    public bool attemptTurnInQuest;
    public int turnInSuccessNodeIndex = -1;
    public int turnInFailureNodeIndex = -1;
}
[Serializable]
public class DialogueNode
{
    public int npcLineIndex;
    public DialogueChoice[] choices;
    public int questState;
    public int preAwardMoneyCount;
    public int[] preAwardItemID;
    public int[] preAwardItemCount;
    public bool isFinaly;
}
public class npc : MonoBehaviour
{
    public GameObject restartButton;
    public GameObject itemNameText;
    public bool finalyAwardIsGeted;
    public bool isAward;
    public AudioSource soundSrc;
    public AudioClip buttonClip;
    public GameObject portalPrefab;
    public Vector3 portalSpawnPos;
    public Vector3 portalToPos;
    public int portalToSceneIndex;
    public int finalyAwardItemCount;
    public int finalyAwardItemID;
    public int finalyAwardMoneyCount;
    public int age;
    public string nacion, nacionEn, nacionFr, nacionSp;
    public Text nacionText;
    public Text ageText;
    public Text headNpcNameText;
    public Animator anim;
    public GameObject dialogWindow;
    public int needItemsCount;
    public int questItemID;
    public bool finishQuestWithItem;
    bool questIsComplete;
    public string questName;
    public Text npcNameText;
    public string npcName, npcNameEn, npcNameFr, npcNameSp;
    public string[] playerProposals, playerProposalsEn, playerProposalsFr, playerProposalsSp;
    public string[] npcProposals, npcProposalsEn, npcProposalsFr, npcProposalsSp;
    public DialogueNode[] dialogueNodes;
    public Text npcDialogueText;
    public Button[] choiceButtons;
    public Text dialogueHistoryText;
    public RectTransform contentRectTransform;
    public int currentNodeIndex = 0;
    private string dialogueHistory = "", dialogueHistoryRu = "", dialogueHistoryEn = "", dialogueHistoryFr = "", dialogueHistorySp = "";
    public GameObject lifeSliders;
    public bool isTalking;
    public void startTalking()
    {
        restartButton.SetActive(false);
        FindObjectOfType<player>().enabled = false;
        FindObjectOfType<rifle>().enabled = false;
        isTalking = true;
        headNpcNameText.gameObject.SetActive(false);
        itemNameText.SetActive(false);
        dialogWindow.SetActive(true);
        anim.SetBool("talk", true);
        if (!finalyAwardIsGeted)
        {
            UpdateDialogueUI();
        }
        else
        {
            HideAllChoiceButtons();
            npcDialogueText.text = showAwardError();
        }
        lifeSliders.SetActive(false);
    }
    public void endTalking()
    {
        FindObjectOfType<player>().enabled = true;
        FindObjectOfType<rifle>().enabled = true;
        isTalking = false;
        headNpcNameText.gameObject.SetActive(true);
        itemNameText.SetActive(true);
        if (currentNodeIndex >= 0)
        {
            if (dialogueNodes[currentNodeIndex].questState == 3)
            {
                questIsComplete = true;
                dialogueHistoryText.text = "";
                npcDialogueText.text = "";
                getFinalyAward();
            }
        }
        else if(currentNodeIndex >= 0)
        {
            if(dialogueNodes[currentNodeIndex].questState == 3)
            questIsComplete = true;
            dialogueHistoryText.text = "";
            npcDialogueText.text = "";
            getFinalyAward();
        }
        dialogWindow.SetActive(false);
        anim.SetBool("talk", false);
        anim.Play("idle");
        FindObjectOfType<player>().endTolk();
        headNpcNameText.gameObject.SetActive(false);
        lifeSliders.SetActive(true);
    }
    void Start()
    {
        setNpcInfo();
        dialogueHistory = PlayerPrefs.GetString(npcName + "history");
        dialogueHistoryText.text = dialogueHistory;
        currentNodeIndex = PlayerPrefs.GetInt(npcName + "nodeIndex");
        if (PlayerPrefs.HasKey(npcName + "isAward"))
        {
            if(PlayerPrefs.GetInt(npcName + "isAward") == 1)
            {
                isAward = true;
            }
            else
            {
                isAward = false;
            }
        }
        if (PlayerPrefs.HasKey(npcName + "QIsComplite"))
        {
            if (PlayerPrefs.GetInt(npcName + "QIsComplite") == 1)
            {
                questIsComplete = true;
            }
            else
            {
                questIsComplete = false;
            }
        }
        if (PlayerPrefs.HasKey(npcName + "finalyAwardGeted"))
        {
            if (PlayerPrefs.GetInt(npcName + "finalyAwardGeted") == 1)
            {
                finalyAwardIsGeted = true;
            }
            else
            {
                finalyAwardIsGeted = false;
            }
        }
    }
    void UpdateDialogueUI()
    {
        if (!questIsComplete)
        {
            if(currentNodeIndex >= 0)
            {
                if (!isAward)
                {
                    for (int i = 0; i < dialogueNodes[currentNodeIndex].preAwardItemID.Length; i++)
                    {
                        if (dialogueNodes[currentNodeIndex].preAwardItemID[i] != -1 && dialogueNodes[currentNodeIndex].preAwardItemCount[i] > 0)
                        {
                            FindObjectOfType<Inventory>().addItems(dialogueNodes[currentNodeIndex].preAwardItemCount[i], dialogueNodes[currentNodeIndex].preAwardItemID[i]);
                            isAward = true;
                        }
                    }
                    if (dialogueNodes[currentNodeIndex].preAwardMoneyCount > 0)
                    {
                        FindObjectOfType<player>().getMoney((dialogueNodes[currentNodeIndex].preAwardMoneyCount));
                        isAward = true;
                    }
                }
            }
            if (currentNodeIndex < 0 || currentNodeIndex >= dialogueNodes.Length)
            {
                switch (PlayerPrefs.GetInt("LanguageIndex"))
                {
                    case 0:
                        npcDialogueText.text = "Диалог завершён!";
                        break;
                    case 1:
                        npcDialogueText.text = "Dialogue complete!";
                        break;
                    case 2:
                        npcDialogueText.text = "Dialogue terminé !";
                        break;
                    case 3:
                        npcDialogueText.text = " ¡Diálogo finalizado!";
                        break;
                }
                restartButton.SetActive(true);
                HideAllChoiceButtons();
                return;
            }
            DialogueNode node = dialogueNodes[currentNodeIndex];
            if (node.npcLineIndex >= 0 && node.npcLineIndex < npcProposals.Length)
            {
                switch (PlayerPrefs.GetInt("LanguageIndex"))
                {
                    case 0:
                        string npcLine = npcProposals[node.npcLineIndex];
                        npcDialogueText.text = npcLine;
                        AppendToHistory(npcName + ": " + npcLine);
                        break;
                    case 1:
                        string npcLineEn = npcProposalsEn[node.npcLineIndex];
                        npcDialogueText.text = npcLineEn;
                        AppendToHistory(npcNameEn + ": " + npcLineEn);
                        break;
                    case 2:
                        string npcLineFr = npcProposalsFr[node.npcLineIndex];
                        npcDialogueText.text = npcLineFr;
                        AppendToHistory(npcNameFr + ": " + npcLineFr);
                        break;
                    case 3:
                        string npcLineSp = npcProposalsSp[node.npcLineIndex];
                        npcDialogueText.text = npcLineSp;
                        AppendToHistory(npcNameSp + ": " + npcLineSp);
                        break;
                }
                dialogueHistoryRu += npcName + ": " + npcProposals[node.npcLineIndex] + "\n" + "\n";
                dialogueHistoryEn += npcNameEn + ": " + npcProposalsEn[node.npcLineIndex] + "\n" + "\n";
                dialogueHistoryFr += npcNameFr + ": " + npcProposalsFr[node.npcLineIndex] + "\n" + "\n";
                dialogueHistorySp += npcNameSp + ": " + npcProposalsSp[node.npcLineIndex] + "\n" + "\n";
            }
            else
            {
                npcDialogueText.text = "";
            }
            HideAllChoiceButtons();
            int choiceIndex;
            switch (node.questState)
            {
                case 0:
                    choiceIndex = 0;
                    choiceButtons[0].gameObject.SetActive(true);
                    choiceButtons[0].onClick.RemoveAllListeners();
                    choiceButtons[0].onClick.AddListener(() => OnChoiceSelected(0));
                    break;
                case 1:
                    choiceButtons[1].gameObject.SetActive(true);
                    choiceButtons[1].onClick.RemoveAllListeners();
                    choiceButtons[1].onClick.AddListener(() => OnChoiceSelected(1));
                    choiceButtons[2].gameObject.SetActive(true);
                    choiceButtons[2].onClick.RemoveAllListeners();
                    choiceButtons[2].onClick.AddListener(() => OnChoiceSelected(0));
                    break;
                case 2:
                    choiceButtons[3].gameObject.SetActive(true);
                    choiceButtons[3].onClick.RemoveAllListeners();
                    choiceButtons[3].onClick.AddListener(() => OnChoiceSelected(1));
                    choiceButtons[4].gameObject.SetActive(true);
                    choiceButtons[4].onClick.RemoveAllListeners();
                    choiceButtons[4].onClick.AddListener(() => OnChoiceSelected(0));
                    break;
                case 3:
                    break;
            }
        }
        else
        {
            dialogueHistoryText.text = "";
            npcDialogueText.text = showAwardError();
            HideAllChoiceButtons();
        }
    }
    void OnChoiceSelected(int choiceIndex)
    {
        if(currentNodeIndex < 0)
        {
            UpdateDialogueUI();
            return;
        }
        DialogueNode node = dialogueNodes[currentNodeIndex];
        DialogueChoice chosen = node.choices[choiceIndex];
        if (chosen.playerLineIndex >= 0 && chosen.playerLineIndex < playerProposals.Length)
        {
            switch (PlayerPrefs.GetInt("LanguageIndex"))
            {
                case 0:
                    AppendToHistory("Вы: " + playerProposals[chosen.playerLineIndex]);
                    break;
                case 1:
                    AppendToHistory("You: " + playerProposalsEn[chosen.playerLineIndex]);
                    break;
                case 2:
                    AppendToHistory("Vous: " + playerProposalsFr[chosen.playerLineIndex]);
                    break;
                case 3:
                    AppendToHistory("Usted: " + playerProposalsSp[chosen.playerLineIndex]);
                    break;
            }
            dialogueHistoryRu += "Вы: " + playerProposals[chosen.playerLineIndex] + "\n" + "\n";
            dialogueHistoryEn += "You: " + playerProposalsEn[chosen.playerLineIndex] + "\n" + "\n";
            dialogueHistoryFr += "Vous: " + playerProposalsFr[chosen.playerLineIndex] + "\n" + "\n";
            dialogueHistorySp += "Usted: " + playerProposalsSp[chosen.playerLineIndex] + "\n" + "\n";
        }
        if (chosen.attemptTurnInQuest)
        {
            if (!finishQuestWithItem)
            {
                if (PlayerPrefs.GetInt(questName) == 1)
                {
                    if (chosen.turnInSuccessNodeIndex >= 0 && chosen.turnInSuccessNodeIndex < dialogueNodes.Length)
                    {
                        currentNodeIndex = chosen.turnInSuccessNodeIndex;
                    }
                }
                else
                {
                    if (chosen.turnInFailureNodeIndex >= 0 && chosen.turnInFailureNodeIndex < dialogueNodes.Length)
                    {
                        currentNodeIndex = chosen.turnInFailureNodeIndex;
                    }
                }
            }
            else
            {
                for (int i = 0; i < FindObjectOfType<Inventory>().slots.Length; i++)
                {
                    if (FindObjectOfType<Inventory>().slots[i].GetComponent<slot>().ID == questItemID && FindObjectOfType<Inventory>().slots[i].GetComponent<slot>().count >= needItemsCount && currentNodeIndex != chosen.turnInSuccessNodeIndex)
                    {
                        if (chosen.turnInSuccessNodeIndex >= 0 && chosen.turnInSuccessNodeIndex < dialogueNodes.Length)
                        {
                            currentNodeIndex = chosen.turnInSuccessNodeIndex;
                            FindObjectOfType<Inventory>().slots[i].GetComponent<slot>().count -= needItemsCount;
                            if (FindObjectOfType<Inventory>().slots[i].GetComponent<slot>().count == 0)
                            {
                                FindObjectOfType<Inventory>().itemName.text = "";
                                for (int x = 0; i < FindObjectOfType<Inventory>().itemsHand.Length; i++)
                                {
                                    FindObjectOfType<Inventory>().itemsHand[i].SetActive(false);
                                    itemNameText.GetComponent<Text>().text = "";
                                }
                            }
                        }
                    }
                    else if (i == FindObjectOfType<Inventory>().slots.Length - 1 && currentNodeIndex != chosen.turnInSuccessNodeIndex)
                    {
                        if (chosen.turnInFailureNodeIndex >= 0 && chosen.turnInFailureNodeIndex < dialogueNodes.Length)
                        {
                            currentNodeIndex = chosen.turnInFailureNodeIndex;
                        }
                    }
                }
            }
            
        }
        else
        {
            currentNodeIndex = chosen.nextNodeIndex;
        }
        UpdateDialogueUI();
    }
    void AppendToHistory(string line)
    {
        dialogueHistory += line + "\n" + "\n";
        if (dialogueHistoryText != null)
        {
            dialogueHistoryText.text = dialogueHistory;
        }
        UpdateContentSize();
    }
    void HideAllChoiceButtons()
    {
        foreach (Button btn in choiceButtons)
        {
            btn.gameObject.SetActive(false);
        }
    }
    void UpdateContentSize()
    {
        Canvas.ForceUpdateCanvases();
        float preferredHeight = dialogueHistoryText.preferredHeight;
        contentRectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, preferredHeight);
        StartCoroutine(scrolDown());
    }
    IEnumerator scrolDown()
    {
        yield return new WaitForEndOfFrame();
        ScrollRect scrollRect = contentRectTransform.transform.parent.GetComponentInParent<ScrollRect>();
        if (scrollRect != null)
        {
            Scrollbar scrollbar = scrollRect.verticalScrollbar;
            if (scrollbar != null)
            {
                scrollbar.value = 0f;
            }
        }
    }
    public void restartDialog()
    {
        restartButton.SetActive(false);
        if (currentNodeIndex >= 0)
        {
            if(dialogueNodes[currentNodeIndex].questState == 3)
            getFinalyAward();
            questIsComplete = true;
        }
        if (!isAward)
        {
            dialogueHistoryText.text = "";
            dialogueHistory = "";
            currentNodeIndex = 0;
            UpdateDialogueUI();
        }
        else
        {
            dialogueHistoryText.text = "";
            npcDialogueText.text = showAwardError();
            HideAllChoiceButtons();
        }  
    }
    public void getFinalyAward()
    {
        if (!finalyAwardIsGeted)
        {
            if (finalyAwardItemID != -1 && finalyAwardItemCount > 0)
            {
                FindObjectOfType<Inventory>().addItems(finalyAwardItemCount, finalyAwardItemID);
                isAward = true;
                finalyAwardIsGeted = true;
            }
            if (finalyAwardMoneyCount > 0)
            {
                FindObjectOfType<player>().getMoney((finalyAwardMoneyCount));
                isAward = true;
                finalyAwardIsGeted = true;
            }
            if (portalToSceneIndex != -1)
            {
                portal portal = Instantiate(portalPrefab, portalSpawnPos, Quaternion.identity).GetComponentInChildren<portal>();
                portal.pos = portalToPos;
                portal.scene = portalToSceneIndex;
                isAward = true;
                finalyAwardIsGeted = true;
            }
        }
    }
    public void playButtonSound()
    {
        soundSrc.clip = buttonClip;
        soundSrc.Play();
    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) && dialogWindow.active == true)
        {
            endTalking();
        }
    }
    public void save()
    {
        PlayerPrefs.SetString(npcName + "history", dialogueHistory);
        PlayerPrefs.SetInt(npcName + "nodeIndex", currentNodeIndex);
        if(isAward == true)
        {
            PlayerPrefs.SetInt(npcName + "isAward", 1);
        }
        else
        {
            PlayerPrefs.SetInt(npcName + "isAward", 0);
        }
        if (questIsComplete == true)
        {
            PlayerPrefs.SetInt(npcName + "QIsComplite", 1);
        }
        else
        {
            PlayerPrefs.SetInt(npcName + "QIsComplite", 0);
        }
        if (finalyAwardIsGeted == true)
        {
            PlayerPrefs.SetInt(npcName + "finalyAwardGeted", 1);
        }
        else
        {
            PlayerPrefs.SetInt(npcName + "finalyAwardGeted", 0);
        }
    }
    public string showAwardError()
    {
        switch (PlayerPrefs.GetInt("LanguageIndex"))
        {
            case 0:
                return "Извини но ты уже получил награду за этот диалог! Можешь просто выйти из него.";
            case 1:
                return "Sorry, but you’ve already claimed the reward for this dialogue. You can just leave it now.";
            case 2:
                return "Désolé, mais tu as déjà reçu la récompense pour ce dialogue. Tu peux simplement le quitter.";
            case 3:
                return "Lo siento, pero ya has recibido la recompensa por este diálogo. Ahora puedes salir.";
        }
        return null;
    }
    public void setNpcInfo()
    {
        if(questIsComplete || finalyAwardIsGeted)
        {
            showAwardError();
        }
        switch (PlayerPrefs.GetInt("LanguageIndex"))
        {
            case 0:
                string suffix;
                if (age % 10 == 1 && age % 100 != 11)
                    suffix = "год";
                else if ((age % 10 >= 2 && age % 10 <= 4) && !(age % 100 >= 12 && age % 100 <= 14))
                    suffix = "года";
                else
                    suffix = "лет";

                ageText.text = "Возраст: " + age + " " + suffix + ".";
                nacionText.text = "Раса: " + nacion + ".";
                npcNameText.text = npcName;
                headNpcNameText.text = npcName;
                dialogueHistory = dialogueHistoryRu;
                dialogueHistoryText.text = dialogueHistory;
                break;
            case 1:
                string yearWord = (age == 1) ? "year" : "years";
                ageText.text = "Age: " + age + " " + yearWord + " old.";
                nacionText.text = "Race: " + nacionEn + ".";
                npcNameText.text = npcNameEn;
                headNpcNameText.text = npcNameEn;
                dialogueHistory = dialogueHistoryEn;
                dialogueHistoryText.text = dialogueHistory;
                break;
            case 2:
                string yearWordFr = (age == 1) ? "an" : "ans";
                ageText.text = "Âge : " + age + " " + yearWordFr + ".";
                nacionText.text = "Race : " + nacionFr + ".";
                npcNameText.text = npcNameFr;
                headNpcNameText.text = npcNameFr;
                dialogueHistory = dialogueHistoryFr;
                dialogueHistoryText.text = dialogueHistory;
                break;
            case 3:
                string yearWordSp = (age == 1) ? "año" : "años";
                ageText.text = "Edad: " + age + " " + yearWordSp + ".";
                nacionText.text = "Raza: " + nacionSp + ".";
                npcNameText.text = npcNameSp;
                headNpcNameText.text = npcNameSp;
                dialogueHistory = dialogueHistorySp;
                dialogueHistoryText.text = dialogueHistory;
                break;
        }

    }
}
