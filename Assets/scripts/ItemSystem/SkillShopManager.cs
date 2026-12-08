using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Linq;
using Unity.VisualScripting.Antlr3.Runtime.Misc;
using Unity.VisualScripting;


public class SkillShopManager : MonoBehaviour
{
    public GameObject GameManagerOBJ;
    public GameManager Manager;
    public GameObject SceneInteractable;
    public GameObject calendario;
    public GameObject panel;
    public GameObject buttonPrefab;
    public NodeParser nodeParser; 
    public List<Item> stock;
    public Sprite[] sprites;
    public DialogueGraph graph;
    public TextMeshProUGUI money;
    public bool open = false;

    public List<DialogueGraph> dialogues;
    public SpriteRenderer WeaponSprite;
    public List<TextMeshProUGUI> Texts;
    public List<UnitBehavior> team;
    public List<Button> ChooseGuy;
    public int chosenguy;
    public List<Sprite> playableMugShots;

    void Start()
    {
        if (SceneInteractable == null)
        {
            SceneInteractable = FindObjectOfType<SceneInteractables>(true).gameObject;
        }
        nodeParser = GameObject.FindGameObjectWithTag("DialogueManager").GetComponent<NodeParser>();
        GameManagerOBJ = GameObject.FindGameObjectWithTag("game manager");
        Manager = GameManagerOBJ.GetComponent<GameManager>();
        foreach (Item item in stock)
        {
            GameObject button = Instantiate(buttonPrefab, panel.transform);
            button.GetComponent<Button>().onClick.AddListener(() => Buy(item));
            button.transform.Find("Name").GetComponent<TextMeshProUGUI>().text = item.ItemName +" " + item.price;
        }
        foreach (GameObject go in Manager.team)
        {
            team.Add(go.GetComponent<UnitBehavior>());
        }
        int c = 0;
        foreach (Button b in ChooseGuy)
        {
            Debug.Log(playableMugShots.Where(obj => obj.name == Manager.team[c].GetComponent<UnitBehavior>().UnitName + " mugshot").SingleOrDefault());
            if (playableMugShots.Where(obj => obj.name == Manager.team[c].GetComponent<UnitBehavior>().UnitName + " mugshot").SingleOrDefault() != null)
            {
                b.transform.parent.gameObject.GetComponent<Image>().sprite = playableMugShots.Where(obj => obj.name == Manager.team[c].GetComponent<UnitBehavior>().UnitName + " mugshot").SingleOrDefault();
            }
            int ct = c;
            b.onClick.AddListener(() => Chooseguy(ct));
            c++;
        }
    }
    private void Update()
    {
        //  money.text = Manager.money.ToString();
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Toggle();
        }
        if (Input.GetKeyDown(KeyCode.Numlock))
        {
            UpdateSprites(Manager.Inventory[3]);
        }
    }
    public void Buy(Item item)
    {
        if (!Manager.storyBattle)
        {

        if(Manager.money >= item.price)
        {
            Manager.money -= item.price;
                team[0].skillInventory.Add(item.ItemName);
        }
        else
        {
            Toggle();
            nodeParser.StartDialogue(graph);
        }
        }
        else
        {
            if (Manager.lumenita >= item.price)
            {
                Manager.lumenita -= item.price;
                team[0].skillInventory.Add(item.ItemName);
            }
            else
            {
                Toggle();
                nodeParser.StartDialogue(graph);
            }
        }
        GameObject[] moneys =  GameObject.FindGameObjectsWithTag("money");
        foreach (GameObject money in moneys)
        {
            if(money.GetComponent<TextMeshPro>() != null)
            {
                money.GetComponent<TextMeshPro>().text = Manager.money.ToString();
            }
        }
    }
    public void Chooseguy(int i)
    {
        Debug.Log(i);
        chosenguy = i;

        foreach(Button b in ChooseGuy)
        {
            b.image.color = Color.white;
        }
        ChooseGuy[i].image.color = Color.yellow;

    }
    public void Toggle()
    {
        open = !open;
        if (open)
        {
            transform.parent.GetComponent<ButtonAssigner>().graph = dialogues[1];
        }
        else
        {
            transform.parent.GetComponent<ButtonAssigner>().graph = dialogues[0];
        }
        GameManagerOBJ = GameObject.FindGameObjectWithTag("game manager");
        Manager = GameManagerOBJ.GetComponent<GameManager>();
            if (SceneInteractable == null)
            {
                SceneInteractable = FindObjectOfType<SceneInteractables>(true).gameObject;
            }
            if (SceneInteractable != null)
            {
                foreach (Transform child in SceneInteractable.transform)
                {
                if (child.name != "Navor")
                    {
                        child.gameObject.SetActive(!open);
                    }
                }
            }

            gameObject.SetActive(!gameObject.activeInHierarchy);
            if (calendario == null)
            {
                calendario = FindObjectOfType<CalendarioUI>(true).gameObject;
            }
            if (!calendario.activeInHierarchy)
            {
                calendario.SetActive(!calendario.activeInHierarchy);
            }
    }
    public void UpdateSprites(Item item)
    {
        InventoryManager inventoryManager = FindAnyObjectByType<InventoryManager>(FindObjectsInactive.Include);

        WeaponSprite.sprite = inventoryManager.EquipableImages.Where(obj => obj.name == item.ItemName).SingleOrDefault();
        if (inventoryManager.EquipableImages.Where(obj => obj.name == item.ItemName).SingleOrDefault() == null)
        {
            WeaponSprite.sprite = inventoryManager.EquipableImages.Where(obj => obj.name == item.name).SingleOrDefault();
        }

        Texts[0].text = item.power.ToString();
        Texts[1].text = item.hit.ToString();
        Texts[2].text = item.crit.ToString();
        Texts[3].text = item.description.ToString();
    }
}
