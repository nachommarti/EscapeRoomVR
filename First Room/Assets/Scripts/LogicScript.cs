using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LogicScript : MonoBehaviour
{
    // enemy HP
    public int maxHP = 10;
    private int currentHP;
    public Text HPText;

    public void ResetHP(){
        currentHP = maxHP;
        UpdateHPText();
    }

    public void ReduceHP(){
        currentHP -= 1;
        UpdateHPText();
    }

    private void UpdateHPText(){
        HPText.text = "Enemy HP: " + currentHP.ToString();
    }

    // Start is called before the first frame update
    void Start()
    {
        ResetHP();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
